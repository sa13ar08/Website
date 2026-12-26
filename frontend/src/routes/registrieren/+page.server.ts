import { fail, redirect } from '@sveltejs/kit';
import type { AuthResponse } from '#lib/api-types.ts';
import { ApiError, callApi } from '#lib/server/api.ts';
import { startSession, targetAfterLogin } from '#lib/server/session.ts';
import type { Actions, PageServerLoad } from './$types';

export const load: PageServerLoad = ({ locals, url }) => {
	if (locals.accessToken) redirect(303, targetAfterLogin(url));
	return { query: url.search };
};

export const actions: Actions = {
	default: async (event) => {
		const form = await event.request.formData();
		const text = (name: string) => String(form.get(name) ?? '').trim();
		const values = { firstName: text('firstName'), lastName: text('lastName'), email: text('email') };
		const password = String(form.get('password') ?? '');

		try {
			const tokens = await callApi<AuthResponse>(event, '/auth/register', {
				method: 'POST',
				body: { ...values, password }
			});
			startSession(event, tokens);
		} catch (cause) {
			if (!(cause instanceof ApiError)) throw cause;
			// Das Passwort geht nie an den Browser zurück.
			return fail(cause.status, { message: cause.message, errors: cause.fieldErrors, values });
		}

		redirect(303, targetAfterLogin(event.url));
	}
};
