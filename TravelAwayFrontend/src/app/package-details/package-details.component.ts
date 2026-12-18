import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { finalize } from 'rxjs/operators';
import { AuthService } from '../travelaway-services/auth-service/auth.service';
import { BookingService } from '../travelaway-services/booking-service/booking.service';
import { CustomerService } from '../travelaway-services/customer-service/customer.service';
import { ItineraryPrintService } from '../travelaway-services/itinerary-print-service/itinerary-print.service';
import { ToastService } from '../travelaway-services/toast-service/toast.service';
import { TripCartService } from '../travelaway-services/trip-cart-service/trip-cart.service';
import { WishlistService } from '../travelaway-services/wishlist-service/wishlist.service';
import { GuideService } from '../travelaway-services/guide-service/guide.service';
import { IPackages } from '../travelaway-interfaces/customer-interface/packages';
import { IBooking } from '../travelaway-interfaces/customer-interface/booking';
import {
  addDaysIsoDate,
  getMinEndIsoDate,
  getTodayIsoDate,
  normalizeCoupledDates
} from '../core/utils/date-range.util';

@Component({
  selector: 'app-package-details',
  standalone: false,
  templateUrl: './package-details.component.html',
  styleUrls: ['./package-details.component.css']
})
export class PackageDetailsComponent implements OnInit {
  id: string = '';
  package: IPackages | null = null;

  readonly minDate: string = getTodayIsoDate();

  // Loading / error / booking feedback
  isLoading: boolean = false;
  errorMsg: string = '';
  isBooking: boolean = false;
  bookingError: string = '';
  confirmedBooking: IBooking | null = null;

  // Interactive booking calculator inputs
  startDate: string = '';
  endDate: string = '';
  adults: number = 2;
  children: number = 0;
  specialRequests: string = '';

  constructor(
    private route: ActivatedRoute,
    private authService: AuthService,
    private bookingService: BookingService,
    private customerService: CustomerService,
    private itineraryPrintService: ItineraryPrintService,
    private toastService: ToastService,
    private tripCartService: TripCartService,
    private wishlistService: WishlistService,
    private guideService: GuideService,
    private router: Router
  ) { }

  ngOnInit(): void {
    const queryParams = this.route.snapshot.queryParamMap;
    const rawStart = queryParams.get('startDate') || addDaysIsoDate(this.minDate, 7);
    const rawEnd = queryParams.get('endDate') || '';
    const normalized = normalizeCoupledDates(rawStart, rawEnd, 3);
    this.startDate = normalized.startDate;
    this.endDate = normalized.endDate;

    const adultsParam = Number(queryParams.get('adults'));
    const childrenParam = Number(queryParams.get('children'));
    const guestsParam = Number(queryParams.get('guests'));

    if (!isNaN(adultsParam) && adultsParam >= 1) {
      this.adults = adultsParam;
    } else if (!isNaN(guestsParam) && guestsParam >= 1) {
      this.adults = guestsParam;
    }

    if (!isNaN(childrenParam) && childrenParam >= 0 && queryParams.has('children')) {
      this.children = childrenParam;
    }

    const requestsParam = queryParams.get('specialRequests');
    if (requestsParam !== null) {
      this.specialRequests = requestsParam;
    }

    this.route.paramMap.subscribe(params => {
      this.id = params.get('id') || '';
      if (this.id) {
        this.fetchPackageDetails();
      } else {
        this.errorMsg = 'No package ID provided in the URL.';
      }
    });
  }

  get minEndDate(): string {
    return getMinEndIsoDate(this.startDate);
  }

  get guideSlug(): string {
    const target = `${this.package?.destination || ''} ${this.package?.city || ''} ${this.package?.country || ''} ${this.package?.packageName || ''}`;
    return this.guideService.resolveSlugForDestination(target);
  }

  get itineraryLegs(): string[] {
    return (this.package?.itineraryLegs || '').split('|').map(s => s.trim()).filter(Boolean);
  }

  get packageTags(): string[] {
    return (this.package?.tags || '').split(',').map(s => s.trim()).filter(Boolean);
  }

  addToTripCart(): void {
    if (!this.package) return;
    this.tripCartService.addItem({
      vertical: 'package',
      itemId: this.package.packageId,
      title: this.package.packageName,
      city: this.package.city || this.package.destination || '',
      country: this.package.country,
      typeLabel: this.package.tier || this.package.packageType,
      unitPriceInr: this.package.price,
      pricingUnit: 'per person',
      quantity: this.totalGuests,
      startDate: this.startDate,
      endDate: this.endDate
    });
    this.toastService.success(`Added "${this.package.packageName}" to your Trip Cart.`, 'Added to Trip');
  }

  fetchPackageDetails(): void {
    this.isLoading = true;
    this.errorMsg = '';
    this.bookingError = '';
    this.confirmedBooking = null;

    this.customerService.GetPackageById(this.id)
      .pipe(finalize(() => (this.isLoading = false)))
      .subscribe({
        next: (data) => {
          this.package = data;
          this.syncEndDateFromStart();
        },
        error: (err: Error) => {
          this.package = null;
          this.errorMsg = err.message || 'Unable to load package details. Please try again.';
          this.toastService.error(this.errorMsg, 'Package Unavailable');
        }
      });
  }

  onStartDateChange(): void {
    const days = Math.max(1, this.package?.numberOfDays || 3);
    const normalized = normalizeCoupledDates(this.startDate, this.endDate, days);
    this.startDate = normalized.startDate;
    this.endDate = normalized.endDate;
    this.bookingError = '';
  }

  onEndDateChange(): void {
    if (this.startDate && this.endDate && this.endDate <= this.startDate) {
      this.endDate = addDaysIsoDate(this.startDate, 1);
    }
    this.bookingError = '';
  }

