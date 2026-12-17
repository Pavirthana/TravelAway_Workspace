import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Router } from '@angular/router';
import { BehaviorSubject, EMPTY, Observable, throwError } from 'rxjs';
import { catchError, map, tap } from 'rxjs/operators';
import { API_BASE_URL } from '../../core/api.config';
import { ReviewItemType } from '../../travelaway-interfaces/customer-interface/review';
import {
  IWishlistItem,
  IWishlistToggleResponse
} from '../../travelaway-interfaces/customer-interface/wishlist';
import { AuthService } from '../auth-service/auth.service';
import { ToastService } from '../toast-service/toast.service';
import { extractHttpErrorMessage } from '../customer-service/customer.service';

@Injectable({
  providedIn: 'root'
})
export class WishlistService {
  private readonly baseUrl = `${API_BASE_URL}/wishlist`;
  private readonly itemsSubject = new BehaviorSubject<IWishlistItem[]>([]);
  private hasLoadedForCustomerId: number | null = null;

  readonly items$: Observable<IWishlistItem[]> = this.itemsSubject.asObservable();
  readonly count$: Observable<number> = this.items$.pipe(map(list => list.length));

  constructor(
    private http: HttpClient,
    private authService: AuthService,
    private toastService: ToastService,
    private router: Router
  ) {
    this.authService.session$.subscribe(session => {
      if (session && session.role.toLowerCase() === 'customer' && session.customerId) {
        if (this.hasLoadedForCustomerId !== session.customerId) {
          this.hasLoadedForCustomerId = session.customerId;
          this.loadMyWishlist().subscribe({ error: () => { /* handled gracefully */ } });
        }
      } else {
        this.hasLoadedForCustomerId = null;
        this.itemsSubject.next([]);
      }
    });
  }

  get currentItems(): IWishlistItem[] {
    return this.itemsSubject.value;
  }

  isSaved(itemType: ReviewItemType, itemId: number): boolean {
    return this.itemsSubject.value.some(
      w => w.itemType.toLowerCase() === itemType.toLowerCase() && w.itemId === itemId
    );
  }

  loadMyWishlist(): Observable<IWishlistItem[]> {
    if (!this.authService.isCustomer() || !this.authService.getCustomerId()) {
      this.itemsSubject.next([]);
      return EMPTY;
    }

    return this.http.get<IWishlistItem[]>(`${this.baseUrl}/me`).pipe(
      tap(items => this.itemsSubject.next(items || [])),
      catchError(this.handleError)
    );
  }

  toggle(itemType: ReviewItemType, itemId: number, itemName?: string): Observable<IWishlistToggleResponse> {
    if (!this.authService.isCustomer() || !this.authService.getCustomerId()) {
      this.toastService.info(
        'Sign in with a customer account to save trips to your wishlist.',
        'Sign In to Save',
        3500
      );
      this.router.navigate(['/login'], { queryParams: { returnUrl: this.router.url } });
      return EMPTY;
    }

    return this.http.post<IWishlistToggleResponse>(`${this.baseUrl}/toggle`, { itemType, itemId }).pipe(
      tap(res => {
        const current = this.itemsSubject.value;
        if (res.saved && res.item) {
          const withoutDup = current.filter(
            x => !(x.itemType.toLowerCase() === itemType.toLowerCase() && x.itemId === itemId)
          );
          this.itemsSubject.next([res.item, ...withoutDup]);
          this.toastService.success(
            `Saved "${itemName || res.item.itemName}" to your wishlist.`,
            'Trip Saved',
            2600
          );
        } else {
          this.itemsSubject.next(
            current.filter(
              x => !(x.itemType.toLowerCase() === itemType.toLowerCase() && x.itemId === itemId)
            )
          );
          this.toastService.info(
            `Removed "${itemName || itemType}" from saved trips.`,
            'Removed from Saved',
            2400
          );
        }
      }),
      catchError(err => {
        const msg = extractHttpErrorMessage(err);
        this.toastService.error(msg, 'Wishlist Error');
        return throwError(() => new Error(msg));
      })
    );
  }

  remove(id: number, itemName?: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`).pipe(
      tap(() => {
        this.itemsSubject.next(this.itemsSubject.value.filter(x => x.id !== id));
        this.toastService.info(
          `Removed "${itemName || 'trip'}" from saved trips.`,
          'Removed from Saved',
          2400
        );
      }),
      catchError(err => {
        const msg = extractHttpErrorMessage(err);
        this.toastService.error(msg, 'Remove Failed');
        return throwError(() => new Error(msg));
      })
    );
  }

  private handleError = (error: HttpErrorResponse): Observable<never> => {
    return throwError(() => new Error(extractHttpErrorMessage(error)));
  };
}
