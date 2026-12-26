<script lang="ts">
	const id = $props.id();

	/** Zehn Striche je Abschnitt: jeder zehnte lang, jeder fünfte mittel. */
	const ticks = Array.from({ length: 10 }, (_, index) => ({
		x: index * 10,
		length: index === 0 ? 20 : index === 5 ? 14 : 9
	}));
</script>

<svg aria-hidden="true">
	<defs>
		<pattern {id} width="100" height="32" patternUnits="userSpaceOnUse">
			{#each ticks as tick (tick.x)}
				<line x1={tick.x + 0.75} x2={tick.x + 0.75} y2={tick.length} />
			{/each}
		</pattern>
	</defs>
	<rect class="band" width="100%" height="100%" />
	<rect width="100%" height="100%" fill="url(#{id})" />
</svg>

<style>
	svg {
		width: 100%;
		height: var(--tape-height);
	}

	.band {
		fill: var(--tape);
	}

	line {
		stroke: var(--on-light);
		stroke-width: 1.5;
	}
</style>
