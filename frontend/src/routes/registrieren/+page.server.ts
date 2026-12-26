import { redirect } from '@sveltejs/kit';
import type { AuthResponse } from '#lib/api-types.ts';
import { callApi } from '#lib/server/api.ts';
import { readText, toFormError } from '#lib/server/forms.ts';
import { startSession, targetAfterLogin } from '#lib/server/session.ts';
import type { Actions, PageServerLoad } from './$types';

export const load: PageServerLoad = ({ locals, url }) => {
	if (locals.accessToken) redirect(303, targetAfterLogin(url));
	return { query: url.search };
};

export const actions: Actions = {
	default: async (event) => {
		const form = await event.request.formData();
		const values = {
			firstName: readText(form, 'firstName'),
			lastName: readText(form, 'lastName'),
			email: readText(form, 'email')
		};
		const password = String(form.get('password') ?? '');

		try {
			const tokens = await callApi<AuthResponse>(event, '/auth/register', {
				method: 'POST',
				body: { ...values, password }
			});
			startSession(event, tokens);
		} catch (cause) {
			return toFormError(cause, values);
		}

		redirect(303, targetAfterLogin(event.url));
	}
};
