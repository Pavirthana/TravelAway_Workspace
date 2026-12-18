import { NgModule } from '@angular/core';
import { Routes, RouterModule } from '@angular/router';
import { HomeComponent } from './home/home.component';
import { HeaderComponent } from './header/header.component';
import { FooterComponent } from './footer/footer.component';
import { PackagesComponent } from './packages/packages.component';
import { LoginComponent } from './login/login.component';
import { ContactComponent } from './contact/contact.component';
import { PackageDetailsComponent } from './package-details/package-details.component';
import { HotelComponent } from './hotel/hotel.component';
import { VehicleComponent } from './vehicle/vehicle.component';
import { CustomerRegisterComponent } from './customer-register/customer-register.component';
import { EditProfileComponent } from './edit-profile/edit-profile.component';
import { ViewHotelComponent } from './view-hotel/view-hotel.component';
import { ViewVehicleComponent } from './view-vehicle/view-vehicle.component';
import { MyBookingsComponent } from './my-bookings/my-bookings.component';
import { CompareBarComponent } from './compare-bar/compare-bar.component';
import { SavedTripsComponent } from './saved-trips/saved-trips.component';
import { ReviewsSectionComponent } from './reviews-section/reviews-section.component';
import { ExploreCatalogComponent } from './explore-catalog/explore-catalog.component';
import { TripCartComponent } from './trip-cart/trip-cart.component';
import { OfflineItinerariesComponent } from './offline-itineraries/offline-itineraries.component';
import { ManagePackagesComponent } from './manage-packages/manage-packages.component';
import { TripCompanionComponent } from './trip-companion/trip-companion.component';
import { authGuard } from './core/guards/auth.guard';
import { adminGuard } from './core/guards/admin.guard';

const routes: Routes = [
  { path: '', redirectTo: 'home', pathMatch: 'full' },
  { path: 'home', component: HomeComponent },
  { path: 'explore', component: ExploreCatalogComponent },
  { path: 'guides', component: TripCompanionComponent },
  { path: 'guides/:slug', component: TripCompanionComponent },
  { path: 'packages', component: PackagesComponent },
  { path: 'stays', component: ViewHotelComponent },
  { path: 'hotel', component: ViewHotelComponent },
  { path: 'transport', component: ViewVehicleComponent },
  { path: 'vehicle', component: ViewVehicleComponent },
  { path: 'trip-cart', component: TripCartComponent },
  { path: 'offline-itineraries', component: OfflineItinerariesComponent },
  { path: 'editprofile', component: EditProfileComponent, canActivate: [authGuard] },
  { path: 'edit-profile', component: EditProfileComponent, canActivate: [authGuard] },
  { path: 'my-bookings', component: MyBookingsComponent, canActivate: [authGuard] },
  { path: 'saved', component: SavedTripsComponent, canActivate: [authGuard] },
  { path: 'login', component: LoginComponent },
  { path: 'register', component: CustomerRegisterComponent },
  { path: 'contact', component: ContactComponent },
  { path: 'packdetails/:id', component: PackageDetailsComponent },
  { path: 'package-details/:id', component: PackageDetailsComponent },
  { path: 'addHotel', component: HotelComponent, canActivate: [adminGuard] },
  { path: 'addVehicle', component: VehicleComponent, canActivate: [adminGuard] },
  { path: 'admin/packages', component: ManagePackagesComponent, canActivate: [adminGuard] },
  { path: 'manage-packages', component: ManagePackagesComponent, canActivate: [adminGuard] },
  // Backward compatibility redirects for old URLs
  { path: 'vechile', redirectTo: 'transport', pathMatch: 'full' },
  { path: 'addVechile', redirectTo: 'addVehicle', pathMatch: 'full' },
  { path: '**', component: HomeComponent }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }

export const allRoute = [
  HeaderComponent,
  HomeComponent,
  PackagesComponent,
  FooterComponent,
  LoginComponent,
  ContactComponent,
  PackageDetailsComponent,
  HotelComponent,
  VehicleComponent,
  CustomerRegisterComponent,
  EditProfileComponent,
  ViewHotelComponent,
  ViewVehicleComponent,
  MyBookingsComponent,
  CompareBarComponent,
  SavedTripsComponent,
  ReviewsSectionComponent,
  ExploreCatalogComponent,
  TripCartComponent,
  OfflineItinerariesComponent,
  ManagePackagesComponent,
  TripCompanionComponent,
];
