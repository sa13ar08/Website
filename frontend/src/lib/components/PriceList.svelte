<script lang="ts">
	import { FROM_PRICES } from '#lib/alterations.ts';
	import { formatPrice } from '#lib/format.ts';
</script>

<!-- Häufige Arbeiten mit ungefährem Mindestpreis. -->
<dl class="tabular">
	{#each FROM_PRICES as item (item.name)}
		<div>
			<dt>{item.name}</dt>
			<dd>ab {formatPrice(item.price)}</dd>
		</div>
	{/each}
</dl>

<style lang="scss">
	dl {
		width: 100%;
		margin: 0;

		div {
			display: flex;
			flex-wrap: wrap;
			align-items: baseline;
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
</style>
