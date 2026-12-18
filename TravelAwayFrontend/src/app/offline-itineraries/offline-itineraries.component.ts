import { Component, OnDestroy, OnInit } from '@angular/core';
import { Subscription } from 'rxjs';
import {
  IOfflineItineraryEntry,
  OfflineItineraryService
} from '../travelaway-services/offline-itinerary-service/offline-itinerary.service';
import { PwaService } from '../travelaway-services/pwa-service/pwa.service';
import { ToastService } from '../travelaway-services/toast-service/toast.service';

@Component({
  selector: 'app-offline-itineraries',
  standalone: false,
  template: `
    <app-header></app-header>

    <div class="container offline-page">
      <div class="offline-header">
        <div>
          <h1><i class="fa fa-cloud-download text-primary"></i> Offline Saved Itineraries &amp; Vouchers</h1>
          <p>Stored on your device (localStorage &amp; IndexedDB) for ferries, islands, flights, and low-signal mountain routes</p>
        </div>
        <span class="label" [ngClass]="isOnline ? 'label-success' : 'label-warning'" style="font-size: 13px; padding: 7px 12px;">
          <i class="fa fa-wifi"></i> {{ isOnline ? 'Online (Synced)' : 'Offline Ready' }}
        </span>
      </div>

      <div *ngIf="entries.length === 0" class="state-card">
        <i class="fa fa-folder-open-o fa-3x text-muted"></i>
        <h4>No offline itineraries stored yet</h4>
        <p>Open <strong>My Bookings</strong> while online to sync confirmed vouchers, or save a multi-modal plan from your <strong>Trip Cart</strong>.</p>
        <div style="display:flex; justify-content:center; gap:8px; margin-top: 12px;">
          <a routerLink="/trip-cart" class="btn btn-primary btn-sm">Open Trip Cart</a>
          <a routerLink="/my-bookings" class="btn btn-default btn-sm">Sync My Bookings</a>
        </div>
      </div>

      <div class="row" *ngIf="entries.length > 0">
        <div class="col-md-6" *ngFor="let entry of entries" style="margin-bottom: 18px;">
          <div class="panel panel-default voucher-card">
            <div class="voucher-head">
              <div>
                <span class="label label-info">{{ entry.category }}</span>
                <strong style="margin-left: 8px;">{{ entry.referenceCode }}</strong>
              </div>
              <span class="label label-success">{{ entry.status }}</span>
            </div>
            <div class="panel-body">
              <h4 style="margin-top:0; font-weight:700;">{{ entry.title }}</h4>
              <p class="text-muted" style="font-size: 13px;">
                <span *ngIf="entry.startDate"><i class="fa fa-calendar"></i> {{ entry.startDate | date:'mediumDate' }}</span>
                <span *ngIf="entry.endDate"> &rarr; {{ entry.endDate | date:'mediumDate' }}</span>
                &middot; <i class="fa fa-users"></i> {{ entry.travelers }} Traveler(s)
                &middot; <strong>{{ entry.totalPriceInr | travelPrice }}</strong>
              </p>

              <ul class="list-group" *ngIf="entry.legs && entry.legs.length > 0" style="margin-bottom: 12px;">
                <li class="list-group-item" *ngFor="let leg of entry.legs" style="font-size: 12px; padding: 6px 10px;">
                  <strong>{{ leg.vertical | titlecase }}:</strong> {{ leg.title }} ({{ leg.city }}) &times; {{ leg.quantity }}
                </li>
              </ul>

              <p *ngIf="entry.notes" style="font-size: 12px; color: #5d6d7e;"><i class="fa fa-comment-o"></i> {{ entry.notes }}</p>

              <div style="display:flex; justify-content:space-between; align-items:center; border-top:1px solid #eee; padding-top:10px;">
                <small class="text-muted">Saved {{ entry.savedAt | date:'short' }}</small>
                <button type="button" class="btn btn-danger btn-xs" (click)="remove(entry.id)">
                  <i class="fa fa-trash"></i> Remove
                </button>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>

    <app-footer></app-footer>
  `,
  styles: [`
    .offline-page { margin-top: 30px; margin-bottom: 50px; min-height: 72vh; }
    .offline-header { display: flex; justify-content: space-between; align-items: center; flex-wrap: wrap; gap: 10px; margin-bottom: 22px; }
    .offline-header h1 { margin: 0; font-size: 28px; font-weight: 700; color: #2c3e50; }
    .offline-header p { margin: 4px 0 0; color: #7f8c8d; }
    .state-card { background: #fff; border-radius: 10px; padding: 45px 25px; text-align: center; color: #7f8c8d; }
    .voucher-card { border-radius: 10px; overflow: hidden; }
    .voucher-head { background: #1a252f; color: #fff; padding: 10px 14px; display: flex; justify-content: space-between; align-items: center; }
  `]
})
export class OfflineItinerariesComponent implements OnInit, OnDestroy {
  entries: IOfflineItineraryEntry[] = [];
  isOnline = true;
  private readonly sub = new Subscription();

  constructor(
    private offlineService: OfflineItineraryService,
    private pwaService: PwaService,
    private toastService: ToastService
  ) { }

  ngOnInit(): void {
    this.sub.add(this.offlineService.entries$.subscribe(list => (this.entries = list)));
    this.sub.add(this.pwaService.isOnline$.subscribe(v => (this.isOnline = v)));
  }

  ngOnDestroy(): void {
    this.sub.unsubscribe();
  }

  remove(id: string): void {
    this.offlineService.removeEntry(id);
    this.toastService.info('Removed offline itinerary entry.', 'Removed', 2200);
  }
}
