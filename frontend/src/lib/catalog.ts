import type photos from '#lib/photos.json';

export type PhotoName = keyof typeof photos;

/** Ein Stoff mit allen Kleidungsstücken, für die es ihn gibt. */
export interface FabricOverview {
	code: string;
	name: string;
	description: string;
	material: string;
	weightGsm: number;
	uses: { slug: string; name: string; label: string; price: number; isAvailable: boolean }[];
}

/** Beispielfoto und Mehrzahl je Kategorie. */
const garments: Partial<Record<string, { photo: PhotoName; label: string }>> = {
	hosen: { photo: 'trousers', label: 'Hosen' },
	maentel: { photo: 'coat', label: 'Mäntel' },
	westen: { photo: 'waistcoat', label: 'Westen' }
};

/** Beispielfoto je Stoff. */
const fabrics: Partial<Record<string, PhotoName>> = {
	'flanell-grau': 'flannel',
	'fischgrat-anthrazit': 'herringbone',
	'loden-dunkelgruen': 'loden',
	'tweed-braun': 'tweed'
};

export const garmentFor = (categorySlug: string) => garments[categorySlug];
export const fabricPhoto = (code: string) => fabrics[code];
export const productPath = (slug: string, fabricCode?: string) =>
	`/kleidung/${slug}${fabricCode ? `?stoff=${fabricCode}` : ''}`;
