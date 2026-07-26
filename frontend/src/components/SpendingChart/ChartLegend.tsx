import { COLORS, FONT_MONO } from '../../lib/tokens';
import type { CategorySpendDto } from '../../lib/types';

interface ChartLegendProps {
  legend: CategorySpendDto[];
}

export default function ChartLegend({ legend }: ChartLegendProps) {
  return (
    <div style={{ flex: 1, display: 'flex', flexDirection: 'column', gap: 8, minWidth: 0 }}>
      {legend.map((l, i) => (
        <div key={l.categoryId ?? `other-${i}`} style={{ display: 'flex', alignItems: 'center', gap: 8 }}>
          <div style={{ width: 9, height: 9, borderRadius: '50%', background: l.color, flex: 'none' }} />
          <div style={{ fontSize: 12.5, fontWeight: 500, flex: 1, whiteSpace: 'nowrap', overflow: 'hidden', textOverflow: 'ellipsis' }}>
            {l.name}
          </div>
          <div style={{ fontFamily: FONT_MONO, fontSize: 12, color: COLORS.mutedStrong }}>{Math.round(l.percentOfExpense)}%</div>
        </div>
      ))}
    </div>
  );
}
