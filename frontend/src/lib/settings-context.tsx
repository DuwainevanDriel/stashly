import { createContext, useContext } from 'react';
import type { CurrencyCode } from './types';

export interface Settings {
  currency: CurrencyCode;
  accentColor: string;
}

export const DEFAULT_SETTINGS: Settings = { currency: 'ZAR', accentColor: '#1B7A53' };

export const SettingsContext = createContext<Settings>(DEFAULT_SETTINGS);

export function useSettings(): Settings {
  return useContext(SettingsContext);
}
