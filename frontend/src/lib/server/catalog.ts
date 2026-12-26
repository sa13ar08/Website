import type { RequestEvent } from '@sveltejs/kit';
import type { PagedResult, ProductFabric, ProductListItem } from '#lib/api-types.ts';
import { garmentFor, type FabricOverview } from '#lib/catalog.ts';
import { formatMaterials } from '#lib/format.ts';
import { callApi } from '#lib/server/api.ts';

export const loadFabrics = (event: RequestEvent, slug: string): Promise<ProductFabric[]> =>
	callApi(event, `/products/${encodeURIComponent(slug)}/fabrics`);

/** Alle Produkte und die Stoffe, jeweils mit den passenden Kleidungsstücken. */
export async function loadCatalog(event: RequestEvent) {
	const { items: products } = await callApi<PagedResult<ProductListItem>>(event, '/products');
	const fabricsByProduct = await Promise.all(products.map((p) => loadFabrics(event, p.slug)));

	const fabrics = new Map<string, FabricOverview>();
	products.forEach((product, index) => {
		for (const fabric of fabricsByProduct[index] ?? []) {
			const overview = fabrics.get(fabric.code) ?? {
				code: fabric.code,
				name: fabric.name,
				description: fabric.description,
				material: formatMaterials(fabric.materials),
				weightGsm: fabric.weightGsm,
				uses: []
			};
			overview.uses.push({
				slug: product.slug,
				name: product.name,
				label: garmentFor(product.categorySlug)?.label ?? product.name,
				price: fabric.price,
				isAvailable: fabric.isAvailable
			});
			fabrics.set(fabric.code, overview);
		}
	});

	return { products, fabrics: [...fabrics.values()] };
}
