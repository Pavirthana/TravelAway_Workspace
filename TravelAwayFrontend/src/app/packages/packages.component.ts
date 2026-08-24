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
    this._custService.GetPackages(this.packType).subscribe({
      next: (responseProductData) => {
        console.log("Packages received in component:", responseProductData);
        this.packages = responseProductData;
        this.filteredPackages = responseProductData;
      },
      error: (responseProductError) => {
        console.error("Component Error:", responseProductError);
        this.errorMsg = "Unable to load tour packages. Please check API connection.";
      }
    });
  }
}
