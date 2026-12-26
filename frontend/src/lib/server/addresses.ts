import { error, redirect, type RequestEvent } from '@sveltejs/kit';
import type { Address, SaveAddress } from '#lib/api-types.ts';
import { readText, toFormError } from '#lib/server/forms.ts';
import { callAccountApi } from '#lib/server/session.ts';

export const loadAddresses = (event: RequestEvent): Promise<Address[]> =>
	callAccountApi(event, '/me/addresses');

/** Die API hat keinen Endpunkt für eine einzelne Adresse, deshalb wird sie in der Liste gesucht. */
export async function loadAddress(event: RequestEvent, id: string): Promise<Address> {
	const addresses = await loadAddresses(event);
	return addresses.find((address) => String(address.id) === id) ?? notFound();
}

/** Legt eine Adresse an. Mit ID wird die vorhandene Adresse geändert. */
export async function saveAddress(event: RequestEvent, id?: string) {
	const form = await event.request.formData();
	const values: SaveAddress = {
		firstName: readText(form, 'firstName'),
		lastName: readText(form, 'lastName'),
		company: readText(form, 'company') || null,
		street: readText(form, 'street'),
		addressLine2: readText(form, 'addressLine2') || null,
		postalCode: readText(form, 'postalCode'),
		city: readText(form, 'city'),
		countryCode: readText(form, 'countryCode'),
		isDefault: form.has('isDefault')
	};

	try {
		if (id) await callAccountApi(event, addressPath(id), { method: 'PUT', body: values });
		else await callAccountApi(event, '/me/addresses', { method: 'POST', body: values });
	} catch (cause) {
		return toFormError(cause, values);
	}

	redirect(303, '/konto/adressen');
}

export async function makeDefaultAddress(event: RequestEvent) {
	const form = await event.request.formData();

	try {
		const { id, ...values } = await loadAddress(event, readText(form, 'id'));
		await callAccountApi(event, addressPath(String(id)), {
			method: 'PUT',
			body: { ...values, isDefault: true } satisfies SaveAddress
		});
	} catch (cause) {
		return toFormError(cause, null);
	}

	return { success: 'Die Standardadresse ist geändert.' };
}

export async function deleteAddress(event: RequestEvent) {
	const form = await event.request.formData();

	try {
		await callAccountApi(event, addressPath(readText(form, 'id')), { method: 'DELETE' });
	} catch (cause) {
		return toFormError(cause, null);
	}

	return { success: 'Die Adresse ist gelöscht.' };
}

/** Nur Ziffern sind erlaubt, damit die Anfrage immer genau eine Adresse trifft. */
function addressPath(id: string): string {
	return /^\d+$/.test(id) ? `/me/addresses/${id}` : notFound();
}

function notFound(): never {
	error(404, 'Die Adresse wurde nicht gefunden.');
}
