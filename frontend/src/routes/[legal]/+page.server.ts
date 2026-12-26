import { error } from '@sveltejs/kit';
import { LEGAL_PAGES } from '#lib/site.ts';
import type { PageServerLoad } from './$types';

export const load: PageServerLoad = ({ params }) => {
	const title = Object.entries(LEGAL_PAGES).find(([path]) => path === params.legal)?.[1];
	if (!title) error(404, 'Seite nicht gefunden');
	return { title };
};
