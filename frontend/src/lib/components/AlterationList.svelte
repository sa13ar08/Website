<script lang="ts">
	import Photo from '#lib/components/Photo.svelte';
	import { ALTERATIONS } from '#lib/home.ts';
</script>

<div class="columns">
	<div class="text">
		<h2 id="alterations-title">Sitzt nicht mehr? Wir passen es an.</h2>
		<p>Ihr Lieblingsstück muss nicht neu sein. Bringen Sie es vorbei, wir stecken es ab und sagen Ihnen vorher, was es kostet.</p>
		<dl class="tabular">
			{#each ALTERATIONS as item (item.name)}
				<div>
					<dt>{item.name}</dt>
					<dd>{item.price}</dd>
				</div>
			{/each}
		</dl>
		<a class="button" href="/termin">Termin vereinbaren</a>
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

	dl {
		width: 100%;
		margin: 0;

		div {
			display: flex;
			flex-wrap: wrap;
			justify-content: space-between;
			gap: 0 var(--space-4);
			padding-block: var(--space-3);
			border-bottom: 2px dashed var(--line);
		}
	}

	dd {
		margin: 0;
		font-weight: 600;
	}

	.photo {
		aspect-ratio: 4 / 3;

		@media (min-width: $desktop) {
			aspect-ratio: 4 / 5;
		}
	}
</style>
