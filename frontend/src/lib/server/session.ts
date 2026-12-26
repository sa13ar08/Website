import { redirect, type RequestEvent } from '@sveltejs/kit';
import type { AuthResponse } from '#lib/api-types.ts';
import { ApiError, callApi, type ApiOptions } from '#lib/server/api.ts';

const ACCESS_COOKIE = 'access_token';
const REFRESH_COOKIE = 'refresh_token';

/** Das Zugriffstoken etwas früher erneuern, damit es nicht mitten in einer Anfrage abläuft. */
const EXPIRY_MARGIN_MS = 30_000;

/** Speichert beide Tokens in Cookies, die JavaScript im Browser nicht lesen kann. */
export function startSession(event: RequestEvent, tokens: AuthResponse): void {
	// "lax": Das Cookie fehlt bei Formularen fremder Seiten (CSRF), Links von außen funktionieren.
	const options = { path: '/', httpOnly: true, sameSite: 'lax' } as const;

	event.cookies.set(ACCESS_COOKIE, tokens.accessToken, {
		...options,
		expires: new Date(Date.parse(tokens.accessTokenExpiresAt) - EXPIRY_MARGIN_MS)
	});
	event.cookies.set(REFRESH_COOKIE, tokens.refreshToken, {
		...options,
		expires: new Date(tokens.refreshTokenExpiresAt)
	});
}

/** Liefert das Zugriffstoken und erneuert es, falls es abgelaufen ist. */
export async function restoreSession(event: RequestEvent): Promise<string | null> {
	const accessToken = event.cookies.get(ACCESS_COOKIE);
	if (accessToken) return accessToken;

	const refreshToken = event.cookies.get(REFRESH_COOKIE);
	if (!refreshToken) return null;

	try {
		const tokens = await callApi<AuthResponse>(event, '/auth/refresh', {
			method: 'POST',
			body: { refreshToken }
		});
		startSession(event, tokens);
		return tokens.accessToken;
	} catch (cause) {
		// Nur bei einem ungültigen Token abmelden, nicht wenn die API kurz ausfällt.
		if (cause instanceof ApiError && cause.status === 401) clearSession(event);
		return null;
	}
}

export async function endSession(event: RequestEvent): Promise<void> {
	const refreshToken = event.cookies.get(REFRESH_COOKIE);
	clearSession(event);
	if (!refreshToken) return;

	try {
		await callApi<void>(event, '/auth/logout', { method: 'POST', body: { refreshToken } });
	} catch (cause) {
		// Im Browser ist die Sitzung trotzdem beendet, das Token läuft auf dem Server von selbst ab.
		console.error('Abmeldung an der API fehlgeschlagen', cause);
	}
}

export function clearSession(event: RequestEvent): void {
	event.cookies.delete(ACCESS_COOKIE, { path: '/' });
	event.cookies.delete(REFRESH_COOKIE, { path: '/' });
	event.locals.accessToken = null;
}

/** Wie callApi, aber für das Konto: Erkennt die API das Token nicht mehr an, geht es zur Anmeldung. */
export async function callAccountApi<T>(
	event: RequestEvent,
	path: string,
	options?: ApiOptions
): Promise<T> {
	try {
		return await callApi<T>(event, path, options);
	} catch (cause) {
		if (!(cause instanceof ApiError) || cause.status !== 401) throw cause;
		clearSession(event);
		redirectToLogin(event);
	}
}

/** Leitet zur Anmeldung um und danach wieder zurück zur aktuellen Seite. */
export function redirectToLogin(event: RequestEvent): never {
	redirect(303, `/anmelden?weiter=${encodeURIComponent(event.url.pathname)}`);
}

/** Ziel nach der Anmeldung. Fremde Adressen werden verworfen (Schutz vor Phishing-Links). */
export function targetAfterLogin(url: URL): string {
	const fallback = '/konto';
	const requested = url.searchParams.get('weiter');
	if (!requested || !URL.canParse(requested, url.origin)) return fallback;

	const target = new URL(requested, url.origin);
	const path = target.pathname + target.search;
	return target.origin === url.origin && !path.startsWith('//') ? path : fallback;
}
