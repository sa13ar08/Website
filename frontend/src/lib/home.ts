/** Texte der Startseite. Angaben in eckigen Klammern vor dem Livegang durch die echten ersetzen. */

/** Preisliste für Änderungen. Zeilen lassen sich ergänzen oder löschen. */
export const ALTERATIONS = [
	{ name: 'Hose kürzen', price: '[Preis]' },
	{ name: 'Bund enger oder weiter machen', price: '[Preis]' },
	{ name: 'Reißverschluss tauschen', price: '[Preis]' },
	{ name: 'Ärmel kürzen', price: '[Preis]' },
	{ name: 'Mantel oder Weste taillieren', price: '[Preis]' },
	{ name: 'Futter erneuern', price: '[Preis]' }
];

/** Vorstellung des Geschäfts, zwei bis vier Sätze. */
export const ABOUT =
	'[Kurze Vorstellung: Wer arbeitet hier, seit wann gibt es das Geschäft, was ist Ihnen beim Schneidern wichtig?]';

/** Inhalt der drei Reißverschlüsse: Überschrift, drei kurze Hinweise und bei Bedarf ein Link. */
export const MADE_TO_MEASURE = {
	title: 'Was steckt in einem Maßstück?',
	tips: [
		{ name: 'Ihr eigener Schnitt', text: 'Zugeschnitten wird nach Ihren Maßen, nicht nach einer Konfektionsgröße.' },
		{ name: 'Ihre Details', text: 'Taschen, Bund, Revers und Knöpfe wählen Sie selbst.' },
		{ name: 'Echte Wolle', text: 'Unsere Stoffe sind aus reiner Schurwolle, von 280 bis 420 Gramm.' }
	]
};

export const CARE_TIPS = {
	title: 'So bleibt Wolle lange schön',
	tips: [
		{ name: 'Lüften statt waschen', text: 'Eine Nacht an der frischen Luft reicht meistens.' },
		{ name: 'Ausbürsten', text: 'Eine weiche Kleiderbürste holt Staub aus dem Stoff.' },
		{ name: 'Ruhen lassen', text: 'Nach dem Tragen einen Tag auf einem breiten Bügel hängen lassen.' }
	]
};

export const FITTING_TIPS = {
	title: 'Gut vorbereitet zur Anprobe',
	tips: [
		{ name: 'Schuhe mitbringen', text: 'Am besten das Paar, das Sie später dazu tragen. Davon hängt die Länge ab.' },
		{ name: 'Dünn anziehen', text: 'Dicke Pullover verfälschen die Maße.' },
		{ name: 'Taschen leeren', text: 'Schlüssel und Telefon ziehen den Stoff nach unten.' }
	],
	link: { label: 'Termin vereinbaren', href: '/termin' }
};

export const QUESTIONS = [
	{
		question: 'Wie lange dauert eine Maßanfertigung?',
		answer: '[Anzahl] Wochen ab der Maßaufnahme. Den genauen Termin nennen wir Ihnen im Geschäft.'
	},
	{
		question: 'Muss ich mich selbst messen?',
		answer: 'Nein. Vereinbaren Sie einen Termin, dann messen wir Sie im Geschäft.'
	},
	{
		question: 'Was passiert, wenn etwas nicht passt?',
		answer: '[Regelung für Nachbesserungen, z. B. wie lange sie kostenlos sind.]'
	},
	{
		question: 'Kann ich eigenen Stoff mitbringen?',
		answer: '[Ja oder nein, und worauf dabei zu achten ist.]'
	},
	{
		question: 'Kann ich online bestellen und bezahlen?',
		answer:
			'Nein. Sie gestalten Ihr Stück hier und sehen einen ungefähren Preis. Den genauen Preis nennen wir Ihnen beim Termin, bezahlt wird im Geschäft. [Bar oder mit Karte?]'
	}
];
