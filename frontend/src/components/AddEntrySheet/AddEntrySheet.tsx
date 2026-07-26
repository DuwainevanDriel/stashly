import { useState } from 'react';
import { COLORS } from '../../lib/tokens';
import { useSettings } from '../../lib/settings-context';
import AmountInput from './AmountInput';
import CategoryChipPicker from './CategoryChipPicker';
import Toggle from '../shared/Toggle';
import type { CategoryDto, TransactionType } from '../../lib/types';

interface AddEntrySheetProps {
  open: boolean;
  onClose: () => void;
  categories: CategoryDto[];
  defaultDate: string;
  onSubmit: (input: { type: TransactionType; amount: number; note: string; date: string; categoryId: string | null; repeatMonthly: boolean }) => void;
  onAddCategory: (input: { name: string; color: string; invest: boolean }) => Promise<CategoryDto>;
}

export default function AddEntrySheet({ open, onClose, categories, defaultDate, onSubmit, onAddCategory }: AddEntrySheetProps) {
  const { accentColor } = useSettings();
  const [fType, setFType] = useState<TransactionType>('expense');
  const [fAmount, setFAmount] = useState('');
  const [fNote, setFNote] = useState('');
  const [fDate, setFDate] = useState(defaultDate);
  const [fCat, setFCat] = useState<string | null>(categories.find((c) => !c.invest)?.id ?? categories[0]?.id ?? null);
  const [fRecurring, setFRecurring] = useState(false);
  const [formError, setFormError] = useState('');

  if (!open) return null;

  const isExpense = fType === 'expense';

  const reset = () => {
    setFAmount(''); setFNote(''); setFRecurring(false); setFormError('');
  };

  const handleSubmit = () => {
    const amount = parseFloat(fAmount);
    if (!(amount > 0)) { setFormError('Enter an amount greater than zero.'); return; }
    if (!fDate) { setFormError('Pick a date.'); return; }
    onSubmit({
      type: fType, amount, note: fNote.trim() || (isExpense ? 'Expense' : 'Income'),
      date: fDate, categoryId: isExpense ? fCat : null, repeatMonthly: fRecurring,
    });
    reset();
  };

  const handleAddCategory = async (input: { name: string; color: string; invest: boolean }) => {
    const created = await onAddCategory(input);
    setFCat(created.id);
  };

  return (
    <div
      onClick={onClose}
      style={{ position: 'fixed', inset: 0, background: COLORS.overlayBg, zIndex: 50, display: 'flex', justifyContent: 'center', alignItems: 'flex-end', animation: 'fadeIn 0.2s ease' }}
    >
      <div
        onClick={(e) => e.stopPropagation()}
        style={{ width: '100%', maxWidth: 430, background: COLORS.cardBg, borderRadius: '22px 22px 0 0', padding: '18px 20px 30px', display: 'flex', flexDirection: 'column', gap: 16, animation: 'sheetUp 0.25s ease', maxHeight: '88vh', overflowY: 'auto' }}
      >
        <div style={{ width: 38, height: 4, borderRadius: 2, background: COLORS.borderStrong, alignSelf: 'center' }} />

        <div style={{ display: 'flex', background: '#ECE8DF', borderRadius: 12, padding: 4, gap: 4 }}>
          <button
            onClick={() => setFType('expense')}
            style={{ flex: 1, border: 'none', borderRadius: 9, padding: '9px 0', fontSize: 13.5, fontWeight: 700, cursor: 'pointer', background: isExpense ? COLORS.ink : 'transparent', color: isExpense ? COLORS.cardBg : COLORS.mutedStrong }}
          >
            Expense
          </button>
          <button
            onClick={() => setFType('income')}
            style={{ flex: 1, border: 'none', borderRadius: 9, padding: '9px 0', fontSize: 13.5, fontWeight: 700, cursor: 'pointer', background: !isExpense ? COLORS.ink : 'transparent', color: !isExpense ? COLORS.cardBg : COLORS.mutedStrong }}
          >
            Income
          </button>
        </div>

        <AmountInput value={fAmount} onChange={setFAmount} />

        <div style={{ display: 'flex', flexDirection: 'column', gap: 6 }}>
          <label style={{ fontSize: 12, fontWeight: 600, color: COLORS.mutedStrong }}>Description</label>
          <input
            value={fNote}
            onChange={(e) => setFNote(e.target.value)}
            placeholder={isExpense ? 'e.g. Groceries at Checkers' : 'e.g. Salary, freelance job'}
            style={{ border: `1px solid ${COLORS.borderStrong}`, borderRadius: 12, padding: '11px 14px', fontSize: 16, background: COLORS.white }}
          />
        </div>

        <div style={{ display: 'flex', flexDirection: 'column', gap: 6 }}>
          <label style={{ fontSize: 12, fontWeight: 600, color: COLORS.mutedStrong }}>Date</label>
          <input
            value={fDate}
            onChange={(e) => setFDate(e.target.value)}
            type="date"
            style={{ border: `1px solid ${COLORS.borderStrong}`, borderRadius: 12, padding: '11px 14px', fontSize: 16, background: COLORS.white, width: '100%' }}
          />
        </div>

        {isExpense && (
          <CategoryChipPicker
            categories={categories}
            selectedId={fCat}
            onSelect={setFCat}
            onAddCategory={handleAddCategory}
          />
        )}

        <Toggle
          checked={fRecurring}
          onChange={() => setFRecurring(!fRecurring)}
          label="Repeat monthly"
          sublabel="Added automatically to future months"
          accent={accentColor}
          size="md"
        />

        {formError && <div style={{ fontSize: 12.5, color: COLORS.danger, fontWeight: 600 }}>{formError}</div>}

        <button
          onClick={handleSubmit}
          style={{ border: 'none', background: accentColor, color: '#FFFFFF', borderRadius: 14, padding: '15px 0', fontSize: 15, fontWeight: 700, cursor: 'pointer', letterSpacing: '0.02em' }}
        >
          {isExpense ? 'Save expense' : 'Save income'}
        </button>
      </div>
    </div>
  );
}
