<script lang="ts">
	import { cubicInOut } from 'svelte/easing';
	import { prefersReducedMotion, Tween } from 'svelte/motion';
	import { CLOSED_HEIGHT, MARGIN, zipperShape } from '#lib/zipper.ts';

	interface Props {
		title: string;
		tips: { name: string; text: string }[];
		link?: { label: string; href: string };
		/** Farbe des Stoffs über und unter dem Reißverschluss. Ohne Angabe scheint die Seite durch. */
		above?: string;
		below?: string;
	}

	let { title, tips, link, above, below }: Props = $props();

	const id = $props.id();
	const DURATION = 1300;
	/** Ab so vielen Pixeln gilt eine Bewegung als Ziehen und nicht mehr als Klick. */
	const DRAG_START = 5;

	let width = $state(0);
	let contentHeight = $state(0);
	let open = $state(false);
	let drag: { x: number; progress: number; moved: boolean } | undefined;

	const progress = new Tween(0, { easing: cubicInOut });
	const shape = $derived(zipperShape(width, contentHeight, progress.current));

	function moveTo(target: boolean) {
		open = target;
		// Aus halb offener Stellung ist der Weg kürzer.
		const distance = Math.abs(Number(target) - progress.current);
		progress.set(Number(target), {
			duration: prefersReducedMotion.current ? 0 : DURATION * distance
		});
	}

	function startDrag(event: PointerEvent & { currentTarget: HTMLElement }) {
		event.currentTarget.setPointerCapture(event.pointerId);
		drag = { x: event.clientX, progress: progress.current, moved: false };
	}

	function moveDrag(event: PointerEvent) {
		if (!drag) return;
		const distance = event.clientX - drag.x;
		drag.moved ||= Math.abs(distance) > DRAG_START;
		if (!drag.moved) return;
		const position = drag.progress + distance / (width - 2 * MARGIN);
		progress.set(Math.min(1, Math.max(0, position)), { duration: 0 });
	}

	/** Losgelassen: in Zugrichtung zu Ende fahren, sobald ein Viertel geschafft ist. */
	function endDrag() {
		if (drag?.moved) moveTo(open ? progress.current > 0.75 : progress.current > 0.25);
	}

	/** Der Browser hat übernommen, zum Beispiel zum Scrollen. Danach folgt kein Klick. */
	function cancelDrag() {
		endDrag();
		drag = undefined;
	}

	function click() {
		// Nach dem Ziehen kommt auch ein Klick an, der zählt nicht.
		if (!drag?.moved) moveTo(!open);
		drag = undefined;
	}
</script>

