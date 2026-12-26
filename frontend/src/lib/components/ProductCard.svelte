<script lang="ts">
	import type { ProductListItem } from '#lib/api-types.ts';
	import { garmentFor, productPath } from '#lib/catalog.ts';
	import GarmentDrawing from '#lib/components/GarmentDrawing.svelte';
	import Icon from '#lib/components/Icon.svelte';
	import { formatPrice } from '#lib/format.ts';

	let { product }: { product: ProductListItem } = $props();

	const garment = $derived(garmentFor(product.categorySlug));
</script>

<a href={productPath(product.slug)}>
	<div class="panel">
		{#if garment}<GarmentDrawing kind={garment.kind} />{/if}
	</div>
	<div class="text">
		<div class="title">
			<h3>{product.name}</h3>
			<span class="price tabular">ab {formatPrice(product.fromPrice)}</span>
		</div>
		<p>{product.shortDescription}</p>
		<span class="more">Stoff wählen <Icon name="right" /></span>
	</div>
</a>

<style lang="scss">
	a {
		container-type: inline-size;
		display: flex;
		flex-direction: column;
		height: 100%;
		overflow: hidden;
		border-radius: var(--radius-m);
		background: var(--surface);
		text-decoration: none;
		transition:
			box-shadow var(--motion),
			transform var(--motion);

		&:hover,
		&:focus-visible {
			box-shadow: var(--shadow-raised);
			transform: translateY(calc(-1 * var(--space-1)));
		}

		&:active {
			box-shadow: none;
			transform: none;
		}
	}

	.panel {
		aspect-ratio: 4 / 5;
		background: var(--paper-shade);
	}

	.text {
		display: flex;
		flex: 1;
		flex-direction: column;
		padding: var(--space-4);
	}

	// Der Preis steht bei allen Karten gleich: neben dem Namen, bei schmalen Karten darunter.
	.title {
		@container (min-width: 18.5rem) {
			display: flex;
			align-items: baseline;
			justify-content: space-between;
			gap: var(--space-4);
		}
	}

	.price {
		font-weight: 500;
	}

	p {
		margin-block: var(--space-1) var(--space-4);
		color: var(--ink-soft);
	}

	// Steht bei allen Karten auf gleicher Höhe, auch wenn ein Text länger ist.
	.more {
		display: flex;
		align-items: center;
		gap: var(--space-2);
		margin-top: auto;
		font-weight: 600;
	}
</style>
