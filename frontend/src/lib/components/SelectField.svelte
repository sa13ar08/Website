<script lang="ts">
	import type { HTMLSelectAttributes } from 'svelte/elements';
	import Field from '#lib/components/Field.svelte';

	interface Props extends HTMLSelectAttributes {
		name: string;
		label: string;
		options: { value: string; label: string }[];
		error?: string;
	}

	let { name, label, options, error, ...select }: Props = $props();
</script>

<Field {name} {label} {error}>
	{#snippet control(attributes)}
		<select {...select} {...attributes}>
			{#each options as option (option.value)}
				<option value={option.value}>{option.label}</option>
			{/each}
		</select>
	{/snippet}
</Field>
