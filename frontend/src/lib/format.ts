import type { FabricMaterial } from '#lib/api-types.ts';

const euro = new Intl.NumberFormat('de-DE', {
	style: 'currency',
	currency: 'EUR',
	// 240 € statt 240,00 €, aber 19,90 € bleibt 19,90 €.
	trailingZeroDisplay: 'stripIfInteger'
});

const list = new Intl.ListFormat('de-DE');

// Österreichische Schreibweise, z. B. "Jänner".
const weekday = new Intl.DateTimeFormat('de-AT', { weekday: 'short' });
const shortDate = new Intl.DateTimeFormat('de-AT', { day: 'numeric', month: 'short' });
const longDate = new Intl.DateTimeFormat('de-AT', { dateStyle: 'full' });

/** Alle Preise auf der Website sind ungefähr. Den genauen nennt das Geschäft beim Termin. */
export const formatPrice = (amount: number): string => `ca. ${euro.format(amount)}`;
export const formatList = (items: string[]): string => list.format(items);
export const formatWeight = (weightGsm: number): string => `${weightGsm} g/m²`;

/** Aus "10:30:00" wird "10:30". */
export const formatTime = (time: string): string => time.slice(0, 5);

/** Schreibt einen Tag wie "2026-12-29" für Menschen lesbar. */
export function formatDate(isoDate: string) {
	// Mittags, damit keine Zeitzone den Tag verschiebt.
	const date = new Date(`${isoDate}T12:00`);
	return {
		weekday: weekday.format(date),
		short: shortDate.format(date),
		long: longDate.format(date)
	};
}

export const formatMaterials = (materials: FabricMaterial[]): string =>
	materials.map((m) => `${m.percentage} % ${m.name}`).join(', ');
