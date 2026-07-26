import { useState } from 'react';
import { COLORS } from '../lib/tokens';
import { groupByDate } from '../lib/dates';
import TransactionRow from './TransactionRow';
import type { TransactionDto } from '../lib/types';

interface TransactionListProps {
  transactions: TransactionDto[];
  onDelete: (id: string) => void;
  onStopRepeating: (recurringRuleId: string) => void;
  emptyTitle: string;
  emptySubtitle: string;
}

export default function TransactionList({ transactions, onDelete, onStopRepeating, emptyTitle, emptySubtitle }: TransactionListProps) {
  const [selectedId, setSelectedId] = useState<string | null>(null);

  if (transactions.length === 0) {
    return (
      <div style={{
        background: COLORS.white, border: `1px dashed ${COLORS.borderStrong}`, borderRadius: 16,
        padding: '28px 20px', textAlign: 'center', color: COLORS.muted, fontSize: 13.5,
      }}>
        {emptyTitle}<br />{emptySubtitle}
      </div>
    );
  }

  const groups = groupByDate(transactions);

  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: 0 }}>
      {groups.map((g) => (
        <div key={g.date} style={{ display: 'flex', flexDirection: 'column', gap: 0 }}>
          <div style={{ fontSize: 12, color: COLORS.muted, fontWeight: 600, padding: '8px 2px 6px' }}>{g.label}</div>
          <div style={{ background: COLORS.white, border: `1px solid ${COLORS.border}`, borderRadius: 16, overflow: 'hidden', display: 'flex', flexDirection: 'column' }}>
            {g.items.map((t) => (
              <TransactionRow
                key={t.id}
                tx={t}
                expanded={selectedId === t.id}
                onToggle={() => setSelectedId(selectedId === t.id ? null : t.id)}
                onDelete={() => { onDelete(t.id); setSelectedId(null); }}
                onStopRepeating={() => { if (t.recurringRuleId) onStopRepeating(t.recurringRuleId); setSelectedId(null); }}
              />
            ))}
          </div>
        </div>
      ))}
    </div>
  );
}
