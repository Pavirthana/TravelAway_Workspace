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
import { IVehicle, IVehicleFilter } from '../travelaway-interfaces/customer-interface/vehicle';
import { IBooking } from '../travelaway-interfaces/customer-interface/booking';
import { TRANSPORT_VEHICLE_TYPES } from '../travelaway-interfaces/customer-interface/catalog';
import {
  addDaysIsoDate,
  getMinEndIsoDate,
  getTodayIsoDate,
  normalizeCoupledDates
} from '../core/utils/date-range.util';

type RentalBillingMode = 'daily' | 'usage';

@Component({
  selector: 'app-view-vehicle',
  standalone: false,
  templateUrl: './view-vehicle.component.html',
  styleUrls: ['./view-vehicle.component.css']
})
export class ViewVehicleComponent implements OnInit, OnDestroy {
  // Multi-filter controls (all 10 transport modes from Plane to Bicycle/Cycle)
  searchTerm: string = '';
  vehicleType: string = '';
  city: string = '';
  minSeats: number | null = null;
  minPrice: number | null = null;
  maxPrice: number | null = null;
  driverFilter: string = '';
  fuelType: string = '';
  directOnly: boolean = false;
  gearIncludedOnly: boolean = false;
  pickupDate: string = '';
  returnDate: string = '';
  sortBy: string = 'price_asc';

  readonly minDate: string = getTodayIsoDate();
  readonly transportTypes = TRANSPORT_VEHICLE_TYPES;

  // Dynamic rental estimator controls
  billingMode: RentalBillingMode = 'daily';
  estimatedHours: number = 8;
  estimatedKm: number = 100;
  passengers: number = 2;

  // Pagination & UI state
  page: number = 1;
  pageSize: number = 6;
  totalPages: number = 1;
  vehicles: IVehicle[] = [];
  totalCount: number = 0;
  isLoading: boolean = false;
  errorMsg: string = '';
  validationMsg: string = '';

  // Sticky booking summary state
  selectedVehicle: IVehicle | null = null;
  private requestedVehicleId: number | null = null;
  specialRequests: string = '';
  isBooking: boolean = false;
  bookingError: string = '';
  confirmedBooking: IBooking | null = null;
  deletingVehicleId: number | null = null;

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
    const defaultPickup = addDaysIsoDate(this.minDate, 2);
    const defaultReturn = addDaysIsoDate(this.minDate, 5);

    this.sub.add(
      this.route.queryParamMap.subscribe(params => {
        this.searchTerm = params.get('searchTerm') || params.get('search') || '';
        this.vehicleType = params.get('vehicleType') || params.get('type') || '';
        this.city = params.get('city') || '';

        const rawPickup = params.get('startDate') || params.get('pickupDate') || defaultPickup;
        const rawReturn = params.get('endDate') || params.get('returnDate') || defaultReturn;
        const normalized = normalizeCoupledDates(rawPickup, rawReturn, 3);
        this.pickupDate = normalized.startDate;
        this.returnDate = normalized.endDate;

        const guestsParam = Number(params.get('guests') || params.get('minSeats'));
        if (!isNaN(guestsParam) && guestsParam >= 1) {
          this.minSeats = guestsParam;
          this.passengers = guestsParam;
        }

        const vehicleIdParam = Number(params.get('vehicleId'));
        this.requestedVehicleId = !isNaN(vehicleIdParam) && vehicleIdParam > 0 ? vehicleIdParam : null;

        const modeParam = params.get('billingMode');
        if (modeParam === 'daily' || modeParam === 'usage') {
          this.billingMode = modeParam;
        }

        const hoursParam = Number(params.get('estimatedHours'));
        if (!isNaN(hoursParam) && hoursParam >= 1) {
          this.estimatedHours = hoursParam;
        }

        const kmParam = Number(params.get('estimatedKm'));
        if (!isNaN(kmParam) && kmParam >= 0 && params.has('estimatedKm')) {
          this.estimatedKm = kmParam;
        }

        const requestsParam = params.get('specialRequests');
        if (requestsParam !== null) {
          this.specialRequests = requestsParam;
        }

        this.page = 1;
        this.searchVehicles();
      })
    );

    this.sub.add(this.pwaService.retryLiveRequested$.subscribe(() => this.searchVehicles()));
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

  get minReturnDate(): string {
    return getMinEndIsoDate(this.pickupDate);
  }

