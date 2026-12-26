<script lang="ts">
	import { page } from '$app/state';
	import { garmentFor, productPath } from '#lib/catalog.ts';
	import FabricFacts from '#lib/components/FabricFacts.svelte';
	import FabricSample from '#lib/components/FabricSample.svelte';
	import Icon from '#lib/components/Icon.svelte';
	import Photo from '#lib/components/Photo.svelte';
	import { formatMaterials, formatPrice } from '#lib/format.ts';
	import { SITE_NAME } from '#lib/site.ts';
	import type { PageProps } from './$types';

	let { data }: PageProps = $props();

	const garment = $derived(garmentFor(data.product.categorySlug));

	// Der gewählte Stoff steht in der Adresse. So lässt er sich verlinken, auch ohne JavaScript.
	const selected = $derived(
		data.fabrics.find((fabric) => fabric.code === page.url.searchParams.get('stoff')) ??
			data.fabrics.find((fabric) => fabric.isDefault) ??
			data.fabrics[0]
	);
</script>

<svelte:head>
	<title>{data.product.name} | {SITE_NAME}</title>
	<meta name="description" content={data.product.description} />
</svelte:head>

<div class="wrap">
	<a class="link" href="/#kleidung"><Icon name="left" /> Alle Kleidungsstücke</a>

	<div class="columns">
		{#if garment}
			<figure>
				<div class="photo" style:view-transition-name="product-{data.product.slug}">
					<Photo name={garment.photo} sizes="(min-width: 60rem) 50vw, 100vw" eager />
				</div>
				<figcaption>Beispielfoto. Ihr Stück entsteht im gewählten Stoff.</figcaption>
			</figure>
		{/if}

		<div class="details">
			<h1>{data.product.name}</h1>
			<p class="description">{data.product.description}</p>

			{#if selected}
				<div aria-live="polite">
					<p class="price tabular">{formatPrice(selected.price)}</p>
					<p class="hint">Mit {selected.name}. Den genauen Preis nennen wir Ihnen beim Termin.</p>
				</div>

				<nav aria-labelledby="fabric-choice">
					<h2 id="fabric-choice">Stoff wählen</h2>
					<ul>
						{#each data.fabrics as fabric (fabric.code)}
							<li>
								<a
									href={productPath(data.product.slug, fabric.code)}
									aria-current={fabric.code === selected.code ? 'true' : undefined}
									data-sveltekit-reset="false"
									data-sveltekit-replacestate
								>
									<span class="swatch"><FabricSample code={fabric.code} sizes="10rem" /></span>
									{fabric.name}
								</a>
							</li>
						{/each}
					</ul>
				</nav>

				<div class="fabric">
					<p class="description">{selected.description}</p>
					<FabricFacts
						material={formatMaterials(selected.materials)}
						weightGsm={selected.weightGsm}
					/>
				</div>
				{#if !selected.isAvailable}
					<p>Dieser Stoff ist zurzeit nicht verfügbar.</p>
				{/if}
			{/if}

			<div class="notice">
				<p>
					Schnitt, Details und Maße legen Sie hier in Kürze selbst fest. Bis dahin machen wir das
					gern persönlich mit Ihnen.
				</p>
				<a class="button" href="/termin">Termin vereinbaren</a>
			</div>
		</div>
	</div>
</div>

<style lang="scss">
	@use '../../../styles/breakpoints' as *;

	.wrap {
		padding-bottom: var(--space-section);
	}

	.columns {
		display: grid;
		gap: var(--space-6) var(--space-8);
		margin-top: var(--space-3);

		@media (min-width: $desktop) {
			grid-template-columns: 1.1fr 1fr;
			align-items: start;
		}
	}

	figure {
		margin: 0;
	}

	.photo {
		aspect-ratio: 4 / 5;
		background: var(--paper-shade);
	}

	figcaption {
		margin-top: var(--space-2);
		color: var(--ink-soft);
		font-size: var(--text-s);
	}

	// Großer Bildschirm: Das Foto bleibt beim Scrollen im Blick.
	@media (min-width: $desktop) {
		figure {
			position: sticky;
			top: var(--space-5);
		}

		.photo {
			aspect-ratio: auto;
			height: min(80vh, 48rem);
		}
	}

	.details {
		display: grid;
		gap: var(--space-5);
		max-width: var(--column-list);
	}

	.description {
		color: var(--ink-soft);
	}

	.price {
		font-size: var(--heading-m);
		line-height: var(--leading-heading);
	}

	.hint {
		color: var(--ink-soft);
	}

	h2 {
		font-family: var(--font-text);
		margin-bottom: var(--space-3);
		font-size: var(--text-m);
		font-weight: 600;
		letter-spacing: 0;
	}

	ul {
		display: grid;
		grid-template-columns: repeat(auto-fill, minmax(7rem, 1fr));
		gap: var(--space-4);
	}

	li a {
		display: block;
		font-size: var(--text-s);
		line-height: 1.3;
		text-decoration: none;

		&:hover .swatch {
			outline-color: var(--ink-soft);
		}

		&[aria-current] {
			font-weight: 600;

			.swatch {
				outline-color: var(--ink);
			}
		}
	}

	.fabric {
		display: grid;
		gap: var(--space-3);
	}

	.swatch {
		display: block;
		aspect-ratio: 1;
		margin-bottom: var(--space-2);
		outline: 2px solid transparent;
		outline-offset: 2px;
		transition: outline-color var(--motion);
	}

	.notice {
		display: grid;
		justify-items: start;
		gap: var(--space-4);
		padding: var(--space-4);
		border: 1px solid var(--line);
		border-radius: var(--radius-s);
	}
</style>
