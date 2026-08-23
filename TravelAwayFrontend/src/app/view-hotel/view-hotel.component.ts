import { Component, OnInit } from '@angular/core';
import { AdminServiceService } from '../travelaway-services/admin-service/admin-service.service';
import { IHotel } from '../travelaway-interfaces/customer-interface/hotel';

@Component({
  selector: 'app-view-hotel',
  standalone: false,
  templateUrl: './view-hotel.component.html',
  styleUrls: ['./view-hotel.component.css']
})
export class ViewHotelComponent implements OnInit {
  hotels: IHotel[] = [];
  errorMsg: string = '';

  constructor(private _adminService: AdminServiceService) { }

  ngOnInit(): void {
    this.getHotels();
  }

  getHotels() {
    this._adminService.GetHotels().subscribe({
      next: (responseData) => {
        this.hotels = responseData;
      },
      error: (responseError) => {
        this.hotels = [];
        this.errorMsg = "Unable to fetch hotel records from the backend API.";
      }
    });
  }
}
