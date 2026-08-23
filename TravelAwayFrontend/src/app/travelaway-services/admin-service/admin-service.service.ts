import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { IHotel } from '../../travelaway-interfaces/customer-interface/hotel';
import { IVehicle } from '../../travelaway-interfaces/customer-interface/vehicle';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';

@Injectable({
  providedIn: 'root'
})
export class AdminServiceService {
  // Use your exact Visual Studio port (63174)
  private baseUrl = 'https://localhost:63174/api/Admin';

  constructor(private _http: HttpClient) { }

  addvehicle(vname: string, vtype: string, rate_h: string, rate_k: string): Observable<boolean> {
    const data = {
      vehicleId: 0,
      vehicleName: vname,
      vehicleType: vtype,
      ratePerHour: Number.parseInt(rate_h),
      ratePerKm: Number.parseInt(rate_k)
    };
    return this._http.post<boolean>(`${this.baseUrl}/AddVehicle`, data)
      .pipe(catchError(this.errorHandler));
  }

  addHotel(hname: string, rating: string, price: string, city: string): Observable<boolean> {
    const data = {
      hotelId: 0,
      hotelName: hname,
      rating: Number.parseInt(rating),
      price: Number.parseInt(price),
      city: city
    };
    return this._http.post<boolean>(`${this.baseUrl}/AddHotel`, data)
      .pipe(catchError(this.errorHandler));
  }

  GetHotels(): Observable<IHotel[]> {
    return this._http.get<IHotel[]>(`${this.baseUrl}/GetAllHotel`)
      .pipe(catchError(this.errorHandler));
  }

  GetVehicles(): Observable<IVehicle[]> {
    return this._http.get<IVehicle[]>(`${this.baseUrl}/GetAllVehicles`)
      .pipe(catchError(this.errorHandler));
  }

  CheckLogin(email: string, password: string): Observable<boolean> {
    return this._http.get<boolean>(`${this.baseUrl}/EmployeeLogin?email=${email}&password=${password}`)
      .pipe(catchError(this.errorHandler));
  }

  errorHandler(error: HttpErrorResponse) {
    console.error(error);
    return throwError(() => error.message || "Server Error");
  }
}
