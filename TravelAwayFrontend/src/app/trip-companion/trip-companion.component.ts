import { Component, OnDestroy, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { Subject } from 'rxjs';
import { finalize, takeUntil } from 'rxjs/operators';
import {
  DEFAULT_DOCUMENT_VAULT_ITEMS,
  DIETARY_TAG_OPTIONS,
  IDestinationGuideDetail,
  IDestinationGuideSummary,
  IHubProcedure,
  ILocalFood,
  INationalityVisaRule,
  IPackingItem,
  IPhotoSpot,
  IGuideRestaurant,
  ITransitLeg
} from '../travelaway-interfaces/customer-interface/destination-guide';
import { CurrencyService } from '../travelaway-services/currency-service/currency.service';
import { GuideService } from '../travelaway-services/guide-service/guide.service';
import { PwaService } from '../travelaway-services/pwa-service/pwa.service';
import { ToastService } from '../travelaway-services/toast-service/toast.service';

export type GuideSectionId =
  | 'entry'
  | 'departure'
  | 'arrival'
  | 'transit'
  | 'explore'
  | 'food'
  | 'packing'
  | 'scams'
  | 'budget';

@Component({
  selector: 'app-trip-companion',
  standalone: false,
  template: `
    <app-header></app-header>
    <div class="guide-shell">
      <div class="container">
        <!-- Hero Header -->
        <div class="guide-hero">
          <div class="hero-top">
            <div>
              <span class="hero-kicker">
                <i class="fa fa-compass"></i> DOOR-TO-DOOR TRIP COMPANION · OFFLINE PWA READY
              </span>
              <h1>{{ guide ? guide.destinationName : 'Global Door-to-Door Survival Guide' }}</h1>
              <p class="hero-sub">
                {{ guide ? guide.heroSubtitle : 'Visas, hub departure & transit procedures, public vs rental transport, dietary food guides, photo spots, scam alerts & live multi-currency budgets.' }}
              </p>
            </div>
            <div class="hero-actions" *ngIf="guide">
              <button type="button" class="btn-hero-primary" (click)="saveCurrentGuideOffline()">
                <i class="fa fa-download"></i> Save Offline
              </button>
              <button type="button" class="btn-hero-ghost" (click)="printGuide()">
                <i class="fa fa-print"></i> Print Guide
              </button>
              <a class="btn-hero-ghost" [routerLink]="['/explore']" [queryParams]="{ q: guide.destinationName }">
                <i class="fa fa-suitcase"></i> Browse Packages
              </a>
            </div>
          </div>

          <!-- Destination Switcher Pills -->
          <div class="dest-switcher" *ngIf="summaries.length > 0">
            <button
              type="button"
              class="dest-pill"
              *ngFor="let item of summaries"
              [class.active]="guide?.slug === item.slug"
              (click)="selectDestination(item.slug)">
              <span class="dest-name">{{ item.destinationName }}</span>
              <span class="dest-meta">{{ item.country }} · {{ item.localCurrency.split(' ')[0] }}</span>
            </button>
          </div>
        </div>

        <!-- Loading Skeleton -->
        <div class="guide-loading" *ngIf="isLoading">
          <div class="skeleton-bar wide"></div>
          <div class="skeleton-grid">
            <div class="skeleton-card" *ngFor="let i of [1,2,3]"></div>
          </div>
        </div>

        <!-- Not Found / Error -->
        <div class="guide-empty" *ngIf="!isLoading && !guide">
          <i class="fa fa-map-o fa-3x"></i>
          <h3>No matching destination guide found</h3>
          <p>Select one of our curated global guides above or retry live data.</p>
          <button type="button" class="btn btn-primary" (click)="selectDestination('phu-quoc')">
            Open Phu Quoc Guide
          </button>
        </div>

        <!-- Main 9-Section Trip Companion Content -->
        <ng-container *ngIf="!isLoading && guide">
          <!-- Sticky Journey Timeline Tabs -->
          <nav class="journey-tabs" aria-label="Door-to-Door Journey Sections">
            <button
              type="button"
              class="journey-tab"
              *ngFor="let tab of sectionTabs"
              [class.active]="activeSection === tab.id"
              (click)="activeSection = tab.id">
              <span class="tab-num">{{ tab.step }}</span>
              <i class="fa" [ngClass]="tab.icon"></i>
              <span>{{ tab.label }}</span>
            </button>
          </nav>

          <!-- =============================================================== -->
          <!-- SECTION 1: PRE-TRIP ENTRY RULES, VISAS, PORTALS & DOCUMENT VAULT -->
          <!-- =============================================================== -->
          <section class="guide-card" *ngIf="activeSection === 'entry'">
            <div class="section-head">
              <h2><i class="fa fa-id-card-o"></i> 1. Pre-Trip Entry Rules, Visas & Official Booking Portals</h2>
              <span class="badge-pill">{{ guide.country }} · {{ guide.localCurrency }}</span>
            </div>

            <div class="info-banner">
              <strong><i class="fa fa-passport fa-book"></i> Passport Validity Rule:</strong>
              {{ guide.passportValidityRule }}
            </div>

            <p class="lead-copy">{{ guide.visaSummary }}</p>

            <!-- Nationality Filter -->
            <div class="sub-block" *ngIf="guide.visaByNationality.length > 0">
              <div class="filter-row">
                <h3>Visa / e-Visa / ETA / VOA by Nationality</h3>
                <div class="chip-group">
                  <button
                    type="button"
                    class="chip"
                    [class.active]="selectedNationality === 'ALL'"
                    (click)="selectedNationality = 'ALL'">
                    All Passports
                  </button>
                  <button
                    type="button"
                    class="chip"
                    *ngFor="let rule of guide.visaByNationality"
                    [class.active]="selectedNationality === rule.nationality"
                    (click)="selectedNationality = rule.nationality">
                    {{ rule.nationality }}
                  </button>
                </div>
              </div>

              <div class="card-grid two-col">
                <div class="mini-card" *ngFor="let rule of filteredVisaRules">
                  <div class="mini-card-head">
                    <strong>{{ rule.nationality }}</strong>
                    <span class="tag-chip green">{{ rule.maxStay }}</span>
                  </div>
                  <div class="visa-type">{{ rule.visaType }}</div>
                  <p class="muted-text">{{ rule.notes }}</p>
                  <a
                    *ngIf="rule.officialPortalUrl"
                    [href]="rule.officialPortalUrl"
                    target="_blank"
                    rel="noopener noreferrer"
                    class="portal-link">
                    <i class="fa fa-external-link"></i> Official Portal
                  </a>
                </div>
              </div>
            </div>

            <div class="card-grid two-col">
              <div class="mini-card">
                <h4><i class="fa fa-qrcode"></i> Arrival Card & Digital Entry</h4>
                <p>{{ guide.arrivalCardNotes }}</p>
              </div>
              <div class="mini-card">
                <h4><i class="fa fa-shield"></i> Customs & Restricted Items</h4>
                <p>{{ guide.customsRules }}</p>
              </div>
            </div>

            <!-- Official Portals & Trusted Booking Links -->
            <div class="sub-block">
              <h3>Official Government Portals & Trusted Booking Links</h3>
              <div class="card-grid two-col">
                <div class="mini-card" *ngFor="let portal of guide.officialPortals">
                  <div class="mini-card-head">
                    <strong>{{ portal.name }}</strong>
                    <span class="tag-chip" [ngClass]="portal.isOfficialGovernment ? 'green' : 'blue'">
                      {{ portal.isOfficialGovernment ? 'Official Govt' : portal.category }}
                    </span>
                  </div>
                  <p class="muted-text">{{ portal.description }}</p>
                  <a [href]="portal.url" target="_blank" rel="noopener noreferrer" class="portal-link">
                    <i class="fa fa-external-link"></i> Open {{ portal.name }}
                  </a>
                </div>
              </div>
            </div>

            <!-- Emergency Numbers -->
            <div class="emergency-strip">
              <div class="em-item"><span>Police</span><strong>{{ guide.emergencyNumbers.police || '112' }}</strong></div>
              <div class="em-item"><span>Ambulance</span><strong>{{ guide.emergencyNumbers.ambulance || '112' }}</strong></div>
              <div class="em-item"><span>Tourist Police / Helpline</span><strong>{{ guide.emergencyNumbers.touristPolice }}</strong></div>
              <div class="em-note"><i class="fa fa-university"></i> {{ guide.emergencyNumbers.embassyNotes }}</div>
            </div>

            <!-- Offline Document Vault Checklist -->
            <div class="sub-block">
              <div class="filter-row">
                <h3><i class="fa fa-check-square-o"></i> Offline Document Vault Checklist</h3>
                <span class="progress-badge">{{ checkedDocs.size }} / {{ documentVaultItems.length }} Ready</span>
              </div>
              <div class="checklist-grid">
                <label
                  class="check-row"
                  *ngFor="let doc of documentVaultItems"
                  [class.checked]="checkedDocs.has(doc.id)">
                  <input
                    type="checkbox"
                    [checked]="checkedDocs.has(doc.id)"
                    (change)="toggleDocument(doc.id)">
                  <div>
                    <strong>{{ doc.label }}</strong>
                    <small>{{ doc.tip }}</small>
                  </div>
                </label>
              </div>
            </div>
          </section>

          <!-- =============================================================== -->
          <!-- SECTION 2: DEPARTURE PROCEDURES (MODE- & HUB-SPECIFIC)          -->
          <!-- =============================================================== -->
          <section class="guide-card" *ngIf="activeSection === 'departure'">
            <div class="section-head">
              <h2><i class="fa fa-plane"></i> 2. Departure Procedures (Flight, Train, Bus & Ferry)</h2>
              <div class="chip-group">
                <button
                  type="button"
                  class="chip"
                  *ngFor="let m of ['ALL', 'Flight', 'Train', 'Bus', 'Ferry']"
                  [class.active]="selectedDepartureMode === m"
                  (click)="selectedDepartureMode = m">
                  {{ m === 'ALL' ? 'All Modes' : m }}
                </button>
              </div>
            </div>

            <div class="info-banner">
              <strong>Universal Carry-On & Security Reminder:</strong>
              Liquids/gels ≤ 100 ml in a single 1L clear zip bag; lithium power banks (&lt;100Wh) &amp; spare camera batteries MUST travel in cabin luggage—never in checked bags.
            </div>

            <div class="proc-list" *ngIf="departureProcedures.length > 0; else noDepartureMatch">
              <div class="proc-card" *ngFor="let proc of departureProcedures">
                <div class="proc-head">
                  <div>
                    <span class="tag-chip blue">{{ proc.transportMode }}</span>
                    <span class="tag-chip">{{ formatFlowLabel(proc.flowType) }}</span>
                    <span class="hub-code" *ngIf="proc.hubCode">{{ proc.hubCode }}</span>
                    <h3>{{ proc.title }}</h3>
                    <div class="muted-text">{{ proc.hubName }} ({{ proc.hubType }})</div>
                  </div>
                  <div class="window-box" *ngIf="proc.checkInWindow">
                    <i class="fa fa-clock-o"></i> {{ proc.checkInWindow }}
                  </div>
                </div>
                <ol class="step-ol">
                  <li *ngFor="let step of proc.steps">{{ step }}</li>
                </ol>
                <div class="proc-notes">
                  <div *ngIf="proc.baggageNotes"><strong><i class="fa fa-suitcase"></i> Baggage & Liquids:</strong> {{ proc.baggageNotes }}</div>
                  <div *ngIf="proc.immigrationCustomsNotes"><strong><i class="fa fa-shield"></i> Security / Exit:</strong> {{ proc.immigrationCustomsNotes }}</div>
                  <div *ngIf="proc.exitAndSimNotes"><strong><i class="fa fa-lightbulb-o"></i> Terminal Tip:</strong> {{ proc.exitAndSimNotes }}</div>
                </div>
              </div>
            </div>
            <ng-template #noDepartureMatch>
              <div class="empty-inline">
                No {{ selectedDepartureMode }} departure card specifically seeded for {{ guide.destinationName }} — switch to <strong>All Modes</strong> to inspect all available hub checklists.
              </div>
            </ng-template>
          </section>

          <!-- =============================================================== -->
          <!-- SECTION 3: ARRIVAL, TRANSIT & EXITING THE HUB                   -->
          <!-- =============================================================== -->
          <section class="guide-card" *ngIf="activeSection === 'arrival'">
            <div class="section-head">
              <h2><i class="fa fa-exchange"></i> 3. Arrival, Transit & Exiting the Airport / Station</h2>
              <div class="chip-group">
                <button
                  type="button"
                  class="chip"
                  *ngFor="let f of arrivalFlowFilters"
                  [class.active]="selectedArrivalFlow === f.value"
                  (click)="selectedArrivalFlow = f.value">
                  {{ f.label }}
                </button>
              </div>
            </div>

            <div class="proc-list" *ngIf="arrivalProcedures.length > 0; else noArrivalMatch">
              <div class="proc-card" *ngFor="let proc of arrivalProcedures">
                <div class="proc-head">
                  <div>
                    <span class="tag-chip" [ngClass]="proc.flowType.includes('SelfTransfer') ? 'red' : 'green'">
                      {{ formatFlowLabel(proc.flowType) }}
                    </span>
                    <span class="tag-chip blue">{{ proc.transportMode }}</span>
                    <span class="hub-code" *ngIf="proc.hubCode">{{ proc.hubCode }}</span>
                    <h3>{{ proc.title }}</h3>
                    <div class="muted-text">{{ proc.hubName }}</div>
                  </div>
                  <div class="window-box" [class.alert-box]="proc.minimumConnectionMinutes">
                    <i class="fa fa-clock-o"></i>
                    <span *ngIf="proc.minimumConnectionMinutes">Min Connection: {{ proc.minimumConnectionMinutes }} mins · </span>
                    {{ proc.checkInWindow }}
                  </div>
                </div>
                <ol class="step-ol">
                  <li *ngFor="let step of proc.steps">{{ step }}</li>
                </ol>
                <div class="proc-notes">
                  <div *ngIf="proc.immigrationCustomsNotes"><strong><i class="fa fa-id-badge"></i> Immigration & Customs:</strong> {{ proc.immigrationCustomsNotes }}</div>
                  <div *ngIf="proc.baggageNotes"><strong><i class="fa fa-suitcase"></i> Baggage Carousel / Re-Check:</strong> {{ proc.baggageNotes }}</div>
                  <div *ngIf="proc.exitAndSimNotes"><strong><i class="fa fa-wifi"></i> SIM / ATM / Scam-Free Exit:</strong> {{ proc.exitAndSimNotes }}</div>
                </div>
              </div>
            </div>
            <ng-template #noArrivalMatch>
              <div class="empty-inline">
                No hub card matches that filter for {{ guide.destinationName }} — choose <strong>All Arrival & Transit Flows</strong>.
              </div>
            </ng-template>
          </section>

          <!-- =============================================================== -->
          <!-- SECTION 4: HUB-TO-HOTEL TRANSIT & HOTEL CHECK-IN GUIDE          -->
          <!-- =============================================================== -->
          <section class="guide-card" *ngIf="activeSection === 'transit'">
            <div class="section-head">
              <h2><i class="fa fa-bus"></i> 4. Hub-to-Hotel & Point-to-Point Transit (Public vs Private/Rental)</h2>
              <div class="chip-group">
                <button type="button" class="chip" [class.active]="transitOperatorFilter === 'ALL'" (click)="transitOperatorFilter = 'ALL'">All Operators</button>
                <button type="button" class="chip" [class.active]="transitOperatorFilter === 'PUBLIC'" (click)="transitOperatorFilter = 'PUBLIC'">Government / Public</button>
                <button type="button" class="chip" [class.active]="transitOperatorFilter === 'PRIVATE'" (click)="transitOperatorFilter = 'PRIVATE'">Private / Rental</button>
              </div>
            </div>

            <div class="card-grid two-col">
              <div class="mini-card transit-card" *ngFor="let leg of filteredTransitLegs">
                <div class="mini-card-head">
                  <span class="tag-chip" [ngClass]="isPublicOperator(leg) ? 'green' : 'amber'">
                    {{ leg.operatorCategory }}
                  </span>
                  <span class="tag-chip blue">{{ leg.mode }}</span>
                </div>
                <h4>{{ leg.routeName }}</h4>
                <div class="transit-provider">{{ leg.providerName }}</div>
                <div class="transit-stats">
                  <span><i class="fa fa-money"></i> <strong>{{ leg.estimatedCostInr === 0 ? 'FREE' : currencyService.formatFromInr(leg.estimatedCostInr) }}</strong></span>
                  <span><i class="fa fa-clock-o"></i> {{ leg.durationMinutes }} min</span>
                  <span><i class="fa fa-suitcase"></i> {{ leg.luggageFriendliness }}</span>
                </div>
                <p class="muted-text"><strong>Where to board / rent:</strong> {{ leg.boardingOrRentalPoint }}</p>
                <p class="muted-text" *ngIf="leg.notes">{{ leg.notes }}</p>
                <a *ngIf="leg.bookingUrl" [href]="leg.bookingUrl" target="_blank" rel="noopener noreferrer" class="portal-link">
                  <i class="fa fa-external-link"></i> App / Booking Portal
                </a>
              </div>
            </div>

            <!-- Hotel Check-In Guide -->
            <div class="sub-block hotel-checkin-box">
              <h3><i class="fa fa-bed"></i> Hotel & Stay Check-In Survival Guide ({{ guide.destinationName }})</h3>
              <div class="card-grid two-col">
                <div class="mini-card">
                  <strong>Standard Check-In / Check-Out</strong>
                  <p>Check-in: {{ guide.hotelCheckInGuide.standardCheckIn }} · Check-out: {{ guide.hotelCheckInGuide.standardCheckOut }}</p>
                  <strong>Early Drop & Luggage Storage</strong>
                  <p class="muted-text">{{ guide.hotelCheckInGuide.earlyDropAndLuggageRules }}</p>
                </div>
                <div class="mini-card">
                  <strong>Deposit & ID / Passport Scan</strong>
                  <p class="muted-text"><strong>Deposit:</strong> {{ guide.hotelCheckInGuide.depositExpectation }}</p>
                  <p class="muted-text"><strong>ID Policy:</strong> {{ guide.hotelCheckInGuide.idPassportPolicy }}</p>
                </div>
                <div class="mini-card">
                  <strong>Wi-Fi & Power Plugs</strong>
                  <p class="muted-text">{{ guide.hotelCheckInGuide.wifiAndPowerNotes }}</p>
                </div>
                <div class="mini-card">
                  <strong>Local Taxes & Resort Fees</strong>
                  <p class="muted-text">{{ guide.hotelCheckInGuide.localTaxesAndFees }}</p>
                </div>
              </div>
            </div>
          </section>

          <!-- =============================================================== -->
          <!-- SECTION 5: PLACES TO EXPLORE, TICKETS & PHOTO SPOTS DIRECTORY   -->
          <!-- =============================================================== -->
          <section class="guide-card" *ngIf="activeSection === 'explore'">
            <div class="section-head">
              <h2><i class="fa fa-camera"></i> 5. Places to Explore, Direct Tickets & Photo Spots Directory</h2>
            </div>

            <h3>Curated Attractions & Free-Time Spots Near Hotels</h3>
            <div class="card-grid two-col">
              <div class="mini-card" *ngFor="let spot of guide.attractions">
                <div class="mini-card-head">
                  <span class="tag-chip" [ngClass]="spot.isNearbyFreeTimeSpot ? 'green' : 'blue'">
                    {{ spot.isNearbyFreeTimeSpot ? 'Free-Time Spot' : spot.category }}
                  </span>
                  <strong>{{ spot.estimatedTicketInr === 0 ? 'FREE' : currencyService.formatFromInr(spot.estimatedTicketInr) }}</strong>
                </div>
                <h4>{{ spot.name }}</h4>
                <div class="muted-text"><i class="fa fa-map-marker"></i> {{ spot.area }} · {{ spot.timeSlots }}</div>
                <p>{{ spot.summary }}</p>
                <div class="alert-inline" *ngIf="spot.advanceBookingAlert">
                  <i class="fa fa-bell-o"></i> <strong>Booking Alert:</strong> {{ spot.advanceBookingAlert }}
                </div>
                <div class="muted-text"><small><strong>Cancellation:</strong> {{ spot.cancellationPolicy }}</small></div>
                <a *ngIf="spot.bookingUrl" [href]="spot.bookingUrl" target="_blank" rel="noopener noreferrer" class="portal-link">
                  <i class="fa fa-ticket"></i> Book on {{ spot.bookingPlatform }}
                </a>
              </div>
            </div>

            <div class="sub-block">
              <div class="filter-row">
                <h3><i class="fa fa-instagram"></i> Dedicated Photo Spots Directory ({{ filteredPhotoSpots.length }})</h3>
                <label class="toggle-inline">
                  <input type="checkbox" [(ngModel)]="instagramOnly"> Instagram-Worthy Only
                </label>
              </div>
              <div class="card-grid two-col">
                <div class="mini-card photo-card" *ngFor="let ps of filteredPhotoSpots">
                  <div class="mini-card-head">
                    <strong>{{ ps.name }}</strong>
                    <span class="tag-chip amber"><i class="fa fa-sun-o"></i> {{ ps.bestTimeOfDay }}</span>
                  </div>
                  <div class="muted-text"><i class="fa fa-map-pin"></i> {{ ps.area }} <span *ngIf="ps.coordinates">({{ ps.coordinates }})</span></div>
                  <p><strong>Light:</strong> {{ ps.lightingNote }}</p>
                  <p><strong>Angle Tip:</strong> {{ ps.angleTip }}</p>
                  <p class="muted-text"><strong>Beat Crowds:</strong> {{ ps.crowdAvoidanceWindow }}</p>
                  <div class="tag-list">
                    <span class="tag-chip" *ngFor="let t of ps.tags">#{{ t }}</span>
                  </div>
                </div>
              </div>
            </div>
          </section>

          <!-- =============================================================== -->
          <!-- SECTION 6: FOOD, DIETARY PREFERENCES & LOCAL SPECIALTIES        -->
          <!-- =============================================================== -->
          <section class="guide-card" *ngIf="activeSection === 'food'">
            <div class="section-head">
              <h2><i class="fa fa-cutlery"></i> 6. Food, Strict Dietary Filters & Local Specialties</h2>
            </div>

            <div class="chip-group dietary-bar">
              <button
                type="button"
                class="chip"
                [class.active]="selectedDietaryTag === 'ALL'"
                (click)="selectedDietaryTag = 'ALL'">
                All Diets
              </button>
              <button
                type="button"
                class="chip"
                *ngFor="let diet of dietaryOptions"
                [class.active]="selectedDietaryTag === diet.key"
                (click)="selectedDietaryTag = diet.key">
                {{ diet.label }}
              </button>
            </div>

            <h3>Verified Restaurants ({{ filteredRestaurants.length }})</h3>
            <div class="card-grid two-col" *ngIf="filteredRestaurants.length > 0; else noRestaurantMatch">
              <div class="mini-card" *ngFor="let rest of filteredRestaurants">
                <div class="mini-card-head">
                  <strong>{{ rest.name }}</strong>
                  <span class="price-pill">{{ rest.priceRangeInr }}</span>
                </div>
                <div class="muted-text"><i class="fa fa-map-marker"></i> {{ rest.area }}</div>
                <div class="tag-list">
                  <span class="tag-chip green" *ngFor="let tag of rest.dietaryTags">{{ formatDietLabel(tag) }}</span>
                </div>
                <p><strong>Must Try:</strong> {{ rest.mustTryDishes }}</p>
                <p class="safe-tip"><i class="fa fa-check-circle"></i> {{ rest.safeEatingTip }}</p>
              </div>
            </div>
            <ng-template #noRestaurantMatch>
              <div class="empty-inline">
                No restaurants tagged with <strong>{{ formatDietLabel(selectedDietaryTag) }}</strong> in this guide yet — switch to <strong>All Diets</strong> to see all curated options.
              </div>
            </ng-template>

            <div class="sub-block">
              <h3>"What to Eat Here" — Local Specialties ({{ filteredLocalFoods.length }})</h3>
              <div class="card-grid two-col">
                <div class="mini-card" *ngFor="let dish of filteredLocalFoods">
                  <div class="mini-card-head">
                    <strong>{{ dish.dishName }}</strong>
                    <span class="price-pill">{{ currencyService.formatFromInr(dish.typicalPriceInr) }}</span>
                  </div>
                  <div class="tag-list">
                    <span class="tag-chip blue" *ngFor="let tag of dish.dietaryTags">{{ formatDietLabel(tag) }}</span>
                  </div>
                  <p>{{ dish.description }}</p>
                  <div class="muted-text"><strong>Where to Try:</strong> {{ dish.whereToTry }}</div>
                  <p class="safe-tip"><i class="fa fa-shield"></i> {{ dish.safeEatingTip }}</p>
                </div>
              </div>
            </div>
          </section>

          <!-- =============================================================== -->
          <!-- SECTION 7: WEATHER-BASED PACKING & UNIVERSAL MUST-HAVES         -->
          <!-- =============================================================== -->
          <section class="guide-card" *ngIf="activeSection === 'packing'">
            <div class="section-head">
              <h2><i class="fa fa-briefcase"></i> 7. Weather-Based Packing & Interactive Checklist</h2>
              <span class="progress-badge">{{ packedCount }} / {{ guide.packingItems.length }} Packed</span>
            </div>

            <div class="card-grid two-col">
              <div class="mini-card">
                <strong><i class="fa fa-sun-o"></i> Best Seasons & Weather Profile</strong>
                <p>{{ guide.bestSeasons }}</p>
                <p class="muted-text">{{ guide.weatherProfile }}</p>
              </div>
              <div class="mini-card">
                <strong><i class="fa fa-user"></i> Cultural & Temple Dress Code</strong>
                <p>{{ guide.dressCode }}</p>
              </div>
            </div>

            <div class="sub-block">
              <h3>Universal Travel Must-Haves</h3>
              <div class="checklist-grid">
                <label
                  class="check-row"
                  *ngFor="let item of universalPackingItems"
                  [class.checked]="checkedPacking.has(packingKey(item))">
                  <input
                    type="checkbox"
                    [checked]="checkedPacking.has(packingKey(item))"
                    (change)="togglePacking(item)">
                  <div>
                    <strong>{{ item.itemName }} <span class="tag-chip red" *ngIf="item.isEssential">Essential</span></strong>
                    <small>{{ item.category }} · {{ item.reason }}</small>
                  </div>
                </label>
              </div>
            </div>

            <div class="sub-block">
              <h3>Destination & Weather-Specific Wardrobe ({{ guide.destinationName }})</h3>
              <div class="checklist-grid">
                <label
                  class="check-row"
                  *ngFor="let item of weatherPackingItems"
                  [class.checked]="checkedPacking.has(packingKey(item))">
                  <input
                    type="checkbox"
                    [checked]="checkedPacking.has(packingKey(item))"
                    (change)="togglePacking(item)">
                  <div>
                    <strong>{{ item.itemName }} <span class="tag-chip amber">{{ item.weatherCondition }}</span></strong>
                    <small>{{ item.category }} · {{ item.reason }}</small>
                  </div>
                </label>
              </div>
            </div>
          </section>

          <!-- =============================================================== -->
          <!-- SECTION 8: DESTINATION SCAMS & HOW TO AVOID THEM                -->
          <!-- =============================================================== -->
          <section class="guide-card" *ngIf="activeSection === 'scams'">
            <div class="section-head">
              <h2><i class="fa fa-exclamation-triangle"></i> 8. Destination Scams & Exact Protection Scripts</h2>
              <span class="badge-pill">{{ guide.scamAlerts.length }} Active Alerts</span>
            </div>

            <div class="scam-list">
              <div class="scam-card" *ngFor="let scam of guide.scamAlerts" [ngClass]="'sev-' + scam.severity.toLowerCase()">
                <div class="mini-card-head">
                  <h3>{{ scam.title }}</h3>
                  <span class="tag-chip" [ngClass]="scam.severity === 'High' ? 'red' : scam.severity === 'Medium' ? 'amber' : 'blue'">
                    {{ scam.severity }} Risk
                  </span>
                </div>
                <div class="muted-text"><i class="fa fa-map-marker"></i> Risk Area: {{ scam.riskArea }}</div>
                <p><strong>How it works:</strong> {{ scam.howItWorks }}</p>
                <p class="avoid-line"><strong><i class="fa fa-shield"></i> How to avoid:</strong> {{ scam.howToAvoid }}</p>
                <div class="script-box" *ngIf="scam.whatToSay">
                  <strong><i class="fa fa-comment-o"></i> What to say:</strong> {{ scam.whatToSay }}
                </div>
              </div>
            </div>
          </section>

          <!-- =============================================================== -->
          <!-- SECTION 9: SHOPPING GUIDE & LIVE MULTI-CURRENCY BUDGET          -->
          <!-- =============================================================== -->
          <section class="guide-card" *ngIf="activeSection === 'budget'">
            <div class="section-head">
              <h2><i class="fa fa-shopping-bag"></i> 9. Shopping Guide & Live Multi-Currency Budget Breakdown</h2>
              <span class="badge-pill">Displaying in {{ currencyService.current.code }}</span>
            </div>

            <h3>"Things to Buy There" & Tax-Refund Rules</h3>
            <div class="card-grid two-col">
              <div class="mini-card" *ngFor="let shop of guide.shoppingItems">
                <div class="mini-card-head">
                  <strong>{{ shop.itemName }}</strong>
                  <span class="price-pill">~{{ currencyService.formatFromInr(shop.priceBenchmarkInr) }}</span>
                </div>
                <div class="muted-text">{{ shop.category }} · Buy at: {{ shop.whereToBuy }}</div>
                <p><strong>Bargaining / Value Tip:</strong> {{ shop.bargainingTip }}</p>
                <p class="safe-tip"><i class="fa fa-receipt fa-file-text-o"></i> <strong>Tax Refund:</strong> {{ shop.taxRefundNote }}</p>
              </div>
            </div>

            <!-- Interactive Live Multi-Currency Budget Breakdown -->
            <div class="sub-block budget-box">
              <div class="filter-row">
                <h3><i class="fa fa-calculator"></i> End-to-End Live Trip Budget Breakdown</h3>
                <button type="button" class="btn-hero-primary" (click)="exportBudgetToGlobalLedger()">
                  <i class="fa fa-share-square-o"></i> Export to GlobalLedger JSON
                </button>
              </div>

              <div class="budget-controls">
                <label>
                  Trip Days
                  <input type="number" min="1" max="30" [(ngModel)]="budgetDays">
                </label>
                <label>
                  Travelers
                  <input type="number" min="1" max="20" [(ngModel)]="budgetTravelers">
                </label>
                <label>
                  Contingency Buffer (%)
                  <input type="number" min="0" max="30" [(ngModel)]="budgetContingencyPct">
                </label>
                <label>
                  Display Currency
                  <select [ngModel]="currencyService.current.code" (ngModelChange)="currencyService.setCurrency($event)">
                    <option *ngFor="let c of currencyService.currencies" [value]="c.code">{{ c.label }}</option>
                  </select>
                </label>
              </div>

              <div class="budget-table">
                <div class="budget-row header">
                  <span>Category</span>
                  <span>Group Total ({{ currencyService.current.code }})</span>
                  <span>Per Traveler</span>
                </div>
                <div class="budget-row" *ngFor="let line of budgetLines">
                  <span>{{ line.label }}</span>
                  <strong>{{ currencyService.formatFromInr(line.amountInr) }}</strong>
                  <span>{{ currencyService.formatFromInr(line.amountInr / safeTravelers) }}</span>
                </div>
                <div class="budget-row subtotal">
                  <span>Contingency Buffer ({{ budgetContingencyPct }}%)</span>
                  <strong>{{ currencyService.formatFromInr(budgetContingencyInr) }}</strong>
                  <span>{{ currencyService.formatFromInr(budgetContingencyInr / safeTravelers) }}</span>
                </div>
                <div class="budget-row grand-total">
                  <span>Estimated End-to-End Total ({{ budgetDays }}D · {{ safeTravelers }} Travelers)</span>
                  <strong>{{ currencyService.formatFromInr(budgetGrandTotalInr) }}</strong>
                  <strong>{{ currencyService.formatFromInr(budgetGrandTotalInr / safeTravelers) }} / person</strong>
                </div>
              </div>
            </div>
          </section>
        </ng-container>
      </div>
    </div>
    <app-footer></app-footer>
  `,
  styles: [`
    .guide-shell { background: #f4f7fb; min-height: 85vh; padding: 72px 0 60px; }
    .guide-hero {
      background: linear-gradient(135deg, #0f172a 0%, #1e3a5f 60%, #0d9488 100%);
      color: #fff; border-radius: 14px; padding: 26px 28px; margin-bottom: 20px;
      box-shadow: 0 12px 30px rgba(15, 23, 42, 0.16);
    }
    .hero-top { display: flex; justify-content: space-between; align-items: flex-start; gap: 16px; flex-wrap: wrap; }
    .hero-kicker { font-size: 11px; letter-spacing: 1px; font-weight: 700; color: #5eead4; display: inline-block; margin-bottom: 6px; }
    .guide-hero h1 { margin: 0 0 8px; font-size: 28px; font-weight: 800; }
    .hero-sub { margin: 0; color: #cbd5e1; max-width: 720px; font-size: 14px; }
    .hero-actions { display: flex; gap: 8px; flex-wrap: wrap; }
    .btn-hero-primary {
      background: #14b8a6; color: #042f2e; border: none; border-radius: 8px;
      padding: 8px 14px; font-weight: 700; font-size: 13px; cursor: pointer;
    }
    .btn-hero-ghost {
      background: rgba(255,255,255,0.12); color: #fff; border: 1px solid rgba(255,255,255,0.28);
      border-radius: 8px; padding: 8px 14px; font-weight: 600; font-size: 13px; text-decoration: none; cursor: pointer;
    }
    .dest-switcher { display: flex; gap: 8px; flex-wrap: wrap; margin-top: 18px; }
    .dest-pill {
      background: rgba(255,255,255,0.1); border: 1px solid rgba(255,255,255,0.2);
      color: #e2e8f0; border-radius: 10px; padding: 7px 12px; text-align: left; cursor: pointer;
      display: flex; flex-direction: column; transition: all 0.15s ease;
    }
    .dest-pill.active, .dest-pill:hover { background: #ffffff; color: #0f172a; border-color: #ffffff; }
    .dest-name { font-weight: 700; font-size: 13px; }
    .dest-meta { font-size: 11px; opacity: 0.75; }

    .journey-tabs {
      display: flex; gap: 6px; overflow-x: auto; padding: 8px; background: #fff;
      border-radius: 12px; margin-bottom: 18px; box-shadow: 0 2px 10px rgba(15, 23, 42, 0.06);
      position: sticky; top: 8px; z-index: 20;
    }
    .journey-tab {
      border: 1px solid #e2e8f0; background: #f8fafc; color: #334155; border-radius: 8px;
      padding: 8px 12px; font-size: 12px; font-weight: 700; white-space: nowrap; cursor: pointer;
      display: inline-flex; align-items: center; gap: 6px;
    }
    .journey-tab.active { background: #0f172a; color: #fff; border-color: #0f172a; }
    .tab-num {
      background: rgba(20, 184, 166, 0.2); color: #0f766e; border-radius: 99px;
      width: 18px; height: 18px; font-size: 11px; display: inline-flex; align-items: center; justify-content: center;
    }
    .journey-tab.active .tab-num { background: #14b8a6; color: #042f2e; }

    .guide-card {
      background: #fff; border-radius: 14px; padding: 24px;
      box-shadow: 0 4px 18px rgba(15, 23, 42, 0.06);
    }
    .section-head { display: flex; justify-content: space-between; align-items: center; gap: 12px; flex-wrap: wrap; margin-bottom: 16px; }
    .section-head h2 { margin: 0; font-size: 20px; font-weight: 800; color: #0f172a; }
    .badge-pill, .progress-badge {
      background: #ecfeff; color: #0e7490; border: 1px solid #a5f3fc;
      padding: 4px 12px; border-radius: 99px; font-size: 12px; font-weight: 700;
    }
    .info-banner {
      background: #eff6ff; border-left: 4px solid #2563eb; color: #1e3a8a;
      padding: 12px 16px; border-radius: 8px; margin-bottom: 16px; font-size: 13.5px;
    }
    .lead-copy { font-size: 14.5px; color: #334155; line-height: 1.6; margin-bottom: 18px; }
    .sub-block { margin-top: 22px; padding-top: 18px; border-top: 1px solid #e2e8f0; }
    .sub-block h3 { margin: 0 0 12px; font-size: 16px; font-weight: 800; color: #0f172a; }
    .filter-row { display: flex; justify-content: space-between; align-items: center; gap: 10px; flex-wrap: wrap; margin-bottom: 12px; }
    .chip-group { display: flex; gap: 6px; flex-wrap: wrap; }
    .chip {
      border: 1px solid #cbd5e1; background: #fff; color: #334155; border-radius: 99px;
      padding: 5px 12px; font-size: 12px; font-weight: 600; cursor: pointer;
    }
    .chip.active { background: #0d9488; color: #fff; border-color: #0d9488; }
    .dietary-bar { margin-bottom: 16px; }

    .card-grid { display: grid; gap: 14px; }
    .card-grid.two-col { grid-template-columns: repeat(auto-fit, minmax(300px, 1fr)); }
    .mini-card {
      border: 1px solid #e2e8f0; border-radius: 10px; padding: 14px 16px; background: #f8fafc;
    }
    .mini-card h4 { margin: 6px 0 4px; font-size: 15px; font-weight: 700; color: #0f172a; }
    .mini-card-head { display: flex; justify-content: space-between; align-items: center; gap: 8px; flex-wrap: wrap; }
    .visa-type { font-weight: 700; color: #0f766e; margin: 6px 0; font-size: 13.5px; }
    .muted-text { color: #64748b; font-size: 13px; margin: 4px 0; }
    .portal-link { display: inline-block; margin-top: 6px; font-size: 12.5px; font-weight: 700; color: #0284c7; }
    .tag-list { display: flex; gap: 5px; flex-wrap: wrap; margin: 8px 0; }
    .tag-chip {
      display: inline-block; padding: 2px 8px; border-radius: 99px; font-size: 11px; font-weight: 700;
      background: #e2e8f0; color: #334155;
    }
    .tag-chip.green { background: #dcfce7; color: #166534; }
    .tag-chip.blue { background: #dbeafe; color: #1e40af; }
    .tag-chip.amber { background: #fef3c7; color: #92400e; }
    .tag-chip.red { background: #fee2e2; color: #991b1b; }
    .price-pill { font-weight: 800; color: #0f766e; font-size: 13px; }

    .emergency-strip {
      margin-top: 18px; background: #fef2f2; border: 1px solid #fecaca; border-radius: 10px;
      padding: 14px 16px; display: flex; flex-wrap: wrap; gap: 16px; align-items: center;
    }
    .em-item { display: flex; flex-direction: column; min-width: 110px; }
    .em-item span { font-size: 11px; color: #991b1b; font-weight: 700; text-transform: uppercase; }
    .em-item strong { font-size: 16px; color: #7f1d1d; }
    .em-note { font-size: 12.5px; color: #7f1d1d; flex: 1; min-width: 220px; }

    .checklist-grid { display: grid; gap: 8px; }
    .check-row {
      display: flex; align-items: flex-start; gap: 10px; padding: 10px 12px;
      border: 1px solid #e2e8f0; border-radius: 8px; background: #fff; cursor: pointer; font-weight: 400;
    }
    .check-row.checked { background: #f0fdf4; border-color: #86efac; text-decoration: line-through; opacity: 0.82; }
    .check-row strong { display: block; font-size: 13.5px; color: #0f172a; }
    .check-row small { color: #64748b; font-size: 12px; }

    .proc-list { display: grid; gap: 16px; }
    .proc-card { border: 1px solid #cbd5e1; border-radius: 12px; padding: 16px 18px; background: #fcfdff; }
    .proc-head { display: flex; justify-content: space-between; align-items: flex-start; gap: 12px; flex-wrap: wrap; margin-bottom: 10px; }
    .proc-head h3 { margin: 6px 0 2px; font-size: 16px; font-weight: 800; }
    .hub-code { background: #0f172a; color: #fff; font-size: 11px; font-weight: 800; padding: 2px 7px; border-radius: 5px; margin-left: 6px; }
    .window-box {
      background: #e0f2fe; color: #075985; padding: 6px 10px; border-radius: 8px; font-size: 12px; font-weight: 700;
    }
    .window-box.alert-box { background: #fef3c7; color: #92400e; }
    .step-ol { padding-left: 20px; margin: 10px 0 12px; }
    .step-ol li { margin-bottom: 6px; font-size: 13.5px; color: #1e293b; line-height: 1.5; }
    .proc-notes { display: grid; gap: 6px; font-size: 12.5px; color: #334155; background: #f1f5f9; padding: 10px 12px; border-radius: 8px; }

    .transit-provider { font-size: 13px; font-weight: 600; color: #0d9488; margin-bottom: 8px; }
    .transit-stats { display: flex; gap: 14px; flex-wrap: wrap; font-size: 13px; margin-bottom: 8px; color: #0f172a; }
    .alert-inline { background: #fffbeb; border: 1px solid #fde68a; color: #92400e; padding: 6px 10px; border-radius: 6px; font-size: 12px; margin: 8px 0; }
    .safe-tip { font-size: 12.5px; color: #166534; margin-top: 6px; }
    .toggle-inline { font-size: 13px; font-weight: 600; cursor: pointer; display: inline-flex; align-items: center; gap: 6px; }

    .scam-list { display: grid; gap: 14px; }
    .scam-card { border: 1px solid #fecaca; border-left: 5px solid #dc2626; border-radius: 10px; padding: 16px; background: #fffafa; }
    .scam-card.sev-medium { border-color: #fde68a; border-left-color: #d97706; background: #fffdf5; }
    .scam-card.sev-low { border-color: #bfdbfe; border-left-color: #2563eb; background: #f8fbff; }
    .scam-card h3 { margin: 0; font-size: 16px; font-weight: 800; color: #0f172a; }
    .avoid-line { color: #166534; font-size: 13.5px; }
    .script-box { background: #0f172a; color: #f8fafc; padding: 10px 14px; border-radius: 8px; font-size: 13px; margin-top: 8px; }

    .budget-controls { display: grid; grid-template-columns: repeat(auto-fit, minmax(160px, 1fr)); gap: 12px; margin-bottom: 16px; }
    .budget-controls label { display: flex; flex-direction: column; gap: 4px; font-size: 12px; font-weight: 700; color: #334155; }
    .budget-controls input, .budget-controls select {
      border: 1px solid #cbd5e1; border-radius: 8px; padding: 7px 10px; font-size: 13.5px; background: #fff;
    }
    .budget-table { border: 1px solid #e2e8f0; border-radius: 10px; overflow: hidden; }
    .budget-row {
      display: grid; grid-template-columns: 2fr 1fr 1fr; padding: 10px 14px;
      border-bottom: 1px solid #e2e8f0; font-size: 13.5px; align-items: center;
    }
    .budget-row.header { background: #f1f5f9; font-weight: 800; color: #334155; }
    .budget-row.subtotal { background: #f8fafc; }
    .budget-row.grand-total { background: #0f172a; color: #fff; font-size: 14.5px; border-bottom: none; }

    .empty-inline { background: #f8fafc; border: 1px dashed #cbd5e1; border-radius: 10px; padding: 18px; text-align: center; color: #64748b; }
    .guide-empty { text-align: center; padding: 48px 20px; background: #fff; border-radius: 12px; color: #475569; }
    .skeleton-bar { height: 42px; background: #e2e8f0; border-radius: 10px; margin-bottom: 16px; }
    .skeleton-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(240px, 1fr)); gap: 14px; }
    .skeleton-card { height: 180px; background: #e2e8f0; border-radius: 12px; }
  `]
})
export class TripCompanionComponent implements OnInit, OnDestroy {
  private readonly destroy$ = new Subject<void>();

  summaries: IDestinationGuideSummary[] = [];
  guide: IDestinationGuideDetail | null = null;
  isLoading = false;

  activeSection: GuideSectionId = 'entry';
  selectedNationality = 'ALL';
  selectedDepartureMode = 'ALL';
  selectedArrivalFlow = 'ALL';
  transitOperatorFilter: 'ALL' | 'PUBLIC' | 'PRIVATE' = 'ALL';
  selectedDietaryTag = 'ALL';
  instagramOnly = false;

  checkedDocs = new Set<string>();
  checkedPacking = new Set<string>();

  // Interactive budget state
  budgetDays = 5;
  budgetTravelers = 2;
  budgetContingencyPct = 10;

  readonly dietaryOptions = DIETARY_TAG_OPTIONS;
  readonly documentVaultItems = DEFAULT_DOCUMENT_VAULT_ITEMS;

  readonly arrivalFlowFilters = [
    { value: 'ALL', label: 'All Arrival & Transit Flows' },
    { value: 'ArrivalInternational', label: 'International Arrival' },
    { value: 'ArrivalDomestic', label: 'Domestic Arrival' },
    { value: 'TransitSamePnr', label: 'Same-PNR Transit' },
    { value: 'TransitSelfTransfer', label: 'Self-Transfer' }
  ];

  readonly sectionTabs: { id: GuideSectionId; step: number; icon: string; label: string }[] = [
    { id: 'entry', step: 1, icon: 'fa-id-card-o', label: 'Visas & Docs' },
    { id: 'departure', step: 2, icon: 'fa-plane', label: 'Departure' },
    { id: 'arrival', step: 3, icon: 'fa-exchange', label: 'Arrival & Transit' },
    { id: 'transit', step: 4, icon: 'fa-bus', label: 'Transit & Check-In' },
    { id: 'explore', step: 5, icon: 'fa-camera', label: 'Explore & Photo Spots' },
    { id: 'food', step: 6, icon: 'fa-cutlery', label: 'Food & Dietary' },
    { id: 'packing', step: 7, icon: 'fa-briefcase', label: 'Packing' },
    { id: 'scams', step: 8, icon: 'fa-exclamation-triangle', label: 'Scam Alerts' },
    { id: 'budget', step: 9, icon: 'fa-calculator', label: 'Shopping & Budget' }
  ];

  constructor(
    private readonly route: ActivatedRoute,
    private readonly router: Router,
    private readonly guideService: GuideService,
    public readonly currencyService: CurrencyService,
    private readonly pwaService: PwaService,
    private readonly toastService: ToastService
  ) {}

  ngOnInit(): void {
    this.loadSummaries();

    this.route.paramMap.pipe(takeUntil(this.destroy$)).subscribe(params => {
      const slug = params.get('slug') || 'phu-quoc';
      this.loadGuide(slug);
    });

    this.pwaService.retryLiveRequested$.pipe(takeUntil(this.destroy$)).subscribe(() => {
      this.loadSummaries();
      this.loadGuide(this.guide?.slug || 'phu-quoc');
    });
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  selectDestination(slug: string): void {
    this.router.navigate(['/guides', slug]);
  }

  saveCurrentGuideOffline(): void {
    if (!this.guide) {
      return;
    }
    this.guideService.saveGuideToLocalCache(this.guide);
    this.toastService.success(
      `${this.guide.destinationName} survival guide saved locally for offline island & flight access.`,
      'Saved Offline'
    );
  }

  printGuide(): void {
    if (typeof window !== 'undefined' && window.print) {
      window.print();
    }
  }

  toggleDocument(docId: string): void {
    if (!this.guide) {
      return;
    }
    this.checkedDocs = this.guideService.toggleDocumentItem(this.guide.slug, docId);
  }

  packingKey(item: IPackingItem): string {
    return `${item.scope}-${item.itemName}`;
  }

  togglePacking(item: IPackingItem): void {
    if (!this.guide) {
      return;
    }
    this.checkedPacking = this.guideService.togglePackingItem(this.guide.slug, this.packingKey(item));
  }

  get filteredVisaRules(): INationalityVisaRule[] {
    if (!this.guide) {
      return [];
    }
    if (this.selectedNationality === 'ALL') {
      return this.guide.visaByNationality;
    }
    return this.guide.visaByNationality.filter(r => r.nationality === this.selectedNationality);
  }

  get departureProcedures(): IHubProcedure[] {
    if (!this.guide) {
      return [];
    }
    const list = this.guide.hubProcedures.filter(p => p.flowType.startsWith('Departure'));
    const source = list.length > 0 ? list : this.guide.hubProcedures;
    if (this.selectedDepartureMode === 'ALL') {
      return source;
    }
    return source.filter(p => p.transportMode.toLowerCase() === this.selectedDepartureMode.toLowerCase());
  }

  get arrivalProcedures(): IHubProcedure[] {
    if (!this.guide) {
      return [];
    }
    const list = this.guide.hubProcedures.filter(
      p => p.flowType.startsWith('Arrival') || p.flowType.startsWith('Transit')
    );
    const source = list.length > 0 ? list : this.guide.hubProcedures;
    if (this.selectedArrivalFlow === 'ALL') {
      return source;
    }
    return source.filter(p => p.flowType === this.selectedArrivalFlow);
  }

  get filteredTransitLegs(): ITransitLeg[] {
    if (!this.guide) {
      return [];
    }
    if (this.transitOperatorFilter === 'PUBLIC') {
      return this.guide.transitLegs.filter(l => this.isPublicOperator(l));
    }
    if (this.transitOperatorFilter === 'PRIVATE') {
      return this.guide.transitLegs.filter(l => !this.isPublicOperator(l));
    }
    return this.guide.transitLegs;
  }

  isPublicOperator(leg: ITransitLeg): boolean {
    const cat = (leg.operatorCategory || '').toLowerCase();
    return cat.includes('government') || cat.includes('public');
  }

  get filteredPhotoSpots(): IPhotoSpot[] {
    if (!this.guide) {
      return [];
    }
    return this.instagramOnly
      ? this.guide.photoSpots.filter(p => p.isInstagramWorthy)
      : this.guide.photoSpots;
  }

  get filteredRestaurants(): IGuideRestaurant[] {
    if (!this.guide) {
      return [];
    }
    if (this.selectedDietaryTag === 'ALL') {
      return this.guide.restaurants;
    }
    return this.guide.restaurants.filter(r =>
      (r.dietaryTags || []).some(t => t.toLowerCase() === this.selectedDietaryTag)
    );
  }

  get filteredLocalFoods(): ILocalFood[] {
    if (!this.guide) {
      return [];
    }
    if (this.selectedDietaryTag === 'ALL') {
      return this.guide.localFoods;
    }
    return this.guide.localFoods.filter(f =>
      (f.dietaryTags || []).some(t => t.toLowerCase() === this.selectedDietaryTag)
    );
  }

  get universalPackingItems(): IPackingItem[] {
    return (this.guide?.packingItems || []).filter(i => i.scope === 'Universal');
  }

  get weatherPackingItems(): IPackingItem[] {
    return (this.guide?.packingItems || []).filter(i => i.scope !== 'Universal');
  }

  get packedCount(): number {
    if (!this.guide) {
      return 0;
    }
    return this.guide.packingItems.filter(i => this.checkedPacking.has(this.packingKey(i))).length;
  }

  get safeTravelers(): number {
    return Math.max(1, Number(this.budgetTravelers) || 1);
  }

  get budgetLines(): { label: string; category: string; amountInr: number }[] {
    if (!this.guide) {
      return [];
    }
    const tpl = this.guide.budgetTemplate;
    const days = Math.max(1, Number(this.budgetDays) || 1);
    const nights = Math.max(1, days - 1);
    const travelers = this.safeTravelers;
    const rooms = Math.max(1, Math.ceil(travelers / 2));

    return [
      { label: `Flights / Intercity Transport (${travelers} travelers)`, category: 'transport', amountInr: tpl.flightsOrIntercityInr * travelers },
      { label: `Stays (${nights} nights × ${rooms} room${rooms > 1 ? 's' : ''})`, category: 'stay', amountInr: tpl.stayPerNightInr * nights * rooms },
      { label: `Local Transit (${days} days)`, category: 'local_transit', amountInr: tpl.localTransitPerDayInr * days * travelers },
      { label: `Food & Dining (${days} days)`, category: 'food', amountInr: tpl.foodPerDayInr * days * travelers },
      { label: `Attraction Tickets & Tours`, category: 'tickets', amountInr: tpl.attractionTicketsInr * travelers },
      { label: `SIM / eSIM Connectivity`, category: 'sim', amountInr: tpl.simOrEsimInr * travelers },
      { label: `Shopping & Souvenirs`, category: 'shopping', amountInr: tpl.shoppingInr * travelers }
    ];
  }

  get budgetSubtotalInr(): number {
    return this.budgetLines.reduce((sum, l) => sum + l.amountInr, 0);
  }

  get budgetContingencyInr(): number {
    return Math.round(this.budgetSubtotalInr * (Math.max(0, Number(this.budgetContingencyPct) || 0) / 100));
  }

  get budgetGrandTotalInr(): number {
    return this.budgetSubtotalInr + this.budgetContingencyInr;
  }

  exportBudgetToGlobalLedger(): void {
    if (!this.guide) {
      return;
    }
    const json = this.guideService.exportBudgetForGlobalLedger({
      destinationName: this.guide.destinationName,
      days: Math.max(1, Number(this.budgetDays) || 1),
      travelers: this.safeTravelers,
      currencyCode: this.currencyService.current.code,
      rateFromInr: this.currencyService.current.rateFromInr,
      breakdownInr: this.budgetLines,
      contingencyPercent: Math.max(0, Number(this.budgetContingencyPct) || 0)
    });

    if (typeof navigator !== 'undefined' && navigator.clipboard?.writeText) {
      navigator.clipboard.writeText(json).catch(() => {});
    }
    this.toastService.success(
      `GlobalLedger budget JSON (${this.currencyService.current.code}) copied to clipboard for group splitting.`,
      'Exported to GlobalLedger'
    );
  }

  formatFlowLabel(flowType: string): string {
    switch (flowType) {
      case 'DepartureInternational': return 'International Departure';
      case 'DepartureDomestic': return 'Domestic Departure';
      case 'ArrivalInternational': return 'International Arrival';
      case 'ArrivalDomestic': return 'Domestic Arrival';
      case 'TransitSamePnr': return 'Same-PNR Transit';
      case 'TransitSelfTransfer': return 'Self-Transfer Transit';
      default: return flowType;
    }
  }

  formatDietLabel(tag: string): string {
    const match = this.dietaryOptions.find(d => d.key === tag.toLowerCase());
    return match ? match.label : tag;
  }

  private loadSummaries(): void {
    this.guideService
      .getAllGuides()
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: list => {
          this.summaries = list;
        },
        error: () => {
          this.summaries = [];
        }
      });
  }

  private loadGuide(slug: string): void {
    this.isLoading = true;
    this.guideService
      .getGuideBySlug(slug)
      .pipe(
        takeUntil(this.destroy$),
        finalize(() => {
          this.isLoading = false;
        })
      )
      .subscribe({
        next: data => {
          this.guide = data;
          if (data) {
            this.selectedNationality = 'ALL';
            this.selectedDepartureMode = 'ALL';
            this.selectedArrivalFlow = 'ALL';
            this.transitOperatorFilter = 'ALL';
            this.selectedDietaryTag = 'ALL';
            this.budgetDays = data.budgetTemplate?.defaultDays || 5;
            this.budgetContingencyPct = data.budgetTemplate?.contingencyPercent ?? 10;
            this.checkedDocs = this.guideService.getCheckedDocumentIds(data.slug);
            this.checkedPacking = this.guideService.getCheckedPackingIds(data.slug);
          }
        },
        error: () => {
          this.guide = null;
        }
      });
  }
}
