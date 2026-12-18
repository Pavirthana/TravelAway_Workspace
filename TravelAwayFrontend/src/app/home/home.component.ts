import { Component, OnDestroy, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { Subscription } from 'rxjs';
import { finalize } from 'rxjs/operators';
import { CustomerService } from '../travelaway-services/customer-service/customer.service';
import { PwaService } from '../travelaway-services/pwa-service/pwa.service';
import {
  IRecentSearch,
  RecentSearchService,
  RecentSearchTab
} from '../travelaway-services/recent-search-service/recent-search.service';
import { ToastService } from '../travelaway-services/toast-service/toast.service';
import { WishlistService } from '../travelaway-services/wishlist-service/wishlist.service';
import { IPackages } from '../travelaway-interfaces/customer-interface/packages';
import {
  addDaysIsoDate,
  getMinEndIsoDate,
  getTodayIsoDate,
  normalizeCoupledDates
} from '../core/utils/date-range.util';

@Component({
  selector: 'app-home',
  standalone: false,
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.css']
})
export class HomeComponent implements OnInit, OnDestroy {
  activeTab: RecentSearchTab = 'packages';

  // Unified real-life travel search inputs
  destination: string = '';
  category: string = '';
  startDate: string = '';
  endDate: string = '';
  guests: number = 2;
  rooms: number = 1;
  searchError: string = '';

  readonly minDate: string = getTodayIsoDate();
  recentSearches: IRecentSearch[] = [];

  // Live featured packages
  featuredPackages: IPackages[] = [];
  isLoadingFeatured: boolean = false;
  featuredError: string = '';

  readonly quickDestinations: string[] = ['Phu Quoc', 'Cebu', 'Seoul', 'Hosur', 'Goa', 'Swiss Alps'];
  private readonly sub = new Subscription();

  constructor(
    private customerService: CustomerService,
    private pwaService: PwaService,
    private recentSearchService: RecentSearchService,
    private toastService: ToastService,
    private wishlistService: WishlistService,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.startDate = addDaysIsoDate(this.minDate, 7);
    this.endDate = addDaysIsoDate(this.minDate, 11);
    this.recentSearches = this.recentSearchService.getAll();
    this.loadFeaturedPackages();
    this.sub.add(this.pwaService.retryLiveRequested$.subscribe(() => this.loadFeaturedPackages()));
  }

  ngOnDestroy(): void {
    this.sub.unsubscribe();
  }

  get minEndDate(): string {
    return getMinEndIsoDate(this.startDate);
  }

  setTab(tab: RecentSearchTab): void {
    this.activeTab = tab;
    this.category = '';
    this.searchError = '';
  }

  onStartDateChange(): void {
    const normalized = normalizeCoupledDates(this.startDate, this.endDate, 4);
    this.startDate = normalized.startDate;
    this.endDate = normalized.endDate;
    this.searchError = '';
  }

  onEndDateChange(): void {
    if (this.startDate && this.endDate && this.endDate <= this.startDate) {
      this.endDate = addDaysIsoDate(this.startDate, 1);
    }
    this.searchError = '';
  }

  onSearch(): void {
    this.searchError = '';

    const normalized = normalizeCoupledDates(this.startDate, this.endDate, 4);
    this.startDate = normalized.startDate;
    this.endDate = normalized.endDate;

    if (this.startDate && this.endDate && this.endDate <= this.startDate) {
      this.searchError = 'Return / check-out date must be after the start / check-in date.';
      this.toastService.warning(this.searchError, 'Check Dates');
      return;
    }

    this.recentSearches = this.recentSearchService.add({
      tab: this.activeTab,
      destination: this.destination.trim(),
      category: this.category || undefined,
      startDate: this.startDate,
      endDate: this.endDate,
      guests: Math.max(1, this.guests || 1),
      rooms: this.activeTab === 'hotels' ? Math.max(1, this.rooms || 1) : undefined
    });

    this.navigateWithSearch(
      this.activeTab,
      this.destination.trim(),
      this.category,
      this.startDate,
      this.endDate,
      this.guests,
      this.rooms
    );
  }

  searchQuickDestination(place: string): void {
    this.destination = place;
    this.recentSearches = this.recentSearchService.add({
      tab: 'packages',
      destination: place,
      startDate: this.startDate,
      endDate: this.endDate,
      guests: Math.max(1, this.guests || 1)
    });

    this.navigateWithSearch('packages', place, '', this.startDate, this.endDate, this.guests, 1);
  }

  applyRecentSearch(item: IRecentSearch): void {
    this.activeTab = item.tab;
    this.destination = item.destination;
    this.category = item.category || '';
    const normalized = normalizeCoupledDates(item.startDate, item.endDate, 4);
    this.startDate = normalized.startDate;
    this.endDate = normalized.endDate;
    this.guests = item.guests || 2;
    this.rooms = item.rooms || 1;

    this.navigateWithSearch(
      this.activeTab,
      this.destination,
      this.category,
      this.startDate,
      this.endDate,
      this.guests,
      this.rooms
    );
  }

  removeRecentSearch(event: Event, id: string): void {
    event.stopPropagation();
    this.recentSearches = this.recentSearchService.remove(id);
  }

  clearRecentSearches(): void {
    this.recentSearches = this.recentSearchService.clear();
    this.toastService.info('Recent searches cleared.', undefined, 2400);
  }

  getRecentTabIcon(tab: RecentSearchTab): string {
    if (tab === 'hotels') {
      return 'fa-building';
    }
    if (tab === 'vehicles') {
      return 'fa-car';
    }
    return 'fa-suitcase';
  }

  loadFeaturedPackages(): void {
    this.isLoadingFeatured = true;
    this.featuredError = '';

    this.customerService.searchPackages({ page: 1, pageSize: 3, sortBy: 'rating', sortDescending: true })
      .pipe(finalize(() => (this.isLoadingFeatured = false)))
      .subscribe({
        next: (paged) => {
          this.featuredPackages = paged.items || [];
        },
        error: (err: Error) => {
          this.featuredPackages = [];
          this.featuredError = err.message || 'Unable to load featured packages right now.';
        }
      });
  }

  getEstimatedTotal(pack: IPackages): number {
    return (pack.price || 0) * Math.max(1, this.guests || 1);
  }

  isPackageSaved(packageId: number): boolean {
    return this.wishlistService.isSaved('Package', packageId);
  }

  toggleSavePackage(pack: IPackages, event: Event): void {
    event.stopPropagation();
    this.wishlistService.toggle('Package', pack.packageId, pack.packageName).subscribe({
      error: () => { /* toast handled in service */ }
    });
  }

  private navigateWithSearch(
    tab: RecentSearchTab,
    destination: string,
    category: string,
    startDate: string,
    endDate: string,
    guests: number,
    rooms: number
  ): void {
    const queryParams: Record<string, any> = {};
    if (destination) {
      queryParams['searchTerm'] = destination;
    }
    if (startDate) {
      queryParams['startDate'] = startDate;
    }
    if (endDate) {
      queryParams['endDate'] = endDate;
    }
    if (guests > 0) {
      queryParams['guests'] = guests;
    }

    if (tab === 'packages') {
      if (category) {
        queryParams['packageType'] = category;
      }
      this.router.navigate(['/packages'], { queryParams });
    } else if (tab === 'hotels') {
      if (destination) {
        queryParams['city'] = destination;
      }
      if (rooms > 0) {
        queryParams['rooms'] = rooms;
      }
      this.router.navigate(['/hotel'], { queryParams });
    } else {
      if (category) {
        queryParams['vehicleType'] = category;
      }
      this.router.navigate(['/vehicle'], { queryParams });
    }
  }
}
