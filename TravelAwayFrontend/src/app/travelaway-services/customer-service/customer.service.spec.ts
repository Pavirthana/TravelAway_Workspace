import { TestBed } from '@angular/core/testing';
import { HttpErrorResponse, provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { API_BASE_URL } from '../../core/api.config';
import { IBooking, IContact } from '../../travelaway-interfaces/customer-interface/booking';
import { IPagedResult } from '../../travelaway-interfaces/customer-interface/common';
import { ICustomer } from '../../travelaway-interfaces/customer-interface/customer';
import { IHotel } from '../../travelaway-interfaces/customer-interface/hotel';
import { IPackages } from '../../travelaway-interfaces/customer-interface/packages';
import { IVehicle } from '../../travelaway-interfaces/customer-interface/vehicle';
import { CustomerService, extractHttpErrorMessage } from './customer.service';

describe('CustomerService', () => {
  let service: CustomerService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });

    service = TestBed.inject(CustomerService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
    vi.restoreAllMocks();
  });

  it('searchPackages builds query params cleanly and omits empty/undefined values', () => {
    const mockResult: IPagedResult<IPackages> = {
      items: [
        {
          packageId: 1,
          packageName: 'Goa Retreat',
          categoryId: 1,
          descriptions: 'Beach stay',
          placesToVisit: 'Baga',
          destination: 'Goa',
          city: 'Panaji',
          numberOfDays: 4,
          numberOfNights: 3,
          price: 12000,
          currency: 'INR',
          packageType: 'Domestic',
          accommodation: 'Available',
          minGuests: 1,
          maxGuests: 6,
          availableSeats: 10,
          rating: 4.7,
          isFeatured: true,
          isAvailable: true,
          isActive: true
        }
      ],
      totalCount: 1,
      page: 1,
      pageSize: 10,
      totalPages: 1
    };

    let response: IPagedResult<IPackages> | undefined;
    service.searchPackages({
      search: 'Goa',
      city: '',
      minPrice: 5000,
      maxPrice: 20000,
      sortBy: 'price_asc',
      page: 1,
      pageSize: 10,
      guests: undefined
    }).subscribe(res => {
      response = res;
    });

    const req = httpMock.expectOne(r => r.url === `${API_BASE_URL}/packages`);
    expect(req.request.method).toBe('GET');
    expect(req.request.params.get('search')).toBe('Goa');
    expect(req.request.params.has('city')).toBe(false);
    expect(req.request.params.has('guests')).toBe(false);
    expect(req.request.params.get('minPrice')).toBe('5000');
    expect(req.request.params.get('maxPrice')).toBe('20000');
    expect(req.request.params.get('sortBy')).toBe('price_asc');
    expect(req.request.params.get('page')).toBe('1');
    expect(req.request.params.get('pageSize')).toBe('10');

    req.flush(mockResult);
    expect(response).toEqual(mockResult);
  });

  it('searchHotels and searchVehicles pass filter params and return paged results', () => {
    const mockHotels: IPagedResult<IHotel> = {
      items: [{
        hotelId: 10,
        hotelName: 'Seaside Resort',
        city: 'Goa',
        rating: 5,
        price: 4500,
        currency: 'INR',
        maxGuestsPerRoom: 2,
        availableRooms: 4,
        isAvailable: true
      }],
      totalCount: 1,
      page: 1,
      pageSize: 12,
      totalPages: 1
    };

    const mockVehicles: IPagedResult<IVehicle> = {
      items: [{
        vehicleId: 20,
        vehicleName: 'Innova Crysta',
        vehicleType: 'SUV',
        ratePerHour: 450,
        ratePerKm: 18,
        pricePerDay: 3200,
        currency: 'INR',
        seatingCapacity: 7,
        rating: 4.8,
        driverIncluded: true,
        isAvailable: true
      }],
      totalCount: 1,
      page: 1,
      pageSize: 12,
      totalPages: 1
    };

    let hotelsRes: IPagedResult<IHotel> | undefined;
    service.searchHotels({ city: 'Goa', minRating: 4, maxPrice: 6000, sortBy: 'rating_desc' }).subscribe(r => {
      hotelsRes = r;
    });

    const hotelReq = httpMock.expectOne(r => r.url === `${API_BASE_URL}/hotels`);
    expect(hotelReq.request.params.get('city')).toBe('Goa');
    expect(hotelReq.request.params.get('minRating')).toBe('4');
    expect(hotelReq.request.params.get('maxPrice')).toBe('6000');
    expect(hotelReq.request.params.get('sortBy')).toBe('rating_desc');
    hotelReq.flush(mockHotels);
    expect(hotelsRes).toEqual(mockHotels);

    let vehiclesRes: IPagedResult<IVehicle> | undefined;
    service.searchVehicles({ city: 'Goa', minSeats: 6, sortBy: 'price_asc' }).subscribe(r => {
      vehiclesRes = r;
    });

    const vehicleReq = httpMock.expectOne(r => r.url === `${API_BASE_URL}/vehicles`);
    expect(vehicleReq.request.params.get('city')).toBe('Goa');
    expect(vehicleReq.request.params.get('minSeats')).toBe('6');
    expect(vehicleReq.request.params.get('sortBy')).toBe('price_asc');
    vehicleReq.flush(mockVehicles);
    expect(vehiclesRes).toEqual(mockVehicles);
  });

  it('fetches package, hotel, and vehicle detail records by ID', () => {
    service.GetPackageById(5).subscribe();
    service.getHotelById(8).subscribe();
    service.getVehicleById(12).subscribe();

    httpMock.expectOne(`${API_BASE_URL}/packages/5`).flush({ packageId: 5 });
    httpMock.expectOne(`${API_BASE_URL}/hotels/8`).flush({ hotelId: 8 });
    httpMock.expectOne(`${API_BASE_URL}/vehicles/12`).flush({ vehicleId: 12 });
  });

  it('handles booking creation, listing with filters, reference lookup, and cancellation', () => {
    const mockBooking: IBooking = {
      id: 101,
      bookingId: 101,
      bookingReference: 'TRV-20261217-ABC123',
      customerId: 1,
      itemType: 'Hotel',
      itemId: 10,
      hotelId: 10,
      startDate: '2027-05-01',
      endDate: '2027-05-04',
      adults: 2,
      children: 0,
      guestCount: 2,
      roomsCount: 1,
      unitPrice: 13500,
      serviceFee: 675,
      taxAmount: 1701,
      discountAmount: 0,
      totalPrice: 15876,
      currency: 'INR',
      status: 'Confirmed',
      createdAt: '2026-12-17T00:00:00Z'
    };

    let created: IBooking | undefined;
    service.createBooking({
      itemType: 'Hotel',
      itemId: 10,
      startDate: '2027-05-01',
      endDate: '2027-05-04',
      adults: 2,
      guestCount: 2,
      roomsCount: 1
    }).subscribe(res => {
      created = res;
    });

    const postReq = httpMock.expectOne(`${API_BASE_URL}/bookings`);
    expect(postReq.request.method).toBe('POST');
    postReq.flush(mockBooking);
    expect(created).toEqual(mockBooking);

    service.getMyBookings('Confirmed', 'Hotel').subscribe();
    const listReq = httpMock.expectOne(r => r.url === `${API_BASE_URL}/bookings/me`);
    expect(listReq.request.params.get('status')).toBe('Confirmed');
    expect(listReq.request.params.get('itemType')).toBe('Hotel');
    listReq.flush([mockBooking]);

    service.getBookingByReference('TRV-2026/01').subscribe();
    const refReq = httpMock.expectOne(`${API_BASE_URL}/bookings/reference/TRV-2026%2F01`);
    expect(refReq.request.method).toBe('GET');
    refReq.flush(mockBooking);

    let cancelled: IBooking | undefined;
    service.cancelBooking(101).subscribe(res => {
      cancelled = res;
    });
    const cancelReq = httpMock.expectOne(`${API_BASE_URL}/bookings/101/cancel`);
    expect(cancelReq.request.method).toBe('PATCH');
    cancelReq.flush({ ...mockBooking, status: 'Cancelled' });
    expect(cancelled?.status).toBe('Cancelled');
  });

  it('fetches and updates customer profile and submits contact inquiry', () => {
    const profile: ICustomer = {
      customerId: 7,
      firstName: 'Alice',
      lastName: 'Traveler',
      fullName: 'Alice Traveler',
      email: 'alice@example.com',
      contactno: 9876543210,
      role: 'Customer',
      isActive: true
    };

    service.getCustomerById(7).subscribe();
    const getReq = httpMock.expectOne(`${API_BASE_URL}/Customer/7`);
    expect(getReq.request.method).toBe('GET');
    getReq.flush(profile);

    service.updateProfile(7, { firstName: 'Alicia', lastName: 'Traveler' }).subscribe();
    const putReq = httpMock.expectOne(`${API_BASE_URL}/Customer/7`);
    expect(putReq.request.method).toBe('PUT');
    expect(putReq.request.body).toEqual({ firstName: 'Alicia', lastName: 'Traveler' });
    putReq.flush({ ...profile, firstName: 'Alicia' });

    const contact: IContact = {
      contactId: 1,
      name: 'Alice',
      email: 'alice@example.com',
      subject: 'Trip inquiry',
      message: 'Need group rate',
      status: 'New',
      submittedAt: '2026-12-17T00:00:00Z'
    };
    service.submitContact({
      name: 'Alice',
      email: 'alice@example.com',
      subject: 'Trip inquiry',
      message: 'Need group rate'
    }).subscribe();
    const contactReq = httpMock.expectOne(`${API_BASE_URL}/Customer/contact`);
    expect(contactReq.request.method).toBe('POST');
    contactReq.flush(contact);
  });

  it('maps HTTP errors to human-readable Error messages via extractHttpErrorMessage', () => {
    const consoleSpy = vi.spyOn(console, 'error').mockImplementation(() => {});
    let capturedError = '';

    service.GetPackageById(999).subscribe({
      error: (err: Error) => {
        capturedError = err.message;
      }
    });

    const req = httpMock.expectOne(`${API_BASE_URL}/packages/999`);
    req.flush({ message: 'Package with ID 999 was not found.' }, { status: 404, statusText: 'Not Found' });

    expect(capturedError).toBe('Package with ID 999 was not found.');
    expect(consoleSpy).toHaveBeenCalled();

    expect(extractHttpErrorMessage(new HttpErrorResponse({ status: 0 }))).toContain('Unable to connect');
    expect(extractHttpErrorMessage(new HttpErrorResponse({
      status: 400,
      error: { errors: { Email: ['Invalid email.'], Password: ['Too short.'] } }
    }))).toBe('Invalid email. Too short.');
    expect(extractHttpErrorMessage(new HttpErrorResponse({
      status: 400,
      error: { detail: 'Validation failed detail.' }
    }))).toBe('Validation failed detail.');
    expect(extractHttpErrorMessage(new HttpErrorResponse({ status: 403 }))).toContain('permission');
    expect(extractHttpErrorMessage(new HttpErrorResponse({ status: 409 }))).toContain('conflict');
  });
});
