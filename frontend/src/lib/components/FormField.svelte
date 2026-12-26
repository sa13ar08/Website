<script lang="ts">
	import type { HTMLInputAttributes } from 'svelte/elements';
	import Field from '#lib/components/Field.svelte';

	interface Props extends HTMLInputAttributes {
		name: string;
		label: string;
		hint?: string;
		error?: string;
	}

	let { name, label, hint, error, ...input }: Props = $props();
</script>

<Field {name} {label} {hint} {error}>
	{#snippet control(attributes)}
		<input {...input} {...attributes} />
	{/snippet}
</Field>
