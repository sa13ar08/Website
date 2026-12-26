<script lang="ts">
	import Photo from '#lib/components/Photo.svelte';
	import ShopDetails from '#lib/components/ShopDetails.svelte';
	import { ABOUT } from '#lib/home.ts';
</script>

<div class="scene">
	<div class="photo"><Photo name="rack" sizes="100vw" /></div>
	<div class="wrap">
		<div class="card">
			<h2 id="visit-title">Kommen Sie vorbei</h2>
			<p>{ABOUT}</p>
			<a class="link" href="/ueber-uns">Mehr über uns</a>
			<ShopDetails />
			<div class="actions">
				<a class="button" href="/termin">Termin vereinbaren</a>
				<a class="button button-outline" href="/standort">Standort und Karte</a>
			</div>
		</div>
	</div>
</div>

<style lang="scss">
	@use '../../styles/breakpoints' as *;
	@use '../../styles/edges' as *;

	.scene {
		display: grid;
		overflow: clip;
	}

	.photo {
		aspect-ratio: 4 / 3;
		overflow: hidden;
	}

	.wrap {
		width: 100%;
	}

	// Liegt wie ein Stoffmuster auf dem Foto.
	.card {
		@include pinked-block(1.5rem);

		position: relative;
		display: grid;
		gap: var(--space-5);
		margin-top: calc(-1 * var(--space-7));
		padding: var(--space-7) var(--space-5);
		background: var(--paper);
	}

	.actions {
		display: flex;
		flex-wrap: wrap;
		gap: var(--space-3);
	}

	@media (min-width: $desktop) {
		.photo,
		.wrap {
			grid-area: 1 / 1;
		}

		.photo {
			aspect-ratio: auto;
			contain: size;

			// Das Foto bewegt sich etwas langsamer als die Seite.
			@supports (animation-timeline: view()) {
				:global(img) {
					height: 120%;
					animation: drift linear both;
					animation-timeline: view();
				}
			}
		}

		.card {
			max-width: var(--column-form);
			margin: var(--space-section) 0;
			padding: var(--space-7);
		}
	}

	@keyframes drift {
		to {
			transform: translateY(-16.6%);
		}
	}
</style>
