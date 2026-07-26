import { COLORS, FONT_MONO } from '../lib/tokens';
import { formatCurrency } from '../lib/currency';
import { useSettings } from '../lib/settings-context';
import type { TransactionDto } from '../lib/types';

interface TransactionRowProps {
  tx: TransactionDto;
  expanded?: boolean;
  onToggle?: () => void;
  onDelete?: () => void;
  onStopRepeating?: () => void;
  readOnly?: boolean;
}

export default function TransactionRow({ tx, expanded, onToggle, onDelete, onStopRepeating, readOnly }: TransactionRowProps) {
  const { currency, accentColor } = useSettings();
  const isIncome = tx.type === 'income';
  const initial = (tx.categoryName || (isIncome ? 'In' : '?')).slice(0, 1).toUpperCase();
  const dotFg = tx.categoryColor || accentColor;
  const dotBg = dotFg + '22';
  const sub = isIncome
    ? tx.recurringRuleId
      ? 'Income · repeats'
      : 'Income'
    : (tx.categoryName || 'Uncategorised') + (tx.recurringRuleId ? ' · repeats' : '');
  const amtStr = (isIncome ? '+' : '−') + formatCurrency(tx.amount, currency);
  const amtColor = isIncome ? COLORS.success : COLORS.ink;

  return (
    <div style={{ display: 'flex', flexDirection: 'column', borderBottom: `1px solid ${COLORS.divider}` }}>
      <div
        onClick={readOnly ? undefined : onToggle}
        style={{
          display: 'flex', alignItems: 'center', gap: 12, padding: '13px 16px',
          cursor: readOnly ? 'default' : 'pointer',
        }}
      >
        <div style={{
          width: 34, height: 34, borderRadius: 11, background: dotBg,
          display: 'flex', alignItems: 'center', justifyContent: 'center',
          fontSize: 13, fontWeight: 700, color: dotFg, flex: 'none',
        }}>
          {initial}
        </div>
        <div style={{ flex: 1, minWidth: 0, display: 'flex', flexDirection: 'column', gap: 1 }}>
          <div style={{ fontSize: 14, fontWeight: 600, whiteSpace: 'nowrap', overflow: 'hidden', textOverflow: 'ellipsis' }}>
            {tx.note}
          </div>
          <div style={{ fontSize: 11.5, color: COLORS.muted }}>{sub}</div>
        </div>
        <div style={{ fontFamily: FONT_MONO, fontSize: 14, fontWeight: 600, color: amtColor, flex: 'none' }}>
          {amtStr}
        </div>
      </div>
      {!readOnly && expanded && (
        <div style={{ display: 'flex', gap: 8, padding: '0 16px 12px', justifyContent: 'flex-end' }}>
          {tx.recurringRuleId && (
            <button
              onClick={onStopRepeating}
              style={{
                border: `1px solid ${COLORS.border}`, background: COLORS.white, borderRadius: 9,
                padding: '7px 12px', fontSize: 12, fontWeight: 600, color: COLORS.mutedStrong, cursor: 'pointer',
              }}
            >
              Stop repeating
            </button>
          )}
          <button
            onClick={onDelete}
            style={{
              border: 'none', background: COLORS.dangerBg, borderRadius: 9,
              padding: '7px 12px', fontSize: 12, fontWeight: 600, color: COLORS.danger, cursor: 'pointer',
            }}
          >
            Delete
          </button>
        </div>
      )}
    </div>
  );
}
