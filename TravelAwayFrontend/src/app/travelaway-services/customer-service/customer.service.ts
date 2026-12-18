import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse, HttpParams } from '@angular/common/http';
import { Observable, of, throwError } from 'rxjs';
import { catchError, map, tap, timeout } from 'rxjs/operators';
import { API_BASE_URL, API_TIMEOUT_MS } from '../../core/api.config';
import { IPagedResult } from '../../travelaway-interfaces/customer-interface/common';
import {
  IAuthResponse,
  ICustomer,
  ICustomerUpdateRequest,
  ILoginRequest,
  IRegisterRequest
} from '../../travelaway-interfaces/customer-interface/customer';
import {
  IPackageFilter,
  IPackages
} from '../../travelaway-interfaces/customer-interface/packages';
import {
  IHotel,
  IHotelFilter
} from '../../travelaway-interfaces/customer-interface/hotel';
import {
  IVehicle,
  IVehicleFilter
} from '../../travelaway-interfaces/customer-interface/vehicle';
import {
  IBooking,
  IContact,
  ICreateBookingRequest,
  ICreateContactRequest
} from '../../travelaway-interfaces/customer-interface/booking';
import {
  ICatalogFacets,
  IFallbackCatalogPayload,
  IUnifiedCatalogFilter,
  IUnifiedCatalogItem
} from '../../travelaway-interfaces/customer-interface/catalog';
import { PwaService } from '../pwa-service/pwa.service';

@Injectable({
  providedIn: 'root'
})
export class CustomerService {
  private readonly customerBaseUrl = `${API_BASE_URL}/Customer`;
  private readonly catalogBaseUrl = API_BASE_URL;
  private readonly bookingsBaseUrl = `${API_BASE_URL}/bookings`;
  private readonly fallbackAssetUrl = 'assets/fallback-catalog.json';

  private cachedFallback: IFallbackCatalogPayload | null = null;

  constructor(
    private _http: HttpClient,
    private pwaService: PwaService
  ) { }

  // ====================================================================
  // AUTH & PROFILE
  // ====================================================================

  login(payload: ILoginRequest): Observable<IAuthResponse> {
    return this._http.post<IAuthResponse>(`${this.customerBaseUrl}/login`, payload)
      .pipe(catchError(this.errorHandler));
  }

  CheckLogin(email: string, password: string): Observable<IAuthResponse> {
    return this.login({ email, password });
  }

  register(payload: IRegisterRequest): Observable<IAuthResponse> {
    return this._http.post<IAuthResponse>(`${this.customerBaseUrl}/register`, payload)
      .pipe(catchError(this.errorHandler));
  }

  addCustomer(
    fname: string,
    lname: string,
    email: string,
    password: string,
    gender: string,
    dob: string,
    contact: number,
    address: string
  ): Observable<IAuthResponse> {
    const data = {
      firstName: fname,
      lastName: lname,
      emailId: email,
      password: password,
      dob: dob,
      gender: gender,
      contactno: contact,
      cusaddress: address
    };
    return this._http.post<IAuthResponse>(`${this.customerBaseUrl}/AddCustomer`, data)
      .pipe(catchError(this.errorHandler));
  }

  getCustomerById(id: number): Observable<ICustomer> {
    return this._http.get<ICustomer>(`${this.customerBaseUrl}/${id}`)
      .pipe(catchError(this.errorHandler));
  }

  updateProfile(id: number, payload: ICustomerUpdateRequest): Observable<ICustomer> {
    return this._http.put<ICustomer>(`${this.customerBaseUrl}/${id}`, payload)
      .pipe(catchError(this.errorHandler));
  }

  updateCustomer(
    cid: string | number,
    fname: string,
    lname: string,
    email: string,
    password: string,
    gender: string,
    dob: string,
    contact: number,
    address: string
  ): Observable<ICustomer> {
    const data = {
      customerId: Number(cid),
      firstName: fname,
      lastName: lname,
      emailId: email,
      password: password || undefined,
      dob: dob,
      gender: gender,
      contactno: contact,
      cusaddress: address
    };
    return this._http.put<ICustomer>(`${this.customerBaseUrl}/UpdateCustomer`, data)
      .pipe(catchError(this.errorHandler));
  }

