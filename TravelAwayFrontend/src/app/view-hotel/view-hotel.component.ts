import { Component, OnDestroy, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { Subscription } from 'rxjs';
import { finalize } from 'rxjs/operators';
import { AuthService } from '../travelaway-services/auth-service/auth.service';
import { AdminServiceService } from '../travelaway-services/admin-service/admin-service.service';
import { BookingService } from '../travelaway-services/booking-service/booking.service';
import { CompareService, ICompareItem } from '../travelaway-services/compare-service/compare.service';
import { CustomerService } from '../travelaway-services/customer-service/customer.service';
import { ItineraryPrintService } from '../travelaway-services/itinerary-print-service/itinerary-print.service';
import { PwaService } from '../travelaway-services/pwa-service/pwa.service';
import { ToastService } from '../travelaway-services/toast-service/toast.service';
import { TripCartService } from '../travelaway-services/trip-cart-service/trip-cart.service';
import { WishlistService } from '../travelaway-services/wishlist-service/wishlist.service';
import { IHotel, IHotelFilter } from '../travelaway-interfaces/customer-interface/hotel';
import { IBooking } from '../travelaway-interfaces/customer-interface/booking';
import { STAY_PROPERTY_TYPES } from '../travelaway-interfaces/customer-interface/catalog';
import {
  addDaysIsoDate,
  getMinEndIsoDate,
  getTodayIsoDate,
  normalizeCoupledDates
} from '../core/utils/date-range.util';

@Component({
  selector: 'app-view-hotel',
  standalone: false,
  templateUrl: './view-hotel.component.html',
  styleUrls: ['./view-hotel.component.css']
})
export class ViewHotelComponent implements OnInit, OnDestroy {
  // Multi-filter controls (all 11 stay property types + Booking.com filters)
  searchTerm: string = '';
  city: string = '';
  propertyType: string = '';
  minRating: number | null = null;
  minPrice: number | null = null;
  maxPrice: number | null = null;
  amenity: string = '';
  freeCancellation: boolean = false;
  payAtProperty: boolean = false;
  breakfastIncluded: boolean = false;
  hasPool: boolean = false;
  beachAccess: boolean = false;
  petFriendly: boolean = false;
  checkInDate: string = '';
  checkOutDate: string = '';
  guests: number = 2;
  rooms: number = 1;
  sortBy: string = 'price_asc';

  readonly minDate: string = getTodayIsoDate();
  readonly propertyTypes = STAY_PROPERTY_TYPES;

  // Pagination & UI state
  page: number = 1;
  pageSize: number = 6;
  totalPages: number = 1;
  hotels: IHotel[] = [];
  totalCount: number = 0;
  isLoading: boolean = false;
  errorMsg: string = '';
  validationMsg: string = '';

  // Sticky booking summary state
  selectedHotel: IHotel | null = null;
  private requestedHotelId: number | null = null;
  specialRequests: string = '';
  isBooking: boolean = false;
  bookingError: string = '';
  confirmedBooking: IBooking | null = null;
  deletingHotelId: number | null = null;

  readonly skeletonItems = [1, 2, 3, 4];
  private readonly sub = new Subscription();

  constructor(
    private authService: AuthService,
    private adminService: AdminServiceService,
    private bookingService: BookingService,
    private compareService: CompareService,
    private customerService: CustomerService,
    private itineraryPrintService: ItineraryPrintService,
    private pwaService: PwaService,
    private toastService: ToastService,
    private tripCartService: TripCartService,
    private wishlistService: WishlistService,
    private route: ActivatedRoute,
    private router: Router
  ) { }

  ngOnInit(): void {
    const defaultIn = addDaysIsoDate(this.minDate, 3);
    const defaultOut = addDaysIsoDate(this.minDate, 6);

    this.sub.add(
      this.route.queryParamMap.subscribe(params => {
        this.searchTerm = params.get('searchTerm') || params.get('search') || '';
        this.city = params.get('city') || '';
        this.propertyType = params.get('propertyType') || params.get('type') || '';
        const rawIn = params.get('startDate') || params.get('checkInDate') || defaultIn;
        const rawOut = params.get('endDate') || params.get('checkOutDate') || defaultOut;
        const normalized = normalizeCoupledDates(rawIn, rawOut, 3);
        this.checkInDate = normalized.startDate;
        this.checkOutDate = normalized.endDate;

        const guestsParam = Number(params.get('guests'));
        if (!isNaN(guestsParam) && guestsParam >= 1) {
          this.guests = guestsParam;
        }

        const roomsParam = Number(params.get('rooms'));
        if (!isNaN(roomsParam) && roomsParam >= 1) {
          this.rooms = roomsParam;
        }

        const hotelIdParam = Number(params.get('hotelId'));
        this.requestedHotelId = !isNaN(hotelIdParam) && hotelIdParam > 0 ? hotelIdParam : null;

        const requestsParam = params.get('specialRequests');
        if (requestsParam !== null) {
          this.specialRequests = requestsParam;
        }

        this.page = 1;
        this.searchHotels();
      })
    );

    this.sub.add(this.pwaService.retryLiveRequested$.subscribe(() => this.searchHotels()));
  }

  ngOnDestroy(): void {
    this.sub.unsubscribe();
  }

  get isAdmin(): boolean {
    return this.authService.isAdmin();
  }

  get isLoggedInCustomer(): boolean {
    return this.authService.isCustomer() && !!this.authService.getCustomerId();
  }

  get minCheckOutDate(): string {
    return getMinEndIsoDate(this.checkInDate);
  }

  get stayNights(): number {
    if (!this.checkInDate || !this.checkOutDate) {
      return 1;
    }
    const start = new Date(this.checkInDate + 'T00:00:00');
    const end = new Date(this.checkOutDate + 'T00:00:00');
    const nights = Math.ceil((end.getTime() - start.getTime()) / (1000 * 60 * 60 * 24));
    return nights > 0 ? nights : 1;
  }

  get hasInvalidDates(): boolean {
    return !!(this.checkInDate && this.checkOutDate && this.checkOutDate <= this.checkInDate);
  }

  get roomCapacityError(): string {
    if (!this.selectedHotel) {
      return '';
    }
    const requestedRooms = Math.max(1, this.rooms || 1);
    const maxPerRoom = Math.max(1, this.selectedHotel.maxGuestsPerRoom || 2);
    if (this.guests > maxPerRoom * requestedRooms) {
      return `${this.guests} guests exceed capacity for ${requestedRooms} room(s) (max ${maxPerRoom} per room). Increase rooms or lower guest count.`;
    }
    if (this.selectedHotel.availableRooms !== undefined && requestedRooms > this.selectedHotel.availableRooms) {
      return `Only ${this.selectedHotel.availableRooms} room(s) available at this hotel.`;
    }
    return '';
  }

  onCheckInChange(): void {
    const normalized = normalizeCoupledDates(this.checkInDate, this.checkOutDate, 2);
    this.checkInDate = normalized.startDate;
    this.checkOutDate = normalized.endDate;
    this.validationMsg = '';
    this.bookingError = '';
  }

  onCheckOutChange(): void {
    if (this.checkInDate && this.checkOutDate && this.checkOutDate <= this.checkInDate) {
      this.checkOutDate = addDaysIsoDate(this.checkInDate, 1);
    }
    this.validationMsg = '';
    this.bookingError = '';
  }

  searchHotels(resetPage: boolean = false): void {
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

    if (this.hasInvalidDates) {
      this.validationMsg = 'Check-out date must be after check-in date.';
      this.toastService.warning(this.validationMsg, 'Check Dates');
      return;
    }

    const filter: IHotelFilter = {
      search: this.searchTerm.trim() || undefined,
      city: this.city.trim() || undefined,
      propertyType: this.propertyType || undefined,
      minRating: this.minRating ?? undefined,
      minPrice: this.minPrice !== null && this.minPrice >= 0 ? this.minPrice : undefined,
      maxPrice: this.maxPrice !== null && this.maxPrice >= 0 ? this.maxPrice : undefined,
      amenity: this.amenity.trim() || undefined,
      freeCancellation: this.freeCancellation || undefined,
      payAtProperty: this.payAtProperty || undefined,
      breakfastIncluded: this.breakfastIncluded || undefined,
      hasPool: this.hasPool || undefined,
      beachAccess: this.beachAccess || undefined,
      petFriendly: this.petFriendly || undefined,
      guests: this.guests > 0 ? this.guests : undefined,
      rooms: this.rooms > 0 ? this.rooms : undefined,
      checkInDate: this.checkInDate || undefined,
      checkOutDate: this.checkOutDate || undefined,
      onlyAvailable: this.isAdmin ? undefined : true,
      sortBy: this.sortBy,
      page: this.page,
      pageSize: this.pageSize
    };

    this.isLoading = true;
    const request$ = this.isAdmin
      ? this.adminService.searchHotels(filter)
      : this.customerService.searchHotels(filter);

    request$
      .pipe(finalize(() => (this.isLoading = false)))
      .subscribe({
        next: (paged) => {
          this.hotels = paged.items || [];
          this.totalCount = paged.totalCount ?? this.hotels.length;
          this.totalPages = Math.max(1, paged.totalPages || 1);

          if (this.requestedHotelId) {
            const restored = this.hotels.find(h => h.hotelId === this.requestedHotelId);
            if (restored) {
              this.selectedHotel = restored;
              this.requestedHotelId = null;
            }
          }

          if (!this.selectedHotel || !this.hotels.some(h => h.hotelId === this.selectedHotel?.hotelId)) {
            this.selectedHotel = this.hotels.length > 0 ? this.hotels[0] : null;
          }
        },
        error: (err: Error) => {
          this.hotels = [];
          this.totalCount = 0;
          this.totalPages = 1;
          this.selectedHotel = null;
          this.errorMsg = err.message || 'Unable to fetch hotel listings from the backend API.';
          this.toastService.error(this.errorMsg, 'Stays Unavailable');
        }
      });
  }

  resetFilters(): void {
    this.searchTerm = '';
    this.city = '';
    this.propertyType = '';
    this.minRating = null;
    this.minPrice = null;
    this.maxPrice = null;
    this.amenity = '';
    this.freeCancellation = false;
    this.payAtProperty = false;
    this.breakfastIncluded = false;
    this.hasPool = false;
    this.beachAccess = false;
    this.petFriendly = false;
    this.guests = 2;
    this.rooms = 1;
    this.sortBy = 'price_asc';
    this.page = 1;
    this.validationMsg = '';
    this.searchHotels();
  }

  addToTripCart(hotel: IHotel): void {
    this.tripCartService.addItem({
      vertical: 'stay',
      itemId: hotel.hotelId,
      title: hotel.hotelName,
      city: hotel.city,
      country: hotel.country,
      typeLabel: hotel.propertyType || 'Hotel',
      unitPriceInr: hotel.price,
      pricingUnit: 'per night',
      quantity: this.stayNights * Math.max(1, this.rooms || 1),
      startDate: this.checkInDate,
      endDate: this.checkOutDate
    });
    this.toastService.success(`Added "${hotel.hotelName}" to your Trip Cart.`, 'Added to Trip');
  }

  goToPage(nextPage: number): void {
    if (nextPage < 1 || nextPage > this.totalPages || nextPage === this.page) {
      return;
    }
    this.page = nextPage;
    this.searchHotels();
  }

  selectHotelForBooking(hotel: IHotel): void {
    this.selectedHotel = hotel;
    this.bookingError = '';
    this.confirmedBooking = null;
  }

  getStaySubtotal(hotel: IHotel): number {
    return (hotel.price || 0) * this.stayNights * Math.max(1, this.rooms || 1);
  }

  getStayServiceFee(hotel: IHotel): number {
    return Math.round(this.getStaySubtotal(hotel) * 0.05);
  }

  getStayTax(hotel: IHotel): number {
    const subtotal = this.getStaySubtotal(hotel);
    const fee = this.getStayServiceFee(hotel);
    return Math.round((subtotal + fee) * 0.12);
  }

  getStayTotal(hotel: IHotel): number {
    return this.getStaySubtotal(hotel) + this.getStayServiceFee(hotel) + this.getStayTax(hotel);
  }

  getStarArray(rating: number): number[] {
    const clamped = Math.max(0, Math.min(5, Math.round(rating || 0)));
    return Array.from({ length: clamped }, (_, i) => i);
  }

  getAmenityTags(amenities?: string): string[] {
    if (!amenities) {
      return [];
    }
    return amenities.split(',').map(a => a.trim()).filter(Boolean).slice(0, 5);
  }

  isCompared(hotel: IHotel): boolean {
    return this.compareService.isSelected('Hotel', hotel.hotelId);
  }

  toggleCompare(hotel: IHotel): void {
    const wasSelected = this.isCompared(hotel);
    const item: ICompareItem = {
      id: hotel.hotelId,
      category: 'Hotel',
      name: hotel.hotelName,
      location: hotel.country ? `${hotel.city}, ${hotel.country}` : hotel.city,
      price: hotel.price,
      priceLabel: '/ night',
      estimatedTotal: this.getStayTotal(hotel),
      rating: hotel.rating,
      badge: `${hotel.rating}★ Hotel`,
      features: [
        { label: 'Max Guests / Room', value: `${hotel.maxGuestsPerRoom || 2} guests` },
        { label: 'Available Rooms', value: `${hotel.availableRooms ?? 10} rooms` },
        { label: 'Check-in / Check-out', value: `${hotel.checkInTime || '14:00'} / ${hotel.checkOutTime || '11:00'}` },
        { label: 'Amenities', value: hotel.amenities || 'Standard amenities' }
      ],
      raw: hotel
    };

    const notice = this.compareService.toggle(item);
    if (notice) {
      this.toastService.warning(notice, 'Compare Limit');
    } else if (wasSelected) {
      this.toastService.info(`Removed "${hotel.hotelName}" from comparison.`, 'Compare Updated', 2400);
    } else {
      this.toastService.success(`Added "${hotel.hotelName}" to side-by-side compare.`, 'Compare Added', 2600);
    }
  }

  selectHotelFromCompare(item: ICompareItem): void {
    const found = this.hotels.find(h => h.hotelId === item.id) || (item.raw as IHotel);
    if (found) {
      this.selectHotelForBooking(found);
    }
  }

  bookSelectedHotel(): void {
    this.bookingError = '';
    this.confirmedBooking = null;

    if (!this.selectedHotel) {
      return;
    }

    if (this.hasInvalidDates) {
      this.bookingError = 'Check-out date must be after check-in date.';
      this.toastService.warning(this.bookingError, 'Check Dates');
      return;
    }

    if (this.roomCapacityError) {
      this.bookingError = this.roomCapacityError;
      this.toastService.warning(this.bookingError, 'Room Capacity');
      return;
    }

    if (!this.isLoggedInCustomer) {
      const returnUrl = this.buildReturnUrl();
      this.toastService.info('Sign in to complete your hotel stay — your dates and rooms are saved.', 'Sign In Required', 3500);
      this.router.navigate(['/login'], { queryParams: { returnUrl } });
      return;
    }

    this.isBooking = true;
    this.bookingService.createBooking({
      itemType: 'Hotel',
      itemId: this.selectedHotel.hotelId,
      hotelId: this.selectedHotel.hotelId,
      startDate: this.checkInDate,
      endDate: this.checkOutDate,
      adults: Math.max(1, this.guests || 1),
      children: 0,
      guestCount: Math.max(1, this.guests || 1),
      roomsCount: Math.max(1, this.rooms || 1),
      specialRequests: this.specialRequests.trim() || undefined
    }).subscribe({
      next: (booking) => {
        this.confirmedBooking = booking;
        this.specialRequests = '';
        this.isBooking = false;
        this.toastService.success(
          `Stay confirmed! Reference: ${booking.bookingReference}`,
          'Hotel Booked'
        );
      },
      error: (err: Error) => {
        this.bookingError = err.message || 'Unable to book this hotel right now.';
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

  deleteHotel(hotel: IHotel): void {
    if (!confirm(`Delete "${hotel.hotelName}" from partner hotels?`)) {
      return;
    }

    this.deletingHotelId = hotel.hotelId;
    this.adminService.deleteHotel(hotel.hotelId).subscribe({
      next: () => {
        this.deletingHotelId = null;
        this.toastService.success(`Deleted "${hotel.hotelName}".`, 'Hotel Removed');
        this.searchHotels();
      },
      error: (err: Error) => {
        this.deletingHotelId = null;
        this.errorMsg = err.message || 'Failed to delete hotel.';
        this.toastService.error(this.errorMsg, 'Delete Failed');
      }
    });
  }

  isSaved(hotel: IHotel): boolean {
    return this.wishlistService.isSaved('Hotel', hotel.hotelId);
  }

  toggleWishlist(hotel: IHotel): void {
    this.wishlistService.toggle('Hotel', hotel.hotelId, hotel.hotelName).subscribe();
  }

  onHotelRatingUpdated(event: { averageRating: number; reviewCount: number }): void {
    if (this.selectedHotel && event.reviewCount > 0) {
      this.selectedHotel.rating = Math.max(1, Math.min(5, Math.round(event.averageRating)));
    }
  }

  private buildReturnUrl(): string {
    const queryParams: Record<string, any> = {
      checkInDate: this.checkInDate || undefined,
      checkOutDate: this.checkOutDate || undefined,
      guests: this.guests || undefined,
      rooms: this.rooms || undefined,
      hotelId: this.selectedHotel?.hotelId || undefined,
      searchTerm: this.searchTerm.trim() || undefined,
      city: this.city.trim() || undefined,
      specialRequests: this.specialRequests.trim() || undefined
    };

    return this.router.createUrlTree(['/hotel'], { queryParams }).toString();
  }
}
