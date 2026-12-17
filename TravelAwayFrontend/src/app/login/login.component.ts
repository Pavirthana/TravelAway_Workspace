import { Component, OnInit } from '@angular/core';
import { NgForm } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { AuthService } from '../travelaway-services/auth-service/auth.service';
import { ToastService } from '../travelaway-services/toast-service/toast.service';

@Component({
  selector: 'app-login',
  standalone: false,
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css']
})
export class LoginComponent implements OnInit {
  email: string = '';
  password: string = '';
  role: 'customer' | 'admin' = 'customer';
  showPassword: boolean = false;

  isSubmitting: boolean = false;
  errorMsg: string = '';
  successMsg: string = '';
  sessionNotice: string = '';
  bookingReturnNotice: string = '';
  returnUrl: string = '';

  readonly emailPattern = '^[^\\s@]+@[^\\s@]+\\.[^\\s@]{2,}$';

  constructor(
    private authService: AuthService,
    private toastService: ToastService,
    private route: ActivatedRoute,
    private router: Router
  ) { }

  ngOnInit(): void {
    const params = this.route.snapshot.queryParamMap;
    this.returnUrl = params.get('returnUrl') || '';
    if (params.get('sessionExpired') === 'true') {
      this.sessionNotice = 'Your session expired or was unauthorized. Please sign in again.';
    } else if (this.isBookingReturnUrl(this.returnUrl)) {
      this.bookingReturnNotice = 'Sign in to continue your booking — your selected dates, guests, and preferences are preserved.';
    }
  }

  togglePasswordVisibility(): void {
    this.showPassword = !this.showPassword;
  }

  submitLoginForm(form: NgForm): void {
    this.errorMsg = '';
    this.successMsg = '';
    this.sessionNotice = '';

    if (!form.valid) {
      this.errorMsg = 'Please enter a valid email address and password.';
      return;
    }

    const trimmedEmail = this.email.trim();
    this.isSubmitting = true;

    const login$ = this.role === 'admin'
      ? this.authService.loginAdmin({ email: trimmedEmail, password: this.password })
      : this.authService.loginCustomer({ email: trimmedEmail, password: this.password });

    login$.subscribe({
      next: (response) => {
        this.isSubmitting = false;
        if (response?.authenticated && response?.token) {
          const targetRoute = this.resolvePostLoginRoute();
          const welcomeName = response.firstName || response.fullName || response.email;
          this.successMsg = this.role === 'admin'
            ? 'Admin sign-in successful! Redirecting...'
            : `Welcome back, ${welcomeName}! Redirecting...`;
          this.toastService.success(
            this.role === 'admin'
              ? 'Signed in as Administrator.'
              : `Welcome back, ${welcomeName}!`,
            'Signed In'
          );
          setTimeout(() => this.router.navigateByUrl(targetRoute), 350);
        } else {
          this.errorMsg = 'Invalid credentials. Please try again.';
          this.toastService.error(this.errorMsg, 'Sign In Failed');
        }
      },
      error: (err: Error) => {
        this.isSubmitting = false;
        this.errorMsg = err.message || 'Invalid email or password.';
        this.toastService.error(this.errorMsg, 'Sign In Failed');
      }
    });
  }

  private resolvePostLoginRoute(): string {
    if (this.returnUrl && this.returnUrl.startsWith('/') && !this.returnUrl.startsWith('/login')) {
      return this.returnUrl;
    }
    return this.role === 'admin' ? '/hotel' : '/packages';
  }

  private isBookingReturnUrl(url: string): boolean {
    return url.startsWith('/hotel') ||
      url.startsWith('/vehicle') ||
      url.startsWith('/package-details') ||
      url.startsWith('/packdetails');
  }
}