  // ====================================================================
  // PUBLIC TRAVEL CATALOG (Resilient Live API + 5s Timeout + Offline Fallback)
  // ====================================================================

  searchUnifiedCatalog(filter?: IUnifiedCatalogFilter): Observable<IPagedResult<IUnifiedCatalogItem>> {
    const params = this.buildParams(filter);
    return this._http.get<IPagedResult<IUnifiedCatalogItem>>(`${this.catalogBaseUrl}/catalog/search`, { params }).pipe(
      timeout(API_TIMEOUT_MS),
      tap(() => this.pwaService.setOfflinePreviewMode(false)),
      catchError(err => this.shouldUseFallback(err)
        ? this.loadFallbackCatalog().pipe(map(fb => this.filterFallbackUnified(fb, filter)))
        : this.errorHandler(err))
    );
  }

  getCatalogFacets(): Observable<ICatalogFacets> {
    return this._http.get<ICatalogFacets>(`${this.catalogBaseUrl}/catalog/facets`).pipe(
      timeout(API_TIMEOUT_MS),
      tap(() => this.pwaService.setOfflinePreviewMode(false)),
      catchError(err => this.shouldUseFallback(err)
        ? this.loadFallbackCatalog().pipe(map(fb => this.buildFallbackFacets(fb)))
        : this.errorHandler(err))
    );
  }

  searchPackages(filter?: IPackageFilter): Observable<IPagedResult<IPackages>> {
    const params = this.buildParams(filter);
    return this._http.get<IPagedResult<IPackages>>(`${this.catalogBaseUrl}/packages`, { params }).pipe(
      timeout(API_TIMEOUT_MS),
      tap(() => this.pwaService.setOfflinePreviewMode(false)),
      catchError(err => this.shouldUseFallback(err)
        ? this.loadFallbackCatalog().pipe(map(fb => this.filterFallbackPackages(fb.packages, filter)))
        : this.errorHandler(err))
    );
  }

  getFeaturedPackages(): Observable<IPackages[]> {
    return this._http.get<IPackages[]>(`${this.customerBaseUrl}/packages/featured`).pipe(
      timeout(API_TIMEOUT_MS),
      tap(() => this.pwaService.setOfflinePreviewMode(false)),
      catchError(err => this.shouldUseFallback(err)
        ? this.loadFallbackCatalog().pipe(map(fb => fb.packages.filter(p => p.isFeatured)))
        : this.errorHandler(err))
    );
  }

  GetPackages(packtype: string = '', filter?: Partial<IPackageFilter>): Observable<IPackages[]> {
    const params = this.buildParams({
      packagetype: packtype && packtype.trim() !== '' ? packtype.trim() : undefined,
      searchTerm: filter?.search || filter?.searchTerm,
      minPrice: filter?.minPrice,
      maxPrice: filter?.maxPrice,
      guests: filter?.guests,
      sortBy: filter?.sortBy,
      sortDescending: filter?.sortDescending
    });

    return this._http.get<IPackages[]>(`${this.customerBaseUrl}/GetAllPackageDetailsByPackageType`, { params }).pipe(
      timeout(API_TIMEOUT_MS),
      catchError(err => this.shouldUseFallback(err)
        ? this.loadFallbackCatalog().pipe(map(fb => this.filterFallbackPackages(fb.packages, { ...filter, packageType: packtype }).items))
        : this.errorHandler(err))
    );
  }

