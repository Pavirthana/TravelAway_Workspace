import { Component, OnInit } from '@angular/core';
import { AdminServiceService } from '../travelaway-services/admin-service/admin-service.service';
import { IVehicle } from '../travelaway-interfaces/customer-interface/vehicle';

@Component({
  selector: 'app-view-vehicle',
  standalone: false,
  templateUrl: './view-vehicle.component.html',
  styleUrls: ['./view-vehicle.component.css']
})
export class ViewVehicleComponent implements OnInit {
  vehicles: IVehicle[] = [];
  errorMsg: string = '';

  constructor(private _adminService: AdminServiceService) { }

  ngOnInit(): void {
    this.getVehicles();
  }

  getVehicles() {
    this._adminService.GetVehicles().subscribe({
      next: (responseData) => {
        this.vehicles = responseData;
      },
      error: (responseError) => {
        this.vehicles = [];
        this.errorMsg = "Unable to fetch vehicle records from the backend API.";
      }
    });
  }
}
