<script lang="ts">
	import type { Snippet } from 'svelte';

	/** Verbindet ein Eingabefeld mit Beschriftung, Hinweis und Fehlermeldung. */
	interface ControlAttributes {
		id: string;
		name: string;
		'aria-invalid'?: 'true';
		'aria-describedby'?: string;
	}

	interface Props {
		name: string;
		label: string;
		hint?: string;
		error?: string;
		control: Snippet<[ControlAttributes]>;
	}

	let { name, label, hint, error, control }: Props = $props();

	const attributes = $derived<ControlAttributes>({
		id: name,
		name,
		'aria-invalid': error ? 'true' : undefined,
		'aria-describedby':
			[hint && `${name}-hint`, error && `${name}-error`].filter(Boolean).join(' ') || undefined
	});
</script>

<div class="field">
	<label for={name}>{label}</label>
	{#if hint}
		<p id="{name}-hint">{hint}</p>
	{/if}
	{@render control(attributes)}
	{#if error}
		<p id="{name}-error" class="error">{error}</p>
	{/if}
</div>

<style lang="scss">
	.field {
		min-width: 0;
	}

	label {
		display: block;
		font-weight: 600;
	}

	p {
		color: var(--ink-soft);
		font-size: var(--text-s);
	}

	.error {
		margin-top: var(--space-2);
		color: var(--error);
	}

	// Das Eingabefeld selbst kommt aus FormField, SelectField oder TextAreaField.
	.field :global :is(input, select, textarea) {
		width: 100%;
		min-height: var(--field);
		margin-top: var(--space-2);
		padding: var(--space-2) var(--space-3);
		border: 1px solid var(--ink-soft);
		border-radius: var(--radius-s);
		background: var(--surface);

		&:focus-visible {
			outline: 2px solid var(--accent);
			outline-offset: 1px;
		}

		&[aria-invalid='true'] {
			border-color: var(--error);
		}
	}
</style>
