import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable } from 'rxjs';
import { map } from 'rxjs/operators';

export type CompareCategory = 'Package' | 'Hotel' | 'Vehicle';

export interface ICompareItem {
  id: number;
  category: CompareCategory;
  name: string;
  location: string;
  price: number;
  priceLabel: string;
  estimatedTotal: number;
  rating: number;
  badge: string;
  features: { label: string; value: string }[];
  raw: any;
}

@Injectable({
  providedIn: 'root'
})
export class CompareService {
  readonly maxItems = 3;

  private readonly itemsByCategory = new BehaviorSubject<Record<CompareCategory, ICompareItem[]>>({
    Package: [],
    Hotel: [],
    Vehicle: []
  });

  getItems$(category: CompareCategory): Observable<ICompareItem[]> {
    return this.itemsByCategory.asObservable().pipe(
      map(state => state[category] || [])
    );
  }

  getItems(category: CompareCategory): ICompareItem[] {
    return this.itemsByCategory.value[category] || [];
  }

  isSelected(category: CompareCategory, id: number): boolean {
    return this.getItems(category).some(item => item.id === id);
  }

  /**
   * Toggles an item in the comparison tray.
   * Returns a warning message if the 3-item limit would be exceeded, otherwise null.
   */
  toggle(item: ICompareItem): string | null {
    const state = this.itemsByCategory.value;
    const current = state[item.category] || [];
    const exists = current.some(x => x.id === item.id);

    if (exists) {
      this.itemsByCategory.next({
        ...state,
        [item.category]: current.filter(x => x.id !== item.id)
      });
      return null;
    }

    if (current.length >= this.maxItems) {
      return `You can compare up to ${this.maxItems} ${item.category.toLowerCase()}s at a time. Remove one to add another.`;
    }

    this.itemsByCategory.next({
      ...state,
      [item.category]: [...current, item]
    });
    return null;
  }

  remove(category: CompareCategory, id: number): void {
    const state = this.itemsByCategory.value;
    const current = state[category] || [];
    this.itemsByCategory.next({
      ...state,
      [category]: current.filter(x => x.id !== id)
    });
  }

  clear(category: CompareCategory): void {
    const state = this.itemsByCategory.value;
    this.itemsByCategory.next({
      ...state,
      [category]: []
    });
  }
}
