// Direct port of the original's fmt()/fmtShort() — a custom thin-space-grouped
// formatter, not Intl.NumberFormat, so the exact visual output (thin-space
// thousands separator, minus sign) is preserved regardless of currency.

export type CurrencyCode = 'ZAR' | 'USD' | 'EUR' | 'GBP';

const SYMBOLS: Record<CurrencyCode, string> = {
  ZAR: 'R',
  USD: '$',
  EUR: '€',
  GBP: '£',
};

const THIN_SPACE = ' ';
const MINUS = '−';

export function formatCurrency(amount: number, currency: CurrencyCode): string {
  const symbol = SYMBOLS[currency];
  const neg = amount < 0;
  const n = Math.abs(amount);
  const s = n.toFixed(2);
  const [intPart, centsPart] = s.split('.');
  const grouped = intPart.replace(/\B(?=(\d{3})+(?!\d))/g, THIN_SPACE);
  return (neg ? MINUS : '') + symbol + THIN_SPACE + grouped + (centsPart ? '.' + centsPart : '');
}

export function formatCurrencyShort(amount: number, currency: CurrencyCode): string {
  if (amount >= 100000) {
    const symbol = SYMBOLS[currency];
    return symbol + THIN_SPACE + (amount / 1000).toFixed(0) + 'k';
  }
  return formatCurrency(amount, currency);
}

export function currencySymbol(currency: CurrencyCode): string {
  return SYMBOLS[currency];
}
