<script lang="ts">
	import GarmentShape from '#lib/components/GarmentShape.svelte';
</script>

<!-- Schnittzeichnung der Startseite. Die Maßlinien zeichnen sich beim Laden einmal ein. -->
<figure>
	<svg
		viewBox="0 0 860 640"
		role="img"
		aria-label="Schnittzeichnungen von Hose, Mantel und Weste mit Beispielmaßen"
	>
		<g class="garments" aria-hidden="true">
			<g transform="translate(-84 74) scale(.92)"><GarmentShape kind="trousers" /></g>
			<g transform="translate(584 128) scale(.86)"><GarmentShape kind="waistcoat" /></g>
			<g transform="translate(150 6) scale(.86)"><GarmentShape kind="coat" /></g>
		</g>
		<g class="measures" aria-hidden="true">
			<path pathLength="1" d="M24 77V95M24 86H176M176 77V95" />
			<path pathLength="1" d="M658 477V495M658 486H854M854 477V495" />
			<path pathLength="1" d="M611 74H629M620 74V614M611 614H629" />
		</g>
		<g class="labels tabular" aria-hidden="true">
			<text x="100" y="62" text-anchor="middle">Bund 88,0 cm</text>
			<text x="756" y="526" text-anchor="middle">Taille 92,0 cm</text>
			<text x="636" y="606">Länge 104,0 cm</text>
		</g>
	</svg>
	<figcaption>Beispielmaße</figcaption>
</figure>

<style lang="scss">
	@use '../../styles/breakpoints' as *;

	figure {
		margin: 0;
	}

	svg {
		width: 100%;
		height: auto;
		overflow: visible;
	}

	.garments {
		fill: var(--section);
		stroke: var(--on-green);
		stroke-linecap: round;
		stroke-linejoin: round;
		stroke-width: 2;
	}

	.measures {
		fill: none;
		stroke: var(--tape-on-green);
		stroke-width: 2.4;

		path {
			stroke-dasharray: 1;
			animation: draw 1.1s ease-out backwards;
		}
	}

	// Einheiten der Zeichnung: Auf schmalen Bildschirmen größer, weil sie dort verkleinert wird.
	.labels {
		fill: var(--tape-on-green);
		font-size: 34px;
		font-weight: 500;

		@media (min-width: $tablet) {
			font-size: 28px;
		}
	}

	figcaption {
		margin-top: var(--space-3);
		color: var(--tape-on-green);
		text-align: right;
	}

	@keyframes draw {
		from {
			stroke-dashoffset: 1;
		}
	}
</style>
