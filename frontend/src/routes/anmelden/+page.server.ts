import { fail, redirect } from '@sveltejs/kit';
import type { AuthResponse } from '#lib/api-types.ts';
import { ApiError, callApi } from '#lib/server/api.ts';
import { startSession, targetAfterLogin } from '#lib/server/session.ts';
import type { Actions, PageServerLoad } from './$types';

export const load: PageServerLoad = ({ locals, url }) => {
	if (locals.accessToken) redirect(303, targetAfterLogin(url));
	// Damit das Ziel erhalten bleibt, wenn jemand zur Registrierung wechselt.
	return { query: url.search };
};

export const actions: Actions = {
	default: async (event) => {
		const form = await event.request.formData();
		const email = String(form.get('email') ?? '').trim();
		const password = String(form.get('password') ?? '');

		try {
			const tokens = await callApi<AuthResponse>(event, '/auth/login', {
				method: 'POST',
				body: { email, password }
			});
			startSession(event, tokens);
		} catch (cause) {
			if (!(cause instanceof ApiError)) throw cause;
			// Das Passwort geht nie an den Browser zurück.
			return fail(cause.status, { message: cause.message, errors: cause.fieldErrors, email });
		}

		redirect(303, targetAfterLogin(event.url));
	}
};
