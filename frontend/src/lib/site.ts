export const SITE_NAME = "Haidar's Änderungsschneiderei";
export const SITE_CLAIM = 'Hosen, Mäntel und Westen nach Maß';

/** Hauptaktion des Shops, überall mit demselben Text und Ziel. */
export const START = { label: 'Maßanfertigung starten', href: '/#kleidung' };

export const MAIN_LINKS = [
	{ label: 'Kleidung', href: '/#kleidung' },
	{ label: 'Stoffe', href: '/#stoffe' },
	{ label: 'Ablauf', href: '/#ablauf' },
	{ label: 'Termin', href: '/termin' }
];

/** Angaben in eckigen Klammern vor dem Livegang durch die echten Daten ersetzen. */
export const CONTACT = {
	street: '[Straße und Hausnummer]',
	city: '[PLZ und Ort]',
	phone: '[Telefonnummer]',
	email: '[E-Mail-Adresse]',
	openingHours: [
		{ days: 'Montag bis Freitag', hours: '[Uhrzeit]' },
		{ days: 'Samstag', hours: '[Uhrzeit]' }
	]
};

/** Rechtliche Seiten. Der Schlüssel ist die Adresse, z. B. /impressum. */
export const LEGAL_PAGES = {
	impressum: 'Impressum',
	datenschutz: 'Datenschutz',
	agb: 'AGB'
} as const;
