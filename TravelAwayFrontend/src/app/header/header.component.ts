import { Component, OnDestroy, OnInit } from '@angular/core';
import { NavigationEnd, Router } from '@angular/router';
import { Subscription } from 'rxjs';
import { filter } from 'rxjs/operators';
import { AuthService } from '../travelaway-services/auth-service/auth.service';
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

  private subscriptions = new Subscription();

  constructor(
    private authService: AuthService,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.subscriptions.add(
      this.authService.session$.subscribe(session => this.applySession(session))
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

  logout(): void {
    this.isMenuOpen = false;
    this.authService.logout('/home');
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
