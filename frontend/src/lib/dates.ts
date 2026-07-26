// Direct port of the original's month/date helpers (nowKey, monthLabel,
// shiftMonth, daysIn, dateLabel). These intentionally run against the
// viewer's own clock, matching the original's client-side behavior.

export function nowKey(): string {
  const d = new Date();
  return d.getFullYear() + '-' + String(d.getMonth() + 1).padStart(2, '0');
}

export function todayISO(): string {
  const d = new Date();
  return d.getFullYear() + '-' + String(d.getMonth() + 1).padStart(2, '0') + '-' + String(d.getDate()).padStart(2, '0');
}

export function monthLabel(key: string): string {
  const [y, m] = key.split('-').map(Number);
  return new Date(y, m - 1, 1).toLocaleDateString(undefined, { month: 'long', year: 'numeric' });
}

export function shiftMonth(key: string, delta: number): string {
  const [y, m] = key.split('-').map(Number);
  const d = new Date(y, m - 1 + delta, 1);
  return d.getFullYear() + '-' + String(d.getMonth() + 1).padStart(2, '0');
}

export function daysIn(key: string): number {
  const [y, m] = key.split('-').map(Number);
  return new Date(y, m, 0).getDate();
}

export interface DateGroup<T> {
  date: string;
  label: string;
  items: T[];
}

// Groups items (must have a `date: string` field) by ISO date, newest first,
// mirroring the original's sort (date desc, then id desc as a tiebreak).
export function groupByDate<T extends { id: string; date: string }>(items: T[]): DateGroup<T>[] {
  const sorted = items.slice().sort((a, b) => b.date.localeCompare(a.date) || (b.id > a.id ? 1 : -1));
  const groups: DateGroup<T>[] = [];
  for (const item of sorted) {
    let g = groups.find((g) => g.date === item.date);
    if (!g) {
      g = { date: item.date, label: dateLabel(item.date), items: [] };
      groups.push(g);
    }
    g.items.push(item);
  }
  return groups;
}

export function dateLabel(iso: string): string {
  const today = todayISO();
  if (iso === today) return 'Today';
  const [y, m, d] = iso.split('-').map(Number);
  const yest = new Date();
  yest.setDate(yest.getDate() - 1);
  const yIso = yest.getFullYear() + '-' + String(yest.getMonth() + 1).padStart(2, '0') + '-' + String(yest.getDate()).padStart(2, '0');
  if (iso === yIso) return 'Yesterday';
  return new Date(y, m - 1, d).toLocaleDateString(undefined, { weekday: 'short', day: 'numeric', month: 'long' });
}
