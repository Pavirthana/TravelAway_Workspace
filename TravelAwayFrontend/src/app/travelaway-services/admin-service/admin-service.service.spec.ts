import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { API_BASE_URL } from '../../core/api.config';
import { AdminServiceService } from './admin-service.service';

describe('AdminServiceService', () => {
  let service: AdminServiceService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });

    service = TestBed.inject(AdminServiceService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
    vi.restoreAllMocks();
  });

  it('login posts admin credentials and CheckLogin maps auth payload to boolean', () => {
    let loggedIn: boolean | undefined;

    service.CheckLogin('admin@travelaway.local', 'StrongPass1!').subscribe(res => {
      loggedIn = res;
    });

    const req = httpMock.expectOne(`${API_BASE_URL}/Admin/login`);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual({
      email: 'admin@travelaway.local',
      password: 'StrongPass1!'
    });
    req.flush({
      authenticated: true,
      role: 'Admin',
      token: 'admin-jwt-token',
      expiresAt: '2027-01-01T00:00:00Z'
    });

    expect(loggedIn).toBe(true);
  });

  it('supports hotel search, addHotel coercion, update, and delete', () => {
    service.searchHotels({ city: 'Goa', minRating: 4, page: 1, pageSize: 20 }).subscribe();
    const searchReq = httpMock.expectOne(r => r.url === `${API_BASE_URL}/Admin/hotels`);
    expect(searchReq.request.method).toBe('GET');
    expect(searchReq.request.params.get('city')).toBe('Goa');
    expect(searchReq.request.params.get('minRating')).toBe('4');
    searchReq.flush({ items: [], totalCount: 0, page: 1, pageSize: 20, totalPages: 0 });

    service.addHotel('Grand Resort', '5', '6500', 'Goa').subscribe();
    const createReq = httpMock.expectOne(`${API_BASE_URL}/Admin/hotels`);
    expect(createReq.request.method).toBe('POST');
    expect(createReq.request.body).toEqual({
      hotelName: 'Grand Resort',
      rating: 5,
      price: 6500,
      city: 'Goa'
    });
    createReq.flush({ hotelId: 1, hotelName: 'Grand Resort', rating: 5, price: 6500, city: 'Goa' });

    service.updateHotel(1, { hotelName: 'Grand Resort Updated', city: 'Goa', rating: 5, price: 7000 }).subscribe();
    const putReq = httpMock.expectOne(`${API_BASE_URL}/Admin/hotels/1`);
    expect(putReq.request.method).toBe('PUT');
    putReq.flush({ hotelId: 1, hotelName: 'Grand Resort Updated' });

    service.deleteHotel(1).subscribe();
    const deleteReq = httpMock.expectOne(`${API_BASE_URL}/Admin/hotels/1`);
    expect(deleteReq.request.method).toBe('DELETE');
    deleteReq.flush(null);
  });

  it('supports vehicle search, addvehicle coercion, update, and delete', () => {
    service.searchVehicles({ vehicleType: 'SUV', minSeats: 7 }).subscribe();
    const searchReq = httpMock.expectOne(r => r.url === `${API_BASE_URL}/Admin/vehicles`);
    expect(searchReq.request.method).toBe('GET');
    expect(searchReq.request.params.get('vehicleType')).toBe('SUV');
    expect(searchReq.request.params.get('minSeats')).toBe('7');
    searchReq.flush({ items: [], totalCount: 0, page: 1, pageSize: 20, totalPages: 0 });

    service.addvehicle('Innova Crysta', 'SUV', '450', '18').subscribe();
    const createReq = httpMock.expectOne(`${API_BASE_URL}/Admin/vehicles`);
    expect(createReq.request.method).toBe('POST');
    expect(createReq.request.body).toEqual({
      vehicleName: 'Innova Crysta',
      vehicleType: 'SUV',
      ratePerHour: 450,
      ratePerKm: 18
    });
    createReq.flush({ vehicleId: 2, vehicleName: 'Innova Crysta' });

    service.updateVehicle(2, { vehicleName: 'Innova Hycross', vehicleType: 'SUV', ratePerHour: 500, ratePerKm: 20 }).subscribe();
    const putReq = httpMock.expectOne(`${API_BASE_URL}/Admin/vehicles/2`);
    expect(putReq.request.method).toBe('PUT');
    putReq.flush({ vehicleId: 2 });

    service.deleteVehicle(2).subscribe();
    const deleteReq = httpMock.expectOne(`${API_BASE_URL}/Admin/vehicles/2`);
    expect(deleteReq.request.method).toBe('DELETE');
    deleteReq.flush(null);
  });

  it('supports package CRUD, customer lookup, booking status updates, and contact resolution', () => {
    service.createPackage({
      packageName: 'Kerala Retreat',
      descriptions: 'Backwaters',
      placesToVisit: 'Alleppey',
      destination: 'Alleppey',
      numberOfDays: 4,
      numberOfNights: 3,
      price: 18000,
      packageType: 'Domestic'
    }).subscribe();
    const pkgReq = httpMock.expectOne(`${API_BASE_URL}/Admin/packages`);
    expect(pkgReq.request.method).toBe('POST');
    pkgReq.flush({ packageId: 10 });

    service.getCustomers('alice').subscribe();
    const custReq = httpMock.expectOne(r => r.url === `${API_BASE_URL}/Admin/customers`);
    expect(custReq.request.params.get('searchTerm')).toBe('alice');
    custReq.flush([]);

    service.searchBookings({ status: 'Confirmed', page: 1, pageSize: 10 }).subscribe();
    const bookingsReq = httpMock.expectOne(r => r.url === `${API_BASE_URL}/Admin/bookings`);
    expect(bookingsReq.request.params.get('status')).toBe('Confirmed');
    bookingsReq.flush({ items: [], totalCount: 0, page: 1, pageSize: 10, totalPages: 0 });

    service.updateBookingStatus(55, 'Completed').subscribe();
    const statusReq = httpMock.expectOne(`${API_BASE_URL}/Admin/bookings/55/status`);
    expect(statusReq.request.method).toBe('PATCH');
    expect(statusReq.request.body).toEqual({ status: 'Completed' });
    statusReq.flush({ bookingId: 55, status: 'Completed' });

    service.getContacts('New').subscribe();
    const contactsReq = httpMock.expectOne(r => r.url === `${API_BASE_URL}/Admin/contacts`);
    expect(contactsReq.request.params.get('status')).toBe('New');
    contactsReq.flush([]);

    service.resolveContact(9).subscribe();
    const resolveReq = httpMock.expectOne(`${API_BASE_URL}/Admin/contacts/9/resolve`);
    expect(resolveReq.request.method).toBe('PATCH');
    resolveReq.flush({ contactId: 9, status: 'Resolved' });
  });

  it('propagates clean error messages on failed admin API calls', () => {
    const consoleSpy = vi.spyOn(console, 'error').mockImplementation(() => {});
    let errMsg = '';

    service.deleteHotel(99).subscribe({
      error: (err: Error) => {
        errMsg = err.message;
      }
    });

    const req = httpMock.expectOne(`${API_BASE_URL}/Admin/hotels/99`);
    req.flush({}, { status: 403, statusText: 'Forbidden' });

    expect(errMsg).toBe('You do not have permission to perform this action.');
    expect(consoleSpy).toHaveBeenCalled();
  });
});
