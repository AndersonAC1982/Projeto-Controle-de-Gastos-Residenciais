import { Pipe, PipeTransform } from '@angular/core';
import { formatCurrency } from '../utils/masks';

@Pipe({ name: 'currencyFormat', standalone: true })
export class CurrencyFormatPipe implements PipeTransform {
  transform(value: number): string {
    return formatCurrency(value);
  }
}
