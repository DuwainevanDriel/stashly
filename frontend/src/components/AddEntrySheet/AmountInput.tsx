import { COLORS, FONT_MONO } from '../../lib/tokens';
import { currencySymbol } from '../../lib/currency';
import { useSettings } from '../../lib/settings-context';

interface AmountInputProps {
  value: string;
  onChange: (value: string) => void;
}

export default function AmountInput({ value, onChange }: AmountInputProps) {
  const { currency } = useSettings();

  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: 6 }}>
      <label style={{ fontSize: 12, fontWeight: 600, color: COLORS.mutedStrong }}>Amount</label>
      <div style={{ display: 'flex', alignItems: 'center', gap: 10, background: COLORS.white, border: `1px solid ${COLORS.borderStrong}`, borderRadius: 14, padding: '12px 16px' }}>
        <span style={{ fontFamily: FONT_MONO, fontSize: 22, fontWeight: 600, color: COLORS.muted }}>{currencySymbol(currency)}</span>
        <input
          value={value}
          onChange={(e) => onChange(e.target.value)}
          type="number"
          inputMode="decimal"
          placeholder="0.00"
          style={{ flex: 1, border: 'none', background: 'transparent', fontFamily: FONT_MONO, fontSize: 24, fontWeight: 600, width: '100%', minWidth: 0, outline: 'none' }}
        />
      </div>
    </div>
  );
}
