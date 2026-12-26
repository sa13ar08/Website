<script lang="ts">
	import { formatWeight } from '#lib/format.ts';

	interface Props {
		material: string;
		weightGsm: number;
		/** Wofür es den Stoff gibt, z. B. "Hosen und Westen". */
		use?: string;
	}

	let { material, weightGsm, use }: Props = $props();
</script>

<dl class="tabular">
	<div>
		<dt>Material</dt>
		<dd>{material}</dd>
	</div>
	<div>
		<dt>Gewicht</dt>
		<dd>{formatWeight(weightGsm)}</dd>
	</div>
	{#if use}
		<div>
			<dt>Einsatz</dt>
			<dd>{use}</dd>
		</div>
	{/if}
</dl>

<style lang="scss">
	dl {
		margin: 0;
		font-size: var(--text-s);
	}

	div {
		display: grid;
		grid-template-columns: 4.5rem 1fr;
		gap: var(--space-3);
		padding-block: var(--space-1);
		border-top: 1px solid var(--line);
	}

	dt {
		color: var(--ink-soft);
	}

	dd {
		margin: 0;
	}
</style>
