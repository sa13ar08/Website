<script module lang="ts">
	export type FabricKind = 'flannel' | 'herringbone' | 'loden' | 'tweed';
</script>

<script lang="ts">
	interface Props {
		id: string;
		kind: FabricKind;
		scale: number;
	}

	let { id, kind, scale }: Props = $props();
</script>

<!-- Muss innerhalb von <defs> stehen. Verwendung danach mit fill="url(#id)". -->
<pattern {id} width="20" height="20" patternUnits="userSpaceOnUse" patternTransform="scale({scale})">
	{#if kind === 'flannel'}
		<rect width="20" height="20" fill="#7F878C" />
		<path d="M2 3h3M11 7h2M6 12h3M16 2h2M14 15h3M1 17h2" stroke="#FFF" opacity=".28" />
	{:else if kind === 'herringbone'}
		<rect width="20" height="20" fill="#3B4247" />
		<path
			d="M0 0L10 -10L20 0M0 5L10 -5L20 5M0 10L10 0L20 10M0 15L10 5L20 15M0 20L10 10L20 20M0 25L10 15L20 25M0 30L10 20L20 30"
			fill="none"
			stroke="#AEB7BC"
			stroke-width="1.5"
			opacity=".5"
		/>
	{:else if kind === 'loden'}
		<rect width="20" height="20" fill="#3E5A4C" />
		<path d="M3 0v7M9 6v8M15 1v6M6 13v6M17 12v7" stroke="#C5D6CB" opacity=".3" />
	{:else}
		<rect width="20" height="20" fill="#7B6652" />
		<path d="M3 4h2M13 9h2M7 16h2" stroke="#E6D6BE" stroke-width="2" opacity=".7" />
		<path d="M10 3h2M17 14h2M2 11h2" stroke="#3B2C20" stroke-width="2" opacity=".6" />
	{/if}
</pattern>