  GetPackageById(id: string | number): Observable<IPackages> {
    return this._http.get<IPackages>(`${this.catalogBaseUrl}/packages/${id}`).pipe(
      timeout(API_TIMEOUT_MS),
      tap(() => this.pwaService.setOfflinePreviewMode(false)),
      catchError(err => {
        if (!this.shouldUseFallback(err)) {
          return this.errorHandler(err);
        }
        return this.loadFallbackCatalog().pipe(
          map(fb => {
            const match = fb.packages.find(p => p.packageId === Number(id)) || fb.packages[0];
            if (!match) {
              throw new Error(`Package #${id} is unavailable offline.`);
            }
            return match;
          })
        );
      })
    );
  }

  searchHotels(filter?: IHotelFilter): Observable<IPagedResult<IHotel>> {
    const params = this.buildParams(filter);
    return this._http.get<IPagedResult<IHotel>>(`${this.catalogBaseUrl}/hotels`, { params }).pipe(
      timeout(API_TIMEOUT_MS),
      tap(() => this.pwaService.setOfflinePreviewMode(false)),
      catchError(err => this.shouldUseFallback(err)
        ? this.loadFallbackCatalog().pipe(map(fb => this.filterFallbackStays(fb.stays, filter)))
        : this.errorHandler(err))
    );
  }

  getHotelById(id: number): Observable<IHotel> {
    return this._http.get<IHotel>(`${this.catalogBaseUrl}/hotels/${id}`).pipe(
      timeout(API_TIMEOUT_MS),
      tap(() => this.pwaService.setOfflinePreviewMode(false)),
      catchError(err => {
        if (!this.shouldUseFallback(err)) {
          return this.errorHandler(err);
        }
        return this.loadFallbackCatalog().pipe(
          map(fb => {
            const match = fb.stays.find(h => h.hotelId === Number(id)) || fb.stays[0];
            if (!match) {
              throw new Error(`Stay #${id} is unavailable offline.`);
            }
            return match;
          })
        );
      })
    );
  }

  searchVehicles(filter?: IVehicleFilter): Observable<IPagedResult<IVehicle>> {
    const params = this.buildParams(filter);
    return this._http.get<IPagedResult<IVehicle>>(`${this.catalogBaseUrl}/vehicles`, { params }).pipe(
      timeout(API_TIMEOUT_MS),
      tap(() => this.pwaService.setOfflinePreviewMode(false)),
      catchError(err => this.shouldUseFallback(err)
        ? this.loadFallbackCatalog().pipe(map(fb => this.filterFallbackTransport(fb.transport, filter)))
        : this.errorHandler(err))
    );
  }

  getVehicleById(id: number): Observable<IVehicle> {
    return this._http.get<IVehicle>(`${this.catalogBaseUrl}/vehicles/${id}`).pipe(
      timeout(API_TIMEOUT_MS),
      tap(() => this.pwaService.setOfflinePreviewMode(false)),
      catchError(err => {
        if (!this.shouldUseFallback(err)) {
          return this.errorHandler(err);
        }
        return this.loadFallbackCatalog().pipe(
          map(fb => {
            const match = fb.transport.find(v => v.vehicleId === Number(id)) || fb.transport[0];
            if (!match) {
              throw new Error(`Transport #${id} is unavailable offline.`);
            }
            return match;
          })
        );
      })
    );
  }

  // ====================================================================
  // BOOKINGS & CONTACT
  // ====================================================================

  createBooking(payload: ICreateBookingRequest): Observable<IBooking> {
    return this._http.post<IBooking>(this.bookingsBaseUrl, payload)
      .pipe(catchError(this.errorHandler));
  }

  getMyBookings(status?: string, itemType?: string): Observable<IBooking[]> {
    const params = this.buildParams({ status, itemType });
    return this._http.get<IBooking[]>(`${this.bookingsBaseUrl}/me`, { params })
      .pipe(catchError(this.errorHandler));
  }

  getCustomerBookings(customerId: number): Observable<IBooking[]> {
    return this._http.get<IBooking[]>(`${this.customerBaseUrl}/${customerId}/bookings`)
      .pipe(catchError(this.errorHandler));
  }

