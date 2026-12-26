import { deleteAddress, loadAddresses, makeDefaultAddress } from '#lib/server/addresses.ts';
import { toErrorPage } from '#lib/server/forms.ts';
import type { Actions, PageServerLoad } from './$types';

export const load: PageServerLoad = async (event) => ({
	addresses: await loadAddresses(event).catch(toErrorPage)
});

export const actions: Actions = {
	standard: makeDefaultAddress,
	loeschen: deleteAddress
};
