import { useState } from 'react';
import { COLORS } from '../lib/tokens';
import { useSettings } from '../lib/settings-context';
import Toggle from './shared/Toggle';
import ColorPalettePicker from './shared/ColorPalettePicker';
import { getCategoryUsage } from '../lib/api';
import type { CategoryDto } from '../lib/types';

interface CategoryEditFormProps {
  category: CategoryDto;
  onSave: (input: { name: string; color: string; invest: boolean; budgetAmount: number | null }) => void;
  onDelete: () => void;
}

export default function CategoryEditForm({ category, onSave, onDelete }: CategoryEditFormProps) {
  const { accentColor } = useSettings();
  const [name, setName] = useState(category.name);
  const [color, setColor] = useState(category.color);
  const [invest, setInvest] = useState(category.invest);
  const [budgetDraft, setBudgetDraft] = useState(category.budgetAmount ? String(category.budgetAmount) : '');
  const [note, setNote] = useState('');
  const [deleteArmed, setDeleteArmed] = useState(false);

  const handleSave = () => {
    const trimmed = name.trim();
    if (!trimmed) { setNote('Name cannot be empty.'); return; }
    const v = parseFloat(budgetDraft);
    onSave({ name: trimmed, color, invest, budgetAmount: v > 0 ? v : null });
  };

  const handleDelete = async () => {
    if (!deleteArmed) {
      const usage = await getCategoryUsage(category.id);
      const n = usage.transactionCount;
      setDeleteArmed(true);
      setNote('Tap Delete again to confirm.' + (n ? ` ${n} transaction${n === 1 ? '' : 's'} will become Uncategorised.` : ''));
      return;
    }
    onDelete();
  };

  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: 12, borderTop: `1px solid ${COLORS.divider}`, paddingTop: 12 }}>
      <div style={{ display: 'flex', flexDirection: 'column', gap: 6 }}>
        <label style={{ fontSize: 11.5, fontWeight: 600, color: COLORS.mutedStrong }}>Name</label>
        <input
          value={name}
          onChange={(e) => setName(e.target.value)}
          placeholder="Category name"
          style={{ border: `1px solid ${COLORS.borderStrong}`, borderRadius: 10, padding: '9px 12px', fontSize: 16, background: COLORS.inputBg }}
        />
      </div>
      <div style={{ display: 'flex', flexDirection: 'column', gap: 6 }}>
        <label style={{ fontSize: 11.5, fontWeight: 600, color: COLORS.mutedStrong }}>Monthly budget</label>
        <input
          value={budgetDraft}
          onChange={(e) => setBudgetDraft(e.target.value)}
          type="number"
          inputMode="decimal"
          placeholder="e.g. 3000 (blank = none)"
          style={{ border: `1px solid ${COLORS.borderStrong}`, borderRadius: 10, padding: '9px 12px', fontSize: 16, background: COLORS.inputBg }}
        />
      </div>
      <ColorPalettePicker value={color} onChange={setColor} />
      <Toggle checked={invest} onChange={() => setInvest(!invest)} label="Counts as investment" accent={accentColor} />
      <div style={{ display: 'flex', gap: 8 }}>
        <button
          onClick={handleDelete}
          style={{ border: 'none', background: COLORS.dangerBg, borderRadius: 10, padding: '10px 14px', fontSize: 13, fontWeight: 600, color: COLORS.danger, cursor: 'pointer' }}
        >
          Delete
        </button>
        <button
          onClick={handleSave}
          style={{ flex: 1, border: 'none', background: COLORS.ink, color: COLORS.cardBg, borderRadius: 10, padding: '10px 0', fontSize: 13, fontWeight: 600, cursor: 'pointer' }}
        >
          Save
        </button>
      </div>
      {note && <div style={{ fontSize: 11.5, color: COLORS.muted }}>{note}</div>}
    </div>
  );
}
