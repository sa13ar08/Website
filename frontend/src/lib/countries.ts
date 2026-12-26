/** Lieferländer. Die Liste muss zu DeliveryCountries.cs im Backend passen. */
export const COUNTRIES = [
	{ value: 'AT', label: 'Österreich' },
	{ value: 'DE', label: 'Deutschland' }
];

export const countryName = (code: string): string =>
	COUNTRIES.find((country) => country.value === code)?.label ?? code;