  get totalGuests(): number {
    return Math.max(1, (this.adults || 0) + (this.children || 0));
  }

  get adultsSubtotal(): number {
    return (this.package?.price || 0) * Math.max(1, this.adults || 1);
  }

  get childrenSubtotal(): number {
    return Math.round((this.package?.price || 0) * 0.5 * Math.max(0, this.children || 0));
  }

  get subtotal(): number {
    return this.adultsSubtotal + this.childrenSubtotal;
  }

  get serviceFee(): number {
    return Math.round(this.subtotal * 0.05);
  }

  get taxAmount(): number {
    return Math.round((this.subtotal + this.serviceFee) * 0.12);
  }

  get grandTotal(): number {
    return this.subtotal + this.serviceFee + this.taxAmount;
  }

  get guestRangeError(): string {
    if (!this.package) {
      return '';
    }
    const min = this.package.minGuests || 1;
    const max = this.package.maxGuests || 10;
    if (this.totalGuests < min || this.totalGuests > max) {
      return `Total guests must be between ${min} and ${max} for this package.`;
    }
    if (this.package.availableSeats !== undefined && this.totalGuests > this.package.availableSeats) {
      return this.package.availableSeats === 0
        ? 'This package is currently sold out.'
        : `Only ${this.package.availableSeats} seat(s) remain for this package.`;
    }
    return '';
  }

  get dateRangeError(): string {
    if (!this.startDate || !this.endDate) {
      return 'Please select both start and end travel dates.';
    }
    if (this.startDate < this.minDate) {
      return 'Start date cannot be in the past.';
    }
    if (this.endDate <= this.startDate) {
      return 'End date must be after the start date.';
    }
    if (this.package?.availableFrom) {
      const fromIso = this.package.availableFrom.slice(0, 10);
      if (this.startDate < fromIso) {
        return `This package is only available starting ${fromIso}.`;
      }
    }
    if (this.package?.availableTo) {
      const toIso = this.package.availableTo.slice(0, 10);
      if (this.endDate > toIso) {
        return `This package is only available through ${toIso}.`;
      }
    }
    return '';
  }

  get isLoggedInCustomer(): boolean {
    return this.authService.isCustomer() && !!this.authService.getCustomerId();
  }

  bookPackage(): void {
    this.bookingError = '';
    this.confirmedBooking = null;

    if (!this.package) {
      return;
    }

    if (this.dateRangeError) {
      this.bookingError = this.dateRangeError;
      this.toastService.warning(this.bookingError, 'Check Dates');
      return;
    }

    if (this.guestRangeError) {
      this.bookingError = this.guestRangeError;
      this.toastService.warning(this.bookingError, 'Traveler Count');
      return;
    }

    if (!this.isLoggedInCustomer) {
      this.goToLogin();
      return;
    }

    this.isBooking = true;
    this.bookingService.createBooking({
      itemType: 'Package',
      itemId: this.package.packageId,
      packageId: this.package.packageId,
      startDate: this.startDate,
      endDate: this.endDate,
      adults: Math.max(1, this.adults || 1),
      children: Math.max(0, this.children || 0),
      guestCount: this.totalGuests,
      specialRequests: this.specialRequests.trim() || undefined
    }).subscribe({
      next: (booking) => {
        this.confirmedBooking = booking;
        if (this.package && this.package.availableSeats !== undefined) {
          this.package.availableSeats = Math.max(0, this.package.availableSeats - (booking.guestCount || this.totalGuests));
        }
        this.isBooking = false;
        this.toastService.success(
          `Package booked! Reference: ${booking.bookingReference}`,
          'Booking Confirmed'
        );
      },
      error: (err: Error) => {
        this.bookingError = err.message || 'Unable to complete booking right now. Please try again.';
        this.toastService.error(this.bookingError, 'Booking Failed');
        this.isBooking = false;
      }
    });
  }

  printConfirmedItinerary(): void {
    if (this.confirmedBooking) {
      this.itineraryPrintService.printItinerary(this.confirmedBooking);
    }
  }

  goToLogin(): void {
    const returnUrl = this.buildReturnUrl();
    this.toastService.info(
      'Sign in to lock in this itinerary — your selected dates and guests are saved.',
      'Sign In Required',
      3500
    );
    this.router.navigate(['/login'], { queryParams: { returnUrl } });
  }

  isSaved(): boolean {
    return this.package ? this.wishlistService.isSaved('Package', this.package.packageId) : false;
  }

  toggleWishlist(): void {
    if (!this.package) {
      return;
    }
    this.wishlistService.toggle('Package', this.package.packageId, this.package.packageName).subscribe();
  }

  onRatingUpdated(event: { averageRating: number; reviewCount: number }): void {
    if (this.package && event.reviewCount > 0) {
      this.package.rating = event.averageRating;
    }
  }

  private buildReturnUrl(): string {
    const targetId = this.package?.packageId || this.id;
    const queryParams: Record<string, any> = {
      startDate: this.startDate || undefined,
      endDate: this.endDate || undefined,
      adults: Math.max(1, this.adults || 1),
      children: Math.max(0, this.children || 0),
      guests: this.totalGuests,
      specialRequests: this.specialRequests.trim() || undefined
    };

    return this.router.createUrlTree(['/package-details', targetId], { queryParams }).toString();
  }

  private syncEndDateFromStart(): void {
    if (!this.startDate) {
      return;
    }
    const days = Math.max(1, this.package?.numberOfDays || 3);
    const normalized = normalizeCoupledDates(this.startDate, this.endDate, days);
    this.startDate = normalized.startDate;
    this.endDate = normalized.endDate;
  }
}
