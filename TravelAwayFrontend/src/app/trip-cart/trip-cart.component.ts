import { Component, OnDestroy, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { Subscription } from 'rxjs';
import { CurrencyService } from '../travelaway-services/currency-service/currency.service';
import { OfflineItineraryService } from '../travelaway-services/offline-itinerary-service/offline-itinerary.service';
import { ToastService } from '../travelaway-services/toast-service/toast.service';
import { ITripCartItem, TripCartService } from '../travelaway-services/trip-cart-service/trip-cart.service';

@Component({
  selector: 'app-trip-cart',
  standalone: false,
  template: `
    <app-header></app-header>

    <div class="container cart-page">
      <div class="cart-header">
        <div>
          <h1><i class="fa fa-shopping-bag text-primary"></i> Unified Trip Cart &amp; Group Planner</h1>
          <p>Combine Packages, Stays, and Transport legs into one shareable itinerary with multi-currency splits</p>
        </div>
        <div style="display:flex; gap:8px; flex-wrap:wrap;">
          <a routerLink="/explore" class="btn btn-primary btn-sm"><i class="fa fa-compass"></i> Add More Items</a>
          <a routerLink="/offline-itineraries" class="btn btn-default btn-sm"><i class="fa fa-cloud-download"></i> Offline Vault</a>
        </div>
      </div>

      <div *ngIf="items.length === 0" class="empty-cart-card">
        <i class="fa fa-suitcase fa-3x text-muted"></i>
        <h4>Your unified trip cart is empty</h4>
        <p>Mix and match curated packages, stays (hotels, villas, glamping, capsules), and transport (flights, trains, ferries, scooters, bikes).</p>
        <a routerLink="/explore" class="btn btn-primary">Explore One-Stop Catalog</a>
      </div>

      <div class="row" *ngIf="items.length > 0">
        <div class="col-md-8">
          <div class="panel panel-default" *ngFor="let item of items" style="margin-bottom: 14px;">
            <div class="panel-body cart-row">
              <div>
                <span class="label" [ngClass]="item.vertical === 'package' ? 'label-primary' : (item.vertical === 'stay' ? 'label-success' : 'label-info')">
                  {{ item.vertical | titlecase }} &middot; {{ item.typeLabel }}
                </span>
                <h4 style="margin: 6px 0 2px; font-weight: 700;">{{ item.title }}</h4>
                <small class="text-muted">
                  <i class="fa fa-map-marker"></i> {{ item.city }}
                  &middot; {{ item.unitPriceInr | travelPrice }} {{ item.pricingUnit }}
                </small>
              </div>
              <div class="cart-controls">
                <input
                  type="number"
                  class="form-control input-sm"
                  style="width: 68px;"
                  min="1"
                  max="30"
                  [ngModel]="item.quantity"
                  (ngModelChange)="updateQty(item.uid, $event)"
                  aria-label="Quantity">
                <strong class="line-total">{{ (item.unitPriceInr * item.quantity) | travelPrice }}</strong>
                <button type="button" class="btn btn-danger btn-xs" (click)="remove(item.uid)" title="Remove item">
                  <i class="fa fa-trash"></i>
                </button>
              </div>
            </div>
          </div>
        </div>

        <div class="col-md-4">
          <div class="panel panel-default summary-box sticky-summary">
            <div class="panel-body">
              <h3 style="margin-top: 0; font-weight: 700;">Trip Summary</h3>
              <div class="form-group">
                <label>Trip Name</label>
                <input type="text" [(ngModel)]="tripName" class="form-control input-sm" placeholder="e.g. Phu Quoc &amp; Seoul 2027">
              </div>
              <div class="form-group">
                <label>Travelers (for group split)</label>
                <input type="number" [(ngModel)]="travelers" min="1" max="30" class="form-control input-sm">
              </div>

              <div class="totals-box">
                <div class="tot-line"><span>Items</span><strong>{{ items.length }}</strong></div>
                <div class="tot-line"><span>Est. Trip Total</span><strong class="text-danger">{{ totalInr | travelPrice }}</strong></div>
                <div class="tot-line"><span>Per Traveler ({{ travelers }})</span><strong>{{ perTravelerInr | travelPrice }}</strong></div>
              </div>

              <button type="button" class="btn btn-success btn-block" (click)="saveOffline()">
                <i class="fa fa-cloud-download"></i> Save Itinerary for Offline Access
              </button>
              <button type="button" class="btn btn-primary btn-block" (click)="copyShareLink()">
                <i class="fa fa-share-alt"></i> Copy Shareable Group-Trip Link
              </button>
              <button type="button" class="btn btn-default btn-block" (click)="exportGlobalLedger()">
                <i class="fa fa-exchange"></i> Export JSON for GlobalLedger Split
              </button>
              <button type="button" class="btn btn-link btn-block text-danger" (click)="clearCart()">
                Clear Trip Cart
              </button>

              <div *ngIf="shareUrl" class="alert alert-info" style="margin-top: 10px; word-break: break-all; font-size: 11px;">
                <strong>Shareable Link:</strong><br>{{ shareUrl }}
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>

    <app-footer></app-footer>
  `,
  styles: [`
    .cart-page { margin-top: 30px; margin-bottom: 50px; min-height: 72vh; }
    .cart-header { display: flex; justify-content: space-between; align-items: center; flex-wrap: wrap; gap: 10px; margin-bottom: 20px; }
    .cart-header h1 { margin: 0; font-size: 28px; font-weight: 700; color: #2c3e50; }
    .cart-header p { margin: 4px 0 0; color: #7f8c8d; }
    .empty-cart-card { background: #fff; border-radius: 10px; padding: 45px 25px; text-align: center; color: #7f8c8d; }
    .cart-row { display: flex; justify-content: space-between; align-items: center; flex-wrap: wrap; gap: 12px; }
    .cart-controls { display: flex; align-items: center; gap: 10px; }
    .line-total { min-width: 90px; text-align: right; color: #2c3e50; }
    .totals-box { background: #f8f9fa; border-radius: 8px; padding: 12px; margin: 12px 0; }
    .tot-line { display: flex; justify-content: space-between; margin-bottom: 6px; font-size: 14px; }
  `]
})
export class TripCartComponent implements OnInit, OnDestroy {
  items: ITripCartItem[] = [];
  totalInr = 0;
  tripName = 'Global Multi-Modal Trip';
  travelers = 2;
  shareUrl = '';

  private readonly sub = new Subscription();

  constructor(
    private tripCartService: TripCartService,
    private offlineItineraryService: OfflineItineraryService,
    private currencyService: CurrencyService,
    private toastService: ToastService,
    private route: ActivatedRoute
  ) { }

  ngOnInit(): void {
    this.sub.add(
      this.tripCartService.items$.subscribe(list => {
        this.items = list;
        this.totalInr = this.tripCartService.totalInr;
      })
    );

    const shareToken = this.route.snapshot.queryParamMap.get('share');
    if (shareToken) {
      const imported = this.tripCartService.importFromShareToken(shareToken);
      if (imported) {
        this.tripName = imported.tripName;
        this.travelers = imported.travelers;
        this.toastService.success(
          `Loaded shared trip "${imported.tripName}" (${imported.importedCount} items).`,
          'Shared Trip Loaded'
        );
      }
    }
  }

  ngOnDestroy(): void {
    this.sub.unsubscribe();
  }

  get perTravelerInr(): number {
    return this.totalInr / Math.max(1, this.travelers || 1);
  }

  updateQty(uid: string, qty: number): void {
    this.tripCartService.updateQuantity(uid, qty);
  }

  remove(uid: string): void {
    this.tripCartService.removeItem(uid);
  }

  clearCart(): void {
    this.tripCartService.clear();
    this.shareUrl = '';
  }

  saveOffline(): void {
    const saved = this.offlineItineraryService.saveTripPlanForOffline(this.tripName, this.travelers, this.items);
    this.toastService.success(`Saved "${saved.title}" (${saved.referenceCode}) for offline viewing.`, 'Saved Offline');
  }

  copyShareLink(): void {
    const token = this.tripCartService.buildShareableToken(this.tripName, this.travelers);
    const origin = typeof window !== 'undefined' ? window.location.origin : '';
    this.shareUrl = `${origin}/trip-cart?share=${encodeURIComponent(token)}`;
    if (typeof navigator !== 'undefined' && navigator.clipboard) {
      navigator.clipboard.writeText(this.shareUrl).catch(() => {});
    }
    this.toastService.success('Shareable group-trip link generated and copied!', 'Link Ready');
  }

  exportGlobalLedger(): void {
    const cur = this.currencyService.current;
    const json = this.tripCartService.exportForGlobalLedger(this.tripName, this.travelers, cur.code, cur.rateFromInr);
    if (typeof window !== 'undefined') {
      const blob = new Blob([json], { type: 'application/json' });
      const url = URL.createObjectURL(blob);
      const a = document.createElement('a');
      a.href = url;
      a.download = `travelaway-globalledger-${Date.now()}.json`;
      a.click();
      URL.revokeObjectURL(url);
    }
    this.toastService.success('Exported GlobalLedger-compatible expense JSON.', 'Export Ready');
  }
}
