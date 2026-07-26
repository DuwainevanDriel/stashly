import { COLORS } from '../../lib/tokens';
import HeroCard from '../HeroCard';
import DonutChart from '../SpendingChart/DonutChart';
import TransactionList from '../TransactionList';
import type { MonthSummaryDto } from '../../lib/types';

interface OverviewTabProps {
  summary: MonthSummaryDto;
  onDeleteTransaction: (id: string) => void;
  onStopRepeating: (recurringRuleId: string) => void;
}

export default function OverviewTab({ summary, onDeleteTransaction, onStopRepeating }: OverviewTabProps) {
  const hasExpenses = summary.expense > 0;

  return (
    <div style={{ flex: 1, padding: '0 20px 130px', display: 'flex', flexDirection: 'column', gap: 16 }}>
      <HeroCard net={summary.net} income={summary.income} expense={summary.expense} />

      {hasExpenses && (
        <div style={{ background: COLORS.white, border: `1px solid ${COLORS.border}`, borderRadius: 18, padding: 20, display: 'flex', flexDirection: 'column', gap: 16 }}>
          <div style={{ fontSize: 13, fontWeight: 700, letterSpacing: '0.06em', textTransform: 'uppercase' }}>Where it went</div>
          <DonutChart legend={summary.categorySpend} totalExpense={summary.expense} />
        </div>
      )}

      <div style={{ display: 'flex', flexDirection: 'column', gap: 10 }}>
        <div style={{ fontSize: 13, fontWeight: 700, letterSpacing: '0.06em', textTransform: 'uppercase', padding: '4px 2px 0' }}>Transactions</div>
        <TransactionList
          transactions={summary.transactions}
          onDelete={onDeleteTransaction}
          onStopRepeating={onStopRepeating}
          emptyTitle="Nothing recorded this month yet."
          emptySubtitle="Tap + to add income or spending."
        />
      </div>
    </div>
  );
}
