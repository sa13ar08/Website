<script lang="ts">
	import FabricGallery from '#lib/components/FabricGallery.svelte';
	import HomeHero from '#lib/components/HomeHero.svelte';
	import ProcessSteps from '#lib/components/ProcessSteps.svelte';
	import ProductCard from '#lib/components/ProductCard.svelte';
	import { SITE_CLAIM, SITE_NAME } from '#lib/site.ts';
	import type { PageProps } from './$types';

	let { data }: PageProps = $props();
</script>

<svelte:head>
	<title>{SITE_NAME} | {SITE_CLAIM}</title>
	<meta
		name="description"
		content="{SITE_CLAIM}. Stoff, Schnitt und Details wählen Sie selbst."
	/>
</svelte:head>

<HomeHero />

<section id="kleidung" class="wrap section" aria-labelledby="products-title">
	<h2 id="products-title">Was dürfen wir für Sie schneidern?</h2>
	{#if data.catalog}
		<ul class="products">
			{#each data.catalog.products as product (product.slug)}
				<li><ProductCard {product} /></li>
			{/each}
		</ul>
	{:else}
		<p class="below">Unsere Kleidung lässt sich gerade nicht laden. Bitte versuchen Sie es gleich noch einmal.</p>
	{/if}
</section>

<section id="stoffe" class="wrap section" aria-labelledby="fabrics-title">
	<div class="heading">
		<h2 id="fabrics-title">Unsere Stoffe</h2>
		<p>Der Stoff bestimmt, wie ein Stück fällt, wie warm es ist und wie es altert.</p>
	</div>
	{#if data.catalog}
		<div class="below"><FabricGallery fabrics={data.catalog.fabrics} /></div>
	{:else}
		<p class="below">Unsere Stoffe lassen sich gerade nicht laden.</p>
	{/if}
</section>

<section id="ablauf" class="wrap section last" aria-labelledby="process-title">
	<ProcessSteps signedIn={data.signedIn} />
</section>

<style lang="scss">
	.products {
		display: grid;
		grid-template-columns: repeat(auto-fit, minmax(min(100%, 13rem), 1fr));
		gap: var(--space-5);
		margin-top: var(--space-6);
	}

	.heading {
		display: flex;
		flex-wrap: wrap;
		align-items: flex-end;
		justify-content: space-between;
		gap: var(--space-4) var(--space-8);

		p {
			max-width: var(--column-text);
		}
	}

	p {
		color: var(--ink-soft);
	}

	.below {
		margin-top: var(--space-6);
	}

	.last {
		padding-bottom: var(--space-section);
	}
</style>
