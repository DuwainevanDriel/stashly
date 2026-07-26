import { COLORS } from '../lib/tokens';
import { monthLabel } from '../lib/dates';
import { currencySymbol } from '../lib/currency';
import { useSettings } from '../lib/settings-context';

interface HeaderProps {
  month: string;
  canPrev: boolean;
  canNext: boolean;
  onPrev: () => void;
  onNext: () => void;
}

export default function Header({ month, canPrev, canNext, onPrev, onNext }: HeaderProps) {
  const { currency } = useSettings();

  return (
    <div style={{ padding: '20px 20px 14px', display: 'flex', flexDirection: 'column', gap: 14 }}>
      <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between' }}>
        <div style={{ fontSize: 15, fontWeight: 800, letterSpacing: '0.08em', textTransform: 'uppercase' }}>Ledger</div>
        <div style={{ fontSize: 12, color: COLORS.muted, fontFamily: "'Spline Sans Mono', monospace", whiteSpace: 'nowrap', flex: 'none' }}>
          {currency} · {currencySymbol(currency)}
        </div>
      </div>
      <div style={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between', background: COLORS.white, border: `1px solid ${COLORS.border}`, borderRadius: 14, padding: 6 }}>
        <button
          onClick={onPrev}
          disabled={!canPrev}
          style={{ width: 40, height: 36, border: 'none', background: 'transparent', borderRadius: 10, fontSize: 20, color: canPrev ? COLORS.ink : COLORS.disabledArrow, cursor: canPrev ? 'pointer' : 'default' }}
        >
          ‹
        </button>
        <div style={{ fontSize: 15, fontWeight: 700 }}>{monthLabel(month)}</div>
        <button
          onClick={onNext}
          disabled={!canNext}
          style={{ width: 40, height: 36, border: 'none', background: 'transparent', borderRadius: 10, fontSize: 20, color: canNext ? COLORS.ink : COLORS.disabledArrow, cursor: canNext ? 'pointer' : 'default' }}
        >
          ›
        </button>
      </div>
    </div>
  );
}
