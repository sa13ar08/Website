import { redirect } from '@sveltejs/kit';
import type { Profile } from '#lib/api-types.ts';
import { loadAddresses } from '#lib/server/addresses.ts';
import { toErrorPage } from '#lib/server/forms.ts';
import { callAccountApi, endSession } from '#lib/server/session.ts';
import type { Actions, PageServerLoad } from './$types';

export const load: PageServerLoad = async (event) => {
	const [profile, addresses] = await Promise.all([
		callAccountApi<Profile>(event, '/me'),
		loadAddresses(event)
	]).catch(toErrorPage);

	return { profile, defaultAddress: addresses.find((address) => address.isDefault) };
};

export const actions: Actions = {
	abmelden: async (event) => {
		await endSession(event);
		redirect(303, '/');
	}
};
