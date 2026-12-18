import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { finalize } from 'rxjs/operators';
import { API_BASE_URL } from '../core/api.config';
import { CustomerService, extractHttpErrorMessage } from '../travelaway-services/customer-service/customer.service';
import { ToastService } from '../travelaway-services/toast-service/toast.service';
import { ICreatePackageRequest, IPackages } from '../travelaway-interfaces/customer-interface/packages';

@Component({
  selector: 'app-manage-packages',
  standalone: false,
  template: `
    <app-header></app-header>

    <div class="container admin-pkg-page">
      <div class="page-head">
        <div>
          <h1><i class="fa fa-globe text-primary"></i> Manage Packages &amp; Destinations</h1>
          <p>Create, update, or remove multi-destination packages, itineraries, tiers, and pricing live via /api/packages</p>
        </div>
        <div style="display:flex; gap:8px;">
          <a routerLink="/addHotel" class="btn btn-default btn-sm"><i class="fa fa-bed"></i> Add Stay</a>
          <a routerLink="/addVehicle" class="btn btn-default btn-sm"><i class="fa fa-plane"></i> Add Transport</a>
        </div>
      </div>

      <div class="row">
        <!-- Create / Edit Form -->
        <div class="col-md-5">
          <div class="panel panel-default">
            <div class="panel-heading">
              <strong>{{ editingId ? ('Edit Package #' + editingId) : 'Add New Package / Destination' }}</strong>
            </div>
            <div class="panel-body">
              <form (ngSubmit)="savePackage()">
                <div class="form-group">
                  <label>Package Name *</label>
                  <input type="text" name="packageName" [(ngModel)]="form.packageName" required class="form-control input-sm" placeholder="e.g. Phu Quoc Sunset Town Escape">
                </div>
                <div class="row">
                  <div class="col-xs-6 form-group">
                    <label>City *</label>
                    <input type="text" name="city" [(ngModel)]="form.city" required class="form-control input-sm" placeholder="Phu Quoc">
                  </div>
                  <div class="col-xs-6 form-group">
                    <label>Country *</label>
                    <input type="text" name="country" [(ngModel)]="form.country" required class="form-control input-sm" placeholder="Vietnam">
                  </div>
                </div>
                <div class="row">
                  <div class="col-xs-6 form-group">
                    <label>Package Type</label>
                    <select name="packageType" [(ngModel)]="form.packageType" class="form-control input-sm">
                      <option value="International">International</option>
                      <option value="Domestic">Domestic</option>
                    </select>
                  </div>
                  <div class="col-xs-6 form-group">
                    <label>Tier</label>
                    <select name="tier" [(ngModel)]="form.tier" class="form-control input-sm">
                      <option value="Budget">Budget</option>
                      <option value="Mid-Range">Mid-Range</option>
                      <option value="Luxury">Luxury</option>
                    </select>
                  </div>
                </div>
                <div class="row">
                  <div class="col-xs-4 form-group">
                    <label>Days</label>
                    <input type="number" name="numberOfDays" [(ngModel)]="form.numberOfDays" min="1" class="form-control input-sm">
                  </div>
                  <div class="col-xs-4 form-group">
                    <label>Nights</label>
                    <input type="number" name="numberOfNights" [(ngModel)]="form.numberOfNights" min="0" class="form-control input-sm">
                  </div>
                  <div class="col-xs-4 form-group">
                    <label>Price (INR)</label>
                    <input type="number" name="price" [(ngModel)]="form.price" min="0" class="form-control input-sm">
                  </div>
                </div>
                <div class="row">
                  <div class="col-xs-6 form-group">
                    <label>Available Seats</label>
                    <input type="number" name="availableSeats" [(ngModel)]="form.availableSeats" min="0" class="form-control input-sm">
                  </div>
                  <div class="col-xs-6 form-group">
                    <label>Tags (comma-separated)</label>
                    <input type="text" name="tags" [(ngModel)]="form.tags" class="form-control input-sm" placeholder="honeymoon,photography,family">
                  </div>
                </div>
                <div class="form-group">
                  <label>Places to Visit *</label>
                  <input type="text" name="placesToVisit" [(ngModel)]="form.placesToVisit" required class="form-control input-sm" placeholder="Sunset Town, Hon Thom, Sao Beach">
                </div>
                <div class="form-group">
                  <label>Accommodation</label>
                  <input type="text" name="accommodation" [(ngModel)]="form.accommodation" class="form-control input-sm" placeholder="4-Star Resort Included">
                </div>
                <div class="form-group">
                  <label>Description *</label>
                  <textarea name="descriptions" [(ngModel)]="form.descriptions" required rows="2" class="form-control input-sm"></textarea>
                </div>
                <div class="form-group">
                  <label>Day-by-Day Itinerary Legs (separated by |)</label>
                  <textarea name="itineraryLegs" [(ngModel)]="form.itineraryLegs" rows="2" class="form-control input-sm" placeholder="Day 1: Arrival | Day 2: Island tour | Day 3: Departure"></textarea>
                </div>
                <div class="form-group">
                  <label>Image URL</label>
                  <input type="text" name="imageUrl" [(ngModel)]="form.imageUrl" class="form-control input-sm" placeholder="https://...">
                </div>

                <div style="display:flex; gap:8px;">
                  <button type="submit" class="btn btn-primary btn-sm" [disabled]="isSaving">
                    <i class="fa" [ngClass]="isSaving ? 'fa-spinner fa-spin' : 'fa-save'"></i>
                    {{ editingId ? 'Update Package' : 'Create Package' }}
                  </button>
                  <button type="button" class="btn btn-default btn-sm" *ngIf="editingId" (click)="resetForm()">Cancel Edit</button>
                </div>
              </form>
            </div>
          </div>
        </div>

        <!-- Existing Packages List -->
        <div class="col-md-7">
          <div class="panel panel-default">
            <div class="panel-heading" style="display:flex; justify-content:space-between; align-items:center;">
              <strong>Catalog Packages ({{ packages.length }})</strong>
              <button type="button" class="btn btn-default btn-xs" (click)="loadPackages()" [disabled]="isLoading">
                <i class="fa fa-refresh"></i> Refresh
              </button>
            </div>
            <div class="panel-body" style="max-height: 680px; overflow-y: auto;">
              <div *ngIf="isLoading" class="text-muted text-center" style="padding: 20px;">
                <i class="fa fa-spinner fa-spin"></i> Loading catalog...
              </div>
              <table class="table table-condensed table-hover" *ngIf="!isLoading && packages.length > 0">
                <thead>
                  <tr>
                    <th>Package</th>
                    <th>Country</th>
                    <th>Tier / Price</th>
                    <th>Actions</th>
                  </tr>
                </thead>
                <tbody>
                  <tr *ngFor="let p of packages">
                    <td>
                      <strong>{{ p.packageName }}</strong><br>
                      <small class="text-muted">{{ p.numberOfDays }}D/{{ p.numberOfNights }}N &middot; {{ p.availableSeats }} seats</small>
                    </td>
                    <td>{{ p.country || p.city }}</td>
                    <td>
                      <span class="label label-info">{{ p.tier || 'Mid-Range' }}</span><br>
                      <small>{{ p.price | travelPrice }}</small>
                    </td>
                    <td style="white-space:nowrap;">
                      <button type="button" class="btn btn-xs btn-default" (click)="editPackage(p)" title="Edit">
                        <i class="fa fa-pencil"></i>
                      </button>
                      <button type="button" class="btn btn-xs btn-danger" style="margin-left:4px;" (click)="deletePackage(p)" title="Delete">
                        <i class="fa fa-trash"></i>
                      </button>
                    </td>
                  </tr>
                </tbody>
              </table>
            </div>
          </div>
        </div>
      </div>
    </div>

    <app-footer></app-footer>
  `,
  styles: [`
    .admin-pkg-page { margin-top: 28px; margin-bottom: 50px; min-height: 75vh; }
    .page-head { display: flex; justify-content: space-between; align-items: center; flex-wrap: wrap; gap: 10px; margin-bottom: 18px; }
    .page-head h1 { margin: 0; font-size: 26px; font-weight: 700; color: #2c3e50; }
    .page-head p { margin: 4px 0 0; color: #7f8c8d; }
  `]
})
export class ManagePackagesComponent implements OnInit {
  packages: IPackages[] = [];
  isLoading = false;
  isSaving = false;
  editingId: number | null = null;
  form: ICreatePackageRequest = this.createEmptyForm();