  getBookingByReference(bookingReference: string): Observable<IBooking> {
    return this._http.get<IBooking>(`${this.bookingsBaseUrl}/reference/${encodeURIComponent(bookingReference)}`)
      .pipe(catchError(this.errorHandler));
  }

  cancelBooking(bookingId: number): Observable<IBooking> {
    return this._http.patch<IBooking>(`${this.bookingsBaseUrl}/${bookingId}/cancel`, {})
      .pipe(catchError(this.errorHandler));
  }

  submitContact(payload: ICreateContactRequest): Observable<IContact> {
    return this._http.post<IContact>(`${this.customerBaseUrl}/contact`, payload)
      .pipe(catchError(this.errorHandler));
  }

  // ====================================================================
  // FALLBACK CATALOG & FILTERING HELPERS
  // ====================================================================

  private shouldUseFallback(error: unknown): boolean {
    if (!error) {
      return false;
    }
    if ((error as { name?: string }).name === 'TimeoutError') {
      return true;
    }
    if (error instanceof HttpErrorResponse) {
      return error.status === 0 || error.status >= 500;
    }
    return false;
  }

  private loadFallbackCatalog(): Observable<IFallbackCatalogPayload> {
    this.pwaService.setOfflinePreviewMode(true);
    if (this.cachedFallback) {
      return of(this.cachedFallback);
    }

    return this._http.get<IFallbackCatalogPayload>(this.fallbackAssetUrl).pipe(
      tap(payload => {
        this.cachedFallback = payload;
      }),
      catchError(() => of({ version: '0', packages: [], stays: [], transport: [] }))
    );
  }

  private filterFallbackPackages(list: IPackages[], filter?: IPackageFilter): IPagedResult<IPackages> {
    let items = [...(list || [])];
    const search = (filter?.search || filter?.searchTerm || '').trim().toLowerCase();
    if (search) {
      items = items.filter(p =>
        [p.packageName, p.destination, p.city, p.country, p.placesToVisit, p.descriptions, p.tags]
          .filter(Boolean)
          .some(v => String(v).toLowerCase().includes(search))
      );
    }
    if (filter?.city) {
      const c = filter.city.trim().toLowerCase();
      items = items.filter(p =>
        (p.city || '').toLowerCase().includes(c) || (p.destination || '').toLowerCase().includes(c)
      );
    }
    if (filter?.country) {
      const cn = filter.country.trim().toLowerCase();
      items = items.filter(p => (p.country || '').toLowerCase().includes(cn));
    }
    if (filter?.packageType) {
      const pt = filter.packageType.trim().toLowerCase();
      items = items.filter(p => p.packageType.toLowerCase() === pt);
    }
    if (filter?.tag) {
      const tag = filter.tag.trim().toLowerCase();
      items = items.filter(p => (p.tags || '').toLowerCase().includes(tag));
    }
    if (filter?.tier) {
      const tier = filter.tier.trim().toLowerCase();
      items = items.filter(p => (p.tier || '').toLowerCase() === tier);
    }
    if (filter?.minPrice !== undefined) items = items.filter(p => p.price >= filter.minPrice!);
    if (filter?.maxPrice !== undefined) items = items.filter(p => p.price <= filter.maxPrice!);
    if (filter?.minDays !== undefined) items = items.filter(p => p.numberOfDays >= filter.minDays!);
    if (filter?.guests !== undefined) {
      items = items.filter(p => (p.minGuests ?? 1) <= filter.guests! && (p.maxGuests ?? 10) >= filter.guests!);
    }

    items.sort((a, b) => {
      switch ((filter?.sortBy || '').toLowerCase()) {
        case 'price_desc': return b.price - a.price;
        case 'rating_desc':
        case 'rating': return (b.rating || 0) - (a.rating || 0);
        case 'duration_desc': return b.numberOfDays - a.numberOfDays;
        case 'name': return a.packageName.localeCompare(b.packageName);
        default: return a.price - b.price;
      }
    });

    return this.paginate(items, filter?.page, filter?.pageSize);
  }

