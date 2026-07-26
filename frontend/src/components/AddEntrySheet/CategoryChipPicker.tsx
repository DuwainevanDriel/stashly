import { useState } from 'react';
import { COLORS } from '../../lib/tokens';
import NewCategoryForm from './NewCategoryForm';
import type { CategoryDto } from '../../lib/types';

interface CategoryChipPickerProps {
  categories: CategoryDto[];
  selectedId: string | null;
  onSelect: (id: string) => void;
  onAddCategory: (input: { name: string; color: string; invest: boolean }) => void;
}

export default function CategoryChipPicker({ categories, selectedId, onSelect, onAddCategory }: CategoryChipPickerProps) {
  const [newCatOpen, setNewCatOpen] = useState(false);

  return (
    <div style={{ display: 'flex', flexDirection: 'column', gap: 8 }}>
      <label style={{ fontSize: 12, fontWeight: 600, color: COLORS.mutedStrong }}>Category</label>
      <div style={{ display: 'flex', flexWrap: 'wrap', gap: 8 }}>
        {categories.map((c) => {
          const active = selectedId === c.id;
          return (
            <button
              key={c.id}
              onClick={() => onSelect(c.id)}
              style={{
                border: `1px solid ${active ? COLORS.ink : COLORS.borderStrong}`,
                background: active ? COLORS.ink : COLORS.white,
                color: active ? COLORS.cardBg : COLORS.inkSoft,
                borderRadius: 20, padding: '8px 13px', fontSize: 12.5, fontWeight: 600, cursor: 'pointer',
                display: 'flex', alignItems: 'center', gap: 6,
              }}
            >
              <span style={{ width: 8, height: 8, borderRadius: '50%', background: c.color, display: 'inline-block' }} />
              {c.name}
            </button>
          );
        })}
        <button
          onClick={() => setNewCatOpen(!newCatOpen)}
          style={{ border: `1px dashed ${COLORS.chipDashedBorder}`, background: 'transparent', color: COLORS.mutedStrong, borderRadius: 20, padding: '8px 13px', fontSize: 12.5, fontWeight: 600, cursor: 'pointer' }}
        >
          + New
        </button>
      </div>

      {newCatOpen && (
        <NewCategoryForm onAdd={(input) => { onAddCategory(input); setNewCatOpen(false); }} />
      )}
    </div>
  );
}
