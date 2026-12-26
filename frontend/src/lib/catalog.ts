import type { FabricKind } from '#lib/components/FabricPattern.svelte';
import type { GarmentKind } from '#lib/components/GarmentShape.svelte';

/** Ein Stoff mit allen Kleidungsstücken, für die es ihn gibt. */
export interface FabricOverview {
	code: string;
	name: string;
	description: string;
	material: string;
	weightGsm: number;
	uses: { slug: string; name: string; label: string; price: number; isAvailable: boolean }[];
}

/** Zeichnungen je Kategorie, bis es Produktfotos gibt. */
const garments: Partial<Record<string, { kind: GarmentKind; label: string }>> = {
	hosen: { kind: 'trousers', label: 'Hosen' },
	maentel: { kind: 'coat', label: 'Mäntel' },
	westen: { kind: 'waistcoat', label: 'Westen' }
};

/** Gezeichnete Muster je Stoff, bis es Stofffotos gibt. */
const fabrics: Partial<Record<string, FabricKind>> = {
	'flanell-grau': 'flannel',
	'fischgrat-anthrazit': 'herringbone',
	'loden-dunkelgruen': 'loden',
	'tweed-braun': 'tweed'
};

export const garmentFor = (categorySlug: string) => garments[categorySlug];
export const fabricFor = (code: string) => fabrics[code];
export const productPath = (slug: string, fabricCode?: string) =>
	`/kleidung/${slug}${fabricCode ? `?stoff=${fabricCode}` : ''}`;
