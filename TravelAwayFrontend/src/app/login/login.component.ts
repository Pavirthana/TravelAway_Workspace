import { Component, OnInit } from '@angular/core';
import { NgForm } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { AuthService } from '../travelaway-services/auth-service/auth.service';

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
  private returnUrl: string = '';

  readonly emailPattern = '^[^\\s@]+@[^\\s@]+\\.[^\\s@]{2,}$';

  constructor(
    private authService: AuthService,
    private route: ActivatedRoute,
    private router: Router
  ) { }

  ngOnInit(): void {
    const params = this.route.snapshot.queryParamMap;
    this.returnUrl = params.get('returnUrl') || '';
    if (params.get('sessionExpired') === 'true') {
      this.sessionNotice = 'Your session expired or was unauthorized. Please sign in again.';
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
          this.successMsg = this.role === 'admin'
            ? 'Admin sign-in successful! Redirecting...'
            : `Welcome back, ${response.firstName || response.fullName || response.email}! Redirecting...`;
          setTimeout(() => this.router.navigateByUrl(targetRoute), 500);
        } else {
          this.errorMsg = 'Invalid credentials. Please try again.';
        }
      },
      error: (err: Error) => {
        this.isSubmitting = false;
        this.errorMsg = err.message || 'Invalid email or password.';
      }
    });
  }

  private resolvePostLoginRoute(): string {
    if (this.returnUrl && this.returnUrl.startsWith('/') && !this.returnUrl.startsWith('/login')) {
      return this.returnUrl;
    }
    return this.role === 'admin' ? '/hotel' : '/packages';
  }
}
