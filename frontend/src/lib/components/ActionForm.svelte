<script lang="ts">
	import { tick, type Snippet } from 'svelte';
	import { enhance } from '$app/forms';

	interface Props {
		submitLabel: string;
		/** Fehlermeldung für das ganze Formular. */
		message?: string;
		/** Bestätigung nach dem Speichern. */
		success?: string;
		/** Leert die Felder nach dem Speichern, z. B. bei Passwörtern. */
		reset?: boolean;
		children: Snippet;
		/** Weitere Aktion neben dem Knopf, z. B. „Abbrechen“. */
		secondary?: Snippet;
	}

	let { submitLabel, message, success, reset = false, children, secondary }: Props = $props();

	let submitting = $state(false);
</script>

<form
	method="POST"
	{@attach enhance(() => {
		submitting = true;
		return async ({ update, formElement }) => {
			// Auch nach einem Fehler neu laden: Vielleicht ist z. B. ein Termin inzwischen vergeben.
			await update({ reset, refreshAll: true });
			submitting = false;
			// Bei falschen Eingaben direkt zum ersten betroffenen Feld springen.
			await tick();
			formElement.querySelector<HTMLElement>('[aria-invalid="true"]')?.focus();
		};
	})}
>
	{@render children()}

	<!-- Direkt beim Knopf, damit die Meldung auch bei langen Formularen im Blick ist. -->
	<div role="alert">
		{#if message}<p class="message error">{message}</p>{/if}
	</div>
	<div role="status">
		{#if success && !submitting}<p class="message">{success}</p>{/if}
	</div>

	<div class="buttons">
		<button class="button" disabled={submitting}>{submitLabel}</button>
		{@render secondary?.()}
	</div>
</form>

<style lang="scss">
	form {
		display: grid;
		gap: var(--form-gap, var(--space-5));
		max-width: var(--form-width, var(--column-form));
	}

	:is([role='alert'], [role='status']):empty {
		display: none;
	}

	.message {
		padding: var(--space-3) var(--space-4);
		border: 1px solid var(--accent);
		border-radius: var(--radius-s);
	}

	.error {
		border-color: var(--error);
		color: var(--error);
	}

	.buttons {
		display: flex;
		flex-wrap: wrap;
		gap: var(--space-3) var(--space-4);
		max-width: var(--column-form);

		> :global(*) {
			flex: 1 0 auto;
		}
	}
</style>
