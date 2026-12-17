import { Component, HostListener, OnInit } from '@angular/core';
import { BookingService } from '../travelaway-services/booking-service/booking.service';
import { ItineraryPrintService } from '../travelaway-services/itinerary-print-service/itinerary-print.service';
import { ToastService } from '../travelaway-services/toast-service/toast.service';
import { IBooking } from '../travelaway-interfaces/customer-interface/booking';

type BookingTab = 'upcoming' | 'past' | 'cancelled';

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
  cancellingId: number | null = null;
  bookingToCancel: IBooking | null = null;

  readonly skeletonItems = [1, 2];

  constructor(
    private bookingService: BookingService,
    private itineraryPrintService: ItineraryPrintService,
    private toastService: ToastService
  ) { }

  ngOnInit(): void {
    this.loadBookings();
  }

  @HostListener('document:keydown.escape')
  onEscapeKey(): void {
    if (this.bookingToCancel && this.cancellingId === null) {
      this.closeCancelModal();
    }
  }

  get upcomingBookings(): IBooking[] {
    return this.bookings.filter(b => this.isUpcoming(b));
  }

  get cancelledBookings(): IBooking[] {
    return this.bookings.filter(b => this.isCancelled(b));
  }

  get pastBookings(): IBooking[] {
    return this.bookings.filter(b => !this.isCancelled(b) && !this.isUpcoming(b));
  }

  get displayedBookings(): IBooking[] {
    if (this.activeTab === 'upcoming') {
      return this.upcomingBookings;
    }
    if (this.activeTab === 'past') {
      return this.pastBookings;
    }
    return this.cancelledBookings;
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
        this.toastService.error(this.errorMsg, 'Bookings Unavailable');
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

  openCancelModal(booking: IBooking): void {
    this.bookingToCancel = booking;
  }

  closeCancelModal(): void {
    if (this.cancellingId !== null) {
      return;
    }
    this.bookingToCancel = null;
  }

  confirmCancelBooking(): void {
    if (!this.bookingToCancel) {
      return;
    }

    const target = this.bookingToCancel;
    this.errorMsg = '';
    this.cancellingId = target.bookingId;

    this.bookingService.cancelBooking(target.bookingId).subscribe({
      next: (updated) => {
        this.cancellingId = null;
        target.status = updated.status || 'Cancelled';
        this.bookingToCancel = null;
        this.toastService.success(
          `Booking ${target.bookingReference} was cancelled and moved to Cancelled.`,
          'Booking Cancelled'
        );
      },
      error: (err: Error) => {
        this.cancellingId = null;
        this.errorMsg = err.message || 'Unable to cancel this booking.';
        this.toastService.error(this.errorMsg, 'Cancellation Failed');
      }
    });
  }

  printItinerary(booking: IBooking): void {
    this.itineraryPrintService.printItinerary(booking);
  }

  getBookingTitle(booking: IBooking): string {
    return booking.itemName || booking.packageName || booking.hotelName || booking.vehicleName || `Item #${booking.itemId}`;
  }

  private isCancelled(booking: IBooking): boolean {
    return (booking.status || '').toLowerCase() === 'cancelled';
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
