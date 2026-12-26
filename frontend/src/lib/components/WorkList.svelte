<script lang="ts">
	import { bookingLink, workLabel, type WorkGroup } from '#lib/alterations.ts';
	import GarmentShape from '#lib/components/GarmentShape.svelte';
	import Icon from '#lib/components/Icon.svelte';

	let { group }: { group: WorkGroup } = $props();

	/** Arbeit unter dem Mauszeiger oder mit Tastaturfokus. Ihre Stelle leuchtet in der Zeichnung auf. */
	let current = $state<number>();
</script>

<!-- Zeichnung mit allen Stellen, an denen gearbeitet wird, daneben die Liste. -->
<div class="columns">
	<svg viewBox={group.viewBox} aria-hidden="true">
		<g class="garment"><GarmentShape kind={group.drawing} /></g>
		{#each group.works as work, index (work.name)}
			<path class={{ current: index === current }} pathLength="1" d={work.mark} />
		{/each}
	</svg>

	<ul>
		{#each group.works as work, index (work.name)}
			<li>
				<a
					href={bookingLink(workLabel(group, work))}
					onpointerenter={() => (current = index)}
					onpointerleave={() => (current = undefined)}
					onfocus={() => (current = index)}
					onblur={() => (current = undefined)}
				>
					{work.name} <Icon name="right" />
				</a>
			</li>
		{/each}
	</ul>
</div>

<style lang="scss">
	@use '../../styles/breakpoints' as *;

	.columns {
		display: grid;
		gap: var(--space-5) var(--space-8);
		align-items: center;
		padding-block: var(--space-3) var(--space-6);

		@media (min-width: $tablet) {
			grid-template-columns: 1fr 1.4fr;
		}
	}

	svg {
		width: 100%;
		height: clamp(14rem, 40vw, 26rem);
	}

	.garment {
		fill: var(--surface);
		stroke: var(--ink-soft);
		stroke-linecap: round;
		stroke-linejoin: round;
		stroke-width: 2;
	}

	.columns > svg > path {
		fill: none;
		stroke: var(--accent);
		stroke-linecap: round;
		stroke-width: 4;
		opacity: 0.55;

		// Zeichnet die Stelle neu und kräftig nach.
		&.current {
			stroke-dasharray: 1;
			stroke-width: 11;
			opacity: 1;
			animation: draw 500ms ease-out;
		}
	}

	a {
		display: flex;
		align-items: center;
		justify-content: space-between;
		gap: var(--space-4);
		min-height: var(--touch);
		padding-block: var(--space-2);
		border-bottom: 1px solid var(--line);
		text-decoration: none;
		transition: padding-left var(--motion);

		&:is(:hover, :focus-visible) {
			padding-left: var(--space-3);
			color: var(--accent);
		}
	}

	li:last-child a {
		border: 0;
	}

	@keyframes draw {
		from {
			stroke-dashoffset: 1;
		}

		to {
			stroke-dashoffset: 0;
		}
	}
</style>
