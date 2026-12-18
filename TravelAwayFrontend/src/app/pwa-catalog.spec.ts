import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { finalize } from 'rxjs/operators';
import { describe, it, expect, beforeEach, afterEach } from 'vitest';
import { API_BASE_URL } from './core/api.config';
import { CustomerService } from './travelaway-services/customer-service/customer.service';
import { PwaService } from './travelaway-services/pwa-service/pwa.service';
import { CurrencyService } from './travelaway-services/currency-service/currency.service';
import { TripCartService } from './travelaway-services/trip-cart-service/trip-cart.service';
import { OfflineItineraryService } from './travelaway-services/offline-itinerary-service/offline-itinerary.service';
import { IUnifiedCatalogItem } from './travelaway-interfaces/customer-interface/catalog';
import { IPackages } from './travelaway-interfaces/customer-interface/packages';
import { IPagedResult } from './travelaway-interfaces/customer-interface/common';

const MOCK_FALLBACK_CATALOG = {
  packages: [
    {
      packageId: 101,
      packageName: 'Phu Quoc Sunset Town & Hon Thom Cable Car Escape',
      categoryId: 1,
      categoryName: 'Island & Beach',
      descriptions: 'Sunset Town, Kiss Bridge, Hon Thom cable car, and VinWonders.',
      placesToVisit: 'Sunset Town, Hon Thom, Vinpearl, VinWonders',
      destination: 'Phu Quoc',
      city: 'Phu Quoc',
      country: 'Vietnam',
      numberOfDays: 5,
      numberOfNights: 4,
      price: 26500,
      currency: 'INR',
      packageType: 'International',
      accommodation: 'Included',
      minGuests: 1,
      maxGuests: 6,
      availableSeats: 16,
      rating: 4.9,
      tags: 'honeymoon,photography,relaxation',
      tier: 'Mid-Range',
      isFeatured: true,
      isAvailable: true,
      isActive: true
    },
    {
      packageId: 102,
      packageName: 'Seoul & Gangwon K-Culture Trail',
      categoryId: 2,
      categoryName: 'Cultural',
      descriptions: 'Seoul palaces, Bukchon Hanok Village, and Gangwon coastal rail.',
      placesToVisit: 'Seoul, Nami Island, Gangwon',
      destination: 'Seoul',
      city: 'Seoul',
      country: 'South Korea',
      numberOfDays: 6,
      numberOfNights: 5,
      price: 42000,
      currency: 'INR',
      packageType: 'International',
      accommodation: 'Included',
      minGuests: 1,
      maxGuests: 8,
      availableSeats: 12,
      rating: 4.8,
      tags: 'friends,solo,photography',
      tier: 'Luxury',
      isFeatured: true,
      isAvailable: true,
      isActive: true
    }
  ],
  stays: [
    {
      hotelId: 201,
      hotelName: 'Sunset Town Oceanfront Villa',
      city: 'Phu Quoc',
      country: 'Vietnam',
      propertyType: 'Villa',
      rating: 5,
      guestReviewScore: 9.4,
      price: 9800,
      currency: 'INR',
      freeCancellation: true,
      payAtProperty: true,
      breakfastIncluded: true,
      hasWifi: true,
      hasPool: true,
      beachAccess: true,
      familyRooms: true,
      petFriendly: false,
      maxGuestsPerRoom: 4,
      availableRooms: 6,
      isAvailable: true
    },
    {
      hotelId: 202,
      hotelName: 'Myeongdong Minimal Capsule Pod',
      city: 'Seoul',
      country: 'South Korea',
      propertyType: 'Capsule Hotel',
      rating: 4,
      guestReviewScore: 8.7,
      price: 2400,
      currency: 'INR',
      freeCancellation: true,
      payAtProperty: false,
      breakfastIncluded: false,
      hasWifi: true,
      hasPool: false,
      beachAccess: false,
      familyRooms: false,
      petFriendly: false,
      maxGuestsPerRoom: 1,
      availableRooms: 20,
      isAvailable: true
    }
  ],
  transport: [
    {
      vehicleId: 301,
      vehicleName: 'Incheon to Phu Quoc Direct Flight',
      vehicleType: 'Plane',
      city: 'Seoul',
      origin: 'Seoul Incheon (ICN)',
      destination: 'Phu Quoc (PQC)',
      durationMinutes: 330,
      stops: 0,
      baggageAllowance: '23kg Checked + 7kg Cabin',
      seatClass: 'Economy',
      pricingUnit: 'per trip',
      pricePerDay: 14500,
      ratePerHour: 0,
      ratePerKm: 0,
      currency: 'INR',
      seatingCapacity: 180,
      rating: 4.7,
      driverIncluded: true,
      gearIncluded: false,
      instantConfirmation: true,
      isAvailable: true
    },
    {
      vehicleId: 302,
      vehicleName: 'Moalboal Coastal City Bicycle',
      vehicleType: 'Bicycle / Cycle',
      city: 'Cebu',
      origin: 'Panagsama Hub',
      destination: 'White Beach Loop',
      durationMinutes: 60,
      stops: 0,
      baggageAllowance: 'Front Basket',
      seatClass: 'Self-Ride',
      pricingUnit: 'per day',
      pricePerDay: 450,
      ratePerHour: 120,
      ratePerKm: 0,
      currency: 'INR',
      seatingCapacity: 1,
      rating: 4.8,
      driverIncluded: false,
      gearIncluded: true,
      instantConfirmation: true,
      isAvailable: true
    }
  ]
};

