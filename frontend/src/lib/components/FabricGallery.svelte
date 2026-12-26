<script lang="ts">
	import { tick } from 'svelte';
	import { fabricPhoto, productPath, type FabricOverview } from '#lib/catalog.ts';
	import FabricFacts from '#lib/components/FabricFacts.svelte';
	import FabricSample from '#lib/components/FabricSample.svelte';
	import Photo from '#lib/components/Photo.svelte';
	import Icon from '#lib/components/Icon.svelte';
	import { formatList, formatPrice } from '#lib/format.ts';

	let { fabrics }: { fabrics: FabricOverview[] } = $props();

	let dialog: HTMLDialogElement;
	let selected = $state<FabricOverview>();

	const photo = $derived(selected && fabricPhoto(selected.code));
	const useOf = (fabric: FabricOverview) => formatList(fabric.uses.map((use) => use.label));

	async function open(fabric: FabricOverview) {
		selected = fabric;
		// Erst den Inhalt zeichnen: showModal setzt den Fokus auf den ersten Knopf im Fenster.
		await tick();
		dialog.showModal();
	}
</script>

<ul class="grid">
	{#each fabrics as fabric (fabric.code)}
		<li>
			<button type="button" aria-haspopup="dialog" onclick={() => open(fabric)}>
				<span class="swatch"><FabricSample code={fabric.code} sizes="(min-width: 60rem) 20vw, (min-width: 40rem) 45vw, 90vw" /></span>
				<span class="name">{fabric.name}<Icon name="right" /></span>
			</button>
			<FabricFacts material={fabric.material} weightGsm={fabric.weightGsm} use={useOf(fabric)} />
		</li>
	{/each}
</ul>

<dialog bind:this={dialog} closedby="any" aria-labelledby="fabric-title">
	{#if selected}
		<div class="preview">
			{#if photo}<Photo name={photo} sizes="28rem" />{/if}
			<button class="close" type="button" onclick={() => dialog.close()}>
				<Icon name="close" /> Schließen
			</button>
		</div>
		<div class="content">
			<h3 id="fabric-title">{selected.name}</h3>
			<p>{selected.description}</p>
			<FabricFacts
				material={selected.material}
				weightGsm={selected.weightGsm}
				use={useOf(selected)}
			/>

			<h4>In diesem Stoff gestalten</h4>
			<ul>
				{#each selected.uses as use (use.slug)}
					<li>
						{#if use.isAvailable}
							<a class="option" href={productPath(use.slug, selected.code)}>
								{use.name}
								<span class="tabular">{formatPrice(use.price)}</span>
							</a>
						{:else}
							<span class="option">{use.name} <span>Zurzeit nicht verfügbar</span></span>
						{/if}
					</li>
				{/each}
			</ul>
		</div>
	{/if}
</dialog>

<style lang="scss">
	@use '../../styles/breakpoints' as *;

	.grid {
		display: grid;
		gap: var(--space-6) var(--space-5);

		@media (min-width: $tablet) {
			grid-template-columns: repeat(2, 1fr);
		}

		@media (min-width: $desktop) {
			grid-template-columns: repeat(4, 1fr);
		}
	}

	// Zwei gemeinsame Zeilen je Reihe: Die Stoffdaten beginnen überall auf gleicher Höhe.
	.grid > li {
		display: grid;
		grid-row: span 2;
		grid-template-rows: subgrid;
		row-gap: 0;
	}

	.grid button {
		display: block;
		align-self: start;
		width: 100%;
		padding: 0;
		border: 0;
		border-radius: var(--radius-m);
		background: none;
		text-align: left;
		cursor: pointer;

		// Das Muster wird leicht angehoben, wie zwischen zwei Fingern.
		&:hover .swatch,
		&:focus-visible .swatch {
			filter: drop-shadow(var(--shadow-raised));
			transform: rotate(-3deg) scale(1.03);
		}

		&:active .swatch {
			filter: none;
			transform: none;
		}
	}

	.swatch {
		display: block;
		aspect-ratio: 4 / 3;
		transition:
			filter var(--motion),
			transform var(--motion-slow);

		@media (min-width: $tablet) {
			aspect-ratio: 1;
		}
	}

	.name {
		display: flex;
		align-items: center;
		justify-content: space-between;
		gap: var(--space-2);
		min-height: var(--touch);
		margin-top: var(--space-2);
		font-size: var(--text-l);
		font-weight: 500;
	}

	// Seitenleiste am rechten Rand, auf dem Smartphone über die ganze Breite.
	dialog {
		width: min(100%, var(--drawer));
		max-width: none;
		height: 100dvh;
		max-height: none;
		margin: 0 0 0 auto;
		padding: 0;
		overscroll-behavior: contain;
		border: 0;
		background: var(--paper);
		color: var(--ink);

		&::backdrop {
			background: rgb(22 33 28 / 0.55);
		}

		&[open] {
			animation: slide-in var(--motion);
		}
	}

	.preview {
		position: relative;
		height: 20rem;
	}

	.content {
		display: grid;
		gap: var(--space-4);
		padding: var(--space-5);
	}

	h4 {
		margin: var(--space-3) 0 0;
		font-size: var(--text-m);
		font-weight: 600;
	}

	.option {
		display: flex;
		flex-wrap: wrap;
		align-items: center;
		justify-content: space-between;
		gap: 0 var(--space-4);
		min-height: var(--field);
		border-top: 1px solid var(--line);
		text-decoration: none;
	}

	a.option:hover {
		text-decoration: underline;
		text-decoration-thickness: 1px;
	}

	span.option {
		color: var(--ink-soft);
	}

	.close {
		position: absolute;
		top: var(--space-4);
		right: var(--space-4);
		display: inline-flex;
		align-items: center;
		gap: var(--space-2);
		min-height: var(--touch);
		padding: 0 var(--space-4);
		border: 1px solid var(--ink-soft);
		border-radius: var(--radius-s);
		background: var(--paper);
		cursor: pointer;
		transition: background-color var(--motion);

		&:hover {
			background: var(--paper-shade);
		}

		// Rahmen nach innen: Über dunklen Stoffen wäre er außen kaum zu sehen.
		&:focus-visible {
			outline-offset: calc(-1 * var(--space-1));
		}
	}

	@keyframes slide-in {
		from {
			transform: translateX(100%);
		}
	}
</style>
