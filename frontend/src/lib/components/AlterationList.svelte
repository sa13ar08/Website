<script lang="ts">
	import Photo from '#lib/components/Photo.svelte';
	import PriceList from '#lib/components/PriceList.svelte';
</script>

<div class="columns">
	<div class="text">
		<h2 id="alterations-title">Sitzt nicht mehr? Wir passen es an.</h2>
		<p>Ihr Lieblingsstück muss nicht neu sein. Bringen Sie es vorbei, wir stecken es ab und sagen Ihnen vorher, was es kostet.</p>
		<PriceList />
		<div class="actions">
			<a class="button" href="/aenderungen">Alle Änderungen und Preise</a>
			<a class="button button-outline" href="/termin">Termin vereinbaren</a>
		</div>
	</div>
	<div class="photo cut-in"><Photo name="mannequin" sizes="(min-width: 60rem) 50vw, 100vw" /></div>
</div>

<style lang="scss">
	@use '../../styles/breakpoints' as *;

	.columns {
		display: grid;
		gap: var(--space-7) var(--space-8);

		@media (min-width: $desktop) {
			grid-template-columns: 1fr 1fr;
		}
	}

	.text {
		display: grid;
		justify-items: start;
		gap: var(--space-5);
		align-content: center;
	}

	p {
		max-width: var(--column-text);
		color: var(--ink-soft);
		font-size: var(--text-l);
	}

	.actions {
		display: flex;
		flex-wrap: wrap;
		gap: var(--space-3);
	}

	.photo {
		aspect-ratio: 4 / 3;

		@media (min-width: $desktop) {
			aspect-ratio: 4 / 5;
		}
	}
</style>
