import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { API_BASE_URL } from '../api.config';
import { AuthService } from '../../travelaway-services/auth-service/auth.service';

/**
 * Functional HTTP error interceptor that clears session state and redirects
 * to /login whenever the TravelAway API returns 401 Unauthorized on protected endpoints.
 */
export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  return next(req).pipe(
    catchError((error: unknown) => {
      if (error instanceof HttpErrorResponse && error.status === 401) {
        const isApiRequest = req.url.startsWith(API_BASE_URL);
        const isLoginAttempt =
          req.url.toLowerCase().includes('/login');

        if (isApiRequest && !isLoginAttempt) {
          authService.clearSession();
          const currentUrl = router.url;
          if (!currentUrl.startsWith('/login')) {
            router.navigate(['/login'], {
              queryParams: {
                returnUrl: currentUrl,
                sessionExpired: 'true'
              }
            });
          }
        }
      }

      return throwError(() => error);
    })
  );
};
