import { THEME_COOKIE, toTheme } from '#lib/theme.ts';
import type { LayoutServerLoad } from './$types';

export const load: LayoutServerLoad = ({ locals, cookies }) => ({
	signedIn: locals.accessToken !== null,
	theme: toTheme(cookies.get(THEME_COOKIE))
});
