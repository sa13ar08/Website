<script lang="ts">
	import type { HTMLInputAttributes } from 'svelte/elements';

	interface Props extends HTMLInputAttributes {
		name: string;
		label: string;
		hint?: string;
		error?: string;
	}

	let { name, label, hint, error, ...input }: Props = $props();

	const describedBy = $derived(
		[hint && `${name}-hint`, error && `${name}-error`].filter(Boolean).join(' ') || undefined
	);
</script>

<div>
	<label for={name}>{label}</label>
	{#if hint}
		<p id="{name}-hint">{hint}</p>
	{/if}
	<input
		{...input}
		id={name}
		{name}
		aria-invalid={error ? 'true' : undefined}
		aria-describedby={describedBy}
	/>
	{#if error}
		<p id="{name}-error" class="error">{error}</p>
	{/if}
</div>

<style lang="scss">
	label {
		display: block;
		font-weight: 600;
	}

	p {
		color: var(--ink-soft);
		font-size: 1.0625rem;
	}

	.error {
		margin-top: 6px;
		color: var(--error);
	}

	input {
		width: 100%;
		min-height: 52px;
		margin-top: 6px;
		padding: 10px 14px;
		border: 1px solid var(--ink-soft);
		border-radius: 0;
		background: #fff;

		&:focus-visible {
			outline: 2px solid var(--green);
			outline-offset: 1px;
		}

		&[aria-invalid='true'] {
			border-color: var(--error);
		}
	}
</style>
