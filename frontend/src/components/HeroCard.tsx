import { COLORS, FONT_MONO } from '../lib/tokens';
import { formatCurrency } from '../lib/currency';
import { useSettings } from '../lib/settings-context';

interface HeroCardProps {
  net: number;
  income: number;
  expense: number;
}

// The dark "Left this month" hero card on the Overview tab.
export default function HeroCard({ net, income, expense }: HeroCardProps) {
  const { currency } = useSettings();
  const netColor = net >= 0 ? COLORS.successSoft : COLORS.dangerTile;

  return (
    <div style={{ background: COLORS.heroBg, color: COLORS.heroFg, borderRadius: 18, padding: 20, display: 'flex', flexDirection: 'column', gap: 14 }}>
      <div style={{ fontSize: 12, letterSpacing: '0.08em', textTransform: 'uppercase', color: COLORS.heroSubtle }}>Left this month</div>
      <div style={{ fontFamily: FONT_MONO, fontSize: 34, fontWeight: 700, color: netColor }}>{formatCurrency(net, currency)}</div>
      <div style={{ display: 'flex', gap: 10 }}>
        <div style={{ flex: 1, background: COLORS.heroTileBg, borderRadius: 12, padding: '10px 12px', display: 'flex', flexDirection: 'column', gap: 2 }}>
          <div style={{ fontSize: 11, color: COLORS.heroSubtle }}>Income</div>
          <div style={{ fontFamily: FONT_MONO, fontSize: 15, fontWeight: 600, color: COLORS.successSoft }}>{formatCurrency(income, currency)}</div>
        </div>
        <div style={{ flex: 1, background: COLORS.heroTileBg, borderRadius: 12, padding: '10px 12px', display: 'flex', flexDirection: 'column', gap: 2 }}>
          <div style={{ fontSize: 11, color: COLORS.heroSubtle }}>Spent</div>
          <div style={{ fontFamily: FONT_MONO, fontSize: 15, fontWeight: 600, color: COLORS.spentTile }}>{formatCurrency(expense, currency)}</div>
        </div>
      </div>
    </div>
  );
}
