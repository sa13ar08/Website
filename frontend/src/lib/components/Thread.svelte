<script lang="ts">
	interface Props {
		/** Start und Ende in Prozent der Breite. */
		from: number;
		to: number;
	}

	let { from, to }: Props = $props();
</script>

<!-- Ein Stück Faden zwischen zwei Bildern. Es näht sich beim Scrollen von oben nach unten ein. -->
<svg viewBox="0 0 100 100" preserveAspectRatio="none" aria-hidden="true">
	<path d="M{from} 0C{from} 60 {to} 40 {to} 100" />
</svg>

<style lang="scss">
	svg {
		display: block;
		width: 100%;
		height: clamp(6rem, 14vw, 11rem);
	}

	path {
		fill: none;
		stroke: var(--accent);
		stroke-dasharray: 14 9;
		stroke-linecap: round;
		stroke-width: 4;
		vector-effect: non-scaling-stroke;
	}

	@supports (animation-timeline: view()) {
		svg {
			animation: sew linear both;
			animation-range: entry 60% cover 60%;
			animation-timeline: view();
		}
	}

	@keyframes sew {
		from {
			clip-path: inset(0 0 100%);
		}

		to {
			clip-path: inset(0);
		}
	}
</style>
