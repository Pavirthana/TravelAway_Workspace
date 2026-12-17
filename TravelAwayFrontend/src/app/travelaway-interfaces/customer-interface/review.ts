export type ReviewItemType = 'Hotel' | 'Package' | 'Vehicle';

export interface IReview {
  id: number;
  customerId: number;
  customerName: string;
  itemType: ReviewItemType;
  itemId: number;
  rating: number;
  comment: string;
  createdAt: string;
}

export interface IReviewSummary {
  itemType: ReviewItemType;
  itemId: number;
  averageRating: number;
  reviewCount: number;
  reviews: IReview[];
}

export interface ICreateReviewRequest {
  itemType: ReviewItemType;
  itemId: number;
  rating: number;
  comment: string;
}
