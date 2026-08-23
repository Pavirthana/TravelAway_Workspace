import { Component, OnInit } from '@angular/core';
import { NgForm } from '@angular/forms';
import { Router } from '@angular/router';
import { CustomerService } from '../travelaway-services/customer-service/customer.service';
import { DatePipe } from '@angular/common';

@Component({
  selector: 'app-edit-profile',
  standalone: false,
  templateUrl: './edit-profile.component.html',
  styleUrls: ['./edit-profile.component.css']
})
export class EditProfileComponent implements OnInit {
  errorMsg: string = '';
  customerId: string = '';
  firstName: string = '';
  lastName: string = '';
  emailId: string = '';
  password: string = '';
  cpassword: string = '';
  dob: string = '';
  gender: string = '';
  contactno: number = 0;
  cusaddress: string = '';

  constructor(
    private _custService: CustomerService,
    private router: Router,
    public datepipe: DatePipe
  ) { }

  ngOnInit(): void {
    const userDetails = sessionStorage.getItem("userDetails");
    if (userDetails) {
      const obj = JSON.parse(userDetails);
      this.dob = this.datepipe.transform(new Date(obj.dob), 'yyyy-MM-dd') || obj.dob;
      this.gender = obj.gender;
      this.customerId = obj.customerId;
      this.cusaddress = obj.cusaddress;
      this.contactno = obj.contactno;
      this.password = obj.password;
      this.cpassword = obj.password;
      this.emailId = obj.emailId;
      this.firstName = obj.firstName;
      this.lastName = obj.lastName;
    }
  }

  submitUpdateForm(form: NgForm) {
    this._custService.updateCustomer(
      this.customerId,
      this.firstName,
      this.lastName,
      this.emailId,
      this.password,
      this.gender,
      this.dob,
      this.contactno,
      this.cusaddress
    ).subscribe({
      next: (response) => {
        if (response) {
          alert("Profile updated successfully!");
          const obj = {
            customerId: this.customerId,
            dob: this.dob,
            gender: this.gender,
            cusaddress: this.cusaddress,
            contactno: this.contactno,
            password: this.password,
            emailId: this.emailId,
            firstName: this.firstName,
            lastName: this.lastName
          };
          sessionStorage.setItem("userDetails", JSON.stringify(obj));
        }
      },
      error: (err) => {
        this.errorMsg = err;
        alert("Failed to update profile. Please try again.");
      }
    });
  }
}
