import type { Handle } from '@sveltejs/kit/hooks';
import { redirectToLogin, restoreSession } from '#lib/server/session.ts';

export const handle: Handle = async ({ event, resolve }) => {
	event.locals.accessToken = await restoreSession(event);

	// Sperrt alle Seiten und Formulare im Konto an einer einzigen Stelle.
	if (event.route.id?.startsWith('/konto') && !event.locals.accessToken) redirectToLogin(event);

	const response = await resolve(event, {
		// Die Hauptschrift früh laden, damit der Text nicht sichtbar umspringt.
		preload: ({ type, path }) =>
			type === 'js' || type === 'css' || path.includes('ysabeau-office-latin-wght-normal')
	});

	response.headers.set('X-Content-Type-Options', 'nosniff');
	response.headers.set('Referrer-Policy', 'strict-origin-when-cross-origin');
	return response;
};
