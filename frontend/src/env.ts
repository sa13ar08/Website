import { building, dev } from '$app/env';
import { defineEnvVars } from '@sveltejs/kit/env';

export const variables = defineEnvVars({
	/** Adresse der ASP.NET-Core-API. Lokal gilt der Standardwert, in Produktion ist sie Pflicht. */
	API_URL: {
		schema: (value) => {
			if (value) return new URL(value).origin;
			if (dev || building) return 'http://localhost:5080';
			throw new Error('Die Umgebungsvariable API_URL fehlt.');
		}
	}
});