  private filterFallbackStays(list: IHotel[], filter?: IHotelFilter): IPagedResult<IHotel> {
    let items = [...(list || [])];
    const search = (filter?.search || filter?.searchTerm || '').trim().toLowerCase();
    if (search) {
      items = items.filter(h =>
        [h.hotelName, h.propertyType, h.city, h.country, h.description, h.amenities]
          .filter(Boolean)
          .some(v => String(v).toLowerCase().includes(search))
      );
    }
    if (filter?.city) {
      const c = filter.city.trim().toLowerCase();
      items = items.filter(h => h.city.toLowerCase().includes(c));
    }
    if (filter?.propertyType) {
      const pt = filter.propertyType.trim().toLowerCase();
      items = items.filter(h => (h.propertyType || 'hotel').toLowerCase().includes(pt));
    }
    if (filter?.minRating !== undefined) items = items.filter(h => h.rating >= filter.minRating!);
    if (filter?.minPrice !== undefined) items = items.filter(h => h.price >= filter.minPrice!);
    if (filter?.maxPrice !== undefined) items = items.filter(h => h.price <= filter.maxPrice!);
    if (filter?.freeCancellation) items = items.filter(h => h.freeCancellation);
    if (filter?.payAtProperty) items = items.filter(h => h.payAtProperty);
    if (filter?.breakfastIncluded) items = items.filter(h => h.breakfastIncluded);
    if (filter?.hasWifi) items = items.filter(h => h.hasWifi);
    if (filter?.hasPool) items = items.filter(h => h.hasPool);
    if (filter?.beachAccess) items = items.filter(h => h.beachAccess);
    if (filter?.familyRooms) items = items.filter(h => h.familyRooms);
    if (filter?.petFriendly) items = items.filter(h => h.petFriendly);

    items.sort((a, b) => {
      switch ((filter?.sortBy || '').toLowerCase()) {
        case 'price_desc': return b.price - a.price;
        case 'rating_desc': return (b.guestReviewScore || b.rating * 2) - (a.guestReviewScore || a.rating * 2);
        case 'city': return a.city.localeCompare(b.city);
        case 'name': return a.hotelName.localeCompare(b.hotelName);
        default: return a.price - b.price;
      }
    });

    return this.paginate(items, filter?.page, filter?.pageSize);
  }

  private filterFallbackTransport(list: IVehicle[], filter?: IVehicleFilter): IPagedResult<IVehicle> {
    let items = [...(list || [])];
    const search = (filter?.search || filter?.searchTerm || '').trim().toLowerCase();
    if (search) {
      items = items.filter(v =>
        [v.vehicleName, v.vehicleType, v.city, v.origin, v.destination, v.seatClass, v.fuelType]
          .filter(Boolean)
          .some(x => String(x).toLowerCase().includes(search))
      );
    }
    if (filter?.vehicleType) {
      const vt = filter.vehicleType.trim().toLowerCase();
      items = items.filter(v => v.vehicleType.toLowerCase().includes(vt));
    }
    if (filter?.city) {
      const c = filter.city.trim().toLowerCase();
      items = items.filter(v =>
        (v.city || '').toLowerCase().includes(c) ||
        (v.origin || '').toLowerCase().includes(c) ||
        (v.destination || '').toLowerCase().includes(c)
      );
    }
    if (filter?.minSeats !== undefined) items = items.filter(v => (v.seatingCapacity || 4) >= filter.minSeats!);
    if (filter?.minPrice !== undefined) items = items.filter(v => (v.pricePerDay || v.ratePerHour * 8) >= filter.minPrice!);
    if (filter?.maxPrice !== undefined) items = items.filter(v => (v.pricePerDay || v.ratePerHour * 8) <= filter.maxPrice!);
    if (filter?.driverIncluded !== undefined) items = items.filter(v => Boolean(v.driverIncluded) === filter.driverIncluded);
    if (filter?.gearIncluded !== undefined) items = items.filter(v => Boolean(v.gearIncluded) === filter.gearIncluded);
    if (filter?.maxStops !== undefined) items = items.filter(v => (v.stops ?? 0) <= filter.maxStops!);

    items.sort((a, b) => {
      const priceA = a.pricePerDay || a.ratePerHour * 8;
      const priceB = b.pricePerDay || b.ratePerHour * 8;
      switch ((filter?.sortBy || '').toLowerCase()) {
        case 'price_desc': return priceB - priceA;
        case 'rating_desc': return (b.rating || 0) - (a.rating || 0);
        case 'seats_desc': return (b.seatingCapacity || 0) - (a.seatingCapacity || 0);
        case 'name': return a.vehicleName.localeCompare(b.vehicleName);
        default: return priceA - priceB;
      }
    });

    return this.paginate(items, filter?.page, filter?.pageSize);
  }

