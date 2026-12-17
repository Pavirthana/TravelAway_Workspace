import { Pipe, PipeTransform } from '@angular/core';
import { CurrencyService } from '../../travelaway-services/currency-service/currency.service';

@Pipe({
  name: 'travelPrice',
  standalone: false,
  pure: false
})
export class TravelPricePipe implements PipeTransform {
  constructor(private currencyService: CurrencyService) { }

  transform(amountInInr: number | null | undefined): string {
    return this.currencyService.formatFromInr(amountInInr);
  }
}
