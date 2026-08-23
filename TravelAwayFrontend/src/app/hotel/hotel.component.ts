import { Component, OnInit } from '@angular/core';
import { NgForm } from '@angular/forms';
import { Router } from '@angular/router';
import { AdminServiceService } from '../travelaway-services/admin-service/admin-service.service';

@Component({
  selector: 'app-hotel',
  standalone: false,
  templateUrl: './hotel.component.html',
  styleUrls: ['./hotel.component.css']
})
export class HotelComponent implements OnInit {
  errorMsg: string = '';

  constructor(private _adminService: AdminServiceService, private router: Router) { }

  ngOnInit(): void { }

  submitForm(form: NgForm) {
    this._adminService.addHotel(
      form.value.hname,
      form.value.rating,
      form.value.price,
      form.value.city
    ).subscribe({
      next: (responseHoteltData) => {
        if (responseHoteltData) {
          alert("Hotel added successfully!");
          this.router.navigate(['/hotel']);
        }
      },
      error: (err) => {
        alert("Failed to add hotel. Please try again.");
      }
    });
  }
}
