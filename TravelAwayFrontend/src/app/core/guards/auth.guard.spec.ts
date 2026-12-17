import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { ActivatedRouteSnapshot, provideRouter, Router, RouterStateSnapshot, UrlTree } from '@angular/router';
import { AuthService } from '../../travelaway-services/auth-service/auth.service';
import { authGuard } from './auth.guard';

describe('authGuard', () => {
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

  it('allows activation when the user is authenticated', () => {
    authService.setSessionFromAuthResponse({
      authenticated: true,
      customerId: 7,
      firstName: 'Alice',
      lastName: 'User',
      fullName: 'Alice User',
      email: 'alice@example.com',
      role: 'Customer',
      tokenType: 'Bearer',
      token: 'valid-token',
      expiresAt: new Date(Date.now() + 60_000).toISOString()
    });

    const result = TestBed.runInInjectionContext(() => authGuard(mockRoute, mockState('/my-bookings')));
    expect(result).toBe(true);
  });

  it('redirects unauthenticated users to /login with returnUrl query parameter', () => {
    const result = TestBed.runInInjectionContext(() => authGuard(mockRoute, mockState('/my-bookings')));

    expect(result).toBeInstanceOf(UrlTree);
    expect(router.serializeUrl(result as UrlTree)).toBe('/login?returnUrl=%2Fmy-bookings');
  });
});
