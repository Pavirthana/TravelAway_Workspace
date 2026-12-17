import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse, HttpParams } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { API_BASE_URL } from '../../core/api.config';
import { IPagedResult } from '../../travelaway-interfaces/customer-interface/common';
import {
  IAuthResponse,
  ICustomer,
  ICustomerUpdateRequest,
  ILoginRequest,
  IRegisterRequest
} from '../../travelaway-interfaces/customer-interface/customer';
import {
  IPackageFilter,
  IPackages
} from '../../travelaway-interfaces/customer-interface/packages';
import {
  IHotel,
  IHotelFilter
} from '../../travelaway-interfaces/customer-interface/hotel';
import {
  IVehicle,
  IVehicleFilter
} from '../../travelaway-interfaces/customer-interface/vehicle';
import {
  IBooking,
  IContact,
  ICreateBookingRequest,
  ICreateContactRequest
} from '../../travelaway-interfaces/customer-interface/booking';

@Injectable({
  providedIn: 'root'
})
export class CustomerService {
  private readonly customerBaseUrl = `${API_BASE_URL}/Customer`;
  private readonly catalogBaseUrl = API_BASE_URL;
  private readonly bookingsBaseUrl = `${API_BASE_URL}/bookings`;

  constructor(private _http: HttpClient) { }

  // ====================================================================
  // AUTH & PROFILE
  // ====================================================================

  login(payload: ILoginRequest): Observable<IAuthResponse> {
    return this._http.post<IAuthResponse>(`${this.customerBaseUrl}/login`, payload)
      .pipe(catchError(this.errorHandler));
  }

  CheckLogin(email: string, password: string): Observable<IAuthResponse> {
    return this.login({ email, password });
  }

  register(payload: IRegisterRequest): Observable<IAuthResponse> {
    return this._http.post<IAuthResponse>(`${this.customerBaseUrl}/register`, payload)
      .pipe(catchError(this.errorHandler));
  }

  addCustomer(
    fname: string,
    lname: string,
    email: string,
    password: string,
    gender: string,
    dob: string,
    contact: number,
    address: string
  ): Observable<IAuthResponse> {
    const data = {
      firstName: fname,
      lastName: lname,
      emailId: email,
      password: password,
      dob: dob,
      gender: gender,
      contactno: contact,
      cusaddress: address
    };
    return this._http.post<IAuthResponse>(`${this.customerBaseUrl}/AddCustomer`, data)
      .pipe(catchError(this.errorHandler));
  }

  getCustomerById(id: number): Observable<ICustomer> {
    return this._http.get<ICustomer>(`${this.customerBaseUrl}/${id}`)
      .pipe(catchError(this.errorHandler));
  }

  updateProfile(id: number, payload: ICustomerUpdateRequest): Observable<ICustomer> {
    return this._http.put<ICustomer>(`${this.customerBaseUrl}/${id}`, payload)
      .pipe(catchError(this.errorHandler));
  }

  updateCustomer(
    cid: string | number,
    fname: string,
    lname: string,
    email: string,
    password: string,
    gender: string,
    dob: string,
    contact: number,
    address: string
  ): Observable<ICustomer> {
    const data = {
      customerId: Number(cid),
      firstName: fname,
      lastName: lname,
      emailId: email,
      password: password || undefined,
      dob: dob,
      gender: gender,
      contactno: contact,
      cusaddress: address
    };
    return this._http.put<ICustomer>(`${this.customerBaseUrl}/UpdateCustomer`, data)
      .pipe(catchError(this.errorHandler));
  }

  // ====================================================================
  // PUBLIC TRAVEL CATALOG (Wego-Style Search / Filter / Sort / Paginate)
  // ====================================================================

  searchPackages(filter?: IPackageFilter): Observable<IPagedResult<IPackages>> {
    const params = this.buildParams(filter);
    return this._http.get<IPagedResult<IPackages>>(`${this.catalogBaseUrl}/packages`, { params })
      .pipe(catchError(this.errorHandler));
  }

  getFeaturedPackages(): Observable<IPackages[]> {
    return this._http.get<IPackages[]>(`${this.customerBaseUrl}/packages/featured`)
      .pipe(catchError(this.errorHandler));
  }

  GetPackages(packtype: string = '', filter?: Partial<IPackageFilter>): Observable<IPackages[]> {
    const params = this.buildParams({
      packagetype: packtype && packtype.trim() !== '' ? packtype.trim() : undefined,
      searchTerm: filter?.search || filter?.searchTerm,
      minPrice: filter?.minPrice,
      maxPrice: filter?.maxPrice,
      guests: filter?.guests,
      sortBy: filter?.sortBy,
      sortDescending: filter?.sortDescending
    });

    return this._http.get<IPackages[]>(`${this.customerBaseUrl}/GetAllPackageDetailsByPackageType`, { params })
      .pipe(catchError(this.errorHandler));
  }

