export interface IDestinationGuideSummary {
  id: number;
  slug: string;
  destinationName: string;
  country: string;
  region: string;
  heroSubtitle: string;
  localCurrency: string;
  bestSeasons: string;
  matchKeywords: string[];
  hubProcedureCount: number;
  transitLegCount: number;
  restaurantCount: number;
  photoSpotCount: number;
  scamAlertCount: number;
}

export interface INationalityVisaRule {
  nationality: string;
  visaType: string;
  maxStay: string;
  notes: string;
  officialPortalUrl: string;
}

export interface IEmergencyContacts {
  police: string;
  ambulance: string;
  touristPolice: string;
  embassyNotes: string;
}

export interface IOfficialPortal {
  name: string;
  category: string;
  url: string;
  description: string;
  isOfficialGovernment: boolean;
}

export interface IHotelCheckInGuide {
  standardCheckIn: string;
  standardCheckOut: string;
  earlyDropAndLuggageRules: string;
  depositExpectation: string;
  idPassportPolicy: string;
  wifiAndPowerNotes: string;
  localTaxesAndFees: string;
}

export interface IGuideAttraction {
  name: string;
  area: string;
  category: string;
  summary: string;
  bookingPlatform: string;
  bookingUrl: string;
  estimatedTicketInr: number;
  advanceBookingAlert: string;
  timeSlots: string;
  cancellationPolicy: string;
  isNearbyFreeTimeSpot: boolean;
}

export interface IBudgetTemplate {
  defaultDays: number;
  flightsOrIntercityInr: number;
  stayPerNightInr: number;
  localTransitPerDayInr: number;
  foodPerDayInr: number;
  attractionTicketsInr: number;
  simOrEsimInr: number;
  shoppingInr: number;
  contingencyPercent: number;
}

export interface IHubProcedure {
  id: number;
  hubName: string;
  hubCode: string;
  hubType: string;
  transportMode: string;
  flowType: string;
  title: string;
  checkInWindow: string;
  steps: string[];
  baggageNotes: string;
  immigrationCustomsNotes: string;
  exitAndSimNotes: string;
  minimumConnectionMinutes?: number | null;
}

export interface ITransitLeg {
  id: number;
  routeName: string;
  fromHub: string;
  toArea: string;
  mode: string;
  operatorCategory: string;
  providerName: string;
  estimatedCostInr: number;
  durationMinutes: number;
  luggageFriendliness: string;
  boardingOrRentalPoint: string;
  bookingUrl?: string;
  notes: string;
}

export interface IGuideRestaurant {
  id: number;
  name: string;
  area: string;
  dietaryTags: string[];
  mustTryDishes: string;
  priceRangeInr: string;
  safeEatingTip: string;
  mapLink?: string;
}

export interface IPhotoSpot {
  id: number;
  name: string;
  area: string;
  coordinates: string;
  bestTimeOfDay: string;
  lightingNote: string;
  angleTip: string;
  crowdAvoidanceWindow: string;
  tags: string[];
  isInstagramWorthy: boolean;
}

export interface IScamAlert {
  id: number;
  title: string;
  riskArea: string;
  severity: 'High' | 'Medium' | 'Low' | string;
  howItWorks: string;
  howToAvoid: string;
  whatToSay: string;
}

export interface IPackingItem {
  id: number;
  scope: 'Universal' | 'WeatherSpecific' | 'DestinationSpecific' | string;
  category: string;
  itemName: string;
  weatherCondition: string;
  reason: string;
  isEssential: boolean;
}

export interface IShoppingItem {
  id: number;
  itemName: string;
  category: string;
  whereToBuy: string;
  priceBenchmarkInr: number;
  bargainingTip: string;
  taxRefundNote: string;
}

export interface ILocalFood {
  id: number;
  dishName: string;
  description: string;
  dietaryTags: string[];
  typicalPriceInr: number;
  whereToTry: string;
  safeEatingTip: string;
}

export interface IDestinationGuideDetail {
  id: number;
  slug: string;
  destinationName: string;
  country: string;
  region: string;
  heroSubtitle: string;
  passportValidityRule: string;
  visaSummary: string;
  visaByNationality: INationalityVisaRule[];
  arrivalCardNotes: string;
  customsRules: string;
  bestSeasons: string;
  weatherProfile: string;
  dressCode: string;
  localCurrency: string;
  emergencyNumbers: IEmergencyContacts;
  officialPortals: IOfficialPortal[];
  hotelCheckInGuide: IHotelCheckInGuide;
  attractions: IGuideAttraction[];
  budgetTemplate: IBudgetTemplate;
  matchKeywords: string[];
  updatedAt: string;

  hubProcedures: IHubProcedure[];
  transitLegs: ITransitLeg[];
  restaurants: IGuideRestaurant[];
  photoSpots: IPhotoSpot[];
  scamAlerts: IScamAlert[];
  packingItems: IPackingItem[];
  shoppingItems: IShoppingItem[];
  localFoods: ILocalFood[];
}

export interface IDietaryFilterOption {
  key: string;
  label: string;
}

export const DIETARY_TAG_OPTIONS: readonly IDietaryFilterOption[] = [
  { key: 'pure_veg', label: 'Pure Veg' },
  { key: 'jain', label: 'Jain Food' },
  { key: 'vegan', label: 'Vegan' },
  { key: 'halal', label: 'Halal' },
  { key: 'non_veg', label: 'Non-Veg' },
  { key: 'seafood', label: 'Seafood' },
  { key: 'asian', label: 'Asian' },
  { key: 'street_food', label: 'Local Street Food' },
  { key: 'allergy_friendly', label: 'Allergy-Friendly' }
];

export const DEFAULT_DOCUMENT_VAULT_ITEMS: readonly { id: string; label: string; tip: string }[] = [
  { id: 'passport', label: 'Passport (6+ months validity, 2+ blank pages) + cloud/offline scan', tip: 'Verify exact expiry date before booking flights.' },
  { id: 'visa', label: 'Visa / e-Visa / K-ETA / eTravel QR printed & saved offline', tip: 'Immigration halls often have weak Wi-Fi.' },
  { id: 'flights', label: 'Outbound & Return Flight / Rail / Ferry e-tickets (PNR)', tip: 'Onward ticket proof is commonly requested at check-in.' },
  { id: 'stays', label: 'Hotel / Resort vouchers with local address & phone number', tip: 'Needed for arrival cards & taxi drivers.' },
  { id: 'insurance', label: 'Travel & medical insurance policy + 24/7 claim hotline', tip: 'Covers delays, bags, and adventure water sports.' },
  { id: 'emergency', label: 'Emergency contacts, embassy phone & backup bank card numbers', tip: 'Keep card-blocking numbers saved offline.' }
];
