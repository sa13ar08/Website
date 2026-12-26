<script lang="ts">
	import TapeMeasure from '#lib/components/TapeMeasure.svelte';
	import { CONTACT, LEGAL_PAGES, MAIN_LINKS, SITE_CLAIM, SITE_NAME } from '#lib/site.ts';
</script>

<footer>
	<TapeMeasure />
	<div class="wrap">
		<div class="brand">
			<p class="name">{SITE_NAME}</p>
			<p>{SITE_CLAIM}</p>
		</div>

		<nav aria-labelledby="footer-shop">
			<h2 id="footer-shop">Shop</h2>
			<ul>
				{#each MAIN_LINKS as link (link.href)}
					<li><a class="link" href={link.href}>{link.label}</a></li>
				{/each}
				<li><a class="link" href="/#stoffe">Stoffe</a></li>
				<li><a class="link" href="/#ablauf">Ablauf</a></li>
				<li><a class="link" href="/#aenderungen">Änderungen</a></li>
				<li><a class="link" href="/konto">Konto</a></li>
			</ul>
		</nav>

		<section aria-labelledby="footer-contact">
			<h2 id="footer-contact">Kontakt</h2>
			<address>
				{CONTACT.street}<br />
				{CONTACT.city}<br />
				<a href={CONTACT.phoneLink}>{CONTACT.phone}</a><br />
				<span class="email">{CONTACT.email}</span>
			</address>
		</section>

		<section aria-labelledby="footer-hours">
			<h2 id="footer-hours">Öffnungszeiten</h2>
			<dl class="tabular">
				{#each CONTACT.openingHours as entry (entry.days)}
					<div>
						<dt>{entry.days}</dt>
						<dd>{entry.hours}</dd>
					</div>
				{/each}
			</dl>
		</section>

		<nav aria-labelledby="footer-legal">
			<h2 id="footer-legal">Rechtliches</h2>
			<ul>
				{#each Object.entries(LEGAL_PAGES) as [path, title] (path)}
					<li><a class="link" href="/{path}">{title}</a></li>
				{/each}
			</ul>
		</nav>
	</div>
</footer>

<style lang="scss">
	@use '../../styles/breakpoints' as *;

	footer {
		background: var(--section);
		color: var(--on-green-soft);
	}

	.wrap {
		display: grid;
		grid-template-columns: repeat(auto-fit, minmax(min(100%, 8.5rem), 1fr));
		gap: var(--space-6);
		padding-block: var(--space-7) var(--space-8);

		@media (min-width: $desktop) {
			grid-template-columns: repeat(5, auto);
			justify-content: space-between;
		}
	}

	.brand {
		grid-column: 1 / -1;

		@media (min-width: $desktop) {
			grid-column: auto;
		}
	}

	.name {
		color: var(--on-green);
		font-size: var(--text-xl);
		font-weight: 500;
		line-height: 1.3;
	}

	h2 {
		font-family: var(--font-text);
		margin-bottom: var(--space-2);
		color: var(--on-green);
		font-size: var(--text-m);
		font-weight: 600;
		letter-spacing: 0;
	}

	// Gleicht die Höhe der Tippflächen aus, damit alle Spalten auf einer Linie beginnen.
	ul {
		margin-top: calc(-1 * var(--space-2));
	}

	address {
		font-style: normal;
	}

	// Lange Adressen dürfen umbrechen, statt die Spalte zu sprengen.
	.email {
		overflow-wrap: anywhere;
	}

	dl {
		margin: 0;

		div {
			margin-bottom: var(--space-2);
		}
	}

	dd {
		margin: 0;
	}
</style>
