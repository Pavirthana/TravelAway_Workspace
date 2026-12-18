import { Component, OnDestroy, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { Subscription } from 'rxjs';
import { finalize } from 'rxjs/operators';
import { CustomerService } from '../travelaway-services/customer-service/customer.service';
import { CompareService, ICompareItem } from '../travelaway-services/compare-service/compare.service';
import { PwaService } from '../travelaway-services/pwa-service/pwa.service';
import { ToastService } from '../travelaway-services/toast-service/toast.service';
import { TripCartService } from '../travelaway-services/trip-cart-service/trip-cart.service';
import { WishlistService } from '../travelaway-services/wishlist-service/wishlist.service';
import { IPackageFilter, IPackages } from '../travelaway-interfaces/customer-interface/packages';
import { PACKAGE_TAGS } from '../travelaway-interfaces/customer-interface/catalog';
import {
  addDaysIsoDate,
  getMinEndIsoDate,
  getTodayIsoDate,
  normalizeCoupledDates
} from '../core/utils/date-range.util';

@Component({
  selector: 'app-packages',
  standalone: false,
  templateUrl: './packages.component.html',
  styleUrls: ['./packages.component.css']
})
export class PackagesComponent implements OnInit, OnDestroy {
  // Search & filter state
  searchTerm: string = '';
  city: string = '';
  packType: string = '';
  selectedTag: string = '';
  minPrice: number | null = null;
  maxPrice: number | null = null;
  minDays: number | null = null;
  guests: number = 2;
  travelStartDate: string = '';
  travelEndDate: string = '';
  sortBy: string = 'price_asc';

  readonly minDate: string = getTodayIsoDate();
  readonly availableTags = PACKAGE_TAGS;

  // Pagination & UI state
  page: number = 1;
  pageSize: number = 6;
  totalPages: number = 1;
  packages: IPackages[] = [];
  totalCount: number = 0;
  isLoading: boolean = false;
  errorMsg: string = '';
  validationMsg: string = '';

  readonly skeletonItems = [1, 2, 3, 4, 5, 6];
  private readonly sub = new Subscription();

  constructor(
    private customerService: CustomerService,
    private compareService: CompareService,
    private pwaService: PwaService,
    private toastService: ToastService,
    private tripCartService: TripCartService,
    private wishlistService: WishlistService,
    private route: ActivatedRoute,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.sub.add(
      this.route.queryParamMap.subscribe(params => {
        this.searchTerm = params.get('searchTerm') || params.get('search') || '';
        this.city = params.get('city') || '';
        this.packType = params.get('packageType') || '';
        this.selectedTag = params.get('tag') || '';
        this.travelStartDate = params.get('startDate') || '';
        this.travelEndDate = params.get('endDate') || '';

        if (this.travelStartDate) {
          const normalized = normalizeCoupledDates(this.travelStartDate, this.travelEndDate, 4);
          this.travelStartDate = normalized.startDate;
          this.travelEndDate = normalized.endDate;
        }

        const guestsParam = Number(params.get('guests'));
        if (!isNaN(guestsParam) && guestsParam >= 1) {
          this.guests = guestsParam;
        }

        this.page = 1;
        this.searchPackages();
      })
    );

    this.sub.add(
      this.pwaService.retryLiveRequested$.subscribe(() => this.searchPackages())
    );
  }

  ngOnDestroy(): void {
    this.sub.unsubscribe();
  }

  get minEndDate(): string {
    return getMinEndIsoDate(this.travelStartDate);
  }

  onStartDateChange(): void {
    if (!this.travelStartDate) {
      return;
    }
    const normalized = normalizeCoupledDates(this.travelStartDate, this.travelEndDate, 4);
    this.travelStartDate = normalized.startDate;
    this.travelEndDate = normalized.endDate;
    this.validationMsg = '';
  }

  onEndDateChange(): void {
    if (this.travelStartDate && this.travelEndDate && this.travelEndDate <= this.travelStartDate) {
      this.travelEndDate = addDaysIsoDate(this.travelStartDate, 1);
    }
    this.validationMsg = '';
  }

  selectTag(tag: string): void {
    this.selectedTag = this.selectedTag === tag ? '' : tag;
    this.searchPackages(true);
  }

  searchPackages(resetPage: boolean = false): void {
    this.validationMsg = '';
    this.errorMsg = '';

    if (resetPage) {
      this.page = 1;
    }

    if (this.minPrice !== null && this.maxPrice !== null && this.minPrice > this.maxPrice) {
      this.validationMsg = 'Minimum price cannot be greater than maximum price.';
      this.toastService.warning(this.validationMsg, 'Filter Validation');
      return;
    }

    if (this.travelStartDate && this.travelEndDate && this.travelEndDate <= this.travelStartDate) {
      this.validationMsg = 'Travel end date must be after the travel start date.';
      this.toastService.warning(this.validationMsg, 'Filter Validation');
      return;
    }

    const filter: IPackageFilter = {
      search: this.searchTerm.trim() || undefined,
      city: this.city.trim() || undefined,
      packageType: this.packType || undefined,
      tag: this.selectedTag || undefined,
      minPrice: this.minPrice !== null && this.minPrice >= 0 ? this.minPrice : undefined,
      maxPrice: this.maxPrice !== null && this.maxPrice >= 0 ? this.maxPrice : undefined,
      minDays: this.minDays !== null && this.minDays > 0 ? this.minDays : undefined,
      guests: this.guests > 0 ? this.guests : undefined,
      travelStartDate: this.travelStartDate || undefined,
      travelEndDate: this.travelEndDate || undefined,
      sortBy: this.sortBy,
      activeOnly: true,
      page: this.page,
      pageSize: this.pageSize
    };

    this.isLoading = true;
    this.customerService.searchPackages(filter)
      .pipe(finalize(() => (this.isLoading = false)))
      .subscribe({
        next: (paged) => {
          this.packages = paged.items || [];
          this.totalCount = paged.totalCount ?? this.packages.length;
          this.totalPages = Math.max(1, paged.totalPages || 1);
        },
        error: (err: Error) => {
          this.packages = [];
          this.totalCount = 0;
          this.totalPages = 1;
          this.errorMsg = err.message || 'Unable to load tour packages. Please check API connection.';
          this.toastService.error(this.errorMsg, 'Packages Unavailable');
        }
      });
  }

  resetFilters(): void {
    this.searchTerm = '';
    this.city = '';
    this.packType = '';
    this.selectedTag = '';
    this.minPrice = null;
    this.maxPrice = null;
    this.minDays = null;
    this.guests = 2;
    this.travelStartDate = '';
    this.travelEndDate = '';
    this.sortBy = 'price_asc';
    this.page = 1;
    this.validationMsg = '';
    this.searchPackages();
  }

  addToTripCart(pack: IPackages): void {
    this.tripCartService.addItem({
      vertical: 'package',
      itemId: pack.packageId,
      title: pack.packageName,
      city: pack.city || pack.destination || '',
      country: pack.country,
      typeLabel: pack.tier || pack.packageType,
      unitPriceInr: pack.price,
      pricingUnit: 'per person',
      quantity: Math.max(1, this.guests || 1),
      startDate: this.travelStartDate || undefined,
      endDate: this.travelEndDate || undefined
    });
    this.toastService.success(`Added "${pack.packageName}" to your Trip Cart.`, 'Added to Trip');
  }

  getPackageTags(pack: IPackages): string[] {
    return (pack.tags || '').split(',').map(t => t.trim()).filter(Boolean).slice(0, 4);
  }

  goToPage(nextPage: number): void {
    if (nextPage < 1 || nextPage > this.totalPages || nextPage === this.page) {
      return;
    }
    this.page = nextPage;
    this.searchPackages();
  }

  getEstimatedSubtotal(pack: IPackages): number {
    return (pack.price || 0) * Math.max(1, this.guests || 1);
  }

  getEstimatedTotalWithFees(pack: IPackages): number {
    const subtotal = this.getEstimatedSubtotal(pack);
    const serviceFee = Math.round(subtotal * 0.05);
    const tax = Math.round((subtotal + serviceFee) * 0.12);
    return subtotal + serviceFee + tax;
  }

  isCompared(pack: IPackages): boolean {
    return this.compareService.isSelected('Package', pack.packageId);
  }

  toggleCompare(pack: IPackages): void {
    const wasSelected = this.isCompared(pack);
    const item: ICompareItem = {
      id: pack.packageId,
      category: 'Package',
      name: pack.packageName,
      location: pack.city || pack.destination || pack.placesToVisit,
      price: pack.price,
      priceLabel: '/ person',
      estimatedTotal: this.getEstimatedTotalWithFees(pack),
      rating: pack.rating || 4.5,
      badge: pack.packageType,
      features: [
        { label: 'Duration', value: `${pack.numberOfDays} Days / ${pack.numberOfNights} Nights` },
        { label: 'Group Size', value: `${pack.minGuests || 1}–${pack.maxGuests || 10} Guests` },
        { label: 'Available Seats', value: `${pack.availableSeats ?? 20} seats` },
        { label: 'Accommodation', value: pack.accommodation || 'Available' },
        { label: 'Highlights', value: pack.placesToVisit }
      ],
      raw: pack
    };

    const notice = this.compareService.toggle(item);
    if (notice) {
      this.toastService.warning(notice, 'Compare Limit');
    } else if (wasSelected) {
      this.toastService.info(`Removed "${pack.packageName}" from comparison.`, 'Compare Updated', 2400);
    } else {
      this.toastService.success(`Added "${pack.packageName}" to side-by-side compare.`, 'Compare Added', 2600);
    }
  }

  isSaved(pack: IPackages): boolean {
    return this.wishlistService.isSaved('Package', pack.packageId);
  }

  toggleWishlist(pack: IPackages): void {
    this.wishlistService.toggle('Package', pack.packageId, pack.packageName).subscribe();
  }

  openPackageFromCompare(item: ICompareItem): void {
    this.router.navigate(['/package-details', item.id], {
      queryParams: {
        startDate: this.travelStartDate,
        endDate: this.travelEndDate,
        guests: this.guests
      }
    });
  }
}
