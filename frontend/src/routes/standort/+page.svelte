<script lang="ts">
	import GoogleMap from '#lib/components/GoogleMap.svelte';
	import ShopDetails from '#lib/components/ShopDetails.svelte';
	import { DIRECTIONS, MAPS_QUERY, SITE_NAME } from '#lib/site.ts';
</script>

<svelte:head>
	<title>Standort | {SITE_NAME}</title>
	<meta name="description" content="Adresse, Öffnungszeiten und Anfahrt zu {SITE_NAME}." />
</svelte:head>

<div class="wrap">
	<h1>So finden Sie uns</h1>

	<div class="columns">
		<div class="info">
			<ShopDetails />
			<dl class="directions">
				{#each DIRECTIONS as item (item.title)}
					<dt>{item.title}</dt>
					<dd>{item.text}</dd>
				{/each}
			</dl>
			<a class="button" href="/termin">Termin vereinbaren</a>
		</div>
		<div><GoogleMap query={MAPS_QUERY} /></div>
	</div>
</div>

<style lang="scss">
	@use '../../styles/breakpoints' as *;

	.wrap {
		padding-block: var(--space-6) var(--space-section);
	}

	.columns {
		display: grid;
		gap: var(--space-7) var(--space-8);
		margin-top: var(--space-6);

		@media (min-width: $desktop) {
			grid-template-columns: 1fr 1.7fr;
		}
	}

	.info {
		display: grid;
		justify-items: start;
		gap: var(--space-6);
		align-content: start;

		> :global(:first-child) {
			width: 100%;
		}
	}

	.directions {
		margin: 0;
	}

	dt {
		font-weight: 600;
	}

	dd {
		margin: 0 0 var(--space-4);
		color: var(--ink-soft);
	}
</style>
