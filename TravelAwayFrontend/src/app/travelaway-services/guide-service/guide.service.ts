import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable, TimeoutError, of } from 'rxjs';
import { catchError, map, shareReplay, tap, timeout } from 'rxjs/operators';
import { API_BASE_URL, API_TIMEOUT_MS } from '../../core/api.config';
import {
  IDestinationGuideDetail,
  IDestinationGuideSummary
} from '../../travelaway-interfaces/customer-interface/destination-guide';
import { PwaService } from '../pwa-service/pwa.service';

const OFFLINE_GUIDES_CACHE_KEY = 'travelaway_offline_guides_cache_v1';
const PACKING_CHECKLIST_PREFIX = 'travelaway_packing_checked_';
const DOC_CHECKLIST_PREFIX = 'travelaway_doc_checked_';

interface IFallbackGuidesPayload {
  guides?: IDestinationGuideDetail[];
}

@Injectable({
  providedIn: 'root'
})
export class GuideService {
  private readonly baseUrl = `${API_BASE_URL}/guides`;
  private fallbackGuides$?: Observable<IDestinationGuideDetail[]>;

  constructor(
    private readonly http: HttpClient,
    private readonly pwaService: PwaService
  ) {}

  getAllGuides(): Observable<IDestinationGuideSummary[]> {
    return this.http.get<IDestinationGuideSummary[]>(this.baseUrl).pipe(
      timeout(API_TIMEOUT_MS),
      tap(() => this.pwaService.setOfflinePreviewMode(false)),
      catchError(err => {
        if (!this.shouldFallback(err)) {
          throw err;
        }
        this.pwaService.setOfflinePreviewMode(true);
        return this.loadOfflineGuides().pipe(
          map(guides => guides.map(g => this.toSummary(g)))
        );
      })
    );
  }

  getGuideBySlug(slugOrKeyword: string): Observable<IDestinationGuideDetail | null> {
    const clean = encodeURIComponent((slugOrKeyword || 'phu-quoc').trim());
    return this.http.get<IDestinationGuideDetail>(`${this.baseUrl}/${clean}`).pipe(
      timeout(API_TIMEOUT_MS),
      tap(guide => {
        this.pwaService.setOfflinePreviewMode(false);
        this.saveGuideToLocalCache(guide);
      }),
      catchError(err => {
        if (!this.shouldFallback(err)) {
          if (err instanceof HttpErrorResponse && err.status === 404) {
            return of(null);
          }
          throw err;
        }
        this.pwaService.setOfflinePreviewMode(true);
        return this.loadOfflineGuides().pipe(
          map(guides => this.findMatchingGuide(guides, slugOrKeyword))
        );
      })
    );
  }

  /**
   * Maps a city/destination/package name to one of the seeded guide slugs for direct deep-linking.
   */
  resolveSlugForDestination(destinationOrCity?: string): string {
    const text = (destinationOrCity || '').toLowerCase();
    if (text.includes('phu quoc') || text.includes('sunset town') || text.includes('hon thom') || text.includes('vinpearl') || text.includes('vietnam')) {
      return 'phu-quoc';
    }
    if (text.includes('cebu') || text.includes('bohol') || text.includes('moalboal') || text.includes('kawasan') || text.includes('balicasag') || text.includes('manila') || text.includes('philippines')) {
      return 'cebu-bohol';
    }
    if (text.includes('seoul') || text.includes('gangwon') || text.includes('korea') || text.includes('jeju') || text.includes('busan') || text.includes('nami')) {
      return 'seoul-gangwon';
    }
    if (text.includes('goa') || text.includes('hosur') || text.includes('bengaluru') || text.includes('india') || text.includes('kerala') || text.includes('jaipur') || text.includes('manali')) {
      return 'goa-hosur';
    }
    if (text.includes('bali') || text.includes('ubud') || text.includes('indonesia') || text.includes('nusa penida')) {
      return 'bali';
    }
    if (text.includes('tokyo') || text.includes('kyoto') || text.includes('osaka') || text.includes('japan')) {
      return 'tokyo-kyoto';
    }
    return 'phu-quoc';
  }

  /** Persists a guide explicitly into localStorage so travelers have it offline on ferries/islands. */
  saveGuideToLocalCache(guide: IDestinationGuideDetail): void {
    try {
      const cached = this.readCachedGuides();
      const filtered = cached.filter(g => g.slug !== guide.slug);
      localStorage.setItem(OFFLINE_GUIDES_CACHE_KEY, JSON.stringify([guide, ...filtered]));
    } catch {
      // Ignore storage quota errors
    }
  }

  getCheckedPackingIds(slug: string): Set<string> {
    return this.readSet(`${PACKING_CHECKLIST_PREFIX}${slug}`);
  }

  togglePackingItem(slug: string, itemKey: string): Set<string> {
    const current = this.getCheckedPackingIds(slug);
    if (current.has(itemKey)) {
      current.delete(itemKey);
    } else {
      current.add(itemKey);
    }
    this.writeSet(`${PACKING_CHECKLIST_PREFIX}${slug}`, current);
    return current;
  }

  getCheckedDocumentIds(slug: string): Set<string> {
    return this.readSet(`${DOC_CHECKLIST_PREFIX}${slug}`);
  }

