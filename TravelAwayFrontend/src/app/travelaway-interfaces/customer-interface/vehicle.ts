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
  origin?: string;
  destination?: string;
  durationMinutes?: number;
  stops?: number;
  baggageAllowance?: string;
  seatClass?: string;
  pricingUnit?: string;
  gearIncluded?: boolean;
  instantConfirmation?: boolean;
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
  origin?: string;
  destination?: string;
  durationMinutes?: number;
  stops?: number;
  baggageAllowance?: string;
  seatClass?: string;
  pricingUnit?: string;
  gearIncluded?: boolean;
  instantConfirmation?: boolean;
  imageUrl?: string;
  isAvailable?: boolean;
}

export interface IVehicleFilter extends IPaginationQuery {
  search?: string;
  searchTerm?: string;
  vehicleType?: string;
  city?: string;
  origin?: string;
  destination?: string;
  pricingUnit?: string;
  maxStops?: number;
  minSeats?: number;
  minPrice?: number;
  maxPrice?: number;
  maxRatePerHour?: number;
  maxRatePerKm?: number;
  maxPricePerDay?: number;
  minRating?: number;
  driverIncluded?: boolean;
  gearIncluded?: boolean;
  instantConfirmation?: boolean;
  fuelType?: string;
  transmission?: string;
  pickupDate?: string;
  returnDate?: string;
  onlyAvailable?: boolean;
}
