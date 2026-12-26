import type { GarmentKind } from '#lib/components/GarmentShape.svelte';

/** Arbeiten der Seite „Änderungen“. Zeilen lassen sich ergänzen oder löschen. */
export interface Work {
	name: string;
	/** Stelle in der Zeichnung, an der gearbeitet wird: Linien im Koordinatensystem der Zeichnung. */
	mark: string;
}

export interface WorkGroup {
	name: string;
	drawing: GarmentKind;
	/** Sichtbarer Ausschnitt der Zeichnung: links, oben, Breite, Höhe. */
	viewBox: string;
	works: Work[];
}

export const WORK_GROUPS: WorkGroup[] = [
	{
		name: 'Hosen',
		drawing: 'trousers',
		viewBox: '80 20 240 590',
		works: [
			{ name: 'Hose kürzen', mark: 'M112 578H190M210 578H288' },
			{ name: 'Hose länger machen', mark: 'M150 540V586M250 540V586' },
			{ name: 'Bund enger oder weiter machen', mark: 'M120 53H280' },
			{ name: 'Beine schmäler machen', mark: 'M103 330C106 420 110 500 114 570M297 330C294 420 290 500 286 570' },
			{ name: 'Reißverschluss tauschen', mark: 'M207 72V182' },
			{ name: 'Taschen ausbessern', mark: 'M134 66L109 146M266 66L291 146' },
			{ name: 'Durchgescheuerten Schritt flicken', mark: 'M184 250L200 204L216 250' }
		]
	},
	{
		name: 'Mäntel',
		drawing: 'coat',
		viewBox: '80 50 440 680',
		works: [
			{ name: 'Mantel kürzen', mark: 'M156 684C204 696 252 698 300 698C348 698 396 696 444 684' },
			{ name: 'Ärmel kürzen', mark: 'M96 456C112 463 130 465 146 461M504 456C488 463 470 465 454 461' },
			{ name: 'Taille enger machen', mark: 'M192 340H280M320 340H408' },
			{ name: 'Schultern anpassen', mark: 'M252 84L174 118M348 84L426 118' },
			{ name: 'Futter ersetzen', mark: 'M200 260C206 400 188 560 176 676M400 260C394 400 412 560 424 676' },
			{ name: 'Knöpfe versetzen', mark: 'M300 344V536' },
			{ name: 'Taschen ausbessern', mark: 'M196 464L262 458M404 464L338 458' }
		]
	},
	{
		name: 'Westen',
		drawing: 'waistcoat',
		viewBox: '70 16 260 384',
		works: [
			{ name: 'Weste enger oder weiter machen', mark: 'M92 210C96 250 97 290 95 330M308 210C304 250 303 290 305 330' },
			{ name: 'Knöpfe versetzen', mark: 'M202 186V342' },
			{ name: 'Futter ersetzen', mark: 'M130 200C134 250 134 290 128 340M270 200C266 250 266 290 272 340' }
		]
	},
	{
		name: 'Blusen und Hemden',
		drawing: 'shirt',
		viewBox: '36 44 328 372',
		works: [
			{ name: 'Ärmel kürzen', mark: 'M54 318L92 323M346 318L308 323' },
			{ name: 'Seiten enger machen', mark: 'M124 210C126 270 124 330 121 384M276 210C274 270 276 330 279 384' },
			{ name: 'Länge kürzen', mark: 'M122 386C172 395 228 395 278 386' },
			{ name: 'Kragen ersetzen', mark: 'M160 66L152 84L178 114L198 96M240 66L248 84L222 114L202 96' },
			{ name: 'Manschetten erneuern', mark: 'M58 300L94 305M342 300L306 305' }
		]
	},
	{
		name: 'Knöpfe und kleine Reparaturen',
		drawing: 'button',
		viewBox: '50 50 300 300',
		works: [
			{ name: 'Knopf annähen auf dünnem Stoff', mark: 'M172 172L228 228' },
			{ name: 'Knopf annähen auf dickem Stoff', mark: 'M172 172L228 228M228 172L172 228' },
			{ name: 'Knopf auf Leder annähen', mark: 'M172 172H228M172 228H228' },
			{ name: 'Doppelknopf annähen', mark: 'M172 172V228M228 172V228' },
			{ name: 'Knopfloch nähen, mit der Maschine', mark: 'M126 294H274' },
			{ name: 'Knopfloch nähen, mit der Hand', mark: 'M126 106H274' },
			{ name: 'Löcher flicken, einfach', mark: 'M92 176V224' },
			{ name: 'Löcher flicken, unsichtbar', mark: 'M308 176V224' }
		]
	}
];

/** Ungefähre Mindestpreise der häufigsten Arbeiten, in Euro. */
export const FROM_PRICES = [
	{ name: 'Hose kürzen', price: 35 },
	{ name: 'Mantel ohne Schlitz kürzen', price: 92 },
	{ name: 'Futter im Mantel ersetzen', price: 280 }
];

export const PRICE_FACTORS = [
	{ name: 'Zeit', text: 'Handarbeit dauert länger als eine Naht mit der Maschine.' },
	{ name: 'Stoff', text: 'Leder, Futter und feine Gewebe brauchen mehr Sorgfalt.' },
	{ name: 'Zustand', text: 'Frühere Änderungen und dünne Stellen machen mehr Arbeit.' }
];

/** Text für das Terminformular, z. B. „Hosen: Hose kürzen“. */
export const workLabel = (group: WorkGroup, work: Work): string => `${group.name}: ${work.name}`;

export const bookingLink = (label: string): string => `/termin?arbeit=${encodeURIComponent(label)}`;

/** Nimmt nur Arbeiten aus der Liste an, damit fremde Links nichts ins Formular schreiben. */
export const findWork = (label: string | null): string | undefined =>
	WORK_GROUPS.flatMap((group) => group.works.map((work) => workLabel(group, work))).find(
		(known) => known === label
	);
