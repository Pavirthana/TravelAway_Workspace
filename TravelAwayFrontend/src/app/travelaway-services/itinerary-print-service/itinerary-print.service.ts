import { Injectable } from '@angular/core';
import { IBooking } from '../../travelaway-interfaces/customer-interface/booking';
import { CurrencyService } from '../currency-service/currency.service';

@Injectable({
  providedIn: 'root'
})
export class ItineraryPrintService {
  constructor(private currencyService: CurrencyService) { }

  printItinerary(booking: IBooking): void {
    const title = booking.itemName || booking.packageName || booking.hotelName || booking.vehicleName || `Item #${booking.itemId}`;
    const itemType = booking.itemType || booking.bookingType || 'Travel';
    const startLabel = this.formatDisplayDate(booking.startDate);
    const endLabel = this.formatDisplayDate(booking.endDate);
    const bookedAt = this.formatDisplayDate(booking.createdAt, true);
    const currencyCode = this.currencyService.current.code;

    const unitFormatted = this.currencyService.formatFromInr(booking.unitPrice);
    const feeFormatted = this.currencyService.formatFromInr(booking.serviceFee);
    const taxFormatted = this.currencyService.formatFromInr(booking.taxAmount);
    const totalFormatted = this.currencyService.formatFromInr(booking.totalPrice);

    const html = `<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="utf-8" />
  <title>TravelAway Itinerary — ${this.escapeHtml(booking.bookingReference)}</title>
  <style>
    * { box-sizing: border-box; }
    body {
      font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif;
      color: #2c3e50;
      margin: 0;
      padding: 32px;
      background: #f4f6f9;
    }
    .sheet {
      max-width: 720px;
      margin: 0 auto;
      background: #fff;
      border-radius: 10px;
      overflow: hidden;
      box-shadow: 0 4px 20px rgba(0, 0, 0, 0.08);
      border: 1px solid #e1e6ec;
    }
    .banner {
      background: #1a252f;
      color: #fff;
      padding: 24px 28px;
      display: flex;
      justify-content: space-between;
      align-items: center;
      border-bottom: 4px solid #f39c12;
    }
    .brand { font-size: 22px; font-weight: 700; color: #3498db; }
    .brand span { color: #f39c12; }
    .ref-block { text-align: right; }
    .ref-label { font-size: 11px; text-transform: uppercase; letter-spacing: 0.8px; color: #bdc3c7; }
    .ref-value { font-size: 18px; font-weight: 700; margin-top: 2px; }
    .content { padding: 26px 28px; }
    .status-pill {
      display: inline-block;
      padding: 4px 10px;
      border-radius: 14px;
      font-size: 12px;
      font-weight: 700;
      background: #eafaf1;
      color: #1e8449;
      border: 1px solid #abebc6;
    }
    .status-pill.cancelled {
      background: #fdedec;
      color: #b03a2e;
      border-color: #f5b7b1;
    }
    h1 { margin: 10px 0 4px; font-size: 24px; }
    .subtitle { color: #7f8c8d; font-size: 13px; margin: 0 0 20px; }
    .grid {
      display: grid;
      grid-template-columns: repeat(2, 1fr);
      gap: 14px;
      margin-bottom: 22px;
    }
    .field {
      background: #f8f9fa;
      border: 1px solid #ecf0f1;
      border-radius: 8px;
      padding: 12px 14px;
    }
    .field-label { font-size: 11px; text-transform: uppercase; color: #7f8c8d; font-weight: 600; }
    .field-val { font-size: 14px; font-weight: 600; margin-top: 4px; }
    .price-table { width: 100%; border-collapse: collapse; margin-top: 12px; }
    .price-table td { padding: 8px 0; border-bottom: 1px solid #ecf0f1; font-size: 14px; }
    .price-table td:last-child { text-align: right; font-weight: 600; }
    .price-table tr.total td {
      border-top: 2px solid #2c3e50;
      border-bottom: none;
      padding-top: 12px;
      font-size: 17px;
      font-weight: 700;
      color: #c0392b;
    }
    .requests {
      margin-top: 18px;
      padding: 12px 14px;
      background: #fef9e7;
      border-left: 4px solid #f39c12;
      border-radius: 4px;
      font-size: 13px;
    }
    .footer {
      padding: 16px 28px;
      background: #f8f9fa;
      border-top: 1px solid #ecf0f1;
      font-size: 12px;
      color: #7f8c8d;
      display: flex;
      justify-content: space-between;
    }
    @media print {
      body { background: #fff; padding: 0; }
      .sheet { box-shadow: none; border: none; }
    }
  </style>
</head>
<body>
  <div class="sheet">
    <div class="banner">
      <div>
        <div class="brand">Travel<span>Away</span></div>
        <div style="font-size: 12px; color: #dfe6e9; margin-top: 2px;">Confirmed Travel Itinerary &amp; Receipt</div>
      </div>
      <div class="ref-block">
        <div class="ref-label">Booking Reference</div>
        <div class="ref-value">${this.escapeHtml(booking.bookingReference)}</div>
      </div>
    </div>
    <div class="content">
      <span class="status-pill ${booking.status?.toLowerCase() === 'cancelled' ? 'cancelled' : ''}">
        ${this.escapeHtml(booking.status || 'Confirmed')} &middot; ${this.escapeHtml(itemType)}
      </span>
      <h1>${this.escapeHtml(title)}</h1>
      <p class="subtitle">Booked on ${this.escapeHtml(bookedAt)} &middot; Display currency: ${this.escapeHtml(currencyCode)}</p>

      <div class="grid">
        <div class="field">
          <div class="field-label">Check-in / Start Date</div>
          <div class="field-val">${this.escapeHtml(startLabel)}</div>
        </div>
        <div class="field">
          <div class="field-label">Check-out / End Date</div>
          <div class="field-val">${this.escapeHtml(endLabel)}</div>
        </div>
        <div class="field">
          <div class="field-label">Travelers</div>
          <div class="field-val">${booking.guestCount} Guest${booking.guestCount === 1 ? '' : 's'} (${booking.adults || booking.guestCount} Adult${(booking.adults || booking.guestCount) === 1 ? '' : 's'}${booking.children ? `, ${booking.children} Child${booking.children === 1 ? '' : 'ren'}` : ''})</div>
        </div>
        <div class="field">
          <div class="field-label">${booking.roomsCount ? 'Rooms Reserved' : 'Category'}</div>
          <div class="field-val">${booking.roomsCount ? `${booking.roomsCount} Room${booking.roomsCount === 1 ? '' : 's'}` : this.escapeHtml(itemType)}</div>
        </div>
      </div>

      <table class="price-table">
        <tr>
          <td>Base Subtotal</td>
          <td>${this.escapeHtml(unitFormatted)}</td>
        </tr>
        ${booking.serviceFee > 0 ? `<tr><td>Service Fee (5%)</td><td>${this.escapeHtml(feeFormatted)}</td></tr>` : ''}
        <tr>
          <td>Taxes (12%)</td>
          <td>${this.escapeHtml(taxFormatted)}</td>
        </tr>
        <tr class="total">
          <td>Total Charged</td>
          <td>${this.escapeHtml(totalFormatted)}</td>
        </tr>
      </table>

      ${booking.specialRequests ? `<div class="requests"><strong>Special Requests:</strong> ${this.escapeHtml(booking.specialRequests)}</div>` : ''}
    </div>
    <div class="footer">
      <span>TravelAway Support &middot; support@travelaway.local</span>
      <span>Present this reference at check-in / pickup</span>
    </div>
  </div>
  <script>window.onload = function() { window.print(); };</script>
</body>
</html>`;

    const printWindow = window.open('', '_blank', 'width=820,height=720');
    if (printWindow) {
      printWindow.document.open();
      printWindow.document.write(html);
      printWindow.document.close();
      return;
    }

    // Fallback when popups are blocked
    window.print();
  }

  private formatDisplayDate(raw: string, withTime: boolean = false): string {
    if (!raw) {
      return '—';
    }
    const parsed = new Date(raw);
    if (isNaN(parsed.getTime())) {
      return raw;
    }
    return withTime
      ? parsed.toLocaleString(undefined, { dateStyle: 'medium', timeStyle: 'short' })
      : parsed.toLocaleDateString(undefined, { dateStyle: 'medium' });
  }

  private escapeHtml(value: string): string {
    return String(value || '')
      .replace(/&/g, '&amp;')
      .replace(/</g, '&lt;')
      .replace(/>/g, '&gt;')
      .replace(/"/g, '&quot;')
      .replace(/'/g, '&#39;');
  }
}
