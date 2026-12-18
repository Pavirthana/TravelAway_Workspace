import { Component, OnDestroy, OnInit } from '@angular/core';
import { Subscription } from 'rxjs';
import { PwaService } from '../travelaway-services/pwa-service/pwa.service';
import { ToastService } from '../travelaway-services/toast-service/toast.service';

@Component({
  selector: 'app-pwa-status-banner',
  standalone: false,
  template: `
    <div class="pwa-banners-wrap">
      <!-- Non-blocking Offline Preview Catalog Banner -->
      <div *ngIf="offlinePreviewMode" class="pwa-banner pwa-banner-preview" role="status">
        <div class="container pwa-banner-inner">
          <span>
            <i class="fa fa-cloud-download"></i>
            <strong>Showing offline preview catalog</strong> &mdash; live API is unreachable or cold-starting.
          </span>
          <div class="pwa-banner-actions">
            <button type="button" class="btn btn-xs btn-warning" (click)="retryLive()">
              <i class="fa fa-refresh"></i> Retry live data
            </button>
            <a routerLink="/offline-itineraries" class="btn btn-xs btn-default">
              <i class="fa fa-suitcase"></i> Offline Itineraries
            </a>
          </div>
        </div>
      </div>

      <!-- Network Offline Banner -->
      <div *ngIf="!isOnline" class="pwa-banner pwa-banner-offline" role="status">
        <div class="container pwa-banner-inner">
          <span>
            <i class="fa fa-wifi"></i>
            You are currently <strong>offline</strong>. Browsing cached catalog &amp; saved itineraries.
          </span>
          <a routerLink="/offline-itineraries" class="btn btn-xs btn-default">
            Open Offline Vault
          </a>
        </div>
      </div>

      <!-- Installable PWA Prompt Banner -->
      <div *ngIf="canInstall && !installDismissed" class="pwa-banner pwa-banner-install" role="region" aria-label="Install app">
        <div class="container pwa-banner-inner">
          <span>
            <i class="fa fa-mobile fa-lg"></i>
            <strong>Install TravelAway App</strong> for instant access &amp; offline itineraries on ferries, flights, and mountain routes.
          </span>
          <div class="pwa-banner-actions">
            <button type="button" class="btn btn-xs btn-success" (click)="installApp()">
              <i class="fa fa-download"></i> Install App
            </button>
            <button type="button" class="btn btn-xs btn-link" style="color: #ecf0f1;" (click)="installDismissed = true" aria-label="Dismiss">
              &times;
            </button>
          </div>
        </div>
      </div>

      <!-- Subtle iOS Safari Add-to-Home-Screen Hint -->
      <div *ngIf="showIosHint" class="pwa-banner pwa-banner-ios" role="note">
        <div class="container pwa-banner-inner">
          <span>
            <i class="fa fa-share-square-o"></i>
            Install TravelAway on iOS: tap <strong>Share</strong> &rarr; <strong>Add to Home Screen</strong>.
          </span>
          <button type="button" class="btn btn-xs btn-link" (click)="dismissIosHint()" aria-label="Dismiss iOS hint">
            Dismiss
          </button>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .pwa-banners-wrap { position: relative; z-index: 900; }
    .pwa-banner { padding: 7px 0; font-size: 13px; border-bottom: 1px solid rgba(0,0,0,0.08); }
    .pwa-banner-inner { display: flex; justify-content: space-between; align-items: center; flex-wrap: wrap; gap: 8px; }
    .pwa-banner-actions { display: flex; align-items: center; gap: 6px; }
    .pwa-banner-preview { background: #fef9e7; color: #7d6608; }
    .pwa-banner-offline { background: #2c3e50; color: #ecf0f1; }
    .pwa-banner-install { background: #1f4e79; color: #ffffff; }
    .pwa-banner-ios { background: #eef6fc; color: #245269; font-size: 12px; }
  `]
})
export class PwaStatusBannerComponent implements OnInit, OnDestroy {
  isOnline = true;
  offlinePreviewMode = false;
  canInstall = false;
  showIosHint = false;
  installDismissed = false;

  private readonly sub = new Subscription();

  constructor(
    private pwaService: PwaService,
    private toastService: ToastService
  ) { }

  ngOnInit(): void {
    this.sub.add(this.pwaService.isOnline$.subscribe(v => (this.isOnline = v)));
    this.sub.add(this.pwaService.offlinePreviewMode$.subscribe(v => (this.offlinePreviewMode = v)));
    this.sub.add(this.pwaService.canInstall$.subscribe(v => (this.canInstall = v)));
    this.sub.add(this.pwaService.showIosHint$.subscribe(v => (this.showIosHint = v)));
  }

  ngOnDestroy(): void {
    this.sub.unsubscribe();
  }

  retryLive(): void {
    this.toastService.info('Retrying live TravelAway API...', 'Refreshing', 2000);
    this.pwaService.requestRetryLive();
  }

  async installApp(): Promise<void> {
    const outcome = await this.pwaService.promptInstall();
    if (outcome === 'accepted') {
      this.toastService.success('TravelAway has been installed to your device!', 'App Installed');
    }
  }

  dismissIosHint(): void {
    this.pwaService.dismissIosHint();
  }
}
