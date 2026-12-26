import { loadAddress, saveAddress } from '#lib/server/addresses.ts';
import { toErrorPage } from '#lib/server/forms.ts';
import type { Actions, PageServerLoad } from './$types';

export const load: PageServerLoad = async (event) => ({
	address: await loadAddress(event, event.params.id).catch(toErrorPage)
});

export const actions: Actions = {
	default: (event) => saveAddress(event, event.params.id)
};
