import { useState } from 'react';
import BudgetCard from '../BudgetCard';
import type { BudgetProgressDto, CategoryDto } from '../../lib/types';

interface BudgetsTabProps {
  categories: CategoryDto[];
  budgetProgress: BudgetProgressDto[];
  onSaveCategory: (id: string, input: { name: string; color: string; invest: boolean; budgetAmount: number | null }) => void;
  onDeleteCategory: (id: string) => void;
}

export default function BudgetsTab({ categories, budgetProgress, onSaveCategory, onDeleteCategory }: BudgetsTabProps) {
  const [editingId, setEditingId] = useState<string | null>(null);
  const progressByCategory = new Map(budgetProgress.map((b) => [b.categoryId, b]));

  return (
    <div style={{ flex: 1, padding: '0 20px 130px', display: 'flex', flexDirection: 'column', gap: 12 }}>
      <div style={{ fontSize: 13, fontWeight: 700, letterSpacing: '0.06em', textTransform: 'uppercase', padding: '4px 2px' }}>Category budgets</div>
      {categories.map((c) => (
        <BudgetCard
          key={c.id}
          category={c}
          progress={progressByCategory.get(c.id)}
          editing={editingId === c.id}
          onToggleEdit={() => setEditingId(editingId === c.id ? null : c.id)}
          onSave={(input) => { onSaveCategory(c.id, input); setEditingId(null); }}
          onDelete={() => { onDeleteCategory(c.id); setEditingId(null); }}
        />
      ))}
    </div>
  );
}