  get rentalDays(): number {
    if (!this.pickupDate || !this.returnDate) {
      return 1;
    }
    const start = new Date(this.pickupDate + 'T00:00:00');
    const end = new Date(this.returnDate + 'T00:00:00');
    const diffDays = Math.ceil((end.getTime() - start.getTime()) / (1000 * 60 * 60 * 24));
    return diffDays > 0 ? diffDays : 1;
  }

  get hasInvalidDates(): boolean {
    return !!(this.pickupDate && this.returnDate && this.returnDate <= this.pickupDate);
  }

  get seatingCapacityError(): string {
    if (!this.selectedVehicle) {
      return '';
    }
    const maxSeats = Math.max(1, this.selectedVehicle.seatingCapacity || 4);
    if ((this.passengers || 1) > maxSeats) {
      return `${this.passengers} passenger(s) exceed this vehicle's seating capacity (${maxSeats} seats).`;
    }
    return '';
  }

  onPickupDateChange(): void {
    const normalized = normalizeCoupledDates(this.pickupDate, this.returnDate, 2);
    this.pickupDate = normalized.startDate;
    this.returnDate = normalized.endDate;
    this.validationMsg = '';
    this.bookingError = '';
  }

  onReturnDateChange(): void {
    if (this.pickupDate && this.returnDate && this.returnDate <= this.pickupDate) {
      this.returnDate = addDaysIsoDate(this.pickupDate, 1);
    }
    this.validationMsg = '';
    this.bookingError = '';
  }

  searchVehicles(resetPage: boolean = false): void {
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
      this.validationMsg = 'Return date must be after pickup date.';
      this.toastService.warning(this.validationMsg, 'Check Dates');
      return;
    }

    const filter: IVehicleFilter = {
      search: this.searchTerm.trim() || undefined,
      vehicleType: this.vehicleType || undefined,
      city: this.city.trim() || undefined,
      minSeats: this.minSeats !== null && this.minSeats > 0 ? this.minSeats : undefined,
      minPrice: this.minPrice !== null && this.minPrice >= 0 ? this.minPrice : undefined,
      maxPrice: this.maxPrice !== null && this.maxPrice >= 0 ? this.maxPrice : undefined,
      driverIncluded: this.driverFilter === '' ? undefined : this.driverFilter === 'true',
      maxStops: this.directOnly ? 0 : undefined,
      gearIncluded: this.gearIncludedOnly || undefined,
      fuelType: this.fuelType || undefined,
      pickupDate: this.pickupDate || undefined,
      returnDate: this.returnDate || undefined,
      onlyAvailable: this.isAdmin ? undefined : true,
      sortBy: this.sortBy,
      page: this.page,
      pageSize: this.pageSize
    };

    this.isLoading = true;
    const request$ = this.isAdmin
      ? this.adminService.searchVehicles(filter)
      : this.customerService.searchVehicles(filter);

