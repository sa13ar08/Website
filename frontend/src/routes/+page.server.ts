import { loadCatalog } from '#lib/server/catalog.ts';
import type { PageServerLoad } from './$types';

export const load: PageServerLoad = async (event) => {
	try {
		return { catalog: await loadCatalog(event) };
	} catch (cause) {
		// Die Startseite bleibt auch ohne API erreichbar und zeigt an dieser Stelle einen Hinweis.
		console.error('Katalog konnte nicht geladen werden', cause);
		return { catalog: null };
	}
};
