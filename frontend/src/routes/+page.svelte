<script lang="ts">
	import AlterationList from '#lib/components/AlterationList.svelte';
	import FabricGallery from '#lib/components/FabricGallery.svelte';
	import HomeHero from '#lib/components/HomeHero.svelte';
	import ProcessSteps from '#lib/components/ProcessSteps.svelte';
	import ProductCard from '#lib/components/ProductCard.svelte';
	import QuestionList from '#lib/components/QuestionList.svelte';
	import ShopVisit from '#lib/components/ShopVisit.svelte';
	import Zipper from '#lib/components/Zipper.svelte';
	import { CARE_TIPS, FITTING_TIPS, MADE_TO_MEASURE } from '#lib/home.ts';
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
<Zipper {...MADE_TO_MEASURE} above="var(--section)" />

<section id="kleidung" class="section" aria-labelledby="products-title">
	<div class="wrap"><h2 id="products-title">Was dürfen wir für Sie schneidern?</h2></div>
	{#if data.catalog}
		<ul class="products">
			{#each data.catalog.products as product (product.slug)}
				<li><ProductCard {product} /></li>
			{/each}
		</ul>
	{:else}
		<p class="wrap below">Unsere Kleidung lässt sich gerade nicht laden. Bitte versuchen Sie es gleich noch einmal.</p>
	{/if}
</section>

<section id="stoffe" class="wrap section" aria-labelledby="fabrics-title">
	<div class="heading">
		<h2 id="fabrics-title">Unsere Stoffe aus der Nähe</h2>
		<p>Der Stoff bestimmt, wie ein Stück fällt, wie warm es ist und wie es altert.</p>
	</div>
	{#if data.catalog}
		<div class="below"><FabricGallery fabrics={data.catalog.fabrics} /></div>
	{:else}
		<p class="below">Unsere Stoffe lassen sich gerade nicht laden.</p>
	{/if}
</section>

<div class="gap"><Zipper {...CARE_TIPS} below="var(--section)" /></div>

<section id="ablauf" class="process glow" aria-labelledby="process-title">
	<div class="wrap">
		<h2 id="process-title">Vom Muster zum Maßstück</h2>
		<div class="below"><ProcessSteps /></div>
	</div>
</section>
<Zipper {...FITTING_TIPS} above="var(--section)" />

<section id="aenderungen" class="wrap section" aria-labelledby="alterations-title">
	<AlterationList />
</section>

<section class="wrap section" aria-labelledby="questions-title">
	<QuestionList />
</section>

<section class="section" aria-labelledby="visit-title">
	<ShopVisit />
</section>

<style lang="scss">
	@use '../styles/breakpoints' as *;

	.products {
		display: grid;
		gap: var(--space-1);
		margin-top: var(--space-6);

		// Drei Bahnen über die ganze Breite. Die gewählte macht sich breiter.
		@media (min-width: $desktop) {
			display: flex;

			li {
				flex: 1 1 0;
				min-width: 0;
				transition: flex-grow var(--motion-slow);

				&:is(:hover, :focus-within) {
					flex-grow: 1.5;
				}
			}
		}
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

	.gap {
		margin-top: var(--space-section);
	}

	.process {
		padding-block: var(--space-8) var(--space-7);
	}
</style>
