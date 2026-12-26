export const SITE_NAME = "Haidar's Änderungsschneiderei";
export const SITE_CLAIM = 'Hosen, Mäntel und Westen nach Maß';

/** Hauptaktion des Shops, überall mit demselben Text und Ziel. */
export const START = { label: 'Maßanfertigung starten', href: '/#kleidung' };

export const MAIN_LINKS = [
	{ label: 'Änderungen', href: '/aenderungen' },
	{ label: 'Termin', href: '/termin' },
	{ label: 'Über uns', href: '/ueber-uns' },
	{ label: 'Standort', href: '/standort' }
];

/** Angaben in eckigen Klammern vor dem Livegang durch die echten Daten ersetzen. */
export const CONTACT = {
	street: 'Lubergasse 5',
	city: '4910 Ried im Innkreis',
	phone: '0677 615414',
	/** Dieselbe Nummer mit Ländervorwahl, damit sie sich am Handy antippen lässt. */
	phoneLink: 'tel:+43677615414',
	email: '[E-Mail-Adresse]',
	/** Nur die Anzeige. Buchbare Zeiten stehen in backend/src/Shop.Api/appsettings.json. */
	openingHours: [
		{ days: 'Montag bis Freitag', hours: '17:30 bis 19:00 Uhr' },
		{ days: 'Samstag und Sonntag', hours: '10:00 bis 14:30 Uhr' }
	]
};

/** Suchtext für Google Maps. */
export const MAPS_QUERY = `${CONTACT.street}, ${CONTACT.city}, Österreich`;

/** Anfahrt auf der Seite „Standort“. */
export const DIRECTIONS = [
	{ title: 'Mit Bus und Bahn', text: '[Linie und Haltestelle]' },
	{ title: 'Mit dem Auto', text: '[Parkmöglichkeiten]' }
];

/** Rechtliche Seiten. Der Schlüssel ist die Adresse, z. B. /impressum. */
export const LEGAL_PAGES = {
	impressum: 'Impressum',
	datenschutz: 'Datenschutz',
	agb: 'AGB'
} as const;
