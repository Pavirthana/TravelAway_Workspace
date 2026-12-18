import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable } from 'rxjs';
import { IBooking } from '../../travelaway-interfaces/customer-interface/booking';
import { ITripCartItem } from '../trip-cart-service/trip-cart.service';

export interface IOfflineItineraryEntry {
  id: string;
  source: 'booking' | 'trip-plan';
  referenceCode: string;
  title: string;
  category: string;
  startDate?: string;
  endDate?: string;
  travelers: number;
  totalPriceInr: number;
  status: string;
  notes?: string;
  legs?: { title: string; vertical: string; city: string; priceInr: number; quantity: number }[];
  savedAt: string;
}

const OFFLINE_VAULT_KEY = 'travelaway_offline_itineraries_v1';
const IDB_NAME = 'TravelAwayOfflineDB';
const IDB_STORE = 'itineraries';

@Injectable({
  providedIn: 'root'
})
export class OfflineItineraryService {
  private readonly entriesSubject = new BehaviorSubject<IOfflineItineraryEntry[]>(this.loadFromLocalStorage());
  readonly entries$: Observable<IOfflineItineraryEntry[]> = this.entriesSubject.asObservable();

  constructor() {
    this.hydrateFromIndexedDb();
  }

  get currentEntries(): IOfflineItineraryEntry[] {
    return this.entriesSubject.value;
  }

  syncBookings(bookings: IBooking[]): void {
    if (!Array.isArray(bookings) || bookings.length === 0) {
      return;
    }

    const existingPlans = this.currentEntries.filter(e => e.source === 'trip-plan');
    const bookingEntries: IOfflineItineraryEntry[] = bookings.map(b => ({
      id: `booking-${b.bookingId}`,
      source: 'booking',
      referenceCode: b.bookingReference,
      title: b.itemName || b.packageName || b.hotelName || b.vehicleName || `Booking #${b.bookingId}`,
      category: b.itemType || b.bookingType || 'Trip',
      startDate: b.startDate,
      endDate: b.endDate,
      travelers: b.guestCount || 1,
      totalPriceInr: b.totalPrice || 0,
      status: b.status || 'Confirmed',
      notes: b.specialRequests,
      savedAt: b.createdAt || new Date().toISOString()
    }));

    this.persistAll([...bookingEntries, ...existingPlans]);
  }

  saveTripPlanForOffline(tripName: string, travelers: number, items: ITripCartItem[]): IOfflineItineraryEntry {
    const totalPriceInr = items.reduce((sum, i) => sum + i.unitPriceInr * Math.max(1, i.quantity), 0);
    const entry: IOfflineItineraryEntry = {
      id: `plan-${Date.now()}`,
      source: 'trip-plan',
      referenceCode: `OFFLINE-${Math.random().toString(36).substring(2, 7).toUpperCase()}`,
      title: tripName.trim() || 'Saved Multi-Modal Itinerary',
      category: 'Multi-Modal Trip',
      startDate: items.find(i => i.startDate)?.startDate,
      endDate: items.find(i => i.endDate)?.endDate,
      travelers: Math.max(1, travelers || 1),
      totalPriceInr,
      status: 'Saved Offline',
      legs: items.map(i => ({
        title: i.title,
        vertical: i.vertical,
        city: i.city,
        priceInr: i.unitPriceInr,
        quantity: i.quantity
      })),
      savedAt: new Date().toISOString()
    };

    this.persistAll([entry, ...this.currentEntries]);
    return entry;
  }

  removeEntry(id: string): void {
    this.persistAll(this.currentEntries.filter(e => e.id !== id));
  }

  private persistAll(entries: IOfflineItineraryEntry[]): void {
    this.entriesSubject.next(entries);
    try {
      localStorage.setItem(OFFLINE_VAULT_KEY, JSON.stringify(entries));
    } catch {
      // ignore quota errors
    }
    this.mirrorToIndexedDb(entries);
  }

  private loadFromLocalStorage(): IOfflineItineraryEntry[] {
    try {
      const raw = localStorage.getItem(OFFLINE_VAULT_KEY);
      if (!raw) {
        return [];
      }
      const parsed = JSON.parse(raw);
      return Array.isArray(parsed) ? parsed : [];
    } catch {
      return [];
    }
  }

  private hydrateFromIndexedDb(): void {
    if (typeof indexedDB === 'undefined') {
      return;
    }
    try {
      const openReq = indexedDB.open(IDB_NAME, 1);
      openReq.onupgradeneeded = () => {
        const db = openReq.result;
        if (!db.objectStoreNames.contains(IDB_STORE)) {
          db.createObjectStore(IDB_STORE, { keyPath: 'id' });
        }
      };
      openReq.onsuccess = () => {
        const db = openReq.result;
        const tx = db.transaction(IDB_STORE, 'readonly');
        const req = tx.objectStore(IDB_STORE).getAll();
        req.onsuccess = () => {
          const rows = req.result as IOfflineItineraryEntry[];
          if (Array.isArray(rows) && rows.length > 0 && this.currentEntries.length === 0) {
            this.entriesSubject.next(rows);
          }
        };
      };
    } catch {
      // IndexedDB unavailable in private browsing or test jsdom
    }
  }

  private mirrorToIndexedDb(entries: IOfflineItineraryEntry[]): void {
    if (typeof indexedDB === 'undefined') {
      return;
    }
    try {
      const openReq = indexedDB.open(IDB_NAME, 1);
      openReq.onupgradeneeded = () => {
        const db = openReq.result;
        if (!db.objectStoreNames.contains(IDB_STORE)) {
          db.createObjectStore(IDB_STORE, { keyPath: 'id' });
        }
      };
      openReq.onsuccess = () => {
        const db = openReq.result;
        const tx = db.transaction(IDB_STORE, 'readwrite');
        const store = tx.objectStore(IDB_STORE);
        store.clear();
        entries.forEach(entry => store.put(entry));
      };
    } catch {
      // ignore IndexedDB errors
    }
  }
}
