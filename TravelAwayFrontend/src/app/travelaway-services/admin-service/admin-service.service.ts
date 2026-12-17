import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse, HttpParams } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, map } from 'rxjs/operators';
import { API_BASE_URL } from '../../core/api.config';
import { IPagedResult } from '../../travelaway-interfaces/customer-interface/common';
import {
  IAdminAuthResponse,
  ICustomer,
  ILoginRequest
} from '../../travelaway-interfaces/customer-interface/customer';
import {
  ICreateHotelRequest,
  IHotel,
  IHotelFilter
} from '../../travelaway-interfaces/customer-interface/hotel';
import {
  ICreateVehicleRequest,
  IVehicle,
  IVehicleFilter
} from '../../travelaway-interfaces/customer-interface/vehicle';
import {
  ICreatePackageRequest,
  IPackageFilter,
  IPackages
} from '../../travelaway-interfaces/customer-interface/packages';
import {
  IBooking,
  IBookingFilter,
  IContact
} from '../../travelaway-interfaces/customer-interface/booking';
import { extractHttpErrorMessage } from '../customer-service/customer.service';

@Injectable({
  providedIn: 'root'
})
export class AdminServiceService {
  private readonly baseUrl = `${API_BASE_URL}/Admin`;

  constructor(private _http: HttpClient) { }

  // ====================================================================
  // ADMIN AUTH
  // ====================================================================

  login(payload: ILoginRequest): Observable<IAdminAuthResponse> {
    return this._http.post<IAdminAuthResponse>(`${this.baseUrl}/login`, payload)
      .pipe(catchError(this.errorHandler));
  }

  CheckLogin(email: string, password: string): Observable<boolean> {
    return this.login({ email, password }).pipe(
      map(res => Boolean(res?.authenticated && res?.token))
    );
  }

  // ====================================================================
  // HOTELS
  // ====================================================================

  searchHotels(filter?: IHotelFilter): Observable<IPagedResult<IHotel>> {
    const params = this.buildParams(filter);
    return this._http.get<IPagedResult<IHotel>>(`${this.baseUrl}/hotels`, { params })
      .pipe(catchError(this.errorHandler));
  }

  GetHotels(filter?: Partial<IHotelFilter>): Observable<IHotel[]> {
    const params = this.buildParams({
      city: filter?.city,
      searchTerm: filter?.search || filter?.searchTerm,
      minRating: filter?.minRating,
      maxPrice: filter?.maxPrice,
      sortBy: filter?.sortBy,
      sortDescending: filter?.sortDescending
    });
    return this._http.get<IHotel[]>(`${this.baseUrl}/GetAllHotel`, { params })
      .pipe(catchError(this.errorHandler));
  }

  getHotelById(id: number): Observable<IHotel> {
    return this._http.get<IHotel>(`${this.baseUrl}/hotels/${id}`)
      .pipe(catchError(this.errorHandler));
  }

  createHotel(payload: ICreateHotelRequest): Observable<IHotel> {
    return this._http.post<IHotel>(`${this.baseUrl}/hotels`, payload)
      .pipe(catchError(this.errorHandler));
  }

  addHotel(hname: string, rating: string | number, price: string | number, city: string): Observable<IHotel> {
    return this.createHotel({
      hotelName: hname,
      rating: Number(rating),
      price: Number(price),
      city: city
    });
  }

  updateHotel(id: number, payload: ICreateHotelRequest): Observable<IHotel> {
    return this._http.put<IHotel>(`${this.baseUrl}/hotels/${id}`, payload)
      .pipe(catchError(this.errorHandler));
  }

  deleteHotel(id: number): Observable<void> {
    return this._http.delete<void>(`${this.baseUrl}/hotels/${id}`)
      .pipe(catchError(this.errorHandler));
  }

  // ====================================================================
  // VEHICLES
  // ====================================================================

  searchVehicles(filter?: IVehicleFilter): Observable<IPagedResult<IVehicle>> {
    const params = this.buildParams(filter);
    return this._http.get<IPagedResult<IVehicle>>(`${this.baseUrl}/vehicles`, { params })
      .pipe(catchError(this.errorHandler));
  }

