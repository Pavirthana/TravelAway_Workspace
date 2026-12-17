import { describe, it, expect, beforeEach, vi } from 'vitest';
import { ToastService } from './travelaway-services/toast-service/toast.service';
import { CurrencyService } from './travelaway-services/currency-service/currency.service';
import { RecentSearchService } from './travelaway-services/recent-search-service/recent-search.service';
import {
  addDaysIsoDate,
  getMinEndIsoDate,
  getTodayIsoDate,
  normalizeCoupledDates
} from './core/utils/date-range.util';

describe('Traveler UX Services & Helpers', () => {
  beforeEach(() => {
    localStorage.clear();
  });

  describe('ToastService', () => {
    it('queues toasts, enforces max limit, and dismisses cleanly', () => {
      const toastService = new ToastService();
      const snapshots: number[] = [];
      const sub = toastService.toasts$.subscribe(list => snapshots.push(list.length));

      const id1 = toastService.success('Booking confirmed!', 'Booked', 0);
      toastService.info('Added to compare', undefined, 0);
      toastService.warning('Compare limit reached', undefined, 0);
      toastService.error('Network error', undefined, 0);
      toastService.success('Fifth toast pushes oldest out', undefined, 0);

      expect(snapshots[snapshots.length - 1]).toBe(4);
      toastService.dismiss(id1);
      toastService.clear();
      expect(snapshots[snapshots.length - 1]).toBe(0);
      sub.unsubscribe();
    });

    it('auto-dismisses after durationMs', () => {
      vi.useFakeTimers();
      const toastService = new ToastService();
      let count = 0;
      const sub = toastService.toasts$.subscribe(list => { count = list.length; });

      toastService.success('Saved!', 'Profile', 2000);
      expect(count).toBe(1);

      vi.advanceTimersByTime(2001);
      expect(count).toBe(0);

      sub.unsubscribe();
      vi.useRealTimers();
    });
  });

  describe('CurrencyService', () => {
    it('defaults to INR, converts/formats currencies, and persists selection in localStorage', () => {
      const service = new CurrencyService();
      expect(service.current.code).toBe('INR');
      expect(service.formatFromInr(10000)).toContain('₹');

      service.setCurrency('USD');
      expect(service.current.code).toBe('USD');
      expect(localStorage.getItem('travelaway_preferred_currency')).toBe('USD');
      expect(service.convertFromInr(10000)).toBe(120);
      expect(service.formatFromInr(10000)).toContain('$');

      // Re-instantiating loads persisted preference
      const reloaded = new CurrencyService();
      expect(reloaded.current.code).toBe('USD');
    });
  });

  describe('RecentSearchService', () => {
    it('deduplicates, caps, removes, and clears recent searches in localStorage', () => {
      const service = new RecentSearchService();
      expect(service.getAll()).toEqual([]);

      service.add({
        tab: 'hotels',
        destination: 'Goa',
        startDate: '2027-05-01',
        endDate: '2027-05-04',
        guests: 2,
        rooms: 1
      });
      service.add({
        tab: 'packages',
        destination: 'Swiss Alps',
        startDate: '2027-06-10',
        endDate: '2027-06-16',
        guests: 4
      });
      // Re-adding Goa moves it back to the top without duplicating
      const afterDupe = service.add({
        tab: 'hotels',
        destination: 'Goa',
        startDate: '2027-05-01',
        endDate: '2027-05-04',
        guests: 2,
        rooms: 1
      });

      expect(afterDupe.length).toBe(2);
      expect(afterDupe[0].destination).toBe('Goa');

      const afterRemove = service.remove(afterDupe[0].id);
      expect(afterRemove.length).toBe(1);
      expect(afterRemove[0].destination).toBe('Swiss Alps');

      expect(service.clear()).toEqual([]);
    });
  });

  describe('Coupled date range helpers', () => {
    it('clamps past start dates to today and auto-advances check-out when <= check-in', () => {
      const today = getTodayIsoDate();
      const result = normalizeCoupledDates('2020-01-01', '2020-01-02', 3);

      expect(result.adjusted).toBe(true);
      expect(result.startDate).toBe(today);
      expect(result.endDate).toBe(addDaysIsoDate(today, 3));
      expect(getMinEndIsoDate(today)).toBe(addDaysIsoDate(today, 1));
    });
  });
});
