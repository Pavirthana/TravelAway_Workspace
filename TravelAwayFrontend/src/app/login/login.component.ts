import { Component, OnInit } from '@angular/core';
import { NgForm } from '@angular/forms';
import { Router } from '@angular/router';
import { CustomerService } from '../travelaway-services/customer-service/customer.service';
import { AdminServiceService } from '../travelaway-services/admin-service/admin-service.service';

@Component({
  selector: 'app-login',
  standalone: false,
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css']
})
export class LoginComponent implements OnInit {
  errorMsg: string = '';

  constructor(
    private _custService: CustomerService,
    private _adminService: AdminServiceService,
    private router: Router
  ) { }

  ngOnInit(): void { }

  submitLoginForm(form: NgForm) {
    if (form.value.role === "admin") {
      this._adminService.CheckLogin(form.value.email, form.value.password).subscribe({
        next: (responseLoginStatus) => {
          if (responseLoginStatus) {
            sessionStorage.setItem('userName', form.value.email);
            sessionStorage.setItem('Role', 'Admin');
            this.router.navigate(['/home']);
          } else {
            this.errorMsg = "Invalid Admin credentials (Default: admin@infosys.com / admin)";
          }
        },
        error: (err) => {
          this.errorMsg = "Server connection error. Please verify the Web API is running.";
        }
      });
    } else {
      this._custService.CheckLogin(form.value.email, form.value.password).subscribe({
        next: (responseLoginStatus: any) => {
          if (responseLoginStatus) {
            sessionStorage.setItem('userName', form.value.email);
            sessionStorage.setItem('Role', 'Customer');
            sessionStorage.setItem('userDetails', JSON.stringify(responseLoginStatus));
            this.router.navigate(['/home']);
          } else {
            this.errorMsg = "Invalid customer email or password.";
          }
        },
        error: (err) => {
          this.errorMsg = "Server connection error. Please verify the Web API is running.";
        }
      });
    }
  }
}
