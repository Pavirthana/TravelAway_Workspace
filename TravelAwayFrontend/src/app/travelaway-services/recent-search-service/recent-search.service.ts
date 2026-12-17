import { Injectable } from '@angular/core';

export type RecentSearchTab = 'packages' | 'hotels' | 'vehicles';

export interface IRecentSearch {
  id: string;
  tab: RecentSearchTab;
  destination: string;
  category?: string;
  startDate: string;
  endDate: string;
  guests: number;
  rooms?: number;
  searchedAt: string;
}

const RECENT_SEARCHES_KEY = 'travelaway_recent_searches';
const MAX_RECENT_SEARCHES = 6;

@Injectable({
  providedIn: 'root'
})
export class RecentSearchService {
  getAll(): IRecentSearch[] {
    try {
      const raw = localStorage.getItem(RECENT_SEARCHES_KEY);
      if (!raw) {
        return [];
      }
      const parsed = JSON.parse(raw);
      return Array.isArray(parsed) ? parsed : [];
    } catch {
      return [];
    }
  }

  add(entry: Omit<IRecentSearch, 'id' | 'searchedAt'>): IRecentSearch[] {
    const normalizedDest = (entry.destination || '').trim();
    const id = [
      entry.tab,
      normalizedDest.toLowerCase(),
      (entry.category || '').toLowerCase(),
      entry.startDate || '',
      entry.endDate || '',
      entry.guests || 1,
      entry.rooms || 1
    ].join('|');

    const newItem: IRecentSearch = {
      ...entry,
      destination: normalizedDest,
      id,
      searchedAt: new Date().toISOString()
    };

    const deduped = this.getAll().filter(item => item.id !== id);
    const updated = [newItem, ...deduped].slice(0, MAX_RECENT_SEARCHES);
    this.save(updated);
    return updated;
  }

  remove(id: string): IRecentSearch[] {
    const updated = this.getAll().filter(item => item.id !== id);
    this.save(updated);
    return updated;
  }

  clear(): IRecentSearch[] {
    try {
      localStorage.removeItem(RECENT_SEARCHES_KEY);
    } catch {
      // Ignore storage errors
    }
    return [];
  }

  private save(items: IRecentSearch[]): void {
    try {
      localStorage.setItem(RECENT_SEARCHES_KEY, JSON.stringify(items));
    } catch {
      // Ignore storage errors
    }
  }
}
