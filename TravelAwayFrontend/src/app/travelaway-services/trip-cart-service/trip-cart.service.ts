import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable } from 'rxjs';
import { map } from 'rxjs/operators';

export type TripCartVertical = 'package' | 'stay' | 'transport';

export interface ITripCartItem {
  uid: string;
  vertical: TripCartVertical;
  itemId: number;
  title: string;
  city: string;
  country?: string;
  typeLabel: string;
  unitPriceInr: number;
  pricingUnit: string;
  quantity: number;
  startDate?: string;
  endDate?: string;
  notes?: string;
}

const CART_STORAGE_KEY = 'travelaway_unified_trip_cart_v1';

@Injectable({
  providedIn: 'root'
})
export class TripCartService {
  private readonly itemsSubject = new BehaviorSubject<ITripCartItem[]>(this.loadFromStorage());

  readonly items$: Observable<ITripCartItem[]> = this.itemsSubject.asObservable();
  readonly count$: Observable<number> = this.items$.pipe(map(list => list.length));
  readonly totalInr$: Observable<number> = this.items$.pipe(
    map(list => list.reduce((sum, item) => sum + item.unitPriceInr * Math.max(1, item.quantity), 0))
  );

  get currentItems(): ITripCartItem[] {
    return this.itemsSubject.value;
  }

  get totalInr(): number {
    return this.currentItems.reduce((sum, item) => sum + item.unitPriceInr * Math.max(1, item.quantity), 0);
  }

  isInCart(vertical: TripCartVertical, itemId: number): boolean {
    return this.currentItems.some(i => i.vertical === vertical && i.itemId === itemId);
  }

  addItem(item: Omit<ITripCartItem, 'uid'>): void {
    const uid = `${item.vertical}-${item.itemId}`;
    const existing = this.currentItems.find(i => i.uid === uid);
    let updated: ITripCartItem[];

    if (existing) {
      updated = this.currentItems.map(i =>
        i.uid === uid
          ? {
              ...i,
              quantity: Math.max(1, i.quantity + Math.max(1, item.quantity)),
              startDate: item.startDate || i.startDate,
              endDate: item.endDate || i.endDate
            }
          : i
      );
    } else {
      updated = [...this.currentItems, { ...item, uid, quantity: Math.max(1, item.quantity) }];
    }

    this.commit(updated);
  }

  updateQuantity(uid: string, quantity: number): void {
    const clamped = Math.max(1, Math.min(30, Math.round(quantity || 1)));
    this.commit(this.currentItems.map(i => (i.uid === uid ? { ...i, quantity: clamped } : i)));
  }

  removeItem(uid: string): void {
    this.commit(this.currentItems.filter(i => i.uid !== uid));
  }

  clear(): void {
    this.commit([]);
  }

  buildShareableToken(tripName: string, travelers: number): string {
    const payload = {
      n: tripName || 'TravelAway Group Trip',
      t: Math.max(1, travelers || 2),
      items: this.currentItems.map(i => ({
        v: i.vertical,
        id: i.itemId,
        title: i.title,
        city: i.city,
        type: i.typeLabel,
        p: i.unitPriceInr,
        u: i.pricingUnit,
        q: i.quantity,
        s: i.startDate || '',
        e: i.endDate || ''
      }))
    };

    const json = JSON.stringify(payload);
    return btoa(unescape(encodeURIComponent(json)));
  }

  importFromShareToken(token: string): { tripName: string; travelers: number; importedCount: number } | null {
    try {
      const json = decodeURIComponent(escape(atob(token)));
      const parsed = JSON.parse(json);
      if (!parsed || !Array.isArray(parsed.items)) {
        return null;
      }

      const items: ITripCartItem[] = parsed.items.map((raw: any) => ({
        uid: `${raw.v}-${raw.id}`,
        vertical: raw.v,
        itemId: Number(raw.id) || 0,
        title: String(raw.title || 'Trip Item'),
        city: String(raw.city || ''),
        typeLabel: String(raw.type || raw.v),
        unitPriceInr: Number(raw.p) || 0,
        pricingUnit: String(raw.u || 'per trip'),
        quantity: Math.max(1, Number(raw.q) || 1),
        startDate: raw.s || undefined,
        endDate: raw.e || undefined
      }));

      this.commit(items);
      return {
        tripName: String(parsed.n || 'Shared Group Trip'),
        travelers: Math.max(1, Number(parsed.t) || 2),
        importedCount: items.length
      };
    } catch {
      return null;
    }
  }

  /**
   * Produces a clean JSON expense payload designed for GlobalLedger group expense splitting.
   */
  exportForGlobalLedger(tripName: string, travelers: number, displayCurrency: string, rateFromInr: number): string {
    const splitCount = Math.max(1, travelers || 1);
    const expenses = this.currentItems.map(item => {
      const subtotalInr = item.unitPriceInr * item.quantity;
      const converted = Math.round(subtotalInr * rateFromInr * 100) / 100;
      return {
        category: item.vertical,
        title: item.title,
        location: item.city,
        quantity: item.quantity,
        pricingUnit: item.pricingUnit,
        amountInr: subtotalInr,
        amount: converted,
        currency: displayCurrency,
        perTraveler: Math.round((converted / splitCount) * 100) / 100,
        startDate: item.startDate || null,
        endDate: item.endDate || null
      };
    });

    const totalInr = this.totalInr;
    const totalDisplay = Math.round(totalInr * rateFromInr * 100) / 100;

    return JSON.stringify(
      {
        schema: 'globalledger-trip-v1',
        source: 'TravelAway PWA',
        exportedAt: new Date().toISOString(),
        tripName: tripName || 'TravelAway Itinerary',
        travelers: splitCount,
        currency: displayCurrency,
        totalAmount: totalDisplay,
        perTravelerAmount: Math.round((totalDisplay / splitCount) * 100) / 100,
        expenses
      },
      null,
      2
    );
  }

  private commit(items: ITripCartItem[]): void {
    this.itemsSubject.next(items);
    try {
      localStorage.setItem(CART_STORAGE_KEY, JSON.stringify(items));
    } catch {
      // ignore storage errors
    }
  }

  private loadFromStorage(): ITripCartItem[] {
    try {
      const raw = localStorage.getItem(CART_STORAGE_KEY);
      if (!raw) {
        return [];
      }
      const parsed = JSON.parse(raw);
      return Array.isArray(parsed) ? parsed : [];
    } catch {
      return [];
    }
  }
}
