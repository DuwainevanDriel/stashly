import { COLORS, FONT_MONO } from '../../lib/tokens';
import { computeDonutSegments } from '../../lib/chart';
import { formatCurrencyShort } from '../../lib/currency';
import { useSettings } from '../../lib/settings-context';
import ChartLegend from './ChartLegend';
import type { CategorySpendDto } from '../../lib/types';

interface DonutChartProps {
  legend: CategorySpendDto[];
  totalExpense: number;
}

export default function DonutChart({ legend, totalExpense }: DonutChartProps) {
  const { currency } = useSettings();
  const segments = computeDonutSegments(legend, totalExpense);

  return (
    <div style={{ display: 'flex', alignItems: 'center', gap: 20 }}>
      <div style={{ position: 'relative', width: 140, height: 140, flex: 'none' }}>
        <svg width={140} height={140} viewBox="0 0 140 140">
          {segments.map((s, i) => <path key={i} d={s.d} fill={s.color} />)}
        </svg>
        <div style={{ position: 'absolute', inset: 0, display: 'flex', flexDirection: 'column', alignItems: 'center', justifyContent: 'center', gap: 1 }}>
          <div style={{ fontSize: 10, color: COLORS.muted, letterSpacing: '0.05em' }}>TOTAL</div>
          <div style={{ fontFamily: FONT_MONO, fontSize: 13, fontWeight: 700 }}>{formatCurrencyShort(totalExpense, currency)}</div>
        </div>
      </div>
      <ChartLegend legend={legend} />
    </div>
  );
}
