import { IPaginationQuery } from './common';

export interface IVehicle {
  vehicleId: number;
  vehicleName: string;
  vehicleType: string;
  ratePerHour: number;
  ratePerKm: number;
  pricePerDay?: number;
  currency?: string;
  seatingCapacity?: number;
  availableSeats?: number;
  rating?: number;
  city?: string;
  fuelType?: string;
  transmission?: string;
  driverIncluded?: boolean;
  imageUrl?: string;
  isAvailable?: boolean;
}

export interface ICreateVehicleRequest {
  vehicleName: string;
  vehicleType: string;
  ratePerHour: number;
  ratePerKm: number;
  pricePerDay?: number;
  currency?: string;
  seatingCapacity?: number;
  availableSeats?: number;
  rating?: number;
  city?: string;
  fuelType?: string;
  transmission?: string;
  driverIncluded?: boolean;
  imageUrl?: string;
  isAvailable?: boolean;
}

export interface IVehicleFilter extends IPaginationQuery {
  search?: string;
  searchTerm?: string;
  vehicleType?: string;
  city?: string;
  minSeats?: number;
  minPrice?: number;
  maxPrice?: number;
  maxRatePerHour?: number;
  maxRatePerKm?: number;
  maxPricePerDay?: number;
  minRating?: number;
  driverIncluded?: boolean;
  fuelType?: string;
  transmission?: string;
  pickupDate?: string;
  returnDate?: string;
  onlyAvailable?: boolean;
}
