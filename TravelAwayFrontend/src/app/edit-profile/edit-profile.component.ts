import { Component, OnInit } from '@angular/core';
import { NgForm } from '@angular/forms';
import { Router } from '@angular/router';
import { DatePipe } from '@angular/common';
import { AuthService } from '../travelaway-services/auth-service/auth.service';
import { CustomerService } from '../travelaway-services/customer-service/customer.service';
import { BookingService } from '../travelaway-services/booking-service/booking.service';
import { ToastService } from '../travelaway-services/toast-service/toast.service';
import { ICustomer } from '../travelaway-interfaces/customer-interface/customer';
import { IBooking } from '../travelaway-interfaces/customer-interface/booking';

@Component({
  selector: 'app-edit-profile',
  standalone: false,
  templateUrl: './edit-profile.component.html',
  styleUrls: ['./edit-profile.component.css']
})
export class EditProfileComponent implements OnInit {
  customerId: number = 0;
  firstName: string = '';
  lastName: string = '';
  email: string = '';
  newPassword: string = '';
  confirmPassword: string = '';
  dob: string = '';
  gender: string = '';
  contactno: string = '';
  address: string = '';

  isAuthenticated: boolean = false;
  isLoading: boolean = false;
  isSaving: boolean = false;
  errorMsg: string = '';
  successMsg: string = '';

  // Customer booking history (loaded via GET /api/bookings/me)
  bookings: IBooking[] = [];
  isLoadingBookings: boolean = false;
  cancellingBookingId: number | null = null;

  readonly emailPattern = '^[^\\s@]+@[^\\s@]+\\.[^\\s@]{2,}$';
  readonly phonePattern = '^[0-9]{10,15}$';
  readonly maxDob: string = new Date().toISOString().split('T')[0];

  constructor(
    private authService: AuthService,
    private customerService: CustomerService,
    private bookingService: BookingService,
    private toastService: ToastService,
    private router: Router,
    public datepipe: DatePipe
  ) { }

  ngOnInit(): void {
    const session = this.authService.getSession();
    const id = this.authService.getCustomerId();

    if (!session || !id) {
      this.isAuthenticated = false;
      return;
    }

    this.isAuthenticated = true;
    this.customerId = id;

    if (session.profile) {
      this.populateFromCustomer(session.profile);
    } else {
      this.email = session.email;
    }

    this.loadLatestProfile(id);
    this.loadMyBookings();
  }

  get passwordsMismatch(): boolean {
    return (this.newPassword.length > 0 || this.confirmPassword.length > 0) &&
      this.newPassword !== this.confirmPassword;
  }

  get newPasswordTooShort(): boolean {
    return this.newPassword.length > 0 && this.newPassword.length < 6;
  }

  submitUpdateForm(form: NgForm): void {
    this.errorMsg = '';
    this.successMsg = '';

    if (!form.valid) {
      this.errorMsg = 'Please fix the highlighted profile fields before saving.';
      return;
    }

    if (this.newPasswordTooShort) {
      this.errorMsg = 'New password must be at least 6 characters.';
      return;
    }

    if (this.passwordsMismatch) {
      this.errorMsg = 'New password and confirmation do not match.';
      return;
    }

    const numericPhone = Number(String(this.contactno).replace(/\D/g, ''));
    this.isSaving = true;

    this.customerService.updateCustomer(
      this.customerId,
      this.firstName.trim(),
      this.lastName.trim(),
      this.email.trim(),
      this.newPassword,
      this.gender,
      this.dob,
      isNaN(numericPhone) ? 0 : numericPhone,
      this.address.trim()
    ).subscribe({
      next: (updated) => {
        this.isSaving = false;
        this.newPassword = '';
        this.confirmPassword = '';
        this.populateFromCustomer(updated);
        this.authService.updateStoredProfile(updated);
        this.successMsg = 'Your profile has been updated successfully.';
        this.toastService.success(this.successMsg, 'Profile Saved');
      },
      error: (err: Error) => {
        this.isSaving = false;
        this.errorMsg = err.message || 'Failed to update profile. Please try again.';
        this.toastService.error(this.errorMsg, 'Profile Update Failed');
      }
    });
  }

  cancelBooking(booking: IBooking): void {
    this.cancellingBookingId = booking.bookingId;
    this.bookingService.cancelBooking(booking.bookingId).subscribe({
      next: (updated) => {
        this.cancellingBookingId = null;
        booking.status = updated.status;
        this.toastService.success(
          `Booking ${booking.bookingReference} has been cancelled.`,
          'Booking Cancelled'
        );
      },
      error: (err: Error) => {
        this.cancellingBookingId = null;
        this.errorMsg = err.message || 'Unable to cancel booking.';
        this.toastService.error(this.errorMsg, 'Cancellation Failed');
      }
    });
  }

  goToLogin(): void {
    this.router.navigate(['/login']);
  }

  private loadLatestProfile(id: number): void {
    this.isLoading = true;
    this.customerService.getCustomerById(id).subscribe({
      next: (profile) => {
        this.populateFromCustomer(profile);
        this.authService.updateStoredProfile(profile);
        this.isLoading = false;
      },
      error: (err: Error) => {
        this.isLoading = false;
        this.errorMsg = err.message || '';
      }
    });
  }

  private loadMyBookings(): void {
    this.isLoadingBookings = true;
    this.bookingService.getMyBookings().subscribe({
      next: (list) => {
        this.bookings = list || [];
        this.isLoadingBookings = false;
      },
      error: () => {
        this.bookings = [];
        this.isLoadingBookings = false;
      }
    });
  }

  private populateFromCustomer(obj: Partial<ICustomer>): void {
    this.customerId = Number(obj.customerId) || this.customerId;
    this.firstName = obj.firstName || '';
    this.lastName = obj.lastName || '';
    this.email = obj.email || obj.emailId || '';
    this.gender = obj.gender || '';
    this.contactno = obj.phoneNumber || (obj.contactno ? String(obj.contactno) : '');
    this.address = obj.address || obj.cusaddress || '';

    const rawDob = obj.dob || obj.dateOfBirth || '';
    if (rawDob) {
      const parsed = new Date(rawDob);
      this.dob = !isNaN(parsed.getTime())
        ? (this.datepipe.transform(parsed, 'yyyy-MM-dd') || rawDob)
        : rawDob;
    }
  }
}
