import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { ActivatedRouteSnapshot, provideRouter, Router, RouterStateSnapshot, UrlTree } from '@angular/router';
import { AuthService } from '../../travelaway-services/auth-service/auth.service';
import { adminGuard } from './admin.guard';

describe('adminGuard', () => {
  let authService: AuthService;
  let router: Router;

  const mockRoute = {} as ActivatedRouteSnapshot;
  const mockState = (url: string) => ({ url } as RouterStateSnapshot);

  beforeEach(() => {
    sessionStorage.clear();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        provideRouter([])
      ]
    });

    authService = TestBed.inject(AuthService);
    router = TestBed.inject(Router);
  });

  afterEach(() => {
    sessionStorage.clear();
  });

  it('allows activation when authenticated with Admin role', () => {
    authService.setSessionFromAuthResponse({
      authenticated: true,
      customerId: null,
      firstName: 'TravelAway',
      lastName: 'Administrator',
      fullName: 'Administrator',
      email: 'admin@travelaway.local',
      role: 'Admin',
      tokenType: 'Bearer',
      token: 'admin-jwt',
      expiresAt: new Date(Date.now() + 60_000).toISOString()
    });

    const result = TestBed.runInInjectionContext(() => adminGuard(mockRoute, mockState('/addHotel')));
    expect(result).toBe(true);
  });

  it('redirects authenticated non-admin Customer users to /home', () => {
    authService.setSessionFromAuthResponse({
      authenticated: true,
      customerId: 12,
      firstName: 'Alice',
      lastName: 'Customer',
      fullName: 'Alice Customer',
      email: 'alice@example.com',
      role: 'Customer',
      tokenType: 'Bearer',
      token: 'customer-jwt',
      expiresAt: new Date(Date.now() + 60_000).toISOString()
    });

    const result = TestBed.runInInjectionContext(() => adminGuard(mockRoute, mockState('/addHotel')));
    expect(result).toBeInstanceOf(UrlTree);
    expect(router.serializeUrl(result as UrlTree)).toBe('/home');
  });

  it('redirects unauthenticated users to /login with returnUrl', () => {
    const result = TestBed.runInInjectionContext(() => adminGuard(mockRoute, mockState('/addVehicle')));
    expect(result).toBeInstanceOf(UrlTree);
    expect(router.serializeUrl(result as UrlTree)).toBe('/login?returnUrl=%2FaddVehicle');
  });
});
