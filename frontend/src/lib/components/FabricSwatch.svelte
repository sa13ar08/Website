<script lang="ts">
	import FabricPattern from '#lib/components/FabricPattern.svelte';
	import { fabricFor } from '#lib/catalog.ts';

	interface Props {
		/** Code des Stoffs aus der API. */
		code: string;
		scale?: number;
	}

	let { code, scale = 1.7 }: Props = $props();

	const id = $props.id();
	const kind = $derived(fabricFor(code));
</script>

<!-- Füllt das umgebende Element. Der Name des Stoffs steht immer als Text daneben. -->
<svg aria-hidden="true">
	{#if kind}
		<defs><FabricPattern {id} {kind} {scale} /></defs>
		<rect width="100%" height="100%" fill="url(#{id})" />
	{/if}
</svg>

<style>
	svg {
		width: 100%;
		height: 100%;
		background: var(--paper-shade);
	}
</style>
