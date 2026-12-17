import { BrowserModule } from '@angular/platform-browser';
import { NgModule } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DatePipe } from '@angular/common';
import { provideHttpClient, withInterceptors } from '@angular/common/http';

import { AppRoutingModule, allRoute } from './app-routing.module';
import { AppComponent } from './app.component';
import { ToastContainerComponent } from './toast-container/toast-container.component';
import { SkeletonCardComponent } from './skeleton-card/skeleton-card.component';
import { TravelPricePipe } from './core/pipes/travel-price.pipe';
import { CustomerService } from './travelaway-services/customer-service/customer.service';
import { authInterceptor } from './core/interceptors/auth.interceptor';
import { errorInterceptor } from './core/interceptors/error.interceptor';

@NgModule({
  declarations: [
    AppComponent,
    ToastContainerComponent,
    SkeletonCardComponent,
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
    provideHttpClient(withInterceptors([authInterceptor, errorInterceptor]))
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }
