import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { API_BASE_URL } from '../../core/api.config';
import { BookingService } from './booking.service';

describe('BookingService', () => {
  let service: BookingService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });

    service = TestBed.inject(BookingService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
    vi.restoreAllMocks();
  });

  it('creates, lists with trimmed filters, fetches by ID/reference, and cancels bookings', () => {
    service.createBooking({
      itemType: 'Package',
      itemId: 3,
      startDate: '2027-04-01',
      endDate: '2027-04-05',
      adults: 2,
      children: 1
    }).subscribe();
    const createReq = httpMock.expectOne(`${API_BASE_URL}/bookings`);
    expect(createReq.request.method).toBe('POST');
    createReq.flush({ bookingId: 1 });

    service.getMyBookings('  Confirmed ', ' Package ').subscribe();
    const listReq = httpMock.expectOne(r => r.url === `${API_BASE_URL}/bookings/me`);
    expect(listReq.request.params.get('status')).toBe('Confirmed');
    expect(listReq.request.params.get('itemType')).toBe('Package');
    listReq.flush([]);

    service.getBookingById(1).subscribe();
    httpMock.expectOne(`${API_BASE_URL}/bookings/1`).flush({ bookingId: 1 });

    service.getBookingByReference('TRV-2027-001').subscribe();
    httpMock.expectOne(`${API_BASE_URL}/bookings/reference/TRV-2027-001`).flush({ bookingId: 1 });

    service.cancelBooking(1).subscribe();
    const cancelReq = httpMock.expectOne(`${API_BASE_URL}/bookings/1/cancel`);
    expect(cancelReq.request.method).toBe('PATCH');
    cancelReq.flush({ bookingId: 1, status: 'Cancelled' });
  });

  it('surfaces backend conflict message when booking creation returns 409', () => {
    const consoleSpy = vi.spyOn(console, 'error').mockImplementation(() => {});
    let errorMessage = '';

    service.createBooking({
      itemType: 'Vehicle',
      itemId: 5,
      startDate: '2027-04-01',
      endDate: '2027-04-03',
      adults: 2
    }).subscribe({
      error: (err: Error) => {
        errorMessage = err.message;
      }
    });

    const req = httpMock.expectOne(`${API_BASE_URL}/bookings`);
    req.flush(
      { message: 'Vehicle is already reserved during the requested dates.' },
      { status: 409, statusText: 'Conflict' }
    );

    expect(errorMessage).toBe('Vehicle is already reserved during the requested dates.');
    expect(consoleSpy).toHaveBeenCalled();
  });
});
