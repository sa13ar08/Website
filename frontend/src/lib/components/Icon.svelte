<script lang="ts">
	const paths = {
		right: 'M4 12h16M14 6l6 6-6 6',
		down: 'M12 4v16M6 14l6 6 6-6',
		left: 'M20 12H4M10 6l-6 6 6 6',
		menu: 'M3 7h18M3 12h18M3 17h18',
		close: 'M5 5l14 14M19 5L5 19',
		sun: 'M12 8a4 4 0 1 0 0 8 4 4 0 0 0 0-8zM12 2v2.5M12 19.5V22M2 12h2.5M19.5 12H22M5 5l1.7 1.7M17.3 17.3L19 19M5 19l1.7-1.7M17.3 6.7L19 5',
		moon: 'M20 14.5A8.5 8.5 0 0 1 9.5 4 8.5 8.5 0 1 0 20 14.5z'
	};

	let { name }: { name: keyof typeof paths } = $props();
</script>

<!-- Immer nur Schmuck neben einem Text, deshalb für Screenreader ausgeblendet. -->
<svg class={name} viewBox="0 0 24 24" aria-hidden="true"><path d={paths[name]} /></svg>

<style lang="scss">
	svg {
		flex: none;
		width: 1.1em;
		height: 1.1em;
		fill: none;
		stroke: currentColor;
		stroke-linecap: round;
		stroke-linejoin: round;
		stroke-width: 1.75;
		transition: transform var(--motion);
	}

	:global(:is(a, button):hover) .right {
		transform: translateX(0.2em);
	}

	:global(:is(a, button):hover) .down {
		transform: translateY(0.2em);
	}

	:global(:is(a, button):hover) .left {
		transform: translateX(-0.2em);
	}
</style>
