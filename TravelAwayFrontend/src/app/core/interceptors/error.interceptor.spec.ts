import { TestBed } from '@angular/core/testing';
import { HttpClient, HttpErrorResponse, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter, Router } from '@angular/router';
import { API_BASE_URL } from '../api.config';
import { AuthService } from '../../travelaway-services/auth-service/auth.service';
import { errorInterceptor } from './error.interceptor';

describe('errorInterceptor', () => {
  let http: HttpClient;
  let httpMock: HttpTestingController;
  let authService: AuthService;
  let router: Router;

  const seedAuthenticatedSession = () => {
    authService.setSessionFromAuthResponse({
      authenticated: true,
      customerId: 1,
      firstName: 'Alice',
      lastName: 'User',
      fullName: 'Alice User',
      email: 'alice@example.com',
      role: 'Customer',
      tokenType: 'Bearer',
      token: 'active-jwt',
      expiresAt: new Date(Date.now() + 60_000).toISOString()
    });
  };

  beforeEach(() => {
    sessionStorage.clear();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([errorInterceptor])),
        provideHttpClientTesting(),
        provideRouter([])
      ]
    });

    http = TestBed.inject(HttpClient);
    httpMock = TestBed.inject(HttpTestingController);
    authService = TestBed.inject(AuthService);
    router = TestBed.inject(Router);
  });

  afterEach(() => {
    httpMock.verify();
    sessionStorage.clear();
    vi.restoreAllMocks();
  });

  it('clears session and redirects to /login on 401 from protected API endpoints', () => {
    seedAuthenticatedSession();
    vi.spyOn(router, 'url', 'get').mockReturnValue('/my-bookings');
    const navigateSpy = vi.spyOn(router, 'navigate').mockResolvedValue(true);
    let capturedError: HttpErrorResponse | undefined;

    http.get(`${API_BASE_URL}/bookings/me`).subscribe({
      error: err => {
        capturedError = err;
      }
    });

    const req = httpMock.expectOne(`${API_BASE_URL}/bookings/me`);
    req.flush({ message: 'Token expired' }, { status: 401, statusText: 'Unauthorized' });

    expect(capturedError?.status).toBe(401);
    expect(authService.isAuthenticated()).toBe(false);
    expect(navigateSpy).toHaveBeenCalledWith(['/login'], {
      queryParams: {
        returnUrl: '/my-bookings',
        sessionExpired: 'true'
      }
    });
  });

  it('does not clear session or redirect on 401 from login endpoints', () => {
    seedAuthenticatedSession();
    const clearSpy = vi.spyOn(authService, 'clearSession');
    const navigateSpy = vi.spyOn(router, 'navigate').mockResolvedValue(true);

    http.post(`${API_BASE_URL}/Customer/login`, { email: 'a@b.com', password: 'bad' }).subscribe({
      error: () => {}
    });

    const req = httpMock.expectOne(`${API_BASE_URL}/Customer/login`);
    req.flush({ message: 'Invalid credentials' }, { status: 401, statusText: 'Unauthorized' });

    expect(clearSpy).not.toHaveBeenCalled();
    expect(navigateSpy).not.toHaveBeenCalled();
  });

  it('does not clear session or redirect on 401 from external URLs', () => {
    seedAuthenticatedSession();
    const clearSpy = vi.spyOn(authService, 'clearSession');
    const navigateSpy = vi.spyOn(router, 'navigate').mockResolvedValue(true);

    http.get('https://external.example.com/secure').subscribe({
      error: () => {}
    });

    const req = httpMock.expectOne('https://external.example.com/secure');
    req.flush('Unauthorized', { status: 401, statusText: 'Unauthorized' });

    expect(clearSpy).not.toHaveBeenCalled();
    expect(navigateSpy).not.toHaveBeenCalled();
    expect(authService.isAuthenticated()).toBe(true);
  });

  it('clears session without duplicate redirect when already on /login', () => {
    seedAuthenticatedSession();
    vi.spyOn(router, 'url', 'get').mockReturnValue('/login?sessionExpired=true');
    const navigateSpy = vi.spyOn(router, 'navigate').mockResolvedValue(true);

    http.get(`${API_BASE_URL}/bookings/me`).subscribe({
      error: () => {}
    });

    const req = httpMock.expectOne(`${API_BASE_URL}/bookings/me`);
    req.flush({}, { status: 401, statusText: 'Unauthorized' });

    expect(authService.isAuthenticated()).toBe(false);
    expect(navigateSpy).not.toHaveBeenCalled();
  });

  it('does not clear session or redirect on non-401 errors such as 403 or 500', () => {
    seedAuthenticatedSession();
    const clearSpy = vi.spyOn(authService, 'clearSession');
    const navigateSpy = vi.spyOn(router, 'navigate').mockResolvedValue(true);

    http.get(`${API_BASE_URL}/Admin/hotels`).subscribe({
      error: () => {}
    });

    const req = httpMock.expectOne(`${API_BASE_URL}/Admin/hotels`);
    req.flush({ message: 'Forbidden' }, { status: 403, statusText: 'Forbidden' });

    expect(clearSpy).not.toHaveBeenCalled();
    expect(navigateSpy).not.toHaveBeenCalled();
    expect(authService.isAuthenticated()).toBe(true);
  });
});
