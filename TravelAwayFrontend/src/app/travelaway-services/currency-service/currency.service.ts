import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable } from 'rxjs';

export type CurrencyCode = 'INR' | 'KRW' | 'USD' | 'VND' | 'PHP' | 'EUR' | 'GBP';

export interface ICurrencyOption {
  code: CurrencyCode;
  symbol: string;
  label: string;
  /** Approximate display conversion rate from base INR prices. */
  rateFromInr: number;
  locale: string;
  zeroDecimal?: boolean;
}

const CURRENCY_STORAGE_KEY = 'travelaway_preferred_currency';

export const SUPPORTED_CURRENCIES: readonly ICurrencyOption[] = [
  { code: 'INR', symbol: '₹', label: 'INR (₹)', rateFromInr: 1, locale: 'en-IN', zeroDecimal: true },
  { code: 'KRW', symbol: '₩', label: 'KRW (₩)', rateFromInr: 16.4, locale: 'ko-KR', zeroDecimal: true },
  { code: 'USD', symbol: '$', label: 'USD ($)', rateFromInr: 0.012, locale: 'en-US' },
  { code: 'VND', symbol: '₫', label: 'VND (₫)', rateFromInr: 302, locale: 'vi-VN', zeroDecimal: true },
  { code: 'PHP', symbol: '₱', label: 'PHP (₱)', rateFromInr: 0.69, locale: 'en-PH' },
  { code: 'EUR', symbol: '€', label: 'EUR (€)', rateFromInr: 0.011, locale: 'de-DE' },
  { code: 'GBP', symbol: '£', label: 'GBP (£)', rateFromInr: 0.0094, locale: 'en-GB' }
];

@Injectable({
  providedIn: 'root'
})
export class CurrencyService {
  readonly currencies: readonly ICurrencyOption[] = SUPPORTED_CURRENCIES;

  private readonly currencySubject = new BehaviorSubject<ICurrencyOption>(this.loadStoredCurrency());
  readonly currency$: Observable<ICurrencyOption> = this.currencySubject.asObservable();

  get current(): ICurrencyOption {
    return this.currencySubject.value;
  }

  setCurrency(code: CurrencyCode | string): void {
    const found = this.currencies.find(c => c.code === code);
    if (!found || found.code === this.current.code) {
      return;
    }

    try {
      localStorage.setItem(CURRENCY_STORAGE_KEY, found.code);
    } catch {
      // Ignore storage quota or private browsing errors
    }

    this.currencySubject.next(found);
  }

  convertFromInr(amountInInr: number | null | undefined): number {
    const numeric = Number(amountInInr);
    if (!isFinite(numeric)) {
      return 0;
    }

    const converted = numeric * this.current.rateFromInr;
    return this.current.zeroDecimal
      ? Math.round(converted)
      : Math.round(converted * 100) / 100;
  }

  formatFromInr(amountInInr: number | null | undefined): string {
    const option = this.current;
    const converted = this.convertFromInr(amountInInr);
    const hasDecimals = !option.zeroDecimal && converted % 1 !== 0;

    const formattedNumber = new Intl.NumberFormat(option.locale, {
      minimumFractionDigits: hasDecimals ? 2 : 0,
      maximumFractionDigits: option.zeroDecimal ? 0 : 2
    }).format(converted);

    return `${option.symbol} ${formattedNumber}`;
  }

  private loadStoredCurrency(): ICurrencyOption {
    try {
      const saved = localStorage.getItem(CURRENCY_STORAGE_KEY);
      const match = this.currencies.find(c => c.code === saved);
      if (match) {
        return match;
      }
    } catch {
      // Ignore storage errors
    }
    return this.currencies[0];
  }
}
