import { Component, OnInit } from '@angular/core';
import { NgForm } from '@angular/forms';
import { Router } from '@angular/router';
import { AdminServiceService } from '../travelaway-services/admin-service/admin-service.service';
import { ICreateVehicleRequest } from '../travelaway-interfaces/customer-interface/vehicle';

@Component({
  selector: 'app-vehicle',
  standalone: false,
  templateUrl: './vehicle.component.html',
  styleUrls: ['./vehicle.component.css']
})
export class VehicleComponent implements OnInit {
  vehicle: ICreateVehicleRequest = {
    vehicleName: '',
    vehicleType: 'Four-Wheeler',
    ratePerHour: 250,
    ratePerKm: 18,
    pricePerDay: 2000,
    currency: 'INR',
    seatingCapacity: 4,
    city: '',
    fuelType: 'Diesel',
    transmission: 'Manual',
    driverIncluded: true,
    imageUrl: '',
    isAvailable: true
  };

  isSubmitting: boolean = false;
  errorMsg: string = '';
  successMsg: string = '';

  constructor(
    private adminService: AdminServiceService,
    private router: Router
  ) { }

  ngOnInit(): void { }

  get effectiveDailyRate(): number {
    const daily = Number(this.vehicle.pricePerDay) || 0;
    if (daily > 0) {
      return daily;
    }
    return (Number(this.vehicle.ratePerHour) || 0) * 8;
  }

  get sampleHourlyDistanceEstimate(): number {
    const base = (Number(this.vehicle.ratePerHour) || 0) * 8 + (Number(this.vehicle.ratePerKm) || 0) * 100;
    const fee = Math.round(base * 0.05);
    const tax = Math.round((base + fee) * 0.12);
    return base + fee + tax;
  }

  submitForm(form: NgForm): void {
    this.errorMsg = '';
    this.successMsg = '';

    if (!form.valid) {
      this.errorMsg = 'Please fill in all required vehicle fields correctly.';
      return;
    }

    if (Number(this.vehicle.ratePerHour) <= 0 || Number(this.vehicle.ratePerKm) <= 0) {
      this.errorMsg = 'Hourly and per-km rates must be greater than 0.';
      return;
    }

    const payload: ICreateVehicleRequest = {
      ...this.vehicle,
      vehicleName: this.vehicle.vehicleName.trim(),
      vehicleType: this.vehicle.vehicleType.trim(),
      ratePerHour: Number(this.vehicle.ratePerHour),
      ratePerKm: Number(this.vehicle.ratePerKm),
      pricePerDay: this.effectiveDailyRate,
      seatingCapacity: Number(this.vehicle.seatingCapacity) || 4,
      city: this.vehicle.city?.trim() || undefined,
      fuelType: this.vehicle.fuelType?.trim() || undefined,
      transmission: this.vehicle.transmission?.trim() || undefined,
      imageUrl: this.vehicle.imageUrl?.trim() || undefined
    };

    this.isSubmitting = true;
    this.adminService.createVehicle(payload).subscribe({
      next: (created) => {
        this.isSubmitting = false;
        this.successMsg = `Vehicle "${created.vehicleName}" added to the fleet! Redirecting...`;
        setTimeout(() => this.router.navigate(['/vehicle']), 800);
      },
      error: (err: Error) => {
        this.isSubmitting = false;
        this.errorMsg = err.message || 'Failed to add vehicle. Please try again.';
      }
    });
  }
}
