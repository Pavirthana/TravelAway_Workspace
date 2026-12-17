import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse, HttpParams } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { API_BASE_URL } from '../../core/api.config';
import { IBooking, ICreateBookingRequest } from '../../travelaway-interfaces/customer-interface/booking';
import { extractHttpErrorMessage } from '../customer-service/customer.service';

@Injectable({
  providedIn: 'root'
})
export class BookingService {
  private readonly baseUrl = `${API_BASE_URL}/bookings`;

  constructor(private http: HttpClient) { }

  createBooking(payload: ICreateBookingRequest): Observable<IBooking> {
    return this.http.post<IBooking>(this.baseUrl, payload)
      .pipe(catchError(this.errorHandler));
  }

  getMyBookings(status?: string, itemType?: string): Observable<IBooking[]> {
    let params = new HttpParams();
    if (status && status.trim()) {
      params = params.set('status', status.trim());
    }
    if (itemType && itemType.trim()) {
      params = params.set('itemType', itemType.trim());
    }

    return this.http.get<IBooking[]>(`${this.baseUrl}/me`, { params })
      .pipe(catchError(this.errorHandler));
  }

  getBookingById(id: number): Observable<IBooking> {
    return this.http.get<IBooking>(`${this.baseUrl}/${id}`)
      .pipe(catchError(this.errorHandler));
  }

  getBookingByReference(bookingReference: string): Observable<IBooking> {
    return this.http.get<IBooking>(`${this.baseUrl}/reference/${encodeURIComponent(bookingReference)}`)
      .pipe(catchError(this.errorHandler));
  }

  cancelBooking(id: number): Observable<IBooking> {
    return this.http.patch<IBooking>(`${this.baseUrl}/${id}/cancel`, {})
      .pipe(catchError(this.errorHandler));
  }

  private errorHandler = (error: HttpErrorResponse): Observable<never> => {
    console.error('BookingService HTTP Error:', error);
    return throwError(() => new Error(extractHttpErrorMessage(error)));
  };
}