  GetPackageById(id: string | number): Observable<IPackages> {
    return this._http.get<IPackages>(`${this.catalogBaseUrl}/packages/${id}`)
      .pipe(catchError(this.errorHandler));
  }

  searchHotels(filter?: IHotelFilter): Observable<IPagedResult<IHotel>> {
    const params = this.buildParams(filter);
    return this._http.get<IPagedResult<IHotel>>(`${this.catalogBaseUrl}/hotels`, { params })
      .pipe(catchError(this.errorHandler));
  }

  getHotelById(id: number): Observable<IHotel> {
    return this._http.get<IHotel>(`${this.catalogBaseUrl}/hotels/${id}`)
      .pipe(catchError(this.errorHandler));
  }

  searchVehicles(filter?: IVehicleFilter): Observable<IPagedResult<IVehicle>> {
    const params = this.buildParams(filter);
    return this._http.get<IPagedResult<IVehicle>>(`${this.catalogBaseUrl}/vehicles`, { params })
      .pipe(catchError(this.errorHandler));
  }

  getVehicleById(id: number): Observable<IVehicle> {
    return this._http.get<IVehicle>(`${this.catalogBaseUrl}/vehicles/${id}`)
      .pipe(catchError(this.errorHandler));
  }

  // ====================================================================
  // BOOKINGS & CONTACT
  // ====================================================================

  createBooking(payload: ICreateBookingRequest): Observable<IBooking> {
    return this._http.post<IBooking>(this.bookingsBaseUrl, payload)
      .pipe(catchError(this.errorHandler));
  }

  getMyBookings(status?: string, itemType?: string): Observable<IBooking[]> {
    const params = this.buildParams({ status, itemType });
    return this._http.get<IBooking[]>(`${this.bookingsBaseUrl}/me`, { params })
      .pipe(catchError(this.errorHandler));
  }

  getCustomerBookings(customerId: number): Observable<IBooking[]> {
    return this._http.get<IBooking[]>(`${this.customerBaseUrl}/${customerId}/bookings`)
      .pipe(catchError(this.errorHandler));
  }

  getBookingByReference(bookingReference: string): Observable<IBooking> {
    return this._http.get<IBooking>(`${this.bookingsBaseUrl}/reference/${encodeURIComponent(bookingReference)}`)
      .pipe(catchError(this.errorHandler));
  }

  cancelBooking(bookingId: number): Observable<IBooking> {
    return this._http.patch<IBooking>(`${this.bookingsBaseUrl}/${bookingId}/cancel`, {})
      .pipe(catchError(this.errorHandler));
  }

  submitContact(payload: ICreateContactRequest): Observable<IContact> {
    return this._http.post<IContact>(`${this.customerBaseUrl}/contact`, payload)
      .pipe(catchError(this.errorHandler));
  }

  // ====================================================================
  // HELPERS
  // ====================================================================

  private buildParams(query?: Record<string, any>): HttpParams {
    let params = new HttpParams();
    if (!query) {
      return params;
    }

    Object.entries(query).forEach(([key, value]) => {
      if (value !== undefined && value !== null && value !== '') {
        params = params.set(key, String(value));
      }
    });

    return params;
  }

  private errorHandler = (error: HttpErrorResponse): Observable<never> => {
    console.error('CustomerService HTTP Error:', error);
    return throwError(() => new Error(extractHttpErrorMessage(error)));
  };
}

export function extractHttpErrorMessage(error: HttpErrorResponse): string {
  if (error.status === 0) {
    return 'Unable to connect to the TravelAway API. Please verify the backend server is running.';
  }

  const body = error.error;
  if (body) {
    if (typeof body === 'string' && body.trim().length > 0) {
      return body;
    }
    if (typeof body.message === 'string' && body.message.trim().length > 0) {
      return body.message;
    }
    if (body.errors && typeof body.errors === 'object') {
      const firstErrors = Object.values(body.errors)
        .flat()
        .filter((msg): msg is string => typeof msg === 'string');
      if (firstErrors.length > 0) {
        return firstErrors.join(' ');
      }
    }
    if (typeof body.detail === 'string' && body.detail.trim().length > 0) {
      return body.detail;
    }
    if (typeof body.title === 'string' && body.title.trim().length > 0) {
      return body.title;
    }
  }

  if (error.status === 401) {
    return 'Invalid credentials or your session has expired. Please sign in again.';
  }
  if (error.status === 403) {
    return 'You do not have permission to perform this action.';
  }
  if (error.status === 404) {
    return 'The requested resource was not found.';
  }
  if (error.status === 409) {
    return 'A conflict occurred while processing your request.';
  }

  return error.message || 'An unexpected server error occurred. Please try again.';
}