  private filterFallbackUnified(fb: IFallbackCatalogPayload, filter?: IUnifiedCatalogFilter): IPagedResult<IUnifiedCatalogItem> {
    const vertical = (filter?.vertical || 'all').toLowerCase();
    const combined: IUnifiedCatalogItem[] = [];

    if (vertical === 'all' || vertical === 'package') {
      const pkgs = this.filterFallbackPackages(fb.packages, {
        search: filter?.q,
        city: filter?.city,
        country: filter?.country,
        packageType: vertical === 'package' ? filter?.type : undefined,
        tag: filter?.tag,
        tier: filter?.tier,
        minPrice: filter?.minPrice,
        maxPrice: filter?.maxPrice,
        guests: filter?.guests,
        page: 1,
        pageSize: 100
      }).items;
      pkgs.forEach(p => combined.push({
        id: p.packageId,
        vertical: 'package',
        title: p.packageName,
        subtitle: `${p.numberOfDays}D / ${p.numberOfNights}N · ${p.destination || p.city}`,
        description: p.descriptions,
        city: p.city || p.destination || '',
        country: p.country,
        type: p.packageType,
        tier: p.tier,
        price: p.price,
        currency: p.currency || 'INR',
        pricingUnit: 'per person',
        rating: p.rating || 4.7,
        reviewScore: Math.round((p.rating || 4.7) * 20) / 10,
        tags: (p.tags || '').split(',').map(s => s.trim()).filter(Boolean),
        highlights: p.placesToVisit,
        availableCount: p.availableSeats ?? 10,
        maxCapacity: p.maxGuests ?? 8,
        isFeatured: !!p.isFeatured,
        isAvailable: p.isAvailable !== false,
        numberOfDays: p.numberOfDays,
        numberOfNights: p.numberOfNights,
        accommodation: p.accommodation,
        itineraryLegs: (p.itineraryLegs || '').split('|').map(s => s.trim()).filter(Boolean)
      }));
    }

    if (vertical === 'all' || vertical === 'stay') {
      const stays = this.filterFallbackStays(fb.stays, {
        search: filter?.q,
        city: filter?.city,
        propertyType: filter?.type,
        minPrice: filter?.minPrice,
        maxPrice: filter?.maxPrice,
        freeCancellation: filter?.freeCancellation,
        payAtProperty: filter?.payAtProperty,
        breakfastIncluded: filter?.breakfastIncluded,
        hasWifi: filter?.hasWifi,
        hasPool: filter?.hasPool,
        beachAccess: filter?.beachAccess,
        familyRooms: filter?.familyRooms,
        petFriendly: filter?.petFriendly,
        page: 1,
        pageSize: 100
      }).items;
      stays.forEach(h => combined.push({
        id: h.hotelId,
        vertical: 'stay',
        title: h.hotelName,
        subtitle: `${h.propertyType || 'Hotel'} · ${h.city}${h.country ? ', ' + h.country : ''}`,
        description: h.description,
        city: h.city,
        country: h.country,
        type: h.propertyType || 'Hotel',
        tier: h.rating >= 5 ? 'Luxury' : (h.rating >= 4 ? 'Mid-Range' : 'Budget'),
        price: h.price,
        currency: h.currency || 'INR',
        pricingUnit: 'per night',
        rating: h.rating,
        reviewScore: h.guestReviewScore || h.rating * 2,
        tags: (h.amenities || '').split(',').map(s => s.trim()).filter(Boolean),
        highlights: h.roomOptions || h.amenities,
        availableCount: h.availableRooms ?? 10,
        maxCapacity: (h.maxGuestsPerRoom || 2) * (h.availableRooms || 5),
        isFeatured: h.rating >= 5,
        isAvailable: h.isAvailable !== false,
        freeCancellation: h.freeCancellation,
        payAtProperty: h.payAtProperty,
        breakfastIncluded: h.breakfastIncluded,
        hasWifi: h.hasWifi,
        hasPool: h.hasPool,
        beachAccess: h.beachAccess,
        familyRooms: h.familyRooms,
        petFriendly: h.petFriendly
      }));
    }

    if (vertical === 'all' || vertical === 'transport') {
      const rides = this.filterFallbackTransport(fb.transport, {
        search: filter?.q,
        city: filter?.city,
        vehicleType: filter?.type,
        minPrice: filter?.minPrice,
        maxPrice: filter?.maxPrice,
        minSeats: filter?.guests,
        gearIncluded: filter?.gearIncluded,
        maxStops: filter?.maxStops,
        page: 1,
        pageSize: 100
      }).items;
      rides.forEach(v => combined.push({
        id: v.vehicleId,
        vertical: 'transport',
        title: v.vehicleName,
        subtitle: `${v.vehicleType} · ${v.origin && v.destination ? v.origin + ' → ' + v.destination : (v.city || 'Multi-city')}`,
        description: v.baggageAllowance,
        city: v.city || v.origin || 'Global',
        type: v.vehicleType,
        tier: v.seatClass,
        price: v.pricePerDay || v.ratePerHour * 8,
        currency: v.currency || 'INR',
        pricingUnit: v.pricingUnit || 'per day',
        rating: v.rating || 4.7,
        reviewScore: Math.round((v.rating || 4.7) * 20) / 10,
        tags: [v.vehicleType, v.seatClass || '', v.gearIncluded ? 'Gear Included' : ''].filter(Boolean),
        highlights: v.origin && v.destination ? `${v.origin} → ${v.destination}` : v.city,
        availableCount: 1,
        maxCapacity: v.seatingCapacity || 4,
        isFeatured: (v.rating || 0) >= 4.8,
        isAvailable: v.isAvailable !== false,
        origin: v.origin,
        destination: v.destination,
        durationMinutes: v.durationMinutes,
        stops: v.stops,
        baggageAllowance: v.baggageAllowance,
        seatClass: v.seatClass,
        gearIncluded: v.gearIncluded,
        instantConfirmation: v.instantConfirmation
      }));
    }

    const sort = (filter?.sort || filter?.sortBy || '').toLowerCase();
    combined.sort((a, b) => {
      if (sort === 'price_asc') return a.price - b.price;
      if (sort === 'price_desc') return b.price - a.price;
      if (sort === 'rating_desc') return (b.reviewScore || b.rating * 2) - (a.reviewScore || a.rating * 2);
      if (sort === 'name') return a.title.localeCompare(b.title);
      return Number(b.isFeatured) - Number(a.isFeatured) || (b.reviewScore || 0) - (a.reviewScore || 0);
    });

    return this.paginate(combined, filter?.page, filter?.pageSize);
  }