  toggleDocumentItem(slug: string, docId: string): Set<string> {
    const current = this.getCheckedDocumentIds(slug);
    if (current.has(docId)) {
      current.delete(docId);
    } else {
      current.add(docId);
    }
    this.writeSet(`${DOC_CHECKLIST_PREFIX}${slug}`, current);
    return current;
  }

  exportBudgetForGlobalLedger(params: {
    destinationName: string;
    days: number;
    travelers: number;
    currencyCode: string;
    rateFromInr: number;
    breakdownInr: { label: string; category: string; amountInr: number }[];
    contingencyPercent: number;
  }): string {
    const split = Math.max(1, params.travelers || 1);
    const subtotalInr = params.breakdownInr.reduce((s, item) => s + item.amountInr, 0);
    const contingencyInr = Math.round(subtotalInr * (Math.max(0, params.contingencyPercent) / 100));
    const grandTotalInr = subtotalInr + contingencyInr;

    const convert = (inr: number) => Math.round(inr * params.rateFromInr * 100) / 100;

    return JSON.stringify(
      {
        schema: 'globalledger-budget-v1',
        source: 'TravelAway Door-to-Door Trip Companion',
        exportedAt: new Date().toISOString(),
        tripName: `${params.destinationName} (${params.days}D / ${split} Travelers)`,
        travelers: split,
        days: params.days,
        currency: params.currencyCode,
        totalAmount: convert(grandTotalInr),
        perTravelerAmount: convert(grandTotalInr / split),
        contingencyPercent: params.contingencyPercent,
        items: [
          ...params.breakdownInr.map(line => ({
            category: line.category,
            title: line.label,
            amountInr: line.amountInr,
            amount: convert(line.amountInr),
            perTraveler: convert(line.amountInr / split)
          })),
          {
            category: 'contingency',
            title: `Contingency Buffer (${params.contingencyPercent}%)`,
            amountInr: contingencyInr,
            amount: convert(contingencyInr),
            perTraveler: convert(contingencyInr / split)
          }
        ]
      },
      null,
      2
    );
  }

  private loadOfflineGuides(): Observable<IDestinationGuideDetail[]> {
    const cached = this.readCachedGuides();
    if (!this.fallbackGuides$) {
      this.fallbackGuides$ = this.http
        .get<IFallbackGuidesPayload>('assets/fallback-catalog.json')
        .pipe(
          map(payload => (Array.isArray(payload?.guides) ? payload.guides : [])),
          catchError(() => of([])),
          shareReplay(1)
        );
    }

    return this.fallbackGuides$.pipe(
      map(assetGuides => {
        // Merge localStorage-cached live guides over bundled fallback guides
        const merged = new Map<string, IDestinationGuideDetail>();
        assetGuides.forEach(g => merged.set(g.slug, g));
        cached.forEach(g => merged.set(g.slug, g));
        return Array.from(merged.values());
      })
    );
  }

  private findMatchingGuide(guides: IDestinationGuideDetail[], slugOrKeyword: string): IDestinationGuideDetail | null {
    if (!guides.length) {
      return null;
    }
    const q = (slugOrKeyword || '').trim().toLowerCase();
    const slugCandidate = q.replace(/\s+/g, '-');
    const exact = guides.find(g => g.slug.toLowerCase() === q || g.slug.toLowerCase() === slugCandidate);
    if (exact) {
      return exact;
    }

    return (
      guides.find(
        g =>
          g.destinationName.toLowerCase().includes(q) ||
          g.country.toLowerCase() === q ||
          (g.matchKeywords || []).some(k => k.toLowerCase().includes(q) || q.includes(k.toLowerCase()))
      ) || guides[0]
    );
  }

  private toSummary(g: IDestinationGuideDetail): IDestinationGuideSummary {
    return {
      id: g.id,
      slug: g.slug,
      destinationName: g.destinationName,
      country: g.country,
      region: g.region,
      heroSubtitle: g.heroSubtitle,
      localCurrency: g.localCurrency,
      bestSeasons: g.bestSeasons,
      matchKeywords: g.matchKeywords || [],
      hubProcedureCount: (g.hubProcedures || []).length,
      transitLegCount: (g.transitLegs || []).length,
      restaurantCount: (g.restaurants || []).length,
      photoSpotCount: (g.photoSpots || []).length,
      scamAlertCount: (g.scamAlerts || []).length
    };
  }

  private shouldFallback(error: unknown): boolean {
    if (error instanceof TimeoutError) {
      return true;
    }
    if (error instanceof HttpErrorResponse) {
      return error.status === 0 || error.status >= 500;
    }
    return false;
  }

  private readCachedGuides(): IDestinationGuideDetail[] {
    try {
      const raw = localStorage.getItem(OFFLINE_GUIDES_CACHE_KEY);
      if (!raw) {
        return [];
      }
      const parsed = JSON.parse(raw);
      return Array.isArray(parsed) ? parsed : [];
    } catch {
      return [];
    }
  }

  private readSet(key: string): Set<string> {
    try {
      const raw = localStorage.getItem(key);
      if (!raw) {
        return new Set();
      }
      const parsed = JSON.parse(raw);
      return Array.isArray(parsed) ? new Set<string>(parsed) : new Set();
    } catch {
      return new Set();
    }
  }

  private writeSet(key: string, values: Set<string>): void {
    try {
      localStorage.setItem(key, JSON.stringify(Array.from(values)));
    } catch {
      // Ignore storage errors
    }
  }
}
