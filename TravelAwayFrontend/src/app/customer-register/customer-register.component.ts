import { Component, OnInit } from '@angular/core';
import { NgForm } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../travelaway-services/auth-service/auth.service';

@Component({
  selector: 'app-customer-register',
  standalone: false,
  templateUrl: './customer-register.component.html',
  styleUrls: ['./customer-register.component.css']
})
export class CustomerRegisterComponent implements OnInit {
  firstName: string = '';
  lastName: string = '';
  email: string = '';
  password: string = '';
  confirmPassword: string = '';
  dob: string = '';
  gender: string = '';
  contactno: string = '';
  address: string = '';

  isSubmitting: boolean = false;
  errorMsg: string = '';
  successMsg: string = '';

  readonly emailPattern = '^[^\\s@]+@[^\\s@]+\\.[^\\s@]{2,}$';
  readonly phonePattern = '^[0-9]{10,15}$';
  readonly maxDob: string = new Date().toISOString().split('T')[0];

  constructor(
    private authService: AuthService,
    private router: Router
  ) { }

  ngOnInit(): void { }

  get passwordsMismatch(): boolean {
    return this.confirmPassword.length > 0 && this.password !== this.confirmPassword;
  }

  submitRegisterForm(form: NgForm): void {
    this.errorMsg = '';
    this.successMsg = '';

    if (!form.valid) {
      this.errorMsg = 'Please fix the highlighted fields before submitting.';
      return;
    }

    if (this.password !== this.confirmPassword) {
      this.errorMsg = 'Passwords do not match.';
      return;
    }

    if (this.dob && this.dob > this.maxDob) {
      this.errorMsg = 'Date of birth cannot be in the future.';
      return;
    }

    const numericPhone = Number(this.contactno.replace(/\D/g, ''));
    this.isSubmitting = true;

    this.authService.registerCustomer({
      firstName: this.firstName.trim(),
      lastName: this.lastName.trim(),
      email: this.email.trim(),
      password: this.password,
      gender: this.gender,
      contactno: isNaN(numericPhone) ? 0 : numericPhone,
      phoneNumber: this.contactno.trim(),
      address: this.address.trim(),
      dateOfBirth: this.dob || undefined
    }).subscribe({
      next: (authRes) => {
        this.isSubmitting = false;
        if (authRes?.token) {
          this.authService.setSessionFromAuthResponse(authRes);
          this.successMsg = `Welcome, ${authRes.firstName || authRes.email}! Account created and signed in. Redirecting...`;
          setTimeout(() => this.router.navigate(['/packages']), 800);
        } else {
          this.successMsg = `Account created for ${authRes.email}! Redirecting to sign in...`;
          setTimeout(() => this.router.navigate(['/login']), 900);
        }
      },
      error: (err: Error) => {
        this.isSubmitting = false;
        this.errorMsg = err.message || 'Registration failed. Please check your details and try again.';
      }
    });
  }
}