  private buildFallbackFacets(fb: IFallbackCatalogPayload): ICatalogFacets {
    const countBy = (arr: string[]) => {
      const mapCounts = new Map<string, number>();
      arr.filter(Boolean).forEach(val => mapCounts.set(val, (mapCounts.get(val) || 0) + 1));
      return Array.from(mapCounts.entries())
        .map(([value, count]) => ({ value, count }))
        .sort((a, b) => b.count - a.count || a.value.localeCompare(b.value));
    };

    const prices = [
      ...fb.packages.map(p => p.price),
      ...fb.stays.map(h => h.price),
      ...fb.transport.map(v => v.pricePerDay || v.ratePerHour * 8)
    ];

    return {
      totalItems: fb.packages.length + fb.stays.length + fb.transport.length,
      verticals: [
        { value: 'package', count: fb.packages.length },
        { value: 'stay', count: fb.stays.length },
        { value: 'transport', count: fb.transport.length }
      ],
      cities: countBy([
        ...fb.packages.map(p => p.city || p.destination || ''),
        ...fb.stays.map(h => h.city),
        ...fb.transport.map(v => v.city || '')
      ]),
      countries: countBy([
        ...fb.packages.map(p => p.country || ''),
        ...fb.stays.map(h => h.country || '')
      ]),
      propertyTypes: countBy(fb.stays.map(h => h.propertyType || 'Hotel')),
      vehicleTypes: countBy(fb.transport.map(v => v.vehicleType)),
      packageTags: countBy(
        fb.packages.flatMap(p => (p.tags || '').split(',').map(t => t.trim().toLowerCase()))
      ),
      packageTiers: countBy(fb.packages.map(p => p.tier || 'Mid-Range')),
      priceRange: {
        min: prices.length ? Math.min(...prices) : 0,
        max: prices.length ? Math.max(...prices) : 0
      }
    };
  }

