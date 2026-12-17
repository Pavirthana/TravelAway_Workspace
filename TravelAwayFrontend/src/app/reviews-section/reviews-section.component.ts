import { Component, EventEmitter, Input, OnChanges, Output, SimpleChanges } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../travelaway-services/auth-service/auth.service';
import { ReviewService } from '../travelaway-services/review-service/review.service';
import { ToastService } from '../travelaway-services/toast-service/toast.service';
import {
  IReview,
  IReviewSummary,
  ReviewItemType
} from '../travelaway-interfaces/customer-interface/review';

@Component({
  selector: 'app-reviews-section',
  standalone: false,
  templateUrl: './reviews-section.component.html',
  styleUrls: ['./reviews-section.component.css']
})
export class ReviewsSectionComponent implements OnChanges {
  @Input() itemType: ReviewItemType = 'Package';
  @Input() itemId: number = 0;
  @Input() itemName: string = '';
  @Output() ratingUpdated = new EventEmitter<{ averageRating: number; reviewCount: number }>();

  summary: IReviewSummary | null = null;
  reviews: IReview[] = [];
  isLoading: boolean = false;
  errorMsg: string = '';

  // Review submission state
  selectedRating: number = 5;
  hoverRating: number = 0;
  comment: string = '';
  isSubmitting: boolean = false;
  submitError: string = '';

  readonly starScale = [1, 2, 3, 4, 5];

  constructor(
    private authService: AuthService,
    private reviewService: ReviewService,
    private toastService: ToastService,
    private router: Router
  ) { }

  ngOnChanges(changes: SimpleChanges): void {
    if ((changes['itemId'] || changes['itemType']) && this.itemId > 0) {
      this.loadReviews();
    }
  }

  get isLoggedInCustomer(): boolean {
    return this.authService.isCustomer() && !!this.authService.getCustomerId();
  }

  get averageRating(): number {
    return this.summary?.averageRating ?? 0;
  }

  get reviewCount(): number {
    return this.summary?.reviewCount ?? 0;
  }

  loadReviews(): void {
    if (!this.itemId || this.itemId <= 0) {
      return;
    }

    this.isLoading = true;
    this.errorMsg = '';

    this.reviewService.getItemReviews(this.itemType, this.itemId).subscribe({
      next: (data) => {
        this.summary = data;
        this.reviews = data.reviews || [];
        this.isLoading = false;
        if (data.reviewCount > 0) {
          this.ratingUpdated.emit({
            averageRating: data.averageRating,
            reviewCount: data.reviewCount
          });
        }
      },
      error: (err: Error) => {
        this.summary = null;
        this.reviews = [];
        this.errorMsg = err.message || 'Unable to load reviews right now.';
        this.isLoading = false;
      }
    });
  }

  setRating(star: number): void {
    this.selectedRating = star;
    this.submitError = '';
  }

  submitReview(): void {
    this.submitError = '';
    const trimmed = this.comment.trim();
    if (trimmed.length < 3) {
      this.submitError = 'Please write at least 3 characters sharing your experience.';
      return;
    }

    this.isSubmitting = true;
    this.reviewService.submitReview({
      itemType: this.itemType,
      itemId: this.itemId,
      rating: this.selectedRating,
      comment: trimmed
    }).subscribe({
      next: () => {
        this.isSubmitting = false;
        this.comment = '';
        this.selectedRating = 5;
        this.toastService.success(
          `Thank you! Your review for ${this.itemName || this.itemType} is now live.`,
          'Review Published'
        );
        this.loadReviews();
      },
      error: (err: Error) => {
        this.isSubmitting = false;
        this.submitError = err.message || 'Unable to publish your review right now.';
        this.toastService.error(this.submitError, 'Review Failed');
      }
    });
  }

  goToLogin(): void {
    this.router.navigate(['/login'], { queryParams: { returnUrl: this.router.url } });
  }
}
