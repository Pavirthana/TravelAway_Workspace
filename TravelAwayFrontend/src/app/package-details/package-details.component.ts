import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { AuthService } from '../travelaway-services/auth-service/auth.service';
import { BookingService } from '../travelaway-services/booking-service/booking.service';
import { CustomerService } from '../travelaway-services/customer-service/customer.service';
import { IPackages } from '../travelaway-interfaces/customer-interface/packages';
import { IBooking } from '../travelaway-interfaces/customer-interface/booking';

@Component({
  selector: 'app-package-details',
  standalone: false,
  templateUrl: './package-details.component.html',
  styleUrls: ['./package-details.component.css']
})
export class PackageDetailsComponent implements OnInit {
  id: string = '';
  package: IPackages | null = null;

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
    private router: Router
  ) { }

  ngOnInit(): void {
    const queryParams = this.route.snapshot.queryParamMap;
    this.startDate = queryParams.get('startDate') || this.getDefaultStartDate();
    this.endDate = queryParams.get('endDate') || '';

    const guestsParam = Number(queryParams.get('guests'));
    if (!isNaN(guestsParam) && guestsParam >= 1) {
      this.adults = guestsParam;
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

  fetchPackageDetails(): void {
    this.isLoading = true;
    this.errorMsg = '';
    this.bookingError = '';
    this.confirmedBooking = null;

    this.customerService.GetPackageById(this.id).subscribe({
      next: (data) => {
        this.package = data;
        this.isLoading = false;
        this.syncEndDateFromStart();
      },
      error: (err: Error) => {
        this.package = null;
        this.errorMsg = err.message || 'Unable to load package details. Please try again.';
        this.isLoading = false;
      }
    });
  }

  onStartDateChange(): void {
    this.syncEndDateFromStart();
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
    return '';
  }

  get dateRangeError(): string {
    if (!this.startDate || !this.endDate) {
      return 'Please select both start and end travel dates.';
    }
    if (this.endDate <= this.startDate) {
      return 'End date must be after the start date.';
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
      return;
    }

    if (this.guestRangeError) {
      this.bookingError = this.guestRangeError;
      return;
    }

    if (!this.isLoggedInCustomer) {
      this.bookingError = 'Please sign in with a customer account to confirm your booking.';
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
        this.isBooking = false;
      },
      error: (err: Error) => {
        this.bookingError = err.message || 'Unable to complete booking right now. Please try again.';
        this.isBooking = false;
      }
    });
  }

  goToLogin(): void {
    this.router.navigate(['/login'], { queryParams: { returnUrl: this.router.url } });
  }

  private syncEndDateFromStart(): void {
    if (!this.startDate) {
      return;
    }
    const days = Math.max(1, this.package?.numberOfDays || 3);
    if (!this.endDate || this.endDate <= this.startDate) {
      const start = new Date(this.startDate + 'T00:00:00');
      if (!isNaN(start.getTime())) {
        start.setDate(start.getDate() + days);
        this.endDate = this.formatDate(start);
      }
    }
  }

  private getDefaultStartDate(): string {
    const date = new Date();
    date.setDate(date.getDate() + 7);
    return this.formatDate(date);
  }

  private formatDate(date: Date): string {
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');
    return `${year}-${month}-${day}`;
  }
}
