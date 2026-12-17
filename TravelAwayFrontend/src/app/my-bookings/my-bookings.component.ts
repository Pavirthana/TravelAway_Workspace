import { Component, OnInit } from '@angular/core';
import { BookingService } from '../travelaway-services/booking-service/booking.service';
import { IBooking } from '../travelaway-interfaces/customer-interface/booking';

type BookingTab = 'upcoming' | 'past' | 'all';

@Component({
  selector: 'app-my-bookings',
  standalone: false,
  templateUrl: './my-bookings.component.html',
  styleUrls: ['./my-bookings.component.css']
})
export class MyBookingsComponent implements OnInit {
  activeTab: BookingTab = 'upcoming';
  bookings: IBooking[] = [];
  selectedItemType: string = '';

  isLoading: boolean = false;
  errorMsg: string = '';
  successMsg: string = '';
  cancellingId: number | null = null;

  readonly skeletonItems = [1, 2];

  constructor(private bookingService: BookingService) { }

  ngOnInit(): void {
    this.loadBookings();
  }

  get upcomingBookings(): IBooking[] {
    return this.bookings.filter(b => this.isUpcoming(b));
  }

  get pastBookings(): IBooking[] {
    return this.bookings.filter(b => !this.isUpcoming(b));
  }

  get displayedBookings(): IBooking[] {
    if (this.activeTab === 'upcoming') {
      return this.upcomingBookings;
    }
    if (this.activeTab === 'past') {
      return this.pastBookings;
    }
    return this.bookings;
  }

  setTab(tab: BookingTab): void {
    this.activeTab = tab;
  }

  loadBookings(): void {
    this.isLoading = true;
    this.errorMsg = '';

    this.bookingService.getMyBookings(undefined, this.selectedItemType).subscribe({
      next: (list) => {
        this.bookings = list || [];
        this.isLoading = false;
      },
      error: (err: Error) => {
        this.bookings = [];
        this.errorMsg = err.message || 'Unable to load your bookings right now.';
        this.isLoading = false;
      }
    });
  }

  resetFilters(): void {
    this.selectedItemType = '';
    this.activeTab = 'upcoming';
    this.loadBookings();
  }

  canCancel(booking: IBooking): boolean {
    const status = (booking.status || '').toLowerCase();
    return (status === 'confirmed' || status === 'pending') && this.isUpcoming(booking);
  }

  cancelBooking(booking: IBooking): void {
    if (!confirm(`Cancel booking ${booking.bookingReference}?`)) {
      return;
    }

    this.errorMsg = '';
    this.successMsg = '';
    this.cancellingId = booking.bookingId;

    this.bookingService.cancelBooking(booking.bookingId).subscribe({
      next: (updated) => {
        this.cancellingId = null;
        booking.status = updated.status;
        this.successMsg = `Booking ${booking.bookingReference} has been cancelled and moved to Past / Cancelled.`;
      },
      error: (err: Error) => {
        this.cancellingId = null;
        this.errorMsg = err.message || 'Unable to cancel this booking.';
      }
    });
  }

  private isUpcoming(booking: IBooking): boolean {
    const status = (booking.status || '').toLowerCase();
    if (status === 'cancelled' || status === 'completed') {
      return false;
    }
    const endMs = Date.parse(booking.endDate);
    if (isNaN(endMs)) {
      return true;
    }
    const todayStart = new Date();
    todayStart.setHours(0, 0, 0, 0);
    return endMs >= todayStart.getTime();
  }
}
