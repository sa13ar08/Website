/** Texte und Fotos der Seite „Über uns“. Angaben in eckigen Klammern durch die echten ersetzen. */

export interface AboutPhoto {
	/** Dateiname in static/photos/ueber-uns, z. B. 'werkstatt.webp'. Bei null steht dort ein Platzhalter. */
	file: string | null;
	/** Was auf dem Foto zu sehen ist. Wird vorgelesen und steht auf dem Platzhalter. */
	alt: string;
	/** Stoff des Platzhalters. */
	fabric: 'copper' | 'wine' | 'petrol' | 'olive';
}

export const HERO_PHOTOS: { large: AboutPhoto; small: AboutPhoto } = {
	large: { file: null, alt: 'Haidar bei der Arbeit', fabric: 'copper' },
	small: { file: null, alt: 'Hände beim Nähen', fabric: 'petrol' }
};

/** Stationen entlang des Fadens. Lassen sich ergänzen oder löschen. */
export const STORY: { title: string; text: string; photo: AboutPhoto }[] = [
	{
		title: 'Wie alles begann',
		text: '[Wann und wo haben Sie das Schneidern gelernt? Wer hat es Ihnen beigebracht?]',
		photo: { file: null, alt: 'Foto aus der Anfangszeit', fabric: 'wine' }
	},
	{
		title: 'Das eigene Geschäft',
		text: '[Seit wann gibt es das Geschäft in Ried im Innkreis? Wie kam es dazu?]',
		photo: { file: null, alt: 'Das Geschäft von außen', fabric: 'olive' }
	},
	{
		title: 'So arbeiten wir heute',
		text: '[Was machen Sie am häufigsten? Was ist Ihnen bei jedem Stück wichtig?]',
		photo: { file: null, alt: 'Blick in die Werkstatt', fabric: 'copper' }
	}
];

/** Etiketten mit kurzen Zahlen und Fakten. */
export const FACTS = [
	{ value: '[Jahr]', label: 'Eröffnung' },
	{ value: '[Anzahl]', label: 'Jahre Erfahrung' },
	{ value: '[Sprachen]', label: 'sprechen wir' }
];

export const TEAM: { name: string; role: string; photo: AboutPhoto }[] = [
	{ name: 'Haidar', role: '[Aufgabe]', photo: { file: null, alt: 'Porträt', fabric: 'petrol' } },
	{ name: '[Name]', role: '[Aufgabe]', photo: { file: null, alt: 'Porträt', fabric: 'wine' } },
	{ name: '[Name]', role: '[Aufgabe]', photo: { file: null, alt: 'Porträt', fabric: 'olive' } }
];
