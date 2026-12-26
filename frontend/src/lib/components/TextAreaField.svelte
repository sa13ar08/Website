<script lang="ts">
	import type { HTMLTextareaAttributes } from 'svelte/elements';
	import Field from '#lib/components/Field.svelte';

	interface Props extends HTMLTextareaAttributes {
		name: string;
		label: string;
		hint?: string;
		error?: string;
	}

	let { name, label, hint, error, value, ...textarea }: Props = $props();
</script>

<Field {name} {label} {hint} {error}>
	{#snippet control(attributes)}
		<textarea rows="4" {...textarea} {...attributes} {value}></textarea>
	{/snippet}
</Field>

<style>
	textarea {
		resize: vertical;
	}
</style>