  private paginate<T>(items: T[], page?: number, pageSize?: number): IPagedResult<T> {
    const p = Math.max(1, page || 1);
    const size = Math.max(1, Math.min(100, pageSize || 12));
    const totalCount = items.length;
    const totalPages = Math.max(1, Math.ceil(totalCount / size));
    return {
      items: items.slice((p - 1) * size, p * size),
      totalCount,
      page: p,
      pageSize: size,
      totalPages
    };
  }

  // ====================================================================
  // HELPERS
  // ====================================================================

  private buildParams(query?: Record<string, any>): HttpParams {
    let params = new HttpParams();
    if (!query) {
      return params;
    }

    Object.entries(query).forEach(([key, value]) => {
      if (value !== undefined && value !== null && value !== '') {
        params = params.set(key, String(value));
      }
    });

    return params;
  }

  private errorHandler = (error: HttpErrorResponse): Observable<never> => {
    console.error('CustomerService HTTP Error:', error);
    return throwError(() => new Error(extractHttpErrorMessage(error)));
  };
}

export function extractHttpErrorMessage(error: HttpErrorResponse): string {
  if (error.status === 0) {
    return 'Unable to connect to the TravelAway API. Please verify the backend server is running.';
  }

  const body = error.error;
  if (body) {
    if (typeof body === 'string' && body.trim().length > 0) {
      return body;
    }
    if (typeof body.message === 'string' && body.message.trim().length > 0) {
      return body.message;
    }
    if (body.errors && typeof body.errors === 'object') {
      const firstErrors = Object.values(body.errors)
        .flat()
        .filter((msg): msg is string => typeof msg === 'string');
      if (firstErrors.length > 0) {
        return firstErrors.join(' ');
      }
    }
    if (typeof body.detail === 'string' && body.detail.trim().length > 0) {
      return body.detail;
    }
    if (typeof body.title === 'string' && body.title.trim().length > 0) {
      return body.title;
    }
  }

  if (error.status === 401) {
    return 'Invalid credentials or your session has expired. Please sign in again.';
  }
  if (error.status === 403) {
    return 'You do not have permission to perform this action.';
  }
  if (error.status === 404) {
    return 'The requested resource was not found.';
  }
  if (error.status === 409) {
    return 'A conflict occurred while processing your request.';
  }

  return error.message || 'An unexpected server error occurred. Please try again.';
}
