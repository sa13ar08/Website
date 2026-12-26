import { redirect } from '@sveltejs/kit';
import type { Profile } from '#lib/api-types.ts';
import { toErrorPage } from '#lib/server/forms.ts';
import { callAccountApi, endSession } from '#lib/server/session.ts';
import type { Actions, PageServerLoad } from './$types';

export const load: PageServerLoad = async (event) => {
	return { profile: await callAccountApi<Profile>(event, '/me').catch(toErrorPage) };
};

export const actions: Actions = {
	abmelden: async (event) => {
		await endSession(event);
		redirect(303, '/');
	}
};