    request$
      .pipe(finalize(() => (this.isLoading = false)))
      .subscribe({
        next: (paged) => {
          this.vehicles = paged.items || [];
          this.totalCount = paged.totalCount ?? this.vehicles.length;
          this.totalPages = Math.max(1, paged.totalPages || 1);

          if (this.requestedVehicleId) {
            const restored = this.vehicles.find(v => v.vehicleId === this.requestedVehicleId);
            if (restored) {
              this.selectedVehicle = restored;
              this.requestedVehicleId = null;
            }
          }

          if (!this.selectedVehicle || !this.vehicles.some(v => v.vehicleId === this.selectedVehicle?.vehicleId)) {
            this.selectedVehicle = this.vehicles.length > 0 ? this.vehicles[0] : null;
          }
        },
        error: (err: Error) => {
          this.vehicles = [];
          this.totalCount = 0;
          this.totalPages = 1;
          this.selectedVehicle = null;
          this.errorMsg = err.message || 'Unable to fetch transport options from the backend API.';
          this.toastService.error(this.errorMsg, 'Transport Unavailable');
        }
      });
  }

  resetFilters(): void {
    this.searchTerm = '';
    this.vehicleType = '';
    this.city = '';
    this.minSeats = null;
    this.minPrice = null;
    this.maxPrice = null;
    this.driverFilter = '';
    this.fuelType = '';
    this.directOnly = false;
    this.gearIncludedOnly = false;
    this.sortBy = 'price_asc';
    this.page = 1;
    this.billingMode = 'daily';
    this.estimatedHours = 8;
    this.estimatedKm = 100;
    this.validationMsg = '';
    this.searchVehicles();
  }

  formatDuration(minutes?: number): string {
    if (!minutes || minutes <= 0) return '';
    const hrs = Math.floor(minutes / 60);
    const mins = minutes % 60;
    return hrs > 0 ? `${hrs}h ${mins}m` : `${mins}m`;
  }

  addToTripCart(vehicle: IVehicle): void {
    this.tripCartService.addItem({
      vertical: 'transport',
      itemId: vehicle.vehicleId,
      title: vehicle.vehicleName,
      city: vehicle.city || vehicle.origin || 'Multi-city',
      typeLabel: vehicle.vehicleType,
      unitPriceInr: this.getDailyRate(vehicle),
      pricingUnit: vehicle.pricingUnit || 'per day',
      quantity: vehicle.pricingUnit === 'per trip' ? Math.max(1, this.passengers || 1) : this.rentalDays,
      startDate: this.pickupDate,
      endDate: this.returnDate
    });
    this.toastService.success(`Added "${vehicle.vehicleName}" to your Trip Cart.`, 'Added to Trip');
  }

  goToPage(nextPage: number): void {
    if (nextPage < 1 || nextPage > this.totalPages || nextPage === this.page) {
      return;
    }
    this.page = nextPage;
    this.searchVehicles();
  }

  selectVehicleForBooking(vehicle: IVehicle): void {
    this.selectedVehicle = vehicle;
    this.bookingError = '';
    this.confirmedBooking = null;
  }

  getDailyRate(vehicle: IVehicle): number {
    return vehicle.pricePerDay && vehicle.pricePerDay > 0
      ? vehicle.pricePerDay
      : (vehicle.ratePerHour || 0) * 8;
  }

  getRentalSubtotal(vehicle: IVehicle): number {
    if (this.billingMode === 'daily') {
      return this.getDailyRate(vehicle) * this.rentalDays;
    }
    const hrs = Math.max(1, this.estimatedHours || 1);
    const km = Math.max(0, this.estimatedKm || 0);
    return (vehicle.ratePerHour || 0) * hrs + (vehicle.ratePerKm || 0) * km;
  }

  getRentalServiceFee(vehicle: IVehicle): number {
    return Math.round(this.getRentalSubtotal(vehicle) * 0.05);
  }

  getRentalTax(vehicle: IVehicle): number {
    const subtotal = this.getRentalSubtotal(vehicle);
    const fee = this.getRentalServiceFee(vehicle);
    return Math.round((subtotal + fee) * 0.12);
  }

  getRentalTotal(vehicle: IVehicle): number {
    return this.getRentalSubtotal(vehicle) + this.getRentalServiceFee(vehicle) + this.getRentalTax(vehicle);
  }

  isCompared(vehicle: IVehicle): boolean {
    return this.compareService.isSelected('Vehicle', vehicle.vehicleId);
  }

  toggleCompare(vehicle: IVehicle): void {
    const wasSelected = this.isCompared(vehicle);
    const item: ICompareItem = {
      id: vehicle.vehicleId,
      category: 'Vehicle',
      name: vehicle.vehicleName,
      location: vehicle.city || 'Multiple Cities',
      price: this.getDailyRate(vehicle),
      priceLabel: '/ day',
      estimatedTotal: this.getRentalTotal(vehicle),
      rating: vehicle.rating || 4.5,
      badge: vehicle.vehicleType,
      features: [
        { label: 'Seating Capacity', value: `${vehicle.seatingCapacity || 4} seats` },
        { label: 'Hourly / Per Km', value: `₹ ${vehicle.ratePerHour}/hr · ₹ ${vehicle.ratePerKm}/km` },
        { label: 'Driver Option', value: vehicle.driverIncluded !== false ? 'With Driver' : 'Self-Drive' },
        { label: 'Fuel / Transmission', value: `${vehicle.fuelType || 'Standard'} / ${vehicle.transmission || 'Manual'}` }
      ],
      raw: vehicle
    };

    const notice = this.compareService.toggle(item);
    if (notice) {
      this.toastService.warning(notice, 'Compare Limit');
    } else if (wasSelected) {
      this.toastService.info(`Removed "${vehicle.vehicleName}" from comparison.`, 'Compare Updated', 2400);
    } else {
      this.toastService.success(`Added "${vehicle.vehicleName}" to side-by-side compare.`, 'Compare Added', 2600);
    }
  }

  selectVehicleFromCompare(item: ICompareItem): void {
    const found = this.vehicles.find(v => v.vehicleId === item.id) || (item.raw as IVehicle);
    if (found) {
      this.selectVehicleForBooking(found);
    }
  }

  bookSelectedVehicle(): void {
    this.bookingError = '';
    this.confirmedBooking = null;

    if (!this.selectedVehicle) {
      return;
    }

    if (this.hasInvalidDates) {
      this.bookingError = 'Return date must be after pickup date.';
      this.toastService.warning(this.bookingError, 'Check Dates');
      return;
    }

    if (this.seatingCapacityError) {
      this.bookingError = this.seatingCapacityError;
      this.toastService.warning(this.bookingError, 'Seating Capacity');
      return;
    }

    if (!this.isLoggedInCustomer) {
      const returnUrl = this.buildReturnUrl();
      this.toastService.info('Sign in to reserve your vehicle — your dates and vehicle choice are saved.', 'Sign In Required', 3500);
      this.router.navigate(['/login'], { queryParams: { returnUrl } });
      return;
    }

    const seatsNeeded = Math.max(1, this.passengers || 1);

    this.isBooking = true;
    this.bookingService.createBooking({
      itemType: 'Vehicle',
      itemId: this.selectedVehicle.vehicleId,
      vehicleId: this.selectedVehicle.vehicleId,
      startDate: this.pickupDate,
      endDate: this.returnDate,
      adults: seatsNeeded,
      children: 0,
      guestCount: seatsNeeded,
      specialRequests: this.specialRequests.trim() || undefined
    }).subscribe({
      next: (booking) => {
        this.confirmedBooking = booking;
        this.specialRequests = '';
        this.isBooking = false;
        this.toastService.success(
          `Vehicle reserved! Reference: ${booking.bookingReference}`,
          'Vehicle Reserved'
        );
      },
      error: (err: Error) => {
        this.bookingError = err.message || 'Unable to reserve this vehicle right now.';
        this.toastService.error(this.bookingError, 'Reservation Failed');
        this.isBooking = false;
      }
    });
  }

  printConfirmedItinerary(): void {
    if (this.confirmedBooking) {
      this.itineraryPrintService.printItinerary(this.confirmedBooking);
    }
  }

  deleteVehicle(vehicle: IVehicle): void {
    if (!confirm(`Delete "${vehicle.vehicleName}" from the rental fleet?`)) {
      return;
    }

    this.deletingVehicleId = vehicle.vehicleId;
    this.adminService.deleteVehicle(vehicle.vehicleId).subscribe({
      next: () => {
        this.deletingVehicleId = null;
        this.toastService.success(`Deleted "${vehicle.vehicleName}".`, 'Vehicle Removed');
        this.searchVehicles();
      },
      error: (err: Error) => {
        this.deletingVehicleId = null;
        this.errorMsg = err.message || 'Failed to delete vehicle.';
        this.toastService.error(this.errorMsg, 'Delete Failed');
      }
    });
  }

  isSaved(vehicle: IVehicle): boolean {
    return this.wishlistService.isSaved('Vehicle', vehicle.vehicleId);
  }

  toggleWishlist(vehicle: IVehicle): void {
    this.wishlistService.toggle('Vehicle', vehicle.vehicleId, vehicle.vehicleName).subscribe();
  }

  onVehicleRatingUpdated(event: { averageRating: number; reviewCount: number }): void {
    if (this.selectedVehicle && event.reviewCount > 0) {
      this.selectedVehicle.rating = event.averageRating;
    }
  }

  private buildReturnUrl(): string {
    const queryParams: Record<string, any> = {
      pickupDate: this.pickupDate || undefined,
      returnDate: this.returnDate || undefined,
      guests: this.passengers || this.minSeats || undefined,
      vehicleId: this.selectedVehicle?.vehicleId || undefined,
      billingMode: this.billingMode !== 'daily' ? this.billingMode : undefined,
      estimatedHours: this.billingMode === 'usage' ? this.estimatedHours : undefined,
      estimatedKm: this.billingMode === 'usage' ? this.estimatedKm : undefined,
      searchTerm: this.searchTerm.trim() || undefined,
      city: this.city.trim() || undefined,
      vehicleType: this.vehicleType || undefined,
      specialRequests: this.specialRequests.trim() || undefined
    };

    return this.router.createUrlTree(['/vehicle'], { queryParams }).toString();
  }
}
