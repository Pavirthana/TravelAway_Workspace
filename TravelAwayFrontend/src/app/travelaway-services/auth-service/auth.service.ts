import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Router } from '@angular/router';
import { BehaviorSubject, Observable, throwError } from 'rxjs';
import { catchError, map, tap } from 'rxjs/operators';
import { API_BASE_URL } from '../../core/api.config';
import {
  IAuthResponse,
  IAuthSession,
  ICustomer,
  ILoginRequest,
  IRegisterRequest
} from '../../travelaway-interfaces/customer-interface/customer';
import { extractHttpErrorMessage } from '../customer-service/customer.service';

const SESSION_STORAGE_KEY = 'travelaway_auth_session';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private readonly sessionSubject = new BehaviorSubject<IAuthSession | null>(this.loadStoredSession());

  readonly session$: Observable<IAuthSession | null> = this.sessionSubject.asObservable();
  readonly isAuthenticated$: Observable<boolean> = this.session$.pipe(map(s => this.isValidSession(s)));
  readonly isAdmin$: Observable<boolean> = this.session$.pipe(
    map(s => this.isValidSession(s) && (s?.role || '').toLowerCase() === 'admin')
  );
  readonly isCustomer$: Observable<boolean> = this.session$.pipe(
    map(s => this.isValidSession(s) && (s?.role || '').toLowerCase() === 'customer')
  );

  constructor(
    private http: HttpClient,
    private router: Router
  ) { }

  loginCustomer(payload: ILoginRequest): Observable<IAuthResponse> {
    return this.http.post<IAuthResponse>(`${API_BASE_URL}/Customer/login`, payload).pipe(
      tap(res => this.setSessionFromAuthResponse(res)),
      catchError(this.errorHandler)
    );
  }

  loginAdmin(payload: ILoginRequest): Observable<IAuthResponse> {
    return this.http.post<IAuthResponse>(`${API_BASE_URL}/Admin/login`, payload).pipe(
      tap(res => this.setSessionFromAuthResponse(res)),
      catchError(this.errorHandler)
    );
  }

  registerCustomer(payload: IRegisterRequest): Observable<IAuthResponse> {
    return this.http.post<IAuthResponse>(`${API_BASE_URL}/Customer/register`, payload).pipe(
      catchError(this.errorHandler)
    );
  }

  setSessionFromAuthResponse(res: IAuthResponse): void {
    if (!res?.token) {
      return;
    }

    const displayName =
      res.profile?.firstName ||
      res.firstName ||
      res.fullName ||
      res.email;

    const session: IAuthSession = {
      token: res.token,
      expiresAt: res.expiresAt,
      role: res.role || 'Customer',
      email: res.email,
      displayName,
      customerId: res.customerId ?? res.profile?.customerId ?? null,
      profile: res.profile ?? null
    };

    this.persistSession(session);
  }

  updateStoredProfile(profile: ICustomer): void {
    const current = this.getSession();
    if (!current) {
      return;
    }

    const updated: IAuthSession = {
      ...current,
      email: profile.email || current.email,
      displayName: profile.firstName || profile.fullName || current.displayName,
      customerId: profile.customerId ?? current.customerId,
      profile
    };

    this.persistSession(updated);
  }

  getSession(): IAuthSession | null {
    const current = this.sessionSubject.value;
    if (!this.isValidSession(current)) {
      if (current) {
        this.clearSession();
      }
      return null;
    }
    return current;
  }

  getToken(): string | null {
    return this.getSession()?.token ?? null;
  }

  getRole(): string | null {
    return this.getSession()?.role ?? null;
  }

  getCustomerId(): number | null {
    const id = this.getSession()?.customerId;
    return typeof id === 'number' && id > 0 ? id : null;
  }

  getDisplayName(): string {
    return this.getSession()?.displayName ?? '';
  }

  isAuthenticated(): boolean {
    return this.getSession() !== null;
  }

  isAdmin(): boolean {
    return (this.getRole() || '').toLowerCase() === 'admin';
  }

  isCustomer(): boolean {
    return (this.getRole() || '').toLowerCase() === 'customer';
  }

  clearSession(): void {
    sessionStorage.removeItem(SESSION_STORAGE_KEY);
    sessionStorage.removeItem('Role');
    sessionStorage.removeItem('userName');
    sessionStorage.removeItem('userDetails');
    this.sessionSubject.next(null);
  }

  logout(redirectUrl: string = '/home'): void {
    this.clearSession();
    if (redirectUrl) {
      this.router.navigate([redirectUrl]);
    }
  }

  private persistSession(session: IAuthSession): void {
    sessionStorage.setItem(SESSION_STORAGE_KEY, JSON.stringify(session));
    // Keep legacy keys synchronized for any components reading them
    sessionStorage.setItem('Role', session.role);
    sessionStorage.setItem('userName', session.displayName);
    if (session.profile) {
      sessionStorage.setItem('userDetails', JSON.stringify(session.profile));
    } else {
      sessionStorage.removeItem('userDetails');
    }
    this.sessionSubject.next(session);
  }

  private loadStoredSession(): IAuthSession | null {
    const raw = sessionStorage.getItem(SESSION_STORAGE_KEY);
    if (!raw) {
      return null;
    }

    try {
      const parsed = JSON.parse(raw) as IAuthSession;
      if (!this.isValidSession(parsed)) {
        sessionStorage.removeItem(SESSION_STORAGE_KEY);
        return null;
      }
      return parsed;
    } catch {
      sessionStorage.removeItem(SESSION_STORAGE_KEY);
      return null;
    }
  }

  private isValidSession(session: IAuthSession | null): boolean {
    if (!session || !session.token) {
      return false;
    }

    if (session.expiresAt) {
      const expiresMs = Date.parse(session.expiresAt);
      if (!isNaN(expiresMs) && expiresMs <= Date.now()) {
        return false;
      }
    }

    return true;
  }

  private errorHandler = (error: HttpErrorResponse): Observable<never> => {
    console.error('AuthService HTTP Error:', error);
    return throwError(() => new Error(extractHttpErrorMessage(error)));
  };
}
