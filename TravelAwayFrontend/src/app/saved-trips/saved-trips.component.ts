import { Component, OnDestroy, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { Subscription } from 'rxjs';
import { WishlistService } from '../travelaway-services/wishlist-service/wishlist.service';
import { IWishlistItem } from '../travelaway-interfaces/customer-interface/wishlist';

type SavedFilterTab = 'All' | 'Package' | 'Hotel' | 'Vehicle';

@Component({
  selector: 'app-saved-trips',
  standalone: false,
  templateUrl: './saved-trips.component.html',
  styleUrls: ['./saved-trips.component.css']
})
export class SavedTripsComponent implements OnInit, OnDestroy {
  activeTab: SavedFilterTab = 'All';
  items: IWishlistItem[] = [];
  isLoading: boolean = false;
  errorMsg: string = '';
  removingId: number | null = null;

  readonly skeletonItems = [1, 2, 3];
  private sub?: Subscription;

  constructor(
    private wishlistService: WishlistService,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.sub = this.wishlistService.items$.subscribe(list => {
      this.items = list;
    });
    this.refreshWishlist();
  }

  ngOnDestroy(): void {
    this.sub?.unsubscribe();
  }

  get filteredItems(): IWishlistItem[] {
    if (this.activeTab === 'All') {
      return this.items;
    }
    return this.items.filter(x => x.itemType === this.activeTab);
  }

  getCount(tab: SavedFilterTab): number {
    if (tab === 'All') {
      return this.items.length;
    }
    return this.items.filter(x => x.itemType === tab).length;
  }

  setTab(tab: SavedFilterTab): void {
    this.activeTab = tab;
  }

  refreshWishlist(): void {
    this.isLoading = true;
    this.errorMsg = '';
    this.wishlistService.loadMyWishlist().subscribe({
      next: () => {
        this.isLoading = false;
      },
      error: (err: Error) => {
        this.errorMsg = err.message || 'Unable to load your saved trips.';
        this.isLoading = false;
      }
    });
  }

  openItem(item: IWishlistItem): void {
    if (item.itemType === 'Package') {
      this.router.navigate(['/package-details', item.itemId]);
    } else if (item.itemType === 'Hotel') {
      this.router.navigate(['/hotel'], { queryParams: { hotelId: item.itemId } });
    } else {
      this.router.navigate(['/vehicle'], { queryParams: { vehicleId: item.itemId } });
    }
  }

  removeItem(item: IWishlistItem): void {
    this.removingId = item.id;
    this.wishlistService.remove(item.id, item.itemName).subscribe({
      next: () => {
        this.removingId = null;
      },
      error: () => {
        this.removingId = null;
      }
    });
  }

  getCategoryIcon(itemType: string): string {
    if (itemType === 'Hotel') return 'fa-building';
    if (itemType === 'Vehicle') return 'fa-car';
    return 'fa-suitcase';
  }
}
