import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { CustomerService } from '../travelaway-services/customer-service/customer.service';
import { IPackages } from '../travelaway-interfaces/customer-interface/packages';

type SearchTab = 'packages' | 'hotels' | 'vehicles';

@Component({
  selector: 'app-home',
  standalone: false,
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.css']
})
export class HomeComponent implements OnInit {
  activeTab: SearchTab = 'packages';

  // Unified real-life travel search inputs
  destination: string = '';
  category: string = '';
  startDate: string = '';
  endDate: string = '';
  guests: number = 2;
  rooms: number = 1;
  searchError: string = '';

  // Live featured packages
  featuredPackages: IPackages[] = [];
  isLoadingFeatured: boolean = false;
  featuredError: string = '';

  readonly quickDestinations: string[] = ['Goa', 'Swiss Alps', 'Paris', 'Kerala'];

  constructor(
    private customerService: CustomerService,
    private router: Router
  ) { }

  ngOnInit(): void {
    const today = new Date();
    const start = new Date(today.getFullYear(), today.getMonth(), today.getDate() + 7);
    const end = new Date(today.getFullYear(), today.getMonth(), today.getDate() + 11);
    this.startDate = this.formatDate(start);
    this.endDate = this.formatDate(end);

    this.loadFeaturedPackages();
  }

  setTab(tab: SearchTab): void {
    this.activeTab = tab;
    this.category = '';
    this.searchError = '';
  }

  onSearch(): void {
    this.searchError = '';

    if (this.startDate && this.endDate && this.endDate <= this.startDate) {
      this.searchError = 'Return / check-out date must be after the start / check-in date.';
      return;
    }

    const queryParams: Record<string, any> = {};
    if (this.destination.trim()) {
      queryParams['searchTerm'] = this.destination.trim();
    }
    if (this.startDate) {
      queryParams['startDate'] = this.startDate;
    }
    if (this.endDate) {
      queryParams['endDate'] = this.endDate;
    }
    if (this.guests > 0) {
      queryParams['guests'] = this.guests;
    }

    if (this.activeTab === 'packages') {
      if (this.category) {
        queryParams['packageType'] = this.category;
      }
      this.router.navigate(['/packages'], { queryParams });
    } else if (this.activeTab === 'hotels') {
      if (this.destination.trim()) {
        queryParams['city'] = this.destination.trim();
      }
      if (this.rooms > 0) {
        queryParams['rooms'] = this.rooms;
      }
      this.router.navigate(['/hotel'], { queryParams });
    } else {
      if (this.category) {
        queryParams['vehicleType'] = this.category;
      }
      this.router.navigate(['/vehicle'], { queryParams });
    }
  }

  searchQuickDestination(place: string): void {
    this.router.navigate(['/packages'], {
      queryParams: {
        searchTerm: place,
        startDate: this.startDate,
        endDate: this.endDate,
        guests: this.guests
      }
    });
  }

  loadFeaturedPackages(): void {
    this.isLoadingFeatured = true;
    this.featuredError = '';

    this.customerService.searchPackages({ page: 1, pageSize: 3, sortBy: 'rating', sortDescending: true }).subscribe({
      next: (paged) => {
        this.featuredPackages = paged.items || [];
        this.isLoadingFeatured = false;
      },
      error: (err: Error) => {
        this.featuredPackages = [];
        this.featuredError = err.message || 'Unable to load featured packages right now.';
        this.isLoadingFeatured = false;
      }
    });
  }

  getEstimatedTotal(pack: IPackages): number {
    return (pack.price || 0) * Math.max(1, this.guests || 1);
  }

  private formatDate(date: Date): string {
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');
    return `${year}-${month}-${day}`;
  }
}
