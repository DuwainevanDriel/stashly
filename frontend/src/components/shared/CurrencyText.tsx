import { FONT_MONO } from '../../lib/tokens';
import type { CSSProperties } from 'react';

interface CurrencyTextProps {
  children: string;
  style?: CSSProperties;
}

export default function CurrencyText({ children, style }: CurrencyTextProps) {
  return <span style={{ fontFamily: FONT_MONO, ...style }}>{children}</span>;
}
