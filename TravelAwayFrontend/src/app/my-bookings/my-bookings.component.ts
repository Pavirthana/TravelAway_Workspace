import { Component, HostListener, OnInit } from '@angular/core';
import { finalize } from 'rxjs/operators';
import { BookingService } from '../travelaway-services/booking-service/booking.service';
import { ItineraryPrintService } from '../travelaway-services/itinerary-print-service/itinerary-print.service';
import { OfflineItineraryService } from '../travelaway-services/offline-itinerary-service/offline-itinerary.service';
import { ReviewService } from '../travelaway-services/review-service/review.service';
import { ToastService } from '../travelaway-services/toast-service/toast.service';
import { IBooking } from '../travelaway-interfaces/customer-interface/booking';
import { ReviewItemType } from '../travelaway-interfaces/customer-interface/review';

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

  // Completed trip review modal state
  bookingToReview: IBooking | null = null;
  reviewRating: number = 5;
  reviewHoverRating: number = 0;
  reviewComment: string = '';
  isSubmittingReview: boolean = false;
  reviewError: string = '';
  reviewedBookingIds = new Set<number>();

  readonly starScale = [1, 2, 3, 4, 5];
  readonly skeletonItems = [1, 2];

  constructor(
    private bookingService: BookingService,
    private itineraryPrintService: ItineraryPrintService,
    private offlineItineraryService: OfflineItineraryService,
    private reviewService: ReviewService,
    private toastService: ToastService
  ) { }

  ngOnInit(): void {
    this.loadBookings();
  }

  @HostListener('document:keydown.escape')
  onEscapeKey(): void {
    if (this.bookingToCancel && this.cancellingId === null) {
      this.closeCancelModal();
    } else if (this.bookingToReview && !this.isSubmittingReview) {
      this.closeReviewModal();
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

    this.bookingService.getMyBookings(undefined, this.selectedItemType)
      .pipe(finalize(() => (this.isLoading = false)))
      .subscribe({
        next: (list) => {
          this.bookings = list || [];
          this.offlineItineraryService.syncBookings(this.bookings);
        },
        error: (err: Error) => {
          this.bookings = [];
          this.errorMsg = err.message || 'Unable to load your bookings right now.';
          this.toastService.error(this.errorMsg, 'Bookings Unavailable');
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

  canReview(booking: IBooking): boolean {
    if (this.isCancelled(booking)) {
      return false;
    }
    const status = (booking.status || '').toLowerCase();
    return status === 'completed' || !this.isUpcoming(booking);
  }

  hasReviewed(booking: IBooking): boolean {
    return this.reviewedBookingIds.has(booking.bookingId);
  }

  openReviewModal(booking: IBooking): void {
    this.bookingToReview = booking;
    this.reviewRating = 5;
    this.reviewHoverRating = 0;
    this.reviewComment = '';
    this.reviewError = '';
  }

  closeReviewModal(): void {
    if (this.isSubmittingReview) {
      return;
    }
    this.bookingToReview = null;
    this.reviewError = '';
  }

  submitBookingReview(): void {
    if (!this.bookingToReview || this.isSubmittingReview) {
      return;
    }

    const trimmed = this.reviewComment.trim();
    if (!trimmed) {
      this.reviewError = 'Please write a short comment about your experience.';
      return;
    }

    const itemType = this.resolveReviewItemType(this.bookingToReview);
    const itemId = this.resolveItemId(this.bookingToReview);
    if (!itemType || !itemId) {
      this.reviewError = 'Unable to determine the booked item to review.';
      return;
    }

    const target = this.bookingToReview;
    this.isSubmittingReview = true;
    this.reviewError = '';

    this.reviewService.submitReview({
      itemType,
      itemId,
      rating: this.reviewRating,
      comment: trimmed
    }).subscribe({
      next: () => {
        this.isSubmittingReview = false;
        this.reviewedBookingIds.add(target.bookingId);
        this.bookingToReview = null;
        this.toastService.success(
          `Thank you for reviewing ${this.getBookingTitle(target)}!`,
          'Review Submitted'
        );
      },
      error: (err: Error) => {
        this.isSubmittingReview = false;
        this.reviewError = err.message || 'Unable to submit your review right now.';
        this.toastService.error(this.reviewError, 'Review Failed');
      }
    });
  }

  getBookingTitle(booking: IBooking): string {
    return booking.itemName || booking.packageName || booking.hotelName || booking.vehicleName || `Item #${booking.itemId}`;
  }

  private resolveReviewItemType(booking: IBooking): ReviewItemType | null {
    const raw = (booking.itemType || booking.bookingType || '').trim().toLowerCase();
    if (raw === 'hotel') {
      return 'Hotel';
    }
    if (raw === 'package') {
      return 'Package';
    }
    if (raw === 'vehicle') {
      return 'Vehicle';
    }
    return null;
  }

  private resolveItemId(booking: IBooking): number {
    return booking.itemId || booking.packageId || booking.hotelId || booking.vehicleId || 0;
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
