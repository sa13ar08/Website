<script lang="ts">
	import FabricPattern, { type FabricKind } from '#lib/components/FabricPattern.svelte';
	import GarmentShape, { type GarmentKind } from '#lib/components/GarmentShape.svelte';

	interface Props {
		kind: GarmentKind;
		/** Ohne Angabe der Stoff, der das Kleidungsstück auf der Startseite zeigt. */
		fabric?: FabricKind;
	}

	let { kind, fabric }: Props = $props();

	/** Zeichenfläche im Seitenverhältnis 4:5, passend zu den Bildflächen. */
	const FRAME = { width: 400, height: 500 };
	const PATTERN_SCALE = 0.5;
	const LINE_WIDTH = 1.2;

	// scale gleicht die Größe so an, dass alle drei Stücke gleich gewichtig wirken.
	// centerX und centerY sind die Mitte der Zeichnung in GarmentShape.
	const shapes: Record<
		GarmentKind,
		{ scale: number; centerX: number; centerY: number; fabric: FabricKind }
	> = {
		trousers: { scale: 0.74, centerX: 200, centerY: 313, fabric: 'flannel' },
		coat: { scale: 0.6, centerX: 300, centerY: 389, fabric: 'herringbone' },
		waistcoat: { scale: 0.92, centerX: 200, centerY: 209, fabric: 'tweed' }
	};

	const colors: Record<FabricKind, { line: string; inside: string }> = {
		flannel: { line: '#394045', inside: '#565E63' },
		herringbone: { line: '#14181B', inside: '#22282C' },
		loden: { line: '#1B2A22', inside: '#2A4035' },
		tweed: { line: '#33261B', inside: '#55432F' }
	};

	const id = $props.id();
	const shape = $derived(shapes[kind]);
	const fabricKind = $derived(fabric ?? shape.fabric);
	const color = $derived(colors[fabricKind]);
	const viewBox = $derived.by(() => {
		const width = FRAME.width / shape.scale;
		const height = FRAME.height / shape.scale;
		return [shape.centerX - width / 2, shape.centerY - height / 2, width, height].join(' ');
	});
</script>

<svg {viewBox} aria-hidden="true">
	<defs><FabricPattern {id} kind={fabricKind} scale={PATTERN_SCALE / shape.scale} /></defs>
	<g
		fill="url(#{id})"
		stroke={color.line}
		stroke-width={LINE_WIDTH / shape.scale}
		stroke-linejoin="round"
		stroke-linecap="round"
	>
		<GarmentShape {kind} inside={color.inside} button="#2A211A" />
	</g>
</svg>

<style>
	svg {
		width: 100%;
		aspect-ratio: 4 / 5;
	}
</style>
