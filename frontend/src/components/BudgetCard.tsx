import { COLORS } from '../lib/tokens';
import { formatCurrency } from '../lib/currency';
import { useSettings } from '../lib/settings-context';
import CategoryEditForm from './CategoryEditForm';
import type { BudgetProgressDto, CategoryDto } from '../lib/types';

interface BudgetCardProps {
  category: CategoryDto;
  progress: BudgetProgressDto | undefined;
  editing: boolean;
  onToggleEdit: () => void;
  onSave: (input: { name: string; color: string; invest: boolean; budgetAmount: number | null }) => void;
  onDelete: () => void;
}

export default function BudgetCard({ category, progress, editing, onToggleEdit, onSave, onDelete }: BudgetCardProps) {
  const { currency, accentColor } = useSettings();
  const spent = progress?.spent ?? 0;
  const hasBudget = category.budgetAmount != null;
  const budgetAmount = category.budgetAmount ?? 0;
  const pct = hasBudget ? (spent / budgetAmount) * 100 : 0;
  const status = progress?.status ?? 'noBudget';

  const fillColor = status === 'over' ? COLORS.dangerSoft : status === 'nearLimit' ? COLORS.warning : accentColor;
  const spentColor = status === 'over' ? COLORS.danger : COLORS.inkSoft;

  return (
    <div style={{ background: COLORS.white, border: `1px solid ${COLORS.border}`, borderRadius: 16, padding: '14px 16px', display: 'flex', flexDirection: 'column', gap: 10 }}>
      <div style={{ display: 'flex', alignItems: 'center', gap: 9 }}>
        <div style={{ width: 9, height: 9, borderRadius: '50%', background: category.color, flex: 'none' }} />
        <div style={{ fontSize: 14, fontWeight: 600, flex: 1 }}>{category.name}</div>
        <button
          onClick={onToggleEdit}
          style={{ border: 'none', background: COLORS.hoverBg, borderRadius: 8, padding: '5px 10px', fontSize: 11.5, fontWeight: 600, color: COLORS.mutedStrong, cursor: 'pointer' }}
        >
          {hasBudget ? 'Edit' : 'Set budget'}
        </button>
      </div>

      {editing && (
        <CategoryEditForm category={category} onSave={onSave} onDelete={onDelete} />
      )}

      {!editing && hasBudget && (
        <div style={{ display: 'flex', flexDirection: 'column', gap: 6 }}>
          <div style={{ height: 8, background: COLORS.hoverBg, borderRadius: 4, overflow: 'hidden' }}>
            <div style={{ height: '100%', borderRadius: 4, background: fillColor, width: `${Math.min(100, pct).toFixed(1)}%` }} />
          </div>
          <div style={{ display: 'flex', justifyContent: 'space-between', fontSize: 11.5, fontFamily: "'Spline Sans Mono', monospace" }}>
            <span style={{ color: spentColor }}>{formatCurrency(spent, currency)} spent</span>
            <span style={{ color: COLORS.muted }}>of {formatCurrency(budgetAmount, currency)}</span>
          </div>
        </div>
      )}

      {!editing && !hasBudget && (
        <div style={{ fontSize: 12, color: COLORS.muted, fontFamily: "'Spline Sans Mono', monospace" }}>
          {formatCurrency(spent, currency)} spent · no budget set
        </div>
      )}
    </div>
  );
}
