import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { ICustomer } from '../../travelaway-interfaces/customer-interface/customer';
import { IPackages } from '../../travelaway-interfaces/customer-interface/packages';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';

@Injectable({
  providedIn: 'root'
})
export class CustomerService {
  private baseUrl = 'https://localhost:63174/api/Customer';

  constructor(private _http: HttpClient) { }

  CheckLogin(email: string, password: string): Observable<ICustomer> {
    return this._http.get<ICustomer>(`${this.baseUrl}/CustomerLogin?email=${email}&password=${password}`)
      .pipe(catchError(this.errorHandler));
  }

  // Clean URL calling the exact working endpoint
  GetPackages(packtype: string = ""): Observable<IPackages[]> {
    const url = (packtype && packtype.trim() !== '') 
      ? `${this.baseUrl}/GetAllPackageDetailsByPackageType?packagetype=${packtype}` 
      : `${this.baseUrl}/GetAllPackageDetailsByPackageType`;

    return this._http.get<IPackages[]>(url).pipe(catchError(this.errorHandler));
  }

  GetPackageById(id: string | number): Observable<IPackages> {
    return this._http.get<IPackages>(`${this.baseUrl}/GetPackageDetailsByPackageId?packId=${id}`)
      .pipe(catchError(this.errorHandler));
  }

  addCustomer(fname: string, lname: string, email: string, password: string, gender: string, dob: string, contact: number, address: string): Observable<boolean> {
    const data = {
      customerId: 0,
      firstName: fname,
      lastName: lname,
      emailId: email,
      password: password,
      dob: dob,
      gender: gender,
      contactno: contact,
      cusaddress: address
    };
    return this._http.post<boolean>(`${this.baseUrl}/AddCustomer`, data)
      .pipe(catchError(this.errorHandler));
  }

  updateCustomer(cid: string, fname: string, lname: string, email: string, password: string, gender: string, dob: string, contact: number, address: string): Observable<boolean> {
    const data = {
      customerId: Number(cid),
      firstName: fname,
      lastName: lname,
      emailId: email,
      password: password,
      dob: dob,
      gender: gender,
      contactno: contact,
      cusaddress: address
    };
    return this._http.put<boolean>(`${this.baseUrl}/UpdateCustomer`, data)
      .pipe(catchError(this.errorHandler));
  }

  errorHandler(error: HttpErrorResponse) {
    console.error("HTTP Service Error:", error);
    return throwError(() => error.message || "Server Error");
  }
}
