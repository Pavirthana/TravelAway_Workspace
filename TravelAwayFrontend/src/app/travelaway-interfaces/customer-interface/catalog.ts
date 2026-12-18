import { IPaginationQuery } from './common';
import { IHotel } from './hotel';
import { IPackages } from './packages';
import { IVehicle } from './vehicle';

export type CatalogVertical = 'all' | 'package' | 'stay' | 'transport';

export const STAY_PROPERTY_TYPES: readonly string[] = [
  'Hotel',
  'Resort',
  'Homestay',
  'Villa',
  'Apartment',
  'Hostel',
  'Boutique Guesthouse',
  'Eco-Lodge',
  'Glamping',
  'Cabin',
  'Capsule Hotel'
];

export const TRANSPORT_VEHICLE_TYPES: readonly string[] = [
  'Plane',
  'Train',
  'Intercity Bus',
  'Ferry / Boat',
  'Private Car / SUV',
  'Van / Minivan',
  'Taxi / Airport Transfer',
  'Motorbike / Scooter',
  'E-Bike',
  'Bicycle / Cycle'
];

export const PACKAGE_TAGS: readonly string[] = [
  'honeymoon',
  'family',
  'friends',
  'solo',
  'photography',
  'budget',
  'luxury',
  'adventure',
  'relaxation'
];

export interface IUnifiedCatalogItem {
  id: number;
  vertical: 'package' | 'stay' | 'transport';
  title: string;
  subtitle?: string;
  description?: string;
  city: string;
  country?: string;
  type: string;
  tier?: string;
  price: number;
  currency: string;
  pricingUnit: string;
  rating: number;
  reviewScore?: number;
  imageUrl?: string;
  tags: string[];
  highlights?: string;
  availableCount: number;
  maxCapacity: number;
  isFeatured: boolean;
  isAvailable: boolean;

  numberOfDays?: number;
  numberOfNights?: number;
  accommodation?: string;
  itineraryLegs?: string[];

  freeCancellation?: boolean;
  payAtProperty?: boolean;
  breakfastIncluded?: boolean;
  hasWifi?: boolean;
  hasPool?: boolean;
  beachAccess?: boolean;
  familyRooms?: boolean;
  petFriendly?: boolean;
  checkInTime?: string;
  checkOutTime?: string;
  roomOptions?: string;

  origin?: string;
  destination?: string;
  durationMinutes?: number;
  stops?: number;
  baggageAllowance?: string;
  seatClass?: string;
  fuelType?: string;
  transmission?: string;
  driverIncluded?: boolean;
  gearIncluded?: boolean;
  instantConfirmation?: boolean;
  ratePerHour?: number;
  ratePerKm?: number;
}

export interface IUnifiedCatalogFilter extends IPaginationQuery {
  vertical?: CatalogVertical;
  q?: string;
  city?: string;
  country?: string;
  type?: string;
  tag?: string;
  tier?: string;
  minPrice?: number;
  maxPrice?: number;
  guests?: number;
  rooms?: number;
  minRating?: number;
  startDate?: string;
  endDate?: string;
  sort?: string;
  freeCancellation?: boolean;
  payAtProperty?: boolean;
  breakfastIncluded?: boolean;
  hasWifi?: boolean;
  hasPool?: boolean;
  beachAccess?: boolean;
  familyRooms?: boolean;
  petFriendly?: boolean;
  origin?: string;
  destination?: string;
  maxStops?: number;
  gearIncluded?: boolean;
  instantConfirmation?: boolean;
}

export interface IFacetCount {
  value: string;
  count: number;
}

export interface ICatalogFacets {
  totalItems: number;
  verticals: IFacetCount[];
  cities: IFacetCount[];
  countries: IFacetCount[];
  propertyTypes: IFacetCount[];
  vehicleTypes: IFacetCount[];
  packageTags: IFacetCount[];
  packageTiers: IFacetCount[];
  priceRange: { min: number; max: number };
}

export interface IFallbackCatalogPayload {
  version: string;
  packages: IPackages[];
  stays: IHotel[];
  transport: IVehicle[];
}
