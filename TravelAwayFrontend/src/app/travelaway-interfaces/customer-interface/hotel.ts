import { IPaginationQuery } from './common';

export interface IHotel {
  hotelId: number;
  hotelName: string;
  city: string;
  country?: string;
  address?: string;
  description?: string;
  rating: number;
  guestReviewScore?: number;
  price: number;
  pricePerNight?: number;
  currency?: string;
  amenities?: string;
  contactNumber?: string;
  imageUrl?: string;
  maxGuestsPerRoom?: number;
  availableRooms?: number;
  propertyType?: string;
  freeCancellation?: boolean;
  payAtProperty?: boolean;
  breakfastIncluded?: boolean;
  hasWifi?: boolean;
  hasPool?: boolean;
  beachAccess?: boolean;
  familyRooms?: boolean;
  petFriendly?: boolean;
  roomOptions?: string;
  checkInTime?: string;
  checkOutTime?: string;
  isAvailable?: boolean;
}

export interface ICreateHotelRequest {
  hotelName: string;
  city: string;
  country?: string;
  address?: string;
  description?: string;
  rating: number;
  guestReviewScore?: number;
  price: number;
  pricePerNight?: number;
  currency?: string;
  amenities?: string;
  contactNumber?: string;
  imageUrl?: string;
  maxGuestsPerRoom?: number;
  availableRooms?: number;
  propertyType?: string;
  freeCancellation?: boolean;
  payAtProperty?: boolean;
  breakfastIncluded?: boolean;
  hasWifi?: boolean;
  hasPool?: boolean;
  beachAccess?: boolean;
  familyRooms?: boolean;
  petFriendly?: boolean;
  roomOptions?: string;
  isAvailable?: boolean;
}

export interface IHotelFilter extends IPaginationQuery {
  search?: string;
  searchTerm?: string;
  city?: string;
  country?: string;
  propertyType?: string;
  minRating?: number;
  minReviewScore?: number;
  minPrice?: number;
  maxPrice?: number;
  guests?: number;
  rooms?: number;
  checkInDate?: string;
  checkOutDate?: string;
  amenity?: string;
  freeCancellation?: boolean;
  payAtProperty?: boolean;
  breakfastIncluded?: boolean;
  hasWifi?: boolean;
  hasPool?: boolean;
  beachAccess?: boolean;
  familyRooms?: boolean;
  petFriendly?: boolean;
  onlyAvailable?: boolean;
}