  constructor(
    private http: HttpClient,
    private customerService: CustomerService,
    private toastService: ToastService
  ) { }

  ngOnInit(): void {
    this.loadPackages();
  }

  loadPackages(): void {
    this.isLoading = true;
    this.customerService.searchPackages({ page: 1, pageSize: 100, sortBy: 'name' })
      .pipe(finalize(() => (this.isLoading = false)))
      .subscribe({
        next: res => (this.packages = res.items || []),
        error: (err: Error) => this.toastService.error(err.message, 'Load Failed')
      });
  }

  editPackage(pkg: IPackages): void {
    this.editingId = pkg.packageId;
    this.form = {
      packageName: pkg.packageName,
      destination: pkg.destination || pkg.city || '',
      city: pkg.city || '',
      country: pkg.country || '',
      packageType: pkg.packageType || 'International',
      tier: pkg.tier || 'Mid-Range',
      tags: pkg.tags || '',
      descriptions: pkg.descriptions,
      placesToVisit: pkg.placesToVisit,
      itineraryLegs: pkg.itineraryLegs || '',
      accommodation: pkg.accommodation || '4-Star Hotel Included',
      numberOfDays: pkg.numberOfDays,
      numberOfNights: pkg.numberOfNights,
      price: pkg.price,
      availableSeats: pkg.availableSeats ?? 20,
      minGuests: pkg.minGuests ?? 1,
      maxGuests: pkg.maxGuests ?? 10,
      imageUrl: pkg.imageUrl || pkg.imageSrc || '',
      isFeatured: !!pkg.isFeatured,
      isAvailable: pkg.isAvailable !== false
    };
  }

