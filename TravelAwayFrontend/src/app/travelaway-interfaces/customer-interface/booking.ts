import { IPaginationQuery } from './common';

export type BookingItemType = 'Hotel' | 'Package' | 'Vehicle';

export interface IBooking {
  id: number;
  bookingId: number;
  bookingReference: string;
  customerId: number;
  customerName?: string;
  itemType: BookingItemType | string;
  bookingType?: string;
  itemId: number;
  itemName?: string;
  packageId?: number;
  packageName?: string;
  hotelId?: number;
  hotelName?: string;
  vehicleId?: number;
  vehicleName?: string;
  startDate: string;
  endDate: string;
  adults: number;
  children: number;
  guestCount: number;
  roomsCount?: number;
  unitPrice: number;
  serviceFee: number;
  taxAmount: number;
  discountAmount: number;
  totalPrice: number;
  currency: string;
  status: string;
  specialRequests?: string;
  createdAt: string;
  updatedAt?: string;
}

/**
 * Client payload for booking creation. Pricing is always computed server-side.
 */
export interface ICreateBookingRequest {
  customerId?: number;
  itemType: BookingItemType;
  itemId: number;
  packageId?: number;
  hotelId?: number;
  vehicleId?: number;
  startDate: string;
  endDate: string;
  guestCount?: number;
  adults?: number;
  children?: number;
  roomsCount?: number;
  specialRequests?: string;
}

export interface IBookingFilter extends IPaginationQuery {
  customerId?: number;
  itemType?: string;
  bookingType?: string;
  status?: string;
  bookingReference?: string;
  fromDate?: string;
  toDate?: string;
  minTotalPrice?: number;
  maxTotalPrice?: number;
}

export interface IContact {
  contactId: number;
  name: string;
  email: string;
  phoneNumber?: string;
  subject: string;
  message: string;
  status: string;
  submittedAt: string;
  resolvedAt?: string;
}

export interface ICreateContactRequest {
  name: string;
  email: string;
  phoneNumber?: string;
  subject: string;
  message: string;
}
