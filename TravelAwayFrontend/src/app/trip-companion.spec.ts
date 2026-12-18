import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { finalize } from 'rxjs/operators';
import { describe, it, expect, beforeEach, afterEach } from 'vitest';
import { API_BASE_URL } from './core/api.config';
import { IDestinationGuideDetail } from './travelaway-interfaces/customer-interface/destination-guide';
import { GuideService } from './travelaway-services/guide-service/guide.service';
import { PwaService } from './travelaway-services/pwa-service/pwa.service';

const MOCK_GUIDE: IDestinationGuideDetail = {
  id: 1,
  slug: 'phu-quoc',
  destinationName: 'Phu Quoc Island',
  country: 'Vietnam',
  region: 'Southeast Asia',
  heroSubtitle: 'Sunset Town, Kiss Bridge & Hon Thom Cable Car',
  passportValidityRule: '6+ months validity',
  visaSummary: '30-day island visa exemption for direct arrivals.',
  visaByNationality: [
    {
      nationality: 'India',
      visaType: '30-Day Phu Quoc Visa-Free',
      maxStay: '30 days',
      notes: 'Direct or same-PNR airside transit into PQC.',
      officialPortalUrl: 'https://evisa.gov.vn'
    }
  ],
  arrivalCardNotes: 'No paper arrival card needed.',
  customsRules: 'Declare cash > USD 5,000.',
  bestSeasons: 'November – April',
  weatherProfile: '26–33C tropical',
  dressCode: 'Smart casual; cover shoulders at pagodas.',
  localCurrency: 'VND',
  emergencyNumbers: { police: '113', ambulance: '115', touristPolice: '1900', embassyNotes: 'HCMC consulates' },
  officialPortals: [
    { name: 'Vietnam e-Visa', category: 'Government', url: 'https://evisa.gov.vn', description: 'Official portal', isOfficialGovernment: true }
  ],
  hotelCheckInGuide: {
    standardCheckIn: '14:00',
    standardCheckOut: '12:00',
    earlyDropAndLuggageRules: 'Free luggage storage',
    depositExpectation: 'None at boutique stays',
    idPassportPolicy: 'Photocopy only',
    wifiAndPowerNotes: 'Type A/C/F',
    localTaxesAndFees: 'VAT included'
  },
  attractions: [],
  budgetTemplate: {
    defaultDays: 5,
    flightsOrIntercityInr: 22000,
    stayPerNightInr: 4500,
    localTransitPerDayInr: 650,
    foodPerDayInr: 1200,
    attractionTicketsInr: 7400,
    simOrEsimInr: 750,
    shoppingInr: 3500,
    contingencyPercent: 10
  },
  matchKeywords: ['phu quoc', 'sunset town', 'hon thom'],
  updatedAt: '2026-12-18T00:00:00Z',
  hubProcedures: [
    {
      id: 1,
      hubName: 'Phu Quoc Airport',
      hubCode: 'PQC',
      hubType: 'Airport',
      transportMode: 'Flight',
      flowType: 'ArrivalInternational',
      title: 'PQC Arrival',
      checkInWindow: '40 mins',
      steps: ['Clear immigration', 'Collect bag'],
      baggageNotes: 'Fast carousels',
      immigrationCustomsNotes: 'X-ray exit',
      exitAndSimNotes: 'Buy Viettel SIM'
    }
  ],
  transitLegs: [
    {
      id: 1,
      routeName: 'PQC -> North',
      fromHub: 'PQC',
      toArea: 'Duong Dong',
      mode: 'Public Bus',
      operatorCategory: 'Government / Public',
      providerName: 'VinBus 17',
      estimatedCostInr: 0,
      durationMinutes: 45,
      luggageFriendliness: 'Good',
      boardingOrRentalPoint: 'Gate A',
      notes: 'Free electric bus'
    }
  ],
  restaurants: [
    {
      id: 1,
      name: 'Ganesh Pure Veg & Jain',
      area: 'Duong Dong',
      dietaryTags: ['pure_veg', 'jain', 'vegan'],
      mustTryDishes: 'Jain Dal Tadka',
      priceRangeInr: '₹450 – ₹800',
      safeEatingTip: 'No onion/garlic option available'
    }
  ],
  photoSpots: [
    {
      id: 1,
      name: 'Kiss Bridge',
      area: 'Sunset Town',
      coordinates: '10.0298, 104.0063',
      bestTimeOfDay: 'Sunset',
      lightingNote: 'Golden hour silhouette',
      angleTip: 'Use 2x telephoto',
      crowdAvoidanceWindow: '16:45',
      tags: ['sunset'],
      isInstagramWorthy: true
    }
  ],
  scamAlerts: [
    {
      id: 1,
      title: 'Unmetered Airport Taxi',
      riskArea: 'PQC Curb',
      severity: 'High',
      howItWorks: 'Fake Grab badges',
      howToAvoid: 'Use Grab app or VinBus',
      whatToSay: 'No thank you, my Grab is booked.'
    }
  ],
  packingItems: [
    {
      id: 1,
      scope: 'Universal',
      category: 'Documents',
      itemName: 'Passport + copies',
      weatherCondition: 'All',
      reason: 'Required everywhere',
      isEssential: true
    }
  ],
  shoppingItems: [],
  localFoods: []
};