  GetVehicles(filter?: Partial<IVehicleFilter>): Observable<IVehicle[]> {
    const params = this.buildParams({
      vehicleType: filter?.vehicleType,
      city: filter?.city,
      searchTerm: filter?.search || filter?.searchTerm,
      minSeats: filter?.minSeats,
      onlyAvailable: filter?.onlyAvailable,
      sortBy: filter?.sortBy,
      sortDescending: filter?.sortDescending
    });
    return this._http.get<IVehicle[]>(`${this.baseUrl}/GetAllVehicles`, { params })
      .pipe(catchError(this.errorHandler));
  }

  getVehicleById(id: number): Observable<IVehicle> {
    return this._http.get<IVehicle>(`${this.baseUrl}/vehicles/${id}`)
      .pipe(catchError(this.errorHandler));
  }

  createVehicle(payload: ICreateVehicleRequest): Observable<IVehicle> {
    return this._http.post<IVehicle>(`${this.baseUrl}/vehicles`, payload)
      .pipe(catchError(this.errorHandler));
  }

  addvehicle(vname: string, vtype: string, rate_h: string | number, rate_k: string | number): Observable<IVehicle> {
    return this.createVehicle({
      vehicleName: vname,
      vehicleType: vtype,
      ratePerHour: Number(rate_h),
      ratePerKm: Number(rate_k)
    });
  }

  updateVehicle(id: number, payload: ICreateVehicleRequest): Observable<IVehicle> {
    return this._http.put<IVehicle>(`${this.baseUrl}/vehicles/${id}`, payload)
      .pipe(catchError(this.errorHandler));
  }

  deleteVehicle(id: number): Observable<void> {
    return this._http.delete<void>(`${this.baseUrl}/vehicles/${id}`)
      .pipe(catchError(this.errorHandler));
  }

  // ====================================================================
  // PACKAGES
  // ====================================================================

  searchPackages(filter?: IPackageFilter): Observable<IPagedResult<IPackages>> {
    const params = this.buildParams(filter);
    return this._http.get<IPagedResult<IPackages>>(`${this.baseUrl}/packages`, { params })
      .pipe(catchError(this.errorHandler));
  }

  createPackage(payload: ICreatePackageRequest): Observable<IPackages> {
    return this._http.post<IPackages>(`${this.baseUrl}/packages`, payload)
      .pipe(catchError(this.errorHandler));
  }

  updatePackage(id: number, payload: ICreatePackageRequest): Observable<IPackages> {
    return this._http.put<IPackages>(`${this.baseUrl}/packages/${id}`, payload)
      .pipe(catchError(this.errorHandler));
  }

  deletePackage(id: number): Observable<void> {
    return this._http.delete<void>(`${this.baseUrl}/packages/${id}`)
      .pipe(catchError(this.errorHandler));
  }

  // ====================================================================
  // CUSTOMERS, BOOKINGS & CONTACTS
  // ====================================================================

  getCustomers(searchTerm?: string): Observable<ICustomer[]> {
    const params = this.buildParams({ searchTerm });
    return this._http.get<ICustomer[]>(`${this.baseUrl}/customers`, { params })
      .pipe(catchError(this.errorHandler));
  }

  searchBookings(filter?: IBookingFilter): Observable<IPagedResult<IBooking>> {
    const params = this.buildParams(filter);
    return this._http.get<IPagedResult<IBooking>>(`${this.baseUrl}/bookings`, { params })
      .pipe(catchError(this.errorHandler));
  }

  updateBookingStatus(id: number, status: string): Observable<IBooking> {
    return this._http.patch<IBooking>(`${this.baseUrl}/bookings/${id}/status`, { status })
      .pipe(catchError(this.errorHandler));
  }

  getContacts(status?: string): Observable<IContact[]> {
    const params = this.buildParams({ status });
    return this._http.get<IContact[]>(`${this.baseUrl}/contacts`, { params })
      .pipe(catchError(this.errorHandler));
  }

  resolveContact(id: number): Observable<IContact> {
    return this._http.patch<IContact>(`${this.baseUrl}/contacts/${id}/resolve`, {})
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
    console.error('AdminService HTTP Error:', error);
    return throwError(() => new Error(extractHttpErrorMessage(error)));
  };
}
