import { TestBed } from '@angular/core/testing';
import { HttpClient, HttpHeaders, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
import { API_BASE_URL } from '../api.config';
import { AuthService } from '../../travelaway-services/auth-service/auth.service';
import { authInterceptor } from './auth.interceptor';

describe('authInterceptor', () => {
  let http: HttpClient;
  let httpMock: HttpTestingController;
  let authService: AuthService;

  beforeEach(() => {
    sessionStorage.clear();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([authInterceptor])),
        provideHttpClientTesting(),
        provideRouter([])
      ]
    });

    http = TestBed.inject(HttpClient);
    httpMock = TestBed.inject(HttpTestingController);
    authService = TestBed.inject(AuthService);
  });

  afterEach(() => {
    httpMock.verify();
    sessionStorage.clear();
  });

  it('attaches Authorization Bearer header to requests targeting API_BASE_URL when authenticated', () => {
    authService.setSessionFromAuthResponse({
      authenticated: true,
      customerId: 1,
      firstName: 'Alice',
      lastName: 'User',
      fullName: 'Alice User',
      email: 'alice@example.com',
      role: 'Customer',
      tokenType: 'Bearer',
      token: 'secret-jwt-token',
      expiresAt: new Date(Date.now() + 60_000).toISOString()
    });

    http.get(`${API_BASE_URL}/bookings/me`).subscribe();

    const req = httpMock.expectOne(`${API_BASE_URL}/bookings/me`);
    expect(req.request.headers.get('Authorization')).toBe('Bearer secret-jwt-token');
    req.flush([]);
  });

  it('does not attach Authorization header to external URLs', () => {
    authService.setSessionFromAuthResponse({
      authenticated: true,
      customerId: 1,
      firstName: 'Alice',
      lastName: 'User',
      fullName: 'Alice User',
      email: 'alice@example.com',
      role: 'Customer',
      tokenType: 'Bearer',
      token: 'secret-jwt-token',
      expiresAt: new Date(Date.now() + 60_000).toISOString()
    });

    http.get('https://third-party.example.com/public-feed').subscribe();

    const req = httpMock.expectOne('https://third-party.example.com/public-feed');
    expect(req.request.headers.has('Authorization')).toBe(false);
    req.flush({});
  });

  it('does not attach Authorization header when unauthenticated', () => {
    http.get(`${API_BASE_URL}/packages`).subscribe();

    const req = httpMock.expectOne(`${API_BASE_URL}/packages`);
    expect(req.request.headers.has('Authorization')).toBe(false);
    req.flush({ items: [], totalCount: 0, page: 1, pageSize: 20 });
  });

  it('preserves an existing Authorization header if already set on the request', () => {
    authService.setSessionFromAuthResponse({
      authenticated: true,
      customerId: 1,
      firstName: 'Alice',
      lastName: 'User',
      fullName: 'Alice User',
      email: 'alice@example.com',
      role: 'Customer',
      tokenType: 'Bearer',
      token: 'session-token',
      expiresAt: new Date(Date.now() + 60_000).toISOString()
    });

    http.get(`${API_BASE_URL}/bookings/me`, {
      headers: new HttpHeaders({ Authorization: 'Bearer custom-override' })
    }).subscribe();

    const req = httpMock.expectOne(`${API_BASE_URL}/bookings/me`);
    expect(req.request.headers.get('Authorization')).toBe('Bearer custom-override');
    req.flush([]);
  });
});
