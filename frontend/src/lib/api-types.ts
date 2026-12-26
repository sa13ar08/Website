// Antworten der API. Die Namen entsprechen den DTOs in backend/src/Shop.Application.

export interface AuthResponse {
	accessToken: string;
	accessTokenExpiresAt: string;
	refreshToken: string;
	refreshTokenExpiresAt: string;
}

export interface Profile {
	email: string;
	firstName: string;
	lastName: string;
	phone: string | null;
	roles: string[];
}

export interface PagedResult<T> {
	items: T[];
	page: number;
	pageSize: number;
	totalCount: number;
}

export interface ProductListItem {
	slug: string;
	name: string;
	shortDescription: string;
	categorySlug: string;
	fromPrice: number;
}

export interface ProductDetail {
	slug: string;
	name: string;
	shortDescription: string;
	description: string;
	categorySlug: string;
	categoryName: string;
	garmentType: string;
	basePrice: number;
	fromPrice: number;
}

export interface FabricMaterial {
	name: string;
	percentage: number;
}

export interface ProductFabric {
	code: string;
	name: string;
	description: string;
	color: string;
	pattern: string;
	weightGsm: number;
	materials: FabricMaterial[];
	surcharge: number;
	price: number;
	isDefault: boolean;
	isAvailable: boolean;
}

/** Eingaben beim Anlegen und Ändern einer Adresse. */
export interface SaveAddress {
	firstName: string;
	lastName: string;
	company: string | null;
	street: string;
	addressLine2: string | null;
	postalCode: string;
	city: string;
	countryCode: string;
	isDefault: boolean;
}

export interface Address extends SaveAddress {
	id: number;
}

/** Tag im Format 2026-12-29 mit freien Uhrzeiten im Format 10:30:00, Ortszeit des Geschäfts. */
export interface AppointmentDay {
	date: string;
	times: string[];
}

export interface Appointment {
	date: string;
	time: string;
	topic: string;
}
