declare global {
	namespace App {
		interface Locals {
			/** Kurzlebiges Zugriffstoken für die API oder null, wenn niemand angemeldet ist. */
			accessToken: string | null;
		}
	}
}

export {};
