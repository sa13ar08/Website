import type { Profile } from '#lib/api-types.ts';
import { readText, toErrorPage, toFormError } from '#lib/server/forms.ts';
import { callAccountApi } from '#lib/server/session.ts';
import type { Actions, PageServerLoad } from './$types';

export const load: PageServerLoad = async (event) => ({
	profile: await callAccountApi<Profile>(event, '/me').catch(toErrorPage)
});

export const actions: Actions = {
	default: async (event) => {
		const form = await event.request.formData();
		const values = {
			firstName: readText(form, 'firstName'),
			lastName: readText(form, 'lastName'),
			phone: readText(form, 'phone') || null
		};

		try {
			await callAccountApi<Profile>(event, '/me', { method: 'PUT', body: values });
		} catch (cause) {
			return toFormError(cause, values);
		}

		return { success: 'Ihre Daten sind gespeichert.' };
	}
};
