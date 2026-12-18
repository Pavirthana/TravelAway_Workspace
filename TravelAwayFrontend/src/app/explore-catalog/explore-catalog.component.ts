import { Component, OnDestroy, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { Subscription } from 'rxjs';
import { finalize } from 'rxjs/operators';
import { CustomerService } from '../travelaway-services/customer-service/customer.service';
import { PwaService } from '../travelaway-services/pwa-service/pwa.service';
import { ToastService } from '../travelaway-services/toast-service/toast.service';
import { TripCartService } from '../travelaway-services/trip-cart-service/trip-cart.service';
import { GuideService } from '../travelaway-services/guide-service/guide.service';
import {
  CatalogVertical,
  ICatalogFacets,
  IUnifiedCatalogFilter,
  IUnifiedCatalogItem,
  PACKAGE_TAGS,
  STAY_PROPERTY_TYPES,
  TRANSPORT_VEHICLE_TYPES
} from '../travelaway-interfaces/customer-interface/catalog';

@Component({
  selector: 'app-explore-catalog',
  standalone: false,
  template: `
    <app-header></app-header>

    <div class="container explore-page">
      <div class="explore-hero">
        <div>
          <h1><i class="fa fa-compass text-primary"></i> One-Stop Global Travel Explorer</h1>
          <p>Search packages across 10+ countries, all 11 stay types, and plane-to-cycle transport in one place</p>
        </div>
        <span class="badge result-badge" *ngIf="!isLoading">{{ totalCount }} Results</span>
      </div>

      <!-- Vertical Tabs -->
      <ul class="nav nav-pills vertical-tabs">
        <li [class.active]="vertical === 'all'">
          <a href="javascript:void(0)" (click)="setVertical('all')">
            <i class="fa fa-globe"></i> All ({{ facets?.totalItems || totalCount }})
          </a>
        </li>
        <li [class.active]="vertical === 'package'">
          <a href="javascript:void(0)" (click)="setVertical('package')">
            <i class="fa fa-suitcase"></i> Packages ({{ getVerticalCount('package') }})
          </a>
        </li>
        <li [class.active]="vertical === 'stay'">
          <a href="javascript:void(0)" (click)="setVertical('stay')">
            <i class="fa fa-bed"></i> Stays &middot; 11 Types ({{ getVerticalCount('stay') }})
          </a>
        </li>
        <li [class.active]="vertical === 'transport'">
          <a href="javascript:void(0)" (click)="setVertical('transport')">
            <i class="fa fa-plane"></i> Transport &middot; Plane to Cycle ({{ getVerticalCount('transport') }})
          </a>
        </li>
      </ul>

      <!-- Shared Search & Filter Bar -->
      <div class="filter-panel">
        <form (ngSubmit)="search(true)">
          <div class="row">
            <div class="col-md-3 col-sm-6 form-group">
              <label>Search Anything</label>
              <input type="text" name="q" [(ngModel)]="q" class="form-control" placeholder="Phu Quoc, Cebu, Seoul, Hosur, KTX...">
            </div>
            <div class="col-md-2 col-sm-6 form-group">
              <label>City / Hub</label>
              <input type="text" name="city" [(ngModel)]="city" class="form-control" placeholder="Any city">
            </div>
            <div class="col-md-2 col-sm-6 form-group" *ngIf="vertical === 'stay'">
              <label>Property Type</label>
              <select name="type" [(ngModel)]="type" (change)="search(true)" class="form-control">
                <option value="">All 11 Types</option>
                <option *ngFor="let t of stayTypes" [value]="t">{{ t }}</option>
              </select>
            </div>
            <div class="col-md-2 col-sm-6 form-group" *ngIf="vertical === 'transport'">
              <label>Transport Mode</label>
              <select name="type" [(ngModel)]="type" (change)="search(true)" class="form-control">
                <option value="">All 10 Modes</option>
                <option *ngFor="let t of transportTypes" [value]="t">{{ t }}</option>
              </select>
            </div>
            <div class="col-md-2 col-sm-6 form-group" *ngIf="vertical === 'package' || vertical === 'all'">
              <label>Travel Style Tag</label>
              <select name="tag" [(ngModel)]="tag" (change)="search(true)" class="form-control">
                <option value="">All Styles</option>
                <option *ngFor="let tg of packageTags" [value]="tg">{{ tg | titlecase }}</option>
              </select>
            </div>
            <div class="col-md-2 col-sm-4 form-group">
              <label>Max Price (INR)</label>
              <input type="number" name="maxPrice" [(ngModel)]="maxPrice" min="0" class="form-control" placeholder="Any">
            </div>
            <div class="col-md-1 col-sm-4 form-group">
              <label>Guests</label>
              <input type="number" name="guests" [(ngModel)]="guests" min="1" max="30" class="form-control">
            </div>
            <div class="col-md-2 col-sm-4 form-group">
              <label>Sort</label>
              <select name="sort" [(ngModel)]="sort" (change)="search(true)" class="form-control">
                <option value="featured">Recommended</option>
                <option value="price_asc">Price: Low to High</option>
                <option value="price_desc">Price: High to Low</option>
                <option value="rating_desc">Top Rated</option>
                <option value="name">Name: A-Z</option>
              </select>
            </div>
          </div>

          <div class="row" style="margin-top: 4px;">
            <div class="col-sm-8" style="display: flex; flex-wrap: wrap; gap: 10px; align-items: center;">
              <label class="checkbox-inline" *ngIf="vertical === 'stay' || vertical === 'all'">
                <input type="checkbox" name="freeCancel" [(ngModel)]="freeCancellation" (change)="search(true)"> Free Cancellation
              </label>
              <label class="checkbox-inline" *ngIf="vertical === 'stay'">
                <input type="checkbox" name="breakfast" [(ngModel)]="breakfastIncluded" (change)="search(true)"> Breakfast Included
              </label>
              <label class="checkbox-inline" *ngIf="vertical === 'stay'">
                <input type="checkbox" name="petFriendly" [(ngModel)]="petFriendly" (change)="search(true)"> Pet-Friendly
              </label>
              <label class="checkbox-inline" *ngIf="vertical === 'transport'">
                <input type="checkbox" name="directOnly" [(ngModel)]="directOnly" (change)="search(true)"> Non-stop / Direct Only
              </label>
            </div>
            <div class="col-sm-4 text-right">
              <button type="submit" class="btn btn-primary btn-sm" [disabled]="isLoading">
                <i class="fa fa-search"></i> Search
              </button>
              <button type="button" class="btn btn-default btn-sm" style="margin-left: 6px;" (click)="reset()">
                <i class="fa fa-undo"></i> Reset
              </button>
            </div>
          </div>
        </form>
      </div>

      <!-- Loading Skeletons -->
      <div *ngIf="isLoading" class="row">
        <div class="col-md-4 col-sm-6" *ngFor="let s of skeletons">
          <app-skeleton-card variant="grid"></app-skeleton-card>
        </div>
      </div>

      <!-- Error Banner -->
      <div *ngIf="!isLoading && errorMsg" class="alert alert-danger" style="display:flex; justify-content:space-between; align-items:center;">
        <span><i class="fa fa-exclamation-circle"></i> {{ errorMsg }}</span>
        <button type="button" class="btn btn-danger btn-sm" (click)="search()">Retry</button>
      </div>

      <!-- Empty State -->
      <div *ngIf="!isLoading && !errorMsg && items.length === 0" class="state-card">
        <i class="fa fa-search fa-3x text-muted"></i>
        <h4>No matching trips, stays, or transport found</h4>
        <p>Try widening your budget, clearing the city/type filter, or switching to All verticals.</p>
        <button type="button" class="btn btn-primary" (click)="reset()">Reset All Filters</button>
      </div>

      <!-- Unified Results Grid -->
      <div class="row" *ngIf="!isLoading && !errorMsg && items.length > 0">
        <div class="col-md-4 col-sm-6" *ngFor="let item of items" style="margin-bottom: 22px;">
          <div class="panel panel-default uni-card">
            <div class="uni-banner" [ngClass]="'banner-' + item.vertical">
              <div style="display:flex; justify-content:space-between; align-items:center;">
                <span class="label label-default" style="background: rgba(255,255,255,0.2); color: #fff;">
                  <i class="fa" [ngClass]="item.vertical === 'package' ? 'fa-suitcase' : (item.vertical === 'stay' ? 'fa-bed' : 'fa-plane')"></i>
                  {{ item.type }}
                </span>
                <span class="score-pill">
                  <i class="fa fa-star"></i> {{ item.reviewScore || item.rating }}
                </span>
              </div>
              <h4>{{ item.title }}</h4>
              <small><i class="fa fa-map-marker"></i> {{ item.subtitle || item.city }}</small>
            </div>

            <div class="panel-body">
              <p class="uni-desc">{{ item.description || item.highlights }}</p>

              <div class="tag-row" *ngIf="item.tags?.length">
                <span class="label label-info tag-chip" *ngFor="let tg of item.tags.slice(0, 4)">{{ tg }}</span>
              </div>

              <div class="uni-footer">
                <div>
                  <div class="uni-price">{{ item.price | travelPrice }}</div>
                  <small class="text-muted">{{ item.pricingUnit }}</small>
                </div>
                <div style="display:flex; gap:6px;">
                  <a class="btn btn-info btn-sm" [routerLink]="['/guides', resolveGuideSlug(item)]" title="Door-to-Door Survival Guide">
                    <i class="fa fa-map-signs"></i> Guide
                  </a>
                  <button type="button" class="btn btn-default btn-sm" (click)="openItem(item)">
                    Details
                  </button>
                  <button
                    type="button"
                    class="btn btn-sm"
                    [ngClass]="isInCart(item) ? 'btn-success' : 'btn-primary'"
                    (click)="addToCart(item)">
                    <i class="fa" [ngClass]="isInCart(item) ? 'fa-check' : 'fa-cart-plus'"></i>
                    {{ isInCart(item) ? 'In Cart' : 'Add' }}
                  </button>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- Pagination -->
      <div class="text-center" style="margin-top: 10px;" *ngIf="!isLoading && totalPages > 1">
        <button type="button" class="btn btn-default btn-sm" (click)="goToPage(page - 1)" [disabled]="page <= 1">&laquo; Prev</button>
        <span style="margin: 0 12px; font-weight: 600;">Page {{ page }} of {{ totalPages }}</span>
        <button type="button" class="btn btn-default btn-sm" (click)="goToPage(page + 1)" [disabled]="page >= totalPages">Next &raquo;</button>
      </div>
    </div>

    <app-footer></app-footer>
  `,
  styles: [`
    .explore-page { margin-top: 28px; margin-bottom: 50px; min-height: 75vh; }
    .explore-hero { display: flex; justify-content: space-between; align-items: center; flex-wrap: wrap; gap: 10px; margin-bottom: 16px; }
    .explore-hero h1 { margin: 0; font-size: 28px; font-weight: 700; color: #2c3e50; }
    .explore-hero p { margin: 4px 0 0; color: #7f8c8d; }
    .result-badge { background: #2c3e50; font-size: 13px; padding: 7px 12px; }
    .vertical-tabs { margin-bottom: 16px; }
    .vertical-tabs > li > a { font-weight: 600; color: #34495e; }
    .vertical-tabs > li.active > a { background: #1a252f; color: #fff; }
    .filter-panel { background: #fff; border-radius: 10px; padding: 16px; box-shadow: 0 2px 10px rgba(0,0,0,0.05); margin-bottom: 22px; }
    .state-card { background: #fff; border-radius: 10px; padding: 40px 20px; text-align: center; color: #7f8c8d; }
    .uni-card { border-radius: 10px; overflow: hidden; height: 100%; display: flex; flex-direction: column; }
    .uni-banner { padding: 14px 16px; color: #fff; }
    .banner-package { background: linear-gradient(135deg, #1a252f, #2980b9); }
    .banner-stay { background: linear-gradient(135deg, #1b4f72, #16a085); }
    .banner-transport { background: linear-gradient(135deg, #34495e, #8e44ad); }
    .uni-banner h4 { margin: 8px 0 3px; font-weight: 700; font-size: 16px; }
    .score-pill { background: rgba(0,0,0,0.28); padding: 2px 8px; border-radius: 12px; font-size: 12px; font-weight: 600; }
    .uni-desc { font-size: 13px; color: #5d6d7e; min-height: 40px; }
    .tag-row { display: flex; flex-wrap: wrap; gap: 5px; margin-bottom: 12px; }
    .tag-chip { font-weight: 500; font-size: 11px; }
    .uni-footer { display: flex; justify-content: space-between; align-items: center; border-top: 1px solid #eee; padding-top: 10px; }
    .uni-price { font-size: 18px; font-weight: 700; color: #e74c3c; }
  `]
})
export class ExploreCatalogComponent implements OnInit, OnDestroy {
  vertical: CatalogVertical = 'all';
  q = '';
  city = '';
  type = '';
  tag = '';
  maxPrice: number | null = null;
  guests = 2;
  sort = 'featured';
  freeCancellation = false;
  breakfastIncluded = false;
  petFriendly = false;
  directOnly = false;

  readonly stayTypes = STAY_PROPERTY_TYPES;
  readonly transportTypes = TRANSPORT_VEHICLE_TYPES;
  readonly packageTags = PACKAGE_TAGS;
  readonly skeletons = [1, 2, 3, 4, 5, 6];

  facets: ICatalogFacets | null = null;
  items: IUnifiedCatalogItem[] = [];
  totalCount = 0;
  page = 1;
  pageSize = 9;
  totalPages = 1;
  isLoading = false;
  errorMsg = '';

  private readonly sub = new Subscription();

  constructor(
    private customerService: CustomerService,
    private pwaService: PwaService,
    private tripCartService: TripCartService,
    private guideService: GuideService,
    private toastService: ToastService,
    private route: ActivatedRoute,
    private router: Router
  ) { }

  resolveGuideSlug(item: IUnifiedCatalogItem): string {
    return this.guideService.resolveSlugForDestination(`${item.city || ''} ${item.country || ''} ${item.title || ''}`);
  }

  ngOnInit(): void {
    this.sub.add(
      this.route.queryParamMap.subscribe(params => {
        const v = params.get('vertical') as CatalogVertical | null;
        if (v === 'all' || v === 'package' || v === 'stay' || v === 'transport') {
          this.vertical = v;
        }
        this.q = params.get('q') || '';
        this.city = params.get('city') || '';
        this.type = params.get('type') || '';
        this.tag = params.get('tag') || '';
        this.loadFacets();
        this.search(true);
      })
    );

    this.sub.add(
      this.pwaService.retryLiveRequested$.subscribe(() => {
        this.loadFacets();
        this.search();
      })
    );
  }

  ngOnDestroy(): void {
    this.sub.unsubscribe();
  }

  setVertical(next: CatalogVertical): void {
    this.vertical = next;
    this.type = '';
    this.search(true);
  }

  getVerticalCount(v: string): number {
    return this.facets?.verticals.find(x => x.value === v)?.count ?? 0;
  }

  loadFacets(): void {
    this.customerService.getCatalogFacets().subscribe({
      next: f => (this.facets = f),
      error: () => { /* non-blocking */ }
    });
  }

  search(resetPage = false): void {
    if (resetPage) {
      this.page = 1;
    }
    this.errorMsg = '';
    this.isLoading = true;

    const filter: IUnifiedCatalogFilter = {
      vertical: this.vertical,
      q: this.q.trim() || undefined,
      city: this.city.trim() || undefined,
      type: this.type || undefined,
      tag: this.tag || undefined,
      maxPrice: this.maxPrice !== null && this.maxPrice >= 0 ? this.maxPrice : undefined,
      guests: this.guests > 0 ? this.guests : undefined,
      sort: this.sort,
      freeCancellation: this.freeCancellation || undefined,
      breakfastIncluded: this.breakfastIncluded || undefined,
      petFriendly: this.petFriendly || undefined,
      maxStops: this.directOnly ? 0 : undefined,
      page: this.page,
      pageSize: this.pageSize
    };

    this.customerService.searchUnifiedCatalog(filter)
      .pipe(finalize(() => (this.isLoading = false)))
      .subscribe({
        next: paged => {
          this.items = paged.items || [];
          this.totalCount = paged.totalCount ?? this.items.length;
          this.totalPages = Math.max(1, paged.totalPages || 1);
        },
        error: (err: Error) => {
          this.items = [];
          this.totalCount = 0;
          this.errorMsg = err.message || 'Unable to load catalog.';
        }
      });
  }

  reset(): void {
    this.q = '';
    this.city = '';
    this.type = '';
    this.tag = '';
    this.maxPrice = null;
    this.guests = 2;
    this.sort = 'featured';
    this.freeCancellation = false;
    this.breakfastIncluded = false;
    this.petFriendly = false;
    this.directOnly = false;
    this.search(true);
  }

  goToPage(next: number): void {
    if (next < 1 || next > this.totalPages || next === this.page) return;
    this.page = next;
    this.search();
  }

  openItem(item: IUnifiedCatalogItem): void {
    if (item.vertical === 'package') {
      this.router.navigate(['/package-details', item.id], { queryParams: { guests: this.guests } });
    } else if (item.vertical === 'stay') {
      this.router.navigate(['/stays'], { queryParams: { hotelId: item.id, city: item.city, guests: this.guests } });
    } else {
      this.router.navigate(['/transport'], { queryParams: { vehicleId: item.id, city: item.city, guests: this.guests } });
    }
  }

  isInCart(item: IUnifiedCatalogItem): boolean {
    return this.tripCartService.isInCart(item.vertical, item.id);
  }

  addToCart(item: IUnifiedCatalogItem): void {
    this.tripCartService.addItem({
      vertical: item.vertical,
      itemId: item.id,
      title: item.title,
      city: item.city,
      country: item.country,
      typeLabel: item.type,
      unitPriceInr: item.price,
      pricingUnit: item.pricingUnit,
      quantity: item.vertical === 'package' ? Math.max(1, this.guests) : 1
    });
    this.toastService.success(`Added "${item.title}" to your Trip Cart.`, 'Added to Trip');
  }
}
