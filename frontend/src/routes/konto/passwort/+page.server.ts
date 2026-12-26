import type { AuthResponse } from '#lib/api-types.ts';
import { toFormError } from '#lib/server/forms.ts';
import { callAccountApi, startSession } from '#lib/server/session.ts';
import type { Actions } from './$types';

export const actions: Actions = {
	default: async (event) => {
		const form = await event.request.formData();

		try {
			// Die API beendet dabei alle Sitzungen und stellt für diese hier neue Tokens aus.
			const tokens = await callAccountApi<AuthResponse>(event, '/me/password', {
				method: 'PUT',
				body: {
					currentPassword: String(form.get('currentPassword') ?? ''),
					newPassword: String(form.get('newPassword') ?? '')
				}
			});
			startSession(event, tokens);
		} catch (cause) {
			return toFormError(cause, null);
		}

		return {
			success: 'Ihr Passwort ist geändert. Andere Geräte werden innerhalb von 15 Minuten abgemeldet.'
		};
	}
};