describe('Door-to-Door Trip Companion — GuideService Offline Fallback, Checklists & Budget Export', () => {
  let service: GuideService;
  let pwaService: PwaService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });
    service = TestBed.inject(GuideService);
    pwaService = TestBed.inject(PwaService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('falls back to bundled offline guides when API returns ERR_CONNECTION_REFUSED (status 0)', () => {
    let isLoading = true;
    let loaded: IDestinationGuideDetail | null | undefined;

    service
      .getGuideBySlug('phu-quoc')
      .pipe(finalize(() => { isLoading = false; }))
      .subscribe(g => { loaded = g; });

    const apiReq = httpMock.expectOne(`${API_BASE_URL}/guides/phu-quoc`);
    apiReq.error(new ProgressEvent('error'), { status: 0, statusText: 'Unknown Error' });

    const fallbackReq = httpMock.expectOne('assets/fallback-catalog.json');
    fallbackReq.flush({ guides: [MOCK_GUIDE] });

    expect(isLoading).toBe(false);
    expect(pwaService.isOfflinePreview).toBe(true);
    expect(loaded).not.toBeNull();
    expect(loaded!.slug).toBe('phu-quoc');
    expect(loaded!.restaurants[0].dietaryTags).toContain('jain');
  });

  it('resolves destination keywords to the matching seeded guide slug', () => {
    expect(service.resolveSlugForDestination('Sunset Town, Phu Quoc')).toBe('phu-quoc');
    expect(service.resolveSlugForDestination('Moalboal & Bohol, Philippines')).toBe('cebu-bohol');
    expect(service.resolveSlugForDestination('Gangwon & Seoul, South Korea')).toBe('seoul-gangwon');
    expect(service.resolveSlugForDestination('Hosur to Goa Roadtrip')).toBe('goa-hosur');
    expect(service.resolveSlugForDestination('Ubud, Bali')).toBe('bali');
    expect(service.resolveSlugForDestination('Kyoto & Tokyo')).toBe('tokyo-kyoto');
  });

  it('persists interactive document vault and packing checklists in localStorage per destination', () => {
    const docsAfterAdd = service.toggleDocumentItem('phu-quoc', 'passport');
    expect(docsAfterAdd.has('passport')).toBe(true);
    expect(service.getCheckedDocumentIds('phu-quoc').has('passport')).toBe(true);
    expect(service.getCheckedDocumentIds('seoul-gangwon').has('passport')).toBe(false);

    const packAfterAdd = service.togglePackingItem('phu-quoc', 'Universal-Passport');
    expect(packAfterAdd.has('Universal-Passport')).toBe(true);
    const packAfterRemove = service.togglePackingItem('phu-quoc', 'Universal-Passport');
    expect(packAfterRemove.has('Universal-Passport')).toBe(false);
  });

  it('exports end-to-end trip budget breakdown in active display currency for GlobalLedger', () => {
    const json = service.exportBudgetForGlobalLedger({
      destinationName: 'Phu Quoc Island',
      days: 5,
      travelers: 2,
      currencyCode: 'KRW',
      rateFromInr: 16.4,
      breakdownInr: [
        { label: 'Flights', category: 'transport', amountInr: 44000 },
        { label: 'Stays', category: 'stay', amountInr: 18000 }
      ],
      contingencyPercent: 10
    });

    const parsed = JSON.parse(json);
    expect(parsed.schema).toBe('globalledger-budget-v1');
    expect(parsed.currency).toBe('KRW');
    expect(parsed.travelers).toBe(2);
    // Subtotal = 62,000 INR + 10% contingency (6,200) = 68,200 INR * 16.4 = 1,118,480 KRW
    expect(parsed.totalAmount).toBe(1118480);
    expect(parsed.perTravelerAmount).toBe(559240);
    expect(parsed.items.length).toBe(3);
  });
});
