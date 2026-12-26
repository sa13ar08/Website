export type Theme = 'day' | 'night';

/** Merkt sich die Wahl des Besuchers, bis der Browser geschlossen wird. Enthält nur "day" oder "night". */
export const THEME_COOKIE = 'theme';

/** Ohne gültige Wahl gilt immer Nacht. */
export const toTheme = (value: string | undefined): Theme => (value === 'day' ? 'day' : 'night');
