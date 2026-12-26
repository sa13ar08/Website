import { error, fail } from '@sveltejs/kit';
import { ApiError } from '#lib/server/api.ts';

/** Liest ein Textfeld ohne Leerzeichen am Rand. Nicht für Passwörter, dort zählt jedes Zeichen. */
export const readText = (form: FormData, name: string): string =>
	String(form.get(name) ?? '').trim();

/**
 * Für Formulare: gibt Meldung, Feldfehler und Eingaben zurück an die Seite.
 * Passwörter gehören nie in "values", sie dürfen nicht an den Browser zurückgehen.
 */
export function toFormError<T>(cause: unknown, values: T) {
	if (!(cause instanceof ApiError)) throw cause;
	return fail(cause.status, { message: cause.message, errors: cause.fieldErrors, values });
}

/** Für load-Funktionen: zeigt bei einem API-Fehler die Fehlerseite mit dem passenden Status. */
export function toErrorPage(cause: unknown): never {
	if (cause instanceof ApiError) error(cause.status, cause.message);
	throw cause;
}
