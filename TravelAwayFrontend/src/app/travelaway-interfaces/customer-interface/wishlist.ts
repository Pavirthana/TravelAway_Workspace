import { ReviewItemType } from './review';

export interface IWishlistItem {
  id: number;
  customerId: number;
  itemType: ReviewItemType;
  itemId: number;
  itemName: string;
  location?: string;
  price: number;
  priceLabel: string;
  rating: number;
  badge?: string;
  imageUrl?: string;
  createdAt: string;
}

export interface IToggleWishlistRequest {
  itemType: ReviewItemType;
  itemId: number;
}

export interface IWishlistToggleResponse {
  saved: boolean;
  item?: IWishlistItem | null;
  removedItemId?: number | null;
}
