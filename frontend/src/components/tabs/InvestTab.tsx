import { COLORS } from '../../lib/tokens';
import InvestHeroCard from '../InvestHeroCard';
import TransactionRow from '../TransactionRow';
import { monthLabel } from '../../lib/dates';
import type { MonthSummaryDto } from '../../lib/types';

interface InvestTabProps {
  summary: MonthSummaryDto;
}

export default function InvestTab({ summary }: InvestTabProps) {
  const investTx = summary.transactions
    .filter((t) => t.isInvestment)
    .sort((a, b) => b.date.localeCompare(a.date));

  return (
    <div style={{ flex: 1, padding: '0 20px 130px', display: 'flex', flexDirection: 'column', gap: 16 }}>
      <InvestHeroCard
        investMonth={summary.investMonth}
        investAll={summary.investAll}
        kept={summary.kept}
        monthLabel={monthLabel(summary.month)}
      />

      <div style={{ display: 'flex', flexDirection: 'column', gap: 10 }}>
        <div style={{ fontSize: 13, fontWeight: 700, letterSpacing: '0.06em', textTransform: 'uppercase', padding: '4px 2px 0' }}>
          This month&apos;s investments
        </div>
        {investTx.length > 0 ? (
          <div style={{ background: COLORS.white, border: `1px solid ${COLORS.border}`, borderRadius: 16, overflow: 'hidden', display: 'flex', flexDirection: 'column' }}>
            {investTx.map((t) => (
              <TransactionRow key={t.id} tx={t} readOnly />
            ))}
          </div>
        ) : (
          <div style={{ background: COLORS.white, border: `1px dashed ${COLORS.borderStrong}`, borderRadius: 16, padding: '28px 20px', textAlign: 'center', color: COLORS.muted, fontSize: 13.5 }}>
            No investments this month.<br />Add an expense in an investment category.
          </div>
        )}
      </div>
    </div>
  );
}
