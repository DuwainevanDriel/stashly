import { COLORS, FONT_MONO } from '../lib/tokens';
import { formatCurrency } from '../lib/currency';
import { useSettings } from '../lib/settings-context';

interface InvestHeroCardProps {
  investMonth: number;
  investAll: number;
  kept: number;
  monthLabel: string;
}

// The green "Net worth contribution" hero card on the Invest tab.
export default function InvestHeroCard({ investMonth, investAll, kept, monthLabel }: InvestHeroCardProps) {
  const { currency } = useSettings();

  return (
    <div style={{ background: COLORS.investHeroBg, color: COLORS.investHeroFg, borderRadius: 18, padding: 20, display: 'flex', flexDirection: 'column', gap: 14 }}>
      <div style={{ fontSize: 12, letterSpacing: '0.08em', textTransform: 'uppercase', color: COLORS.investHeroSubtle }}>Net worth contribution</div>
      <div style={{ display: 'flex', flexDirection: 'column', gap: 2 }}>
        <div style={{ fontFamily: FONT_MONO, fontSize: 32, fontWeight: 700 }}>{formatCurrency(investMonth, currency)}</div>
        <div style={{ fontSize: 12, color: COLORS.investHeroSubtle }}>invested in {monthLabel}</div>
      </div>
      <div style={{ display: 'flex', gap: 10 }}>
        <div style={{ flex: 1, background: COLORS.investHeroTileBg, borderRadius: 12, padding: '10px 12px', display: 'flex', flexDirection: 'column', gap: 2 }}>
          <div style={{ fontSize: 11, color: COLORS.investHeroSubtle }}>All time</div>
          <div style={{ fontFamily: FONT_MONO, fontSize: 15, fontWeight: 600 }}>{formatCurrency(investAll, currency)}</div>
        </div>
        <div style={{ flex: 1, background: COLORS.investHeroTileBg, borderRadius: 12, padding: '10px 12px', display: 'flex', flexDirection: 'column', gap: 2 }}>
          <div style={{ fontSize: 11, color: COLORS.investHeroSubtle }}>Kept this month</div>
          <div style={{ fontFamily: FONT_MONO, fontSize: 15, fontWeight: 600 }}>{formatCurrency(kept, currency)}</div>
        </div>
      </div>
      <div style={{ fontSize: 11.5, color: COLORS.investHeroSubtle, lineHeight: 1.5 }}>
        &ldquo;Kept&rdquo; counts investments as money you still own — income minus true spending.
      </div>
    </div>
  );
}
