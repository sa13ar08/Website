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
