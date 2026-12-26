const euro = new Intl.NumberFormat('de-DE', {
	style: 'currency',
	currency: 'EUR',
	// 240 € statt 240,00 €, aber 19,90 € bleibt 19,90 €.
	trailingZeroDisplay: 'stripIfInteger'
});

export const formatPrice = (amount: number): string => euro.format(amount);
