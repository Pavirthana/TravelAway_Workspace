import { Component, OnInit } from '@angular/core';
import { NgForm } from '@angular/forms';
import { Router } from '@angular/router';
import { AdminServiceService } from '../travelaway-services/admin-service/admin-service.service';
import { ICreateHotelRequest } from '../travelaway-interfaces/customer-interface/hotel';

@Component({
  selector: 'app-hotel',
  standalone: false,
  templateUrl: './hotel.component.html',
  styleUrls: ['./hotel.component.css']
})
export class HotelComponent implements OnInit {
  hotel: ICreateHotelRequest = {
    hotelName: '',
    city: '',
    country: 'India',
    address: '',
    description: '',
    rating: 4,
    price: 4500,
    currency: 'INR',
    amenities: 'Free WiFi, Breakfast, Pool, Airport Transfer',
    contactNumber: '',
    imageUrl: '',
    maxGuestsPerRoom: 2,
    availableRooms: 10,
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

  get previewThreeNightTotal(): number {
    const base = Math.max(0, Number(this.hotel.price) || 0) * 3;
    const fee = Math.round(base * 0.05);
    const tax = Math.round((base + fee) * 0.12);
    return base + fee + tax;
  }

  submitForm(form: NgForm): void {
    this.errorMsg = '';
    this.successMsg = '';

    if (!form.valid) {
      this.errorMsg = 'Please fill in all required hotel fields correctly.';
      return;
    }

    if (Number(this.hotel.price) <= 0) {
      this.errorMsg = 'Price per night must be greater than 0.';
      return;
    }

    const payload: ICreateHotelRequest = {
      ...this.hotel,
      hotelName: this.hotel.hotelName.trim(),
      city: this.hotel.city.trim(),
      country: this.hotel.country?.trim() || undefined,
      address: this.hotel.address?.trim() || undefined,
      description: this.hotel.description?.trim() || undefined,
      amenities: this.hotel.amenities?.trim() || undefined,
      contactNumber: this.hotel.contactNumber?.trim() || undefined,
      imageUrl: this.hotel.imageUrl?.trim() || undefined,
      rating: Number(this.hotel.rating),
      price: Number(this.hotel.price),
      maxGuestsPerRoom: Number(this.hotel.maxGuestsPerRoom) || 2,
      availableRooms: Number(this.hotel.availableRooms) || 1
    };

    this.isSubmitting = true;
    this.adminService.createHotel(payload).subscribe({
      next: (created) => {
        this.isSubmitting = false;
        this.successMsg = `Hotel "${created.hotelName}" added successfully! Redirecting...`;
        setTimeout(() => this.router.navigate(['/hotel']), 800);
      },
      error: (err: Error) => {
        this.isSubmitting = false;
        this.errorMsg = err.message || 'Failed to add hotel. Please try again.';
      }
    });
  }
}
