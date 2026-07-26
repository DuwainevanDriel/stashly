import { COLORS } from '../../lib/tokens';

interface ToggleProps {
  checked: boolean;
  onChange: () => void;
  label: string;
  sublabel?: string;
  accent: string;
  size?: 'sm' | 'md';
}

// The pill switch — duplicated 3x in the original (invest x2, repeat x1),
// consolidated into one component here.
export default function Toggle({ checked, onChange, label, sublabel, accent, size = 'sm' }: ToggleProps) {
  const width = size === 'md' ? 44 : 40;
  const height = size === 'md' ? 26 : 24;
  const knob = size === 'md' ? 20 : 18;
  const knobOn = size === 'md' ? 21 : 19;

  return (
    <button
      onClick={onChange}
      style={{
        border: sublabel ? `1px solid ${COLORS.border}` : 'none',
        background: sublabel ? COLORS.white : 'transparent',
        borderRadius: sublabel ? 14 : 0,
        padding: sublabel ? '13px 16px' : 0,
        display: 'flex',
        alignItems: 'center',
        gap: sublabel ? 12 : 10,
        cursor: 'pointer',
        textAlign: 'left',
        width: sublabel ? '100%' : 'auto',
      }}
    >
      <div
        style={{
          width,
          height,
          borderRadius: height / 2,
          background: checked ? accent : COLORS.borderStrong,
          position: 'relative',
          transition: 'background 0.15s',
          flex: 'none',
        }}
      >
        <div
          style={{
            position: 'absolute',
            top: 3,
            left: checked ? knobOn : 3,
            width: knob,
            height: knob,
            borderRadius: '50%',
            background: COLORS.white,
            transition: 'left 0.15s',
            boxShadow: '0 1px 3px rgba(0,0,0,0.2)',
          }}
        />
      </div>
      <div style={{ display: 'flex', flexDirection: 'column', gap: 1 }}>
        <div style={{ fontSize: sublabel ? 14 : 13, fontWeight: 600, color: COLORS.inkSoft }}>{label}</div>
        {sublabel && <div style={{ fontSize: 11.5, color: COLORS.muted }}>{sublabel}</div>}
      </div>
    </button>
  );
}
