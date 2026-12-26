<script lang="ts">
	import TapeMeasure from '#lib/components/TapeMeasure.svelte';

	let { steps }: { steps: { label: string; done: boolean }[] } = $props();

	/** Auch am Anfang schaut schon ein Stück Maßband heraus. */
	const START_PERCENT = 4;

	const donePercent = $derived((steps.filter((step) => step.done).length / steps.length) * 100);
</script>

<div>
	<div class="track" aria-hidden="true">
		<div class="tape" style:width="{Math.max(donePercent, START_PERCENT)}%"><TapeMeasure /></div>
	</div>
	<ol aria-label="Fortschritt">
		{#each steps as step, index (step.label)}
			<li class={{ done: step.done }}>
				<span class="tabular">{index + 1}</span>
				{step.label}
				{#if step.done}<span class="visually-hidden">, erledigt</span>{/if}
			</li>
		{/each}
	</ol>
</div>

<style>
	.track {
		overflow: hidden;
		border-radius: var(--radius-s);
		background: var(--paper-shade);
	}

	.tape {
		transition: width var(--motion-slow);
	}

	ol {
		display: grid;
		grid-auto-columns: 1fr;
		grid-auto-flow: column;
		gap: var(--space-3);
		margin-top: var(--space-2);
	}

	li {
		color: var(--ink-soft);
		transition: color var(--motion);
	}

	.done {
		color: var(--ink);
		font-weight: 600;
	}
</style>
