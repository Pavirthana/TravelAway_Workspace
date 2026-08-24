import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { CustomerService } from '../travelaway-services/customer-service/customer.service';
import { IPackages } from '../travelaway-interfaces/customer-interface/packages';

@Component({
  selector: 'app-package-deails',
  standalone: false,
  templateUrl: './package-deails.component.html',
  styleUrls: ['./package-deails.component.css']
})
export class PackageDeailsComponent implements OnInit {
  id: string = '';
  package: IPackages | null = null;
  errorMsg: string = '';

  constructor(
    private route: ActivatedRoute,
    private _custService: CustomerService,
    private router: Router
  ) { }

  ngOnInit(): void {
    // Reactively extract the :id parameter from the URL
    this.route.paramMap.subscribe(params => {
      this.id = params.get('id') || '';
      console.log("Package Details Route ID:", this.id);

      if (this.id) {
        this.fetchPackageDetails();
      } else {
        this.errorMsg = "No package ID provided in the URL.";
      }
    });
  }

  fetchPackageDetails() {
    this._custService.GetPackageById(this.id).subscribe({
      next: (responseProductData) => {
        console.log("Package Details Loaded Successfully:", responseProductData);
        this.package = responseProductData;
      },
      error: (err) => {
        console.error("Failed to load package details:", err);
        this.package = null;
        this.errorMsg = "Unable to load package details. Please try again.";
      }
    });
  }

  bookPackage() {
    alert(`Thank you! Your booking for ${this.package?.packageName || 'this tour'} has been recorded.`);
    this.router.navigate(['/packages']);
  }
}
