import { IPaginationQuery } from './common';

export interface IPackages {
  packageId: number;
  packageName: string;
  imageSrc?: string;
  imageUrl?: string;
  categoryId: number;
  descriptions: string;
  placesToVisit: string;
  destination?: string;
  city?: string;
  country?: string;
  numberOfDays: number;
  numberOfNights: number;
  price: number;
  pricePerPerson?: number;
  currency?: string;
  packageType: string;
  accommodation: string;
  availableFrom?: string;
  availableTo?: string;
  minGuests?: number;
  maxGuests?: number;
  availableSeats?: number;
  rating?: number;
  tags?: string;
  tier?: string;
  itineraryLegs?: string;
  isFeatured?: boolean;
  isAvailable?: boolean;
  isActive?: boolean;
}

export interface ICreatePackageRequest {
  packageName: string;
  imageSrc?: string;
  imageUrl?: string;
  categoryId?: number;
  descriptions: string;
  placesToVisit: string;
  destination?: string;
  city?: string;
  country?: string;
  numberOfDays: number;
  numberOfNights: number;
  price: number;
  pricePerPerson?: number;
  currency?: string;
  packageType: string;
  accommodation?: string;
  availableFrom?: string;
  availableTo?: string;
  minGuests?: number;
  maxGuests?: number;
  availableSeats?: number;
  rating?: number;
  tags?: string;
  tier?: string;
  itineraryLegs?: string;
  isFeatured?: boolean;
  isAvailable?: boolean;
}

export interface IPackageFilter extends IPaginationQuery {
  search?: string;
  searchTerm?: string;
  packageType?: string;
  city?: string;
  country?: string;
  destination?: string;
  tag?: string;
  tier?: string;
  categoryId?: number;
  minPrice?: number;
  maxPrice?: number;
  minDays?: number;
  maxDays?: number;
  guests?: number;
  travelStartDate?: string;
  travelEndDate?: string;
  minRating?: number;
  featuredOnly?: boolean;
  activeOnly?: boolean;
}
