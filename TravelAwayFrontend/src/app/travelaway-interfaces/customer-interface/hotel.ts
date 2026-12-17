import { IPaginationQuery } from './common';

export interface IHotel {
  hotelId: number;
  hotelName: string;
  city: string;
  country?: string;
  address?: string;
  description?: string;
  rating: number;
  price: number;
  pricePerNight?: number;
  currency?: string;
  amenities?: string;
  contactNumber?: string;
  imageUrl?: string;
  maxGuestsPerRoom?: number;
  availableRooms?: number;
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
  price: number;
  pricePerNight?: number;
  currency?: string;
  amenities?: string;
  contactNumber?: string;
  imageUrl?: string;
  maxGuestsPerRoom?: number;
  availableRooms?: number;
  isAvailable?: boolean;
}

export interface IHotelFilter extends IPaginationQuery {
  search?: string;
  searchTerm?: string;
  city?: string;
  country?: string;
  minRating?: number;
  minPrice?: number;
  maxPrice?: number;
  guests?: number;
  rooms?: number;
  checkInDate?: string;
  checkOutDate?: string;
  amenity?: string;
  onlyAvailable?: boolean;
}