  savePackage(): void {
    if (!this.form.packageName.trim() || !this.form.descriptions.trim() || !this.form.placesToVisit.trim()) {
      this.toastService.warning('Please fill in Package Name, Places to Visit, and Description.', 'Missing Fields');
      return;
    }

    const payload: ICreatePackageRequest = {
      ...this.form,
      destination: this.form.destination?.trim() || this.form.city?.trim() || this.form.placesToVisit.trim()
    };

    this.isSaving = true;
    const req$ = this.editingId
      ? this.http.put<IPackages>(`${API_BASE_URL}/packages/${this.editingId}`, payload)
      : this.http.post<IPackages>(`${API_BASE_URL}/packages`, payload);

    req$.pipe(finalize(() => (this.isSaving = false))).subscribe({
      next: saved => {
        this.toastService.success(
          this.editingId ? `Updated "${saved.packageName}".` : `Created "${saved.packageName}".`,
          'Catalog Saved'
        );
        this.resetForm();
        this.loadPackages();
      },
      error: err => {
        this.toastService.error(extractHttpErrorMessage(err), 'Save Failed');
      }
    });
  }

  deletePackage(pkg: IPackages): void {
    if (!confirm(`Delete "${pkg.packageName}"?`)) return;
    this.http.delete<void>(`${API_BASE_URL}/packages/${pkg.packageId}`).subscribe({
      next: () => {
        this.toastService.info(`Deleted "${pkg.packageName}".`, 'Package Deleted');
        this.loadPackages();
      },
      error: err => this.toastService.error(extractHttpErrorMessage(err), 'Delete Failed')
    });
  }

  resetForm(): void {
    this.editingId = null;
    this.form = this.createEmptyForm();
  }

  private createEmptyForm(): ICreatePackageRequest {
    return {
      packageName: '',
      destination: '',
      city: '',
      country: '',
      packageType: 'International',
      tier: 'Mid-Range',
      tags: 'photography,family',
      descriptions: '',
      placesToVisit: '',
      itineraryLegs: '',
      accommodation: '4-Star Hotel Included',
      numberOfDays: 4,
      numberOfNights: 3,
      price: 25000,
      minGuests: 1,
      maxGuests: 10,
      availableSeats: 20,
      imageUrl: '',
      isFeatured: false,
      isAvailable: true
    };
  }
}
