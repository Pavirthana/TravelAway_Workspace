import { Component, OnDestroy, OnInit } from '@angular/core';
import { NavigationEnd, Router } from '@angular/router';
import { Subscription } from 'rxjs';
import { filter } from 'rxjs/operators';
import { AuthService } from '../travelaway-services/auth-service/auth.service';
import {
  CurrencyCode,
  CurrencyService,
  ICurrencyOption
} from '../travelaway-services/currency-service/currency.service';
import { ToastService } from '../travelaway-services/toast-service/toast.service';
import { WishlistService } from '../travelaway-services/wishlist-service/wishlist.service';
import { TripCartService } from '../travelaway-services/trip-cart-service/trip-cart.service';
import { PwaService } from '../travelaway-services/pwa-service/pwa.service';
import { IAuthSession } from '../travelaway-interfaces/customer-interface/customer';

@Component({
  selector: 'app-header',
  standalone: false,
  templateUrl: './header.component.html',
  styleUrls: ['./header.component.css']
})
export class HeaderComponent implements OnInit, OnDestroy {
  admin: boolean = false;
  customer: boolean = false;
  normal: boolean = true;
  userDisplayName: string = '';
  isMenuOpen: boolean = false;
  savedCount: number = 0;
  cartCount: number = 0;
  isOnline: boolean = true;

  selectedCurrency: CurrencyCode = 'INR';
  readonly currencies: readonly ICurrencyOption[];

  private subscriptions = new Subscription();

  constructor(
    private authService: AuthService,
    private currencyService: CurrencyService,
    private toastService: ToastService,
    private wishlistService: WishlistService,
    private tripCartService: TripCartService,
    private pwaService: PwaService,
    private router: Router
  ) {
    this.currencies = this.currencyService.currencies;
    this.selectedCurrency = this.currencyService.current.code;
  }

  ngOnInit(): void {
    this.subscriptions.add(
      this.authService.session$.subscribe(session => this.applySession(session))
    );

    this.subscriptions.add(
      this.currencyService.currency$.subscribe(option => {
        this.selectedCurrency = option.code;
      })
    );

    this.subscriptions.add(
      this.wishlistService.count$.subscribe(count => {
        this.savedCount = count;
      })
    );

    this.subscriptions.add(
      this.tripCartService.count$.subscribe(count => {
        this.cartCount = count;
      })
    );

    this.subscriptions.add(
      this.pwaService.isOnline$.subscribe(online => {
        this.isOnline = online;
      })
    );

    this.subscriptions.add(
      this.router.events
        .pipe(filter((event): event is NavigationEnd => event instanceof NavigationEnd))
        .subscribe(() => {
          this.isMenuOpen = false;
          this.applySession(this.authService.getSession());
        })
    );
  }

  ngOnDestroy(): void {
    this.subscriptions.unsubscribe();
  }

  toggleMenu(): void {
    this.isMenuOpen = !this.isMenuOpen;
  }

  onCurrencyChange(code: CurrencyCode): void {
    this.currencyService.setCurrency(code);
    const active = this.currencyService.current;
    this.toastService.info(`Display prices switched to ${active.label}.`, 'Currency Updated', 2600);
  }

  logout(): void {
    this.isMenuOpen = false;
    this.authService.logout('/home');
    this.toastService.info('You have been signed out safely.', 'Signed Out', 3000);
  }

  private applySession(session: IAuthSession | null): void {
    if (!session) {
      this.normal = true;
      this.customer = false;
      this.admin = false;
      this.userDisplayName = '';
      return;
    }

    const role = (session.role || '').toLowerCase();
    this.admin = role === 'admin';
    this.customer = role === 'customer';
    this.normal = !this.admin && !this.customer;
    this.userDisplayName = session.displayName || session.email;
  }
}