<div class="zipper" bind:clientWidth={width} style:height="{shape.height}px" style:--closed="{CLOSED_HEIGHT}px">
	<div
		{id}
		class={{ inside: true, closed: progress.current === 0 }}
		style:clip-path="path('{shape.opening}')"
	>
		<div class="content" bind:clientHeight={contentHeight}>
			<div class="wrap">
				<h2>{title}</h2>
				<dl>
					{#each tips as tip (tip.name)}
						<div>
							<dt>{tip.name}</dt>
							<dd>{tip.text}</dd>
						</div>
					{/each}
				</dl>
				{#if link}<a class="button button-light" href={link.href}>{link.label}</a>{/if}
			</div>
		</div>
	</div>

	<svg aria-hidden="true">
		<defs>
			<linearGradient id="{id}-metal" x2="0" y2="1">
				<stop offset="0" stop-color="#fbe7a6" />
				<stop offset="0.5" stop-color="#d3a233" />
				<stop offset="1" stop-color="#8d6416" />
			</linearGradient>
		</defs>
		{#if above}<path d={shape.above} fill={above} />{/if}
		{#if below}<path d={shape.below} fill={below} />{/if}
		<path class="tapes" d={shape.tapes} />
		<path d={shape.teeth} fill="url(#{id}-metal)" />
	</svg>

	<button
		type="button"
		aria-expanded={open}
		aria-controls={id}
		style:left="{shape.slider}px"
		style:top="{shape.middle}px"
		onpointerdown={startDrag}
		onpointermove={moveDrag}
		onpointerup={endDrag}
		onpointercancel={cancelDrag}
		onclick={click}
	>
		<svg viewBox="0 0 44 44" aria-hidden="true">
			<path d="M4 6Q22 14 40 12V32Q22 30 4 38Q10 22 4 6Z" fill="url(#{id}-metal)" />
			<rect x="17" y="17" width="10" height="10" rx="5" />
		</svg>
		<span class="tag">{open ? 'Schließen' : 'Öffnen'}<span class="visually-hidden">: {title}</span></span>
	</button>
</div>

<style lang="scss">
	@use '../../styles/breakpoints' as *;

	.zipper {
		position: relative;
		min-height: var(--closed);

		> svg {
			position: absolute;
			inset: 0;
			width: 100%;
			height: 100%;
			// Nur der Schieber reagiert, der Inhalt darunter bleibt anklickbar.
			pointer-events: none;
		}
	}

	.tapes {
		fill: none;
		stroke: var(--on-light);
		stroke-width: 18;
	}

	// Das Innenfutter: glänzender Stoff mit feinen Streifen.
	.inside {
		position: absolute;
		display: grid;
		align-content: center;
		inset: 0;
		background:
			repeating-linear-gradient(115deg, rgb(255 255 255 / 0.05) 0 1px, transparent 1px 9px),
			var(--lining);
		color: var(--on-green);

		&.closed {
			visibility: hidden;
		}
	}

	.content {
		padding-block: var(--space-7);
	}

	.wrap {
		width: 100%;
		// Rechts steht der offene Schieber.
		padding-right: max(var(--space-page), 6.5rem);
	}

	dl {
		display: grid;
		gap: var(--space-5) var(--space-6);
		margin: var(--space-5) 0 0;

		@media (min-width: $tablet) {
			grid-template-columns: repeat(3, 1fr);
		}
	}

	dt {
		font-size: var(--text-l);
		font-weight: 600;
	}

	dd {
		margin: var(--space-1) 0 0;
	}

	.button {
		margin-top: var(--space-5);
	}

	button {
		position: absolute;
		z-index: 1;
		display: grid;
		justify-items: center;
		width: 6rem;
		margin: -1.5rem 0 0 -3rem;
		padding: 0;
		border: 0;
		background: none;
		color: var(--on-light);
		cursor: grab;
		// Seitlich ziehen wir, nach oben und unten scrollt die Seite.
		touch-action: pan-y;
		user-select: none;

		&:active {
			cursor: grabbing;
		}

		&:focus-visible {
			outline-color: var(--tape-on-green);
			border-radius: var(--radius-m);
			box-shadow: 0 0 0 6px var(--on-light);
		}

		svg {
			width: 3rem;
			height: 3rem;
			filter: drop-shadow(0 2px 3px rgb(0 0 0 / 0.45));
		}

		rect {
			fill: var(--on-light);
		}
	}

	// Der Anhänger pendelt, sobald man ihn berührt.
	.tag {
		margin-top: -1.1rem;
		padding: var(--space-1) var(--space-3);
		border-radius: var(--radius-m);
		background: linear-gradient(#fbe7a6, #e2b738);
		box-shadow: 0 3px 6px rgb(0 0 0 / 0.35);
		font-size: var(--text-xs);
		font-weight: 600;
		transform-origin: 50% -0.75rem;
	}

	button:is(:hover, :focus-visible) .tag {
		animation: swing 900ms ease-out;
	}

	@keyframes swing {
		20% {
			transform: rotate(-13deg);
		}

		45% {
			transform: rotate(9deg);
		}

		70% {
			transform: rotate(-4deg);
		}
	}

	// Ohne JavaScript steht der Inhalt offen da.
	@media (scripting: none) {
		.zipper {
			height: auto !important;

			> svg,
			button {
				display: none;
			}
		}

		.inside {
			position: static;
			clip-path: none !important;
			visibility: visible !important;
		}
	}
</style>
