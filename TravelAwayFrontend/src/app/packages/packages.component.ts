import { Component, OnInit } from '@angular/core';
import { CustomerService } from '../travelaway-services/customer-service/customer.service';
import { IPackages } from '../travelaway-interfaces/customer-interface/packages';

@Component({
  selector: 'app-packages',
  standalone: false,
  templateUrl: './packages.component.html',
  styleUrls: ['./packages.component.css']
})
export class PackagesComponent implements OnInit {
  packType: string = "";
  errorMsg: string = '';
  packages: IPackages[] = [];
  filteredPackages: IPackages[] = [];

  constructor(private _custService: CustomerService) { }

  ngOnInit(): void {
    this.getPackages();
  }

  getPackages() {
    console.log("Fetching packages..."); // Add this
    this._custService.GetPackages(this.packType).subscribe({
      next: (responseProductData) => {
        console.log("API Response:", responseProductData); // Add this
        this.packages = responseProductData;
        this.filteredPackages = responseProductData;
      },
      error: (err) => {
        console.error("API Error:", err); // Add this
        this.errorMsg = "Unable to load packages.";
      }
    });
  }
}
