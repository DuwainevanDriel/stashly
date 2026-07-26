import { CATEGORY_PALETTE, COLORS } from '../../lib/tokens';

interface ColorPalettePickerProps {
  value: string;
  onChange: (color: string) => void;
}

// The 10-swatch picker, duplicated in category-edit and new-category forms
// in the original — one component here.
export default function ColorPalettePicker({ value, onChange }: ColorPalettePickerProps) {
  return (
    <div style={{ display: 'flex', gap: 8, flexWrap: 'wrap' }}>
      {CATEGORY_PALETTE.map((color) => (
        <button
          key={color}
          onClick={() => onChange(color)}
          style={{
            width: 28,
            height: 28,
            borderRadius: '50%',
            background: color,
            border: `2px solid ${value === color ? COLORS.ink : 'transparent'}`,
            cursor: 'pointer',
          }}
        />
      ))}
    </div>
  );
}
