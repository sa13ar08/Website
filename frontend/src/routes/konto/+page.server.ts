import { error, redirect } from '@sveltejs/kit';
import type { Profile } from '#lib/api-types.ts';
import { ApiError, callApi } from '#lib/server/api.ts';
import { clearSession, endSession, redirectToLogin } from '#lib/server/session.ts';
import type { Actions, PageServerLoad } from './$types';

export const load: PageServerLoad = async (event) => {
	if (!event.locals.accessToken) redirectToLogin(event);

	try {
		return { profile: await callApi<Profile>(event, '/me') };
	} catch (cause) {
		if (!(cause instanceof ApiError)) throw cause;
		if (cause.status === 401) {
			// Die API erkennt das Token nicht mehr an, z. B. nach einem Schlüsselwechsel.
			clearSession(event);
			redirectToLogin(event);
		}
		error(cause.status, cause.message);
	}
};

export const actions: Actions = {
	abmelden: async (event) => {
		await endSession(event);
		redirect(303, '/');
	}
};
