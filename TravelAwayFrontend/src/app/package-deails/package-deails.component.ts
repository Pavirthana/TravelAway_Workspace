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
  className: string = '';
  btn: string = '';

  constructor(
    private route: ActivatedRoute,
    private _custService: CustomerService,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.id = this.route.snapshot.paramMap.get('id') || '';
    this.getPackages();
  }

  getPackages() {
    this._custService.GetPackageById(this.id).subscribe({
      next: (responseProductData) => {
        this.package = responseProductData;
      },
      error: (responseProductError) => {
        this.package = null;
        this.errorMsg = responseProductError;
      }
    });
  }

  bookPackage() {
    alert("Thank you for your interest! Booking confirmed for " + this.package?.packageName);
    this.router.navigate(['/packages']);
  }
}
