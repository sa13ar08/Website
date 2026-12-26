import { error } from '@sveltejs/kit';
import type { ProductDetail } from '#lib/api-types.ts';
import { ApiError, callApi } from '#lib/server/api.ts';
import { loadFabrics } from '#lib/server/catalog.ts';
import type { PageServerLoad } from './$types';

export const load: PageServerLoad = async (event) => {
	const { slug } = event.params;

	try {
		const [product, fabrics] = await Promise.all([
			callApi<ProductDetail>(event, `/products/${encodeURIComponent(slug)}`),
			loadFabrics(event, slug)
		]);
		return { product, fabrics };
	} catch (cause) {
		if (cause instanceof ApiError) error(cause.status, cause.message);
		throw cause;
	}
};
