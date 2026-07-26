import { useSettings } from '../lib/settings-context';

interface FloatingActionButtonProps {
  onClick: () => void;
}

export default function FloatingActionButton({ onClick }: FloatingActionButtonProps) {
  const { accentColor } = useSettings();

  return (
    <button
      onClick={onClick}
      style={{
        position: 'fixed', bottom: 86, right: 'max(20px, calc(50% - 195px))',
        width: 56, height: 56, borderRadius: '50%', border: 'none', background: accentColor,
        color: '#FFFFFF', fontSize: 28, fontWeight: 400, lineHeight: 1, cursor: 'pointer',
        boxShadow: '0 6px 18px rgba(25,24,20,0.28)', zIndex: 41,
        display: 'flex', alignItems: 'center', justifyContent: 'center',
      }}
    >
      +
    </button>
  );
}
