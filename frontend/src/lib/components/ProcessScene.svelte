<script lang="ts">
	import FabricSample from '#lib/components/FabricSample.svelte';
	import GarmentShape, { COAT_BODY, COAT_SLEEVE } from '#lib/components/GarmentShape.svelte';
	import Photo from '#lib/components/Photo.svelte';

	interface Props {
		scene: 'design' | 'measure' | 'sew';
		/** Setzt die Szene in Bewegung. */
		active: boolean;
	}

	let { scene, active }: Props = $props();

	const id = $props.id();
	const FAN = ['flanell-grau', 'fischgrat-anthrazit', 'loden-dunkelgruen', 'tweed-braun'];
</script>

{#snippet coatClip()}
	<clipPath id="{id}-coat">
		<path d={COAT_BODY} />
		<path d={COAT_SLEEVE} />
		<path d={COAT_SLEEVE} transform="translate(600 0) scale(-1 1)" />
	</clipPath>
{/snippet}

<!-- Aus Stoffmustern wird ein vermessener Schnitt und daraus der fertige Mantel. Der Text daneben sagt dasselbe. -->
<div class={['scene', scene, { active }]} aria-hidden="true">
	{#if scene === 'design'}
		<div class="book"><Photo name="swatchbook" sizes="(min-width: 60rem) 28vw, 60vw" decorative /></div>
		<div class="fan">
			{#each FAN as code, index (code)}
				<div style:--turn={index - 1.5}><FabricSample {code} sizes="16rem" /></div>
			{/each}
		</div>
	{:else if scene === 'measure'}
		<svg viewBox="60 40 560 700">
			<defs>
				{@render coatClip()}
				<!-- Raster wie auf Schnittmusterpapier. -->
				<pattern id="{id}-grid" width="26" height="26" patternUnits="userSpaceOnUse">
					<path class="grid" d="M26 0H0V26" />
				</pattern>
			</defs>
			<rect class="paper" x="60" y="40" width="560" height="700" clip-path="url(#{id}-coat)" />
			<rect x="60" y="40" width="560" height="700" fill="url(#{id}-grid)" clip-path="url(#{id}-coat)" />
			<g class="pattern"><GarmentShape kind="coat" /></g>
			<g class="measures">
				<path pathLength="1" d="M170 52V72M170 62H430M430 52V72" />
				<path pathLength="1" d="M178 300H422" />
				<path pathLength="1" d="M526 78H546M536 78V714M526 714H546" />
			</g>
			<g class="labels">
				<g transform="translate(300 62)"><rect x="-68" y="-19" width="136" height="38" /><text>46,0 cm</text></g>
				<g transform="translate(300 300)"><rect x="-74" y="-19" width="148" height="38" /><text>102,0 cm</text></g>
				<g transform="translate(536 580)"><rect x="-74" y="-19" width="148" height="38" /><text>104,0 cm</text></g>
			</g>
		</svg>
	{:else}
		<svg viewBox="60 40 560 700">
			<defs>
				{@render coatClip()}
				<clipPath id="{id}-lens"><circle cx="450" cy="610" r="112" /></clipPath>
				<!-- Deckt die Naht erst nach und nach auf, wie eine laufende Nähmaschine. -->
				<mask id="{id}-sewn">
					<path class="reveal" d={COAT_BODY} pathLength="1" />
				</mask>
			</defs>
			<image
				class="cloth"
				href="/photos/loden.webp"
				x="40"
				y="70"
				width="520"
				height="660"
				preserveAspectRatio="xMidYMid slice"
				clip-path="url(#{id}-coat)"
			/>
			<g class="finished"><GarmentShape kind="coat" button="#e2b738" /></g>
			<path class="seam" d={COAT_BODY} mask="url(#{id}-sewn)" />
			<g class="lens">
				<image
					href="/photos/sewing-small.webp"
					x="322"
					y="450"
					width="256"
					height="320"
					clip-path="url(#{id}-lens)"
				/>
				<circle cx="450" cy="610" r="112" />
			</g>
		</svg>
	{/if}
</div>

<style lang="scss">
	.scene {
		position: relative;
		width: 100%;
		height: 100%;
	}

	svg {
		width: 100%;
		height: 100%;
		overflow: visible;
	}

	// 1. Musterbuch, vor dem sich vier Stoffe auffächern.
	.book {
		position: absolute;
		inset: 2% 34% 30% 2%;
		box-shadow: 0 24px 40px rgb(0 0 0 / 0.35);
		rotate: -5deg;
	}

	.fan {
		position: absolute;
		inset: auto 14% 4% auto;
		width: 42%;
		aspect-ratio: 3 / 4;

		div {
			position: absolute;
			inset: 0;
			filter: drop-shadow(0 8px 10px rgb(0 0 0 / 0.4));
			transform-origin: 50% 115%;
			transition: transform 900ms cubic-bezier(0.2, 1.3, 0.4, 1);
		}
	}

	.active .fan div {
		transform: rotate(calc(var(--turn) * 19deg));
	}

	// 2. Der Schnitt mit Maßlinien.
	.paper {
		fill: #f6ead0;
	}

	.grid {
		fill: none;
		stroke: #cdb98c;
		stroke-width: 1;
	}

	.pattern {
		fill: none;
		stroke: var(--on-light);
		stroke-dasharray: 9 7;
		stroke-width: 2.5;
	}

	.measures {
		fill: none;
		stroke: var(--tape-on-green);
		stroke-width: 5;

		path {
			stroke-dasharray: 1;
			stroke-dashoffset: 1;
			transition: stroke-dashoffset 900ms ease-out;

			&:nth-child(2) {
				stroke: var(--on-light);
				transition-delay: 250ms;
			}

			&:nth-child(3) {
				transition-delay: 500ms;
			}
		}
	}

	.active .measures path {
		stroke-dashoffset: 0;
	}

	.labels {
		font-size: 27px;
		font-weight: 600;

		rect {
			fill: var(--tape-on-green);
		}

		text {
			fill: var(--on-light);
			dominant-baseline: central;
			text-anchor: middle;
		}
	}

	// 3. Derselbe Schnitt, jetzt aus Loden und mit laufender Naht.
	.finished {
		fill: none;
		stroke: rgb(255 255 255 / 0.55);
		stroke-width: 2;
	}

	.seam {
		fill: none;
		stroke: var(--tape-on-green);
		stroke-dasharray: 14 9;
		stroke-linecap: round;
		stroke-width: 4;
	}

	.reveal {
		fill: none;
		stroke: white;
		stroke-dasharray: 1;
		stroke-dashoffset: 1;
		stroke-width: 14;
		transition: stroke-dashoffset 2600ms ease-in-out;
	}

	.active .reveal {
		stroke-dashoffset: 0;
	}

	.lens {
		transform: scale(0.7);
		transform-origin: 450px 610px;
		transition: transform 700ms cubic-bezier(0.2, 1.4, 0.4, 1);

		circle {
			fill: none;
			stroke: var(--tape-on-green);
			stroke-width: 7;
		}
	}

	.active .lens {
		transform: none;
	}
</style>
