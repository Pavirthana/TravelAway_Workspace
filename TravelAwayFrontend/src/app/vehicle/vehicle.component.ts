import { Component, OnInit } from '@angular/core';
import { NgForm } from '@angular/forms';
import { Router } from '@angular/router';
import { AdminServiceService } from '../travelaway-services/admin-service/admin-service.service';

@Component({
  selector: 'app-vehicle',
  standalone: false,
  templateUrl: './vehicle.component.html',
  styleUrls: ['./vehicle.component.css']
})
export class VehicleComponent implements OnInit {
  errorMsg: string = '';

  constructor(private _adminService: AdminServiceService, private router: Router) { }

  ngOnInit(): void { }

  submitForm(form: NgForm) {
    this._adminService.addvehicle(
      form.value.vname,
      form.value.vtype,
      form.value.rateH,
      form.value.rateK
    ).subscribe({
      next: (responseData) => {
        if (responseData) {
          alert("Vehicle added successfully!");
          this.router.navigate(['/vehicle']);
        }
      },
      error: (responseError) => {
        alert("Failed to add vehicle. Please try again.");
      }
    });
  }
}
