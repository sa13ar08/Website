<script lang="ts">
	import type { ProductListItem } from '#lib/api-types.ts';
	import { garmentFor, productPath } from '#lib/catalog.ts';
	import Icon from '#lib/components/Icon.svelte';
	import Photo from '#lib/components/Photo.svelte';
	import { formatPrice } from '#lib/format.ts';

	let { product }: { product: ProductListItem } = $props();

	const garment = $derived(garmentFor(product.categorySlug));
</script>

<a href={productPath(product.slug)}>
	<!-- Derselbe Übergangsname steht auf der Produktseite: Das Foto wandert dorthin mit. -->
	<div class="photo" style:view-transition-name="product-{product.slug}">
		{#if garment}
			<Photo name={garment.photo} sizes="(min-width: 60rem) 40vw, 100vw" decorative />
		{/if}
	</div>
	<div class="text">
		<h3>{product.name}</h3>
		<p>{product.shortDescription}</p>
		<div class="row">
			<span class="price tabular">ab {formatPrice(product.fromPrice)}</span>
			<span class="more">Stoff wählen <Icon name="right" /></span>
		</div>
	</div>
</a>

<style lang="scss">
	@use '../../styles/breakpoints' as *;

	a {
		position: relative;
		display: grid;
		height: 100%;
		min-height: 28rem;
		overflow: hidden;
		background: var(--on-light);
		color: var(--on-green);
		text-decoration: none;

		&:focus-visible {
			outline: 3px solid var(--ink);
		}
	}

	.photo,
	.text {
		grid-area: 1 / 1;
	}

	.photo {
		min-height: 0;
		contain: size;

		:global(img) {
			transition: transform var(--motion-slow);
		}
	}

	// Der dunkle Verlauf hält die Schrift auf jedem Foto lesbar.
	.text {
		position: relative;
		align-self: end;
		padding: 6rem var(--space-5) var(--space-5);
		background: linear-gradient(transparent, rgb(0 0 0 / 0.45) 22%, rgb(0 0 0 / 0.82) 45%);
	}

	// Der Name wird beim Überfahren breiter, als würde er neu angepasst.
	h3 {
		font-family: var(--font-display);
		font-size: var(--heading-s);
		font-stretch: 80%;
		font-weight: 500;
		line-height: 1.1;
		white-space: nowrap;
		transition: font-stretch var(--motion-slow);
	}

	p {
		margin-top: var(--space-2);
		color: var(--on-green-soft);
	}

	.row {
		display: flex;
		flex-wrap: wrap;
		justify-content: space-between;
		gap: var(--space-1) var(--space-4);
		margin-top: var(--space-3);
		font-weight: 600;
	}

	.price {
		color: var(--tape-on-green);
	}

	.more {
		display: inline-flex;
		align-items: center;
		gap: var(--space-2);
	}

	a:is(:hover, :focus-visible) {
		h3 {
			font-stretch: 105%;
		}

		.photo :global(img) {
			transform: scale(1.04);
		}
	}

	@media (min-width: $desktop) {
		a {
			min-height: 36rem;
		}
	}
</style>