describe('Global Travel PWA — Resilience, Multi-Vertical Catalog, Currency & Offline Vault', () => {
  let customerService: CustomerService;
  let pwaService: PwaService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });

    customerService = TestBed.inject(CustomerService);
    pwaService = TestBed.inject(PwaService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('falls back to offline preview catalog and clears skeleton loading on ERR_CONNECTION_REFUSED (status 0)', () => {
    let isLoading = true;
    let result: IPagedResult<IPackages> | undefined;

    customerService
      .searchPackages({ search: 'Phu Quoc', page: 1, pageSize: 12 })
      .pipe(finalize(() => { isLoading = false; }))
      .subscribe(res => {
        result = res;
      });

    // Simulate unreachable backend API (ERR_CONNECTION_REFUSED -> status 0)
    const apiReq = httpMock.expectOne(r => r.url === `${API_BASE_URL}/packages`);
    apiReq.error(new ProgressEvent('error'), { status: 0, statusText: 'Unknown Error' });

    // CustomerService automatically fetches the bundled fallback-catalog.json
    const fallbackReq = httpMock.expectOne('assets/fallback-catalog.json');
    fallbackReq.flush(MOCK_FALLBACK_CATALOG);

    expect(isLoading).toBe(false);
    expect(pwaService.isOfflinePreview).toBe(true);
    expect(result).toBeDefined();
    expect(result!.items.length).toBe(1);
    expect(result!.items[0].packageName).toContain('Phu Quoc');
  });

  it('falls back cleanly on HTTP 500 server error and filters multi-vertical catalog by vertical, type, and price', () => {
    let isLoading = true;
    let stayResult: IPagedResult<IUnifiedCatalogItem> | undefined;

    customerService
      .searchUnifiedCatalog({
        vertical: 'stay',
        type: 'Capsule Hotel',
        maxPrice: 5000,
        sort: 'price_asc'
      })
      .pipe(finalize(() => { isLoading = false; }))
      .subscribe(res => {
        stayResult = res;
      });

    const apiReq = httpMock.expectOne(r => r.url === `${API_BASE_URL}/catalog/search`);
    apiReq.flush({ title: 'Server Unavailable' }, { status: 500, statusText: 'Internal Server Error' });

    const fallbackReq = httpMock.expectOne('assets/fallback-catalog.json');
    fallbackReq.flush(MOCK_FALLBACK_CATALOG);

    expect(isLoading).toBe(false);
    expect(pwaService.isOfflinePreview).toBe(true);
    expect(stayResult!.items.length).toBe(1);
    expect(stayResult!.items[0].vertical).toBe('stay');
    expect(stayResult!.items[0].type).toBe('Capsule Hotel');
    expect(stayResult!.items[0].title).toContain('Capsule');

    // Second fallback call reuses the in-memory cached fallback JSON without a second HTTP fetch
    let transportResult: IPagedResult<IUnifiedCatalogItem> | undefined;
    customerService
      .searchUnifiedCatalog({
        vertical: 'transport',
        type: 'Bicycle / Cycle',
        sort: 'price_asc'
      })
      .subscribe(res => {
        transportResult = res;
      });

    const secondApiReq = httpMock.expectOne(r => r.url === `${API_BASE_URL}/catalog/search`);
    secondApiReq.error(new ProgressEvent('error'), { status: 0, statusText: 'Unknown Error' });

    expect(transportResult!.items.length).toBe(1);
    expect(transportResult!.items[0].vertical).toBe('transport');
    expect(transportResult!.items[0].type).toBe('Bicycle / Cycle');
  });

  it('clears offline preview banner when live API recovers', () => {
    pwaService.setOfflinePreviewMode(true);
    expect(pwaService.isOfflinePreview).toBe(true);

    let liveResult: IPagedResult<IUnifiedCatalogItem> | undefined;
    customerService.searchUnifiedCatalog({ vertical: 'all', q: 'Seoul' }).subscribe(res => {
      liveResult = res;
    });

    const liveReq = httpMock.expectOne(r => r.url === `${API_BASE_URL}/catalog/search`);
    expect(liveReq.request.params.get('vertical')).toBe('all');
    expect(liveReq.request.params.get('q')).toBe('Seoul');
    liveReq.flush({
      items: [
        {
          vertical: 'package',
          id: 102,
          title: 'Seoul & Gangwon K-Culture Trail',
          city: 'Seoul',
          country: 'South Korea',
          type: 'Cultural',
          price: 42000,
          currency: 'INR',
          pricingUnit: 'per person',
          rating: 4.8,
          availableCount: 12,
          maxCapacity: 8,
          isFeatured: true,
          isAvailable: true,
          tags: ['friends', 'solo']
        }
      ],
      totalCount: 1,
      page: 1,
      pageSize: 12,
      totalPages: 1
    });

    expect(pwaService.isOfflinePreview).toBe(false);
    expect(liveResult!.totalCount).toBe(1);
  });

  it('CurrencyService converts and formats KRW, VND, PHP, INR, USD, EUR, and GBP accurately', () => {
    const currency = new CurrencyService();
    const codes = currency.currencies.map(c => c.code);
    expect(codes).toEqual(['INR', 'KRW', 'USD', 'VND', 'PHP', 'EUR', 'GBP']);

    // Zero-decimal currencies: KRW & VND
    currency.setCurrency('KRW');
    expect(currency.convertFromInr(1000)).toBe(16400);
    expect(currency.formatFromInr(1000)).toContain('₩');
    expect(currency.formatFromInr(1000)).not.toContain('.');

    currency.setCurrency('VND');
    expect(currency.convertFromInr(1000)).toBe(302000);
    expect(currency.formatFromInr(1000)).toContain('₫');

    // Decimal-capable currencies: PHP & EUR
    currency.setCurrency('PHP');
    expect(currency.convertFromInr(1000)).toBe(690);
    expect(currency.formatFromInr(1000)).toContain('₱');

    currency.setCurrency('EUR');
    expect(currency.convertFromInr(10000)).toBe(110);
    expect(currency.formatFromInr(10000)).toContain('€');
  });

  it('TripCartService combines multi-vertical legs, round-trips shareable tokens, and exports GlobalLedger JSON', () => {
    const cart = new TripCartService();
    cart.addItem({
      vertical: 'package',
      itemId: 101,
      title: 'Phu Quoc Sunset Town Escape',
      city: 'Phu Quoc',
      typeLabel: 'Package',
      unitPriceInr: 26500,
      pricingUnit: 'per person',
      quantity: 2
    });
    cart.addItem({
      vertical: 'stay',
      itemId: 201,
      title: 'Sunset Town Oceanfront Villa',
      city: 'Phu Quoc',
      typeLabel: 'Villa',
      unitPriceInr: 9800,
      pricingUnit: 'per night',
      quantity: 3
    });
    cart.addItem({
      vertical: 'transport',
      itemId: 301,
      title: 'ICN to PQC Direct Flight',
      city: 'Seoul',
      typeLabel: 'Plane',
      unitPriceInr: 14500,
      pricingUnit: 'per trip',
      quantity: 2
    });

    expect(cart.currentItems.length).toBe(3);
    expect(cart.totalInr).toBe(26500 * 2 + 9800 * 3 + 14500 * 2);

    const token = cart.buildShareableToken('Phu Quoc Friends 2027', 2);
    cart.clear();
    expect(cart.currentItems.length).toBe(0);

    const imported = cart.importFromShareToken(token);
    expect(imported).not.toBeNull();
    expect(imported!.tripName).toBe('Phu Quoc Friends 2027');
    expect(imported!.importedCount).toBe(3);

    const ledgerJson = JSON.parse(cart.exportForGlobalLedger('Phu Quoc Friends 2027', 2, 'USD', 0.012));
    expect(ledgerJson.schema).toBe('globalledger-trip-v1');
    expect(ledgerJson.currency).toBe('USD');
    expect(ledgerJson.travelers).toBe(2);
    expect(ledgerJson.expenses.length).toBe(3);
  });

  it('OfflineItineraryService saves multi-modal trip plans for offline island/ferry access', () => {
    const vault = new OfflineItineraryService();
    const saved = vault.saveTripPlanForOffline('Cebu & Bohol Ferry Loop', 2, [
      {
        uid: 'transport-302',
        vertical: 'transport',
        itemId: 302,
        title: 'Moalboal Coastal City Bicycle',
        city: 'Cebu',
        typeLabel: 'Bicycle / Cycle',
        unitPriceInr: 450,
        pricingUnit: 'per day',
        quantity: 2
      }
    ]);

    expect(saved.source).toBe('trip-plan');
    expect(saved.referenceCode.startsWith('OFFLINE-')).toBe(true);
    expect(vault.currentEntries.length).toBe(1);
    expect(vault.currentEntries[0].totalPriceInr).toBe(900);
  });
});
