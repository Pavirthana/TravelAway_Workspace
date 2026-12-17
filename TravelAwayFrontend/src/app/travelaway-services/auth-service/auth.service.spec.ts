import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter, Router } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { API_BASE_URL } from '../../core/api.config';
import { IAuthResponse, ICustomer } from '../../travelaway-interfaces/customer-interface/customer';
import { AuthService } from './auth.service';

describe('AuthService', () => {
  let service: AuthService;
  let httpMock: HttpTestingController;
  let router: Router;

  const futureIso = () => new Date(Date.now() + 30 * 60 * 1000).toISOString();
  const pastIso = () => new Date(Date.now() - 60 * 1000).toISOString();

  const mockProfile: ICustomer = {
    customerId: 42,
    firstName: 'Alice',
    lastName: 'Traveler',
    fullName: 'Alice Traveler',
    email: 'alice@example.com',
    contactno: 9876543210,
    role: 'Customer',
    isActive: true
  };

  const mockCustomerAuthResponse = (): IAuthResponse => ({
    authenticated: true,
    customerId: 42,
    firstName: 'Alice',
    lastName: 'Traveler',
    fullName: 'Alice Traveler',
    email: 'alice@example.com',
    role: 'Customer',
    tokenType: 'Bearer',
    token: 'jwt-customer-token',
    expiresAt: futureIso(),
    profile: mockProfile
  });

  const mockAdminAuthResponse = (): IAuthResponse => ({
    authenticated: true,
    customerId: null,
    firstName: 'TravelAway',
    lastName: 'Administrator',
    fullName: 'Administrator',
    email: 'admin@travelaway.local',
    role: 'Admin',
    tokenType: 'Bearer',
    token: 'jwt-admin-token',
    expiresAt: futureIso(),
    profile: null
  });

  beforeEach(() => {
    sessionStorage.clear();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        provideRouter([])
      ]
    });

    service = TestBed.inject(AuthService);
    httpMock = TestBed.inject(HttpTestingController);
    router = TestBed.inject(Router);
  });

  afterEach(() => {
    httpMock.verify();
    sessionStorage.clear();
    vi.restoreAllMocks();
  });

  it('starts unauthenticated when sessionStorage is empty', async () => {
    expect(service.isAuthenticated()).toBe(false);
    expect(service.getToken()).toBeNull();
    expect(service.getRole()).toBeNull();
    expect(service.getCustomerId()).toBeNull();
    expect(service.getDisplayName()).toBe('');
    expect(await firstValueFrom(service.isAuthenticated$)).toBe(false);
  });

  it('loginCustomer posts credentials, persists session, and updates observables', async () => {
    const response = mockCustomerAuthResponse();
    let received: IAuthResponse | undefined;

    service.loginCustomer({ email: 'alice@example.com', password: 'Password1!' }).subscribe(res => {
      received = res;
    });

    const req = httpMock.expectOne(`${API_BASE_URL}/Customer/login`);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual({ email: 'alice@example.com', password: 'Password1!' });
    req.flush(response);

    expect(received).toEqual(response);
    expect(service.isAuthenticated()).toBe(true);
    expect(service.isCustomer()).toBe(true);
    expect(service.isAdmin()).toBe(false);
    expect(service.getToken()).toBe('jwt-customer-token');
    expect(service.getRole()).toBe('Customer');
    expect(service.getCustomerId()).toBe(42);
    expect(service.getDisplayName()).toBe('Alice');
    expect(sessionStorage.getItem('Role')).toBe('Customer');
    expect(sessionStorage.getItem('userName')).toBe('Alice');
    expect(sessionStorage.getItem('userDetails')).toContain('alice@example.com');

    expect(await firstValueFrom(service.isAuthenticated$)).toBe(true);
    expect(await firstValueFrom(service.isCustomer$)).toBe(true);
    expect(await firstValueFrom(service.isAdmin$)).toBe(false);
  });

  it('loginAdmin posts to Admin/login and sets Admin role without userDetails', async () => {
    const response = mockAdminAuthResponse();
    sessionStorage.setItem('userDetails', '{"stale":true}');

    service.loginAdmin({ email: 'admin@travelaway.local', password: 'AdminPass1!' }).subscribe();

    const req = httpMock.expectOne(`${API_BASE_URL}/Admin/login`);
    expect(req.request.method).toBe('POST');
    req.flush(response);

    expect(service.isAuthenticated()).toBe(true);
    expect(service.isAdmin()).toBe(true);
    expect(service.isCustomer()).toBe(false);
    expect(service.getCustomerId()).toBeNull();
    expect(service.getToken()).toBe('jwt-admin-token');
    expect(sessionStorage.getItem('userDetails')).toBeNull();
    expect(await firstValueFrom(service.isAdmin$)).toBe(true);
  });

  it('registerCustomer posts payload and surfaces extracted API errors', () => {
    const consoleSpy = vi.spyOn(console, 'error').mockImplementation(() => {});
    let errorMessage = '';

    service.registerCustomer({
      firstName: 'Bob',
      lastName: 'User',
      email: 'bob@example.com',
      password: 'Password1!'
    }).subscribe({
      error: (err: Error) => {
        errorMessage = err.message;
      }
    });

    const req = httpMock.expectOne(`${API_BASE_URL}/Customer/register`);
    expect(req.request.method).toBe('POST');
    req.flush({ message: 'A customer with this email already exists.' }, { status: 409, statusText: 'Conflict' });

    expect(errorMessage).toBe('A customer with this email already exists.');
    expect(service.isAuthenticated()).toBe(false);
    expect(consoleSpy).toHaveBeenCalled();
  });

  it('updateStoredProfile refreshes display name, email, and stored profile', () => {
    service.setSessionFromAuthResponse(mockCustomerAuthResponse());

    service.updateStoredProfile({
      ...mockProfile,
      firstName: 'Alicia',
      email: 'alicia@example.com'
    });

    expect(service.getDisplayName()).toBe('Alicia');
    expect(service.getSession()?.email).toBe('alicia@example.com');
    expect(sessionStorage.getItem('userName')).toBe('Alicia');
  });

  it('invalidates and clears expired sessions automatically', () => {
    service.setSessionFromAuthResponse({
      ...mockCustomerAuthResponse(),
      expiresAt: pastIso()
    });

    expect(service.getSession()).toBeNull();
    expect(service.isAuthenticated()).toBe(false);
    expect(service.getToken()).toBeNull();
    expect(sessionStorage.getItem('travelaway_auth_session')).toBeNull();
  });

  it('handles corrupted sessionStorage safely during service initialization', () => {
    TestBed.resetTestingModule();
    sessionStorage.setItem('travelaway_auth_session', '{not-valid-json');

    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        provideRouter([])
      ]
    });

    const freshService = TestBed.inject(AuthService);
    expect(freshService.isAuthenticated()).toBe(false);
    expect(sessionStorage.getItem('travelaway_auth_session')).toBeNull();
  });

  it('logout clears all storage keys and navigates to redirect route', () => {
    const navigateSpy = vi.spyOn(router, 'navigate').mockResolvedValue(true);
    service.setSessionFromAuthResponse(mockCustomerAuthResponse());

    service.logout('/login');

    expect(service.isAuthenticated()).toBe(false);
    expect(sessionStorage.getItem('travelaway_auth_session')).toBeNull();
    expect(sessionStorage.getItem('Role')).toBeNull();
    expect(sessionStorage.getItem('userName')).toBeNull();
    expect(sessionStorage.getItem('userDetails')).toBeNull();
    expect(navigateSpy).toHaveBeenCalledWith(['/login']);
  });
});
