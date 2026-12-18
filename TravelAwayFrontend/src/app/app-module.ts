import { BrowserModule } from '@angular/platform-browser';
import { isDevMode, NgModule } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DatePipe } from '@angular/common';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { provideServiceWorker } from '@angular/service-worker';

import { AppRoutingModule, allRoute } from './app-routing.module';
import { AppComponent } from './app.component';
import { ToastContainerComponent } from './toast-container/toast-container.component';
import { SkeletonCardComponent } from './skeleton-card/skeleton-card.component';
import { PwaStatusBannerComponent } from './pwa-status-banner/pwa-status-banner.component';
import { TravelPricePipe } from './core/pipes/travel-price.pipe';
import { CustomerService } from './travelaway-services/customer-service/customer.service';
import { authInterceptor } from './core/interceptors/auth.interceptor';
import { errorInterceptor } from './core/interceptors/error.interceptor';

@NgModule({
  declarations: [
    AppComponent,
    ToastContainerComponent,
    SkeletonCardComponent,
    PwaStatusBannerComponent,
    TravelPricePipe,
    ...allRoute,
  ],
  imports: [
    BrowserModule,
    AppRoutingModule,
    FormsModule
  ],
  providers: [
    CustomerService,
    DatePipe,
    provideHttpClient(withInterceptors([authInterceptor, errorInterceptor])),
    provideServiceWorker('ngsw-worker.js', {
      enabled: !isDevMode(),
      registrationStrategy: 'registerWhenStable:30000'
    })
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }
