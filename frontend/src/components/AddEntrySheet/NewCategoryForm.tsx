import { useState } from 'react';
import { COLORS } from '../../lib/tokens';
import { useSettings } from '../../lib/settings-context';
import Toggle from '../shared/Toggle';
import ColorPalettePicker from '../shared/ColorPalettePicker';
import { CATEGORY_PALETTE } from '../../lib/tokens';

interface NewCategoryFormProps {
  onAdd: (input: { name: string; color: string; invest: boolean }) => void;
}

export default function NewCategoryForm({ onAdd }: NewCategoryFormProps) {
  const { accentColor } = useSettings();
  const [name, setName] = useState('');
  const [color, setColor] = useState<string>(CATEGORY_PALETTE[0]);
  const [invest, setInvest] = useState(false);

  const submit = () => {
    const trimmed = name.trim();
    if (!trimmed) return;
    onAdd({ name: trimmed, color, invest });
    setName('');
    setInvest(false);
  };

  return (
    <div style={{ background: COLORS.white, border: `1px solid ${COLORS.border}`, borderRadius: 14, padding: 14, display: 'flex', flexDirection: 'column', gap: 12 }}>
      <input
        value={name}
        onChange={(e) => setName(e.target.value)}
        placeholder="Category name"
        style={{ border: `1px solid ${COLORS.borderStrong}`, borderRadius: 10, padding: '10px 12px', fontSize: 16, background: COLORS.inputBg }}
      />
      <ColorPalettePicker value={color} onChange={setColor} />
      <Toggle checked={invest} onChange={() => setInvest(!invest)} label="Counts as investment" accent={accentColor} />
      <button
        onClick={submit}
        style={{ border: 'none', background: COLORS.ink, color: COLORS.cardBg, borderRadius: 10, padding: '10px 0', fontSize: 13.5, fontWeight: 700, cursor: 'pointer' }}
      >
        Add category
      </button>
    </div>
  );
}
