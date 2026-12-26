<script lang="ts">
	import { enhance } from '$app/forms';
	import { page } from '$app/state';
	import type { LayoutProps } from './$types';

	let { children }: LayoutProps = $props();

	const links = [
		{ label: 'Übersicht', href: '/konto' },
		{ label: 'Profil', href: '/konto/profil' },
		{ label: 'Passwort', href: '/konto/passwort' },
		{ label: 'Adressen', href: '/konto/adressen' }
	];

	// Unterseiten wie /konto/adressen/neu gehören zu ihrem Menüpunkt, aber nie zur Übersicht.
	const isCurrent = (href: string) =>
		page.url.pathname === href ||
		(href !== '/konto' && page.url.pathname.startsWith(`${href}/`));
</script>

<div class="wrap">
	<div class="menu">
		<nav aria-label="Konto">
			<ul>
				{#each links as link (link.href)}
					<li>
						<a class="link" href={link.href} aria-current={isCurrent(link.href) ? 'page' : undefined}>
							{link.label}
						</a>
					</li>
				{/each}
			</ul>
		</nav>
		<form method="POST" action="/konto?/abmelden" {@attach enhance()}>
			<button class="action">Abmelden</button>
		</form>
	</div>

	<div class="content">
		{@render children()}
	</div>
</div>

<style lang="scss">
	@use '../../styles/breakpoints' as *;

	.wrap {
		display: grid;
		gap: var(--space-6) var(--space-8);
		padding-block: var(--space-5) var(--space-section);

		@media (min-width: $desktop) {
			grid-template-columns: 10rem minmax(0, 1fr);
		}
	}

	.menu {
		display: flex;
		flex-wrap: wrap;
		justify-content: space-between;
		gap: 0 var(--space-5);
		padding-bottom: var(--space-3);
		border-bottom: 1px solid var(--line);

		@media (min-width: $desktop) {
			flex-direction: column;
			justify-content: start;
			gap: var(--space-4);
			padding: 0;
			border: 0;
		}
	}

	ul {
		display: flex;
		flex-wrap: wrap;
		gap: 0 var(--space-5);

		@media (min-width: $desktop) {
			flex-direction: column;
		}
	}

	[aria-current] {
		font-weight: 600;
		text-decoration-color: currentColor;
	}

	.content {
		display: grid;
		align-content: start;
		gap: var(--space-6);
		min-width: 0;

		> :global(h1) {
			font-size: var(--heading-m);
			overflow-wrap: anywhere;
		}
	}
</style>
