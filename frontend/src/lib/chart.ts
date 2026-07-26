// Direct TS port of the original's arc() SVG-path helper and the donut
// segment-angle-accumulation loop, so the donut chart renders pixel-identical
// to the source .dc.html.

export interface CategorySpend {
  categoryId: string | null;
  name: string;
  color: string;
  amount: number;
  percentOfExpense: number;
}

export interface DonutSegment {
  d: string;
  color: string;
}

export interface LegendEntry {
  name: string;
  color: string;
  pct: number;
}

function arc(cx: number, cy: number, rOuter: number, rInner: number, a0: number, a1: number): string {
  if (a1 - a0 >= Math.PI * 2 - 0.001) a1 = a0 + Math.PI * 2 - 0.001;
  const p = (r: number, a: number) => (cx + r * Math.cos(a)).toFixed(2) + ' ' + (cy + r * Math.sin(a)).toFixed(2);
  const large = a1 - a0 > Math.PI ? 1 : 0;
  return (
    'M ' + p(rOuter, a0) +
    ' A ' + rOuter + ' ' + rOuter + ' 0 ' + large + ' 1 ' + p(rOuter, a1) +
    ' L ' + p(rInner, a1) +
    ' A ' + rInner + ' ' + rInner + ' 0 ' + large + ' 0 ' + p(rInner, a0) + ' Z'
  );
}

export function computeDonutSegments(
  entries: CategorySpend[],
  totalExpense: number,
  cx = 70, cy = 70, rOuter = 68, rInner = 44
): DonutSegment[] {
  const segs: DonutSegment[] = [];
  let angle = -Math.PI / 2;
  const gap = entries.length > 1 ? 0.03 : 0;
  for (const e of entries) {
    const sweep = totalExpense > 0 ? (e.amount / totalExpense) * Math.PI * 2 : 0;
    segs.push({ d: arc(cx, cy, rOuter, rInner, angle + gap / 2, angle + sweep - gap / 2), color: e.color });
    angle += sweep;
  }
  return segs;
}
