import { COLORS, MAX_WIDTH } from '../lib/tokens';
import { useSettings } from '../lib/settings-context';

export type Tab = 'home' | 'budget' | 'invest';

interface BottomTabBarProps {
  tab: Tab;
  onChange: (tab: Tab) => void;
}

const TABS: { key: Tab; label: string }[] = [
  { key: 'home', label: 'Overview' },
  { key: 'budget', label: 'Budgets' },
  { key: 'invest', label: 'Invest' },
];

export default function BottomTabBar({ tab, onChange }: BottomTabBarProps) {
  const { accentColor } = useSettings();

  return (
    <div style={{
      position: 'fixed', bottom: 0, left: '50%', transform: 'translateX(-50%)',
      width: '100%', maxWidth: MAX_WIDTH, background: COLORS.tabBarBg, backdropFilter: 'blur(12px)',
      borderTop: `1px solid ${COLORS.border}`, display: 'flex', padding: '10px 12px 22px', zIndex: 40,
    }}>
      {TABS.map((t) => {
        const active = tab === t.key;
        return (
          <button
            key={t.key}
            onClick={() => onChange(t.key)}
            style={{ flex: 1, border: 'none', background: 'transparent', display: 'flex', flexDirection: 'column', alignItems: 'center', gap: 4, cursor: 'pointer', padding: '4px 0' }}
          >
            <div style={{ width: 5, height: 5, borderRadius: '50%', background: active ? accentColor : 'transparent' }} />
            <div style={{ fontSize: 12, fontWeight: 700, color: active ? COLORS.ink : COLORS.muted }}>{t.label}</div>
          </button>
        );
      })}
    </div>
  );
}
