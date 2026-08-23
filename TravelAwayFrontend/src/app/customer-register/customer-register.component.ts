import { Component, OnInit } from '@angular/core';
import { NgForm } from '@angular/forms';
import { Router } from '@angular/router';
import { CustomerService } from '../travelaway-services/customer-service/customer.service';

@Component({
  selector: 'app-customer-register',
  standalone: false,
  templateUrl: './customer-register.component.html',
  styleUrls: ['./customer-register.component.css']
})
export class CustomerRegisterComponent implements OnInit {
  errorMsg: string = '';

  constructor(private _custService: CustomerService, private router: Router) { }

  ngOnInit(): void { }

  submitRegisterForm(form: NgForm) {
    if (form.value.password !== form.value.cpassword) {
      alert("Passwords do not match!");
      return;
    }

    this._custService.addCustomer(
      form.value.fname,
      form.value.lname,
      form.value.email,
      form.value.password,
      form.value.gender,
      form.value.dob,
      Number.parseInt(form.value.contactno),
      form.value.address
    ).subscribe({
      next: (response) => {
        if (response) {
          alert("Registration successful! Please login.");
          this.router.navigate(['/login']);
        }
      },
      error: (err) => {
        this.errorMsg = err;
        alert("Registration failed. Please try again.");
      }
    });
  }
}
