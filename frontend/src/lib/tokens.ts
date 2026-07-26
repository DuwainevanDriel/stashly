// Design tokens ported 1:1 from the original assets/Financial Tracker.dc.html
// (colors, fonts, spacing) so every component pulls from one source instead of
// re-typing hex literals.

export const FONT_SANS = "'Archivo', sans-serif";
export const FONT_MONO = "'Spline Sans Mono', monospace";

export const COLORS = {
  pageBg: '#EDEAE2',
  cardBg: '#F7F5F0',
  white: '#FFFFFF',
  ink: '#191814',
  inkSoft: '#403C33',
  muted: '#8B867A',
  mutedStrong: '#6E6A60',
  border: '#E7E3DA',
  borderStrong: '#D8D3C6',
  inputBg: '#FBFAF7',
  hoverBg: '#F0EDE5',
  rowHoverBg: '#FBFAF7',
  divider: '#F0EDE5',
  disabledArrow: '#D0CBBE',

  success: '#1B7A53',
  successSoft: '#7FD6AC',
  danger: '#A33B28',
  dangerSoft: '#C4553F',
  dangerTile: '#F2988A',
  spentTile: '#F2B8A0',
  dangerBg: '#F6E3DE',
  warning: '#C99339',

  heroBg: '#191814',
  heroFg: '#F7F5F0',
  heroSubtle: '#A9A498',
  heroTileBg: 'rgba(255,255,255,0.07)',

  investHeroBg: '#1B7A53',
  investHeroFg: '#F2FBF6',
  investHeroSubtle: '#A8DCC4',
  investHeroTileBg: 'rgba(255,255,255,0.12)',

  overlayBg: 'rgba(25,24,20,0.45)',
  tabBarBg: 'rgba(247,245,240,0.92)',
  chipDashedBorder: '#B8B2A3',
} as const;

// The 10-color category palette from the original PALETTE array.
export const CATEGORY_PALETTE = [
  '#B4552D', '#5B8C51', '#3E6FA8', '#C99339', '#8A5FA8',
  '#3E8F8A', '#1B7A53', '#8B867A', '#A84E6B', '#5E6DB0',
] as const;

// The original's 4 selectable accent ("Theme") options.
export const ACCENT_OPTIONS = ['#1B7A53', '#2E5EAA', '#8A4FBE', '#B4552D'] as const;

export const MAX_WIDTH = 430;
