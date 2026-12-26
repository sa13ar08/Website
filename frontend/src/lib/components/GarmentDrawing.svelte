<script lang="ts">
	import FabricPattern, { type FabricKind } from '#lib/components/FabricPattern.svelte';
	import GarmentShape, { type GarmentKind } from '#lib/components/GarmentShape.svelte';

	let { kind }: { kind: GarmentKind } = $props();

	interface Style {
		viewBox: string;
		fabric: FabricKind;
		line: string;
		inside?: string;
	}

	const styles: Record<GarmentKind, Style> = {
		trousers: { viewBox: '60 26 280 576', fabric: 'flannel', line: '#394045' },
		coat: { viewBox: '70 50 460 676', fabric: 'herringbone', line: '#14181B', inside: '#22282C' },
		waistcoat: { viewBox: '50 -10 300 440', fabric: 'tweed', line: '#33261B', inside: '#55432F' }
	};

	const id = $props.id();
	const style = $derived(styles[kind]);
</script>

<svg viewBox={style.viewBox} aria-hidden="true">
	<defs><FabricPattern {id} kind={style.fabric} scale={0.6} /></defs>
	<g
		fill="url(#{id})"
		stroke={style.line}
		stroke-width="1.6"
		stroke-linejoin="round"
		stroke-linecap="round"
	>
		<GarmentShape {kind} inside={style.inside} button="#2A211A" />
	</g>
</svg>

<style>
	svg {
		width: 100%;
		height: 440px;
	}
</style>
