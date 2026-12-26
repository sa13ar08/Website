import type { Profile } from '#lib/api-types.ts';
import { saveAddress } from '#lib/server/addresses.ts';
import { toErrorPage } from '#lib/server/forms.ts';
import { callAccountApi } from '#lib/server/session.ts';
import type { Actions, PageServerLoad } from './$types';

export const load: PageServerLoad = async (event) => {
	// Der eigene Name ist die sinnvollste Vorbelegung.
	const { firstName, lastName } = await callAccountApi<Profile>(event, '/me').catch(toErrorPage);
	return { suggestion: { firstName, lastName } };
};

export const actions: Actions = {
	default: (event) => saveAddress(event)
};
