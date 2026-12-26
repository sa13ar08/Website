import type { PagedResult, ProductListItem } from '#lib/api-types.ts';
import { callApi } from '#lib/server/api.ts';
import type { PageServerLoad } from './$types';

export const load: PageServerLoad = async (event) => {
	try {
		const products = await callApi<PagedResult<ProductListItem>>(event, '/products');
		return { products: products.items };
	} catch {
		// Die Startseite bleibt auch ohne API erreichbar und zeigt an dieser Stelle einen Hinweis.
		return { products: null };
	}
};
