import type { RequestEvent } from '@sveltejs/kit';
import { API_URL } from '$app/env/private';

/** Felder der ProblemDetails, die das Frontend auswertet. */
interface Problem {
	detail?: string;
	code?: string;
	errors?: Record<string, string[]>;
}

/** Fachliche Fehler, die zu genau einem Eingabefeld gehören. */
const FIELD_BY_CODE: Partial<Record<string, string>> = {
	email_taken: 'email',
	current_password_wrong: 'currentPassword',
	postal_code_invalid: 'postalCode',
	country_not_supported: 'countryCode',
	slot_taken: 'time',
	message_required: 'message'
};

export class ApiError extends Error {
	constructor(
		/** HTTP-Status oder 503, wenn die API nicht erreichbar ist. */
		readonly status: number,
		message: string,
		readonly code?: string,
		/** Fehlermeldung je Formularfeld, z. B. { email: '…' }. */
		readonly fieldErrors: Record<string, string> = {}
	) {
		super(message);
	}
}

export interface ApiOptions {
	method?: 'GET' | 'POST' | 'PUT' | 'DELETE';
	body?: unknown;
}

/** Ruft die ASP.NET-Core-API auf. Läuft nur auf dem Server, der Browser spricht nie direkt mit ihr. */
export async function callApi<T>(
	event: RequestEvent,
	path: string,
	{ method = 'GET', body }: ApiOptions = {}
): Promise<T> {
	const headers = new Headers({
		Accept: 'application/json',
		// Die API begrenzt Anmeldeversuche je IP-Adresse und braucht dafür die des Besuchers.
		'X-Forwarded-For': event.getClientAddress()
	});
	if (body !== undefined) headers.set('Content-Type', 'application/json');
	if (event.locals.accessToken) headers.set('Authorization', `Bearer ${event.locals.accessToken}`);

	let response: Response;
	try {
		response = await fetch(`${API_URL}/api/v1${path}`, {
			method,
			headers,
			body: body === undefined ? undefined : JSON.stringify(body),
			signal: AbortSignal.timeout(10_000)
		});
	} catch (cause) {
		console.error(`API nicht erreichbar: ${method} ${path}`, cause);
		throw new ApiError(503, 'Der Shop ist gerade nicht erreichbar. Bitte versuchen Sie es gleich noch einmal.');
	}

	if (!response.ok) throw await toApiError(response);
	return (response.status === 204 ? undefined : await response.json()) as T;
}

async function toApiError(response: Response): Promise<ApiError> {
	const problem: Problem = await response.json().catch(() => ({}));

	const fieldErrors: Record<string, string> = {};
	for (const [name, messages] of Object.entries(problem.errors ?? {})) {
		// Die API nennt Felder wie in C#: "FirstName" statt "firstName".
		if (messages[0]) fieldErrors[name.charAt(0).toLowerCase() + name.slice(1)] = messages[0];
	}

	const field = problem.code && FIELD_BY_CODE[problem.code];
	if (field && problem.detail) fieldErrors[field] = problem.detail;

	const inputIsWrong = response.status === 400 || Object.keys(fieldErrors).length > 0;
	const message = inputIsWrong
		? 'Bitte prüfen Sie Ihre Eingaben.'
		: messageFor(response.status, problem);

	return new ApiError(response.status, message, problem.code, fieldErrors);
}

function messageFor(status: number, problem: Problem): string {
	if (status === 429) return 'Zu viele Versuche. Bitte warten Sie eine Minute.';
	// Nur Meldungen mit Code stammen aus unserer Anwendungslogik und sind für Kunden gedacht.
	if (problem.code && problem.detail) return problem.detail;
	return 'Das hat nicht geklappt. Bitte versuchen Sie es noch einmal.';
}
