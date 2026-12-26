<script lang="ts">
	import FabricPattern, { type FabricKind } from '#lib/components/FabricPattern.svelte';

	let { kind }: { kind: FabricKind } = $props();

	const id = $props.id();
</script>

<svg aria-hidden="true">
	<defs><FabricPattern {id} {kind} scale={1.7} /></defs>
	<rect width="100%" height="100%" fill="url(#{id})" />
</svg>

<style>
	svg {
		width: 100%;
		height: clamp(180px, 22vw, 300px);
	}
</style>
