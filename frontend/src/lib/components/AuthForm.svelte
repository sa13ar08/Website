<script lang="ts">
	import type { Snippet } from 'svelte';
	import { enhance } from '$app/forms';

	interface Props {
		title: string;
		submitLabel: string;
		/** Meldung für das ganze Formular, z. B. ein falsches Passwort. */
		message?: string;
		children: Snippet;
		footer: Snippet;
	}

	let { title, submitLabel, message, children, footer }: Props = $props();

	let submitting = $state(false);
</script>

<div class="wrap">
	<div class="column">
		<h1>{title}</h1>

		<form
			method="POST"
			{@attach enhance(() => {
				submitting = true;
				return async ({ update }) => {
					await update();
					submitting = false;
				};
			})}
		>
			<div role="alert">
				{#if message}<p class="message">{message}</p>{/if}
			</div>
			{@render children()}
			<button class="button" disabled={submitting}>{submitLabel}</button>
		</form>

		<p class="footer">{@render footer()}</p>
	</div>
</div>

<style lang="scss">
	.wrap {
		padding-block: clamp(32px, 5vw, 72px) var(--section-gap);
	}

	.column {
		max-width: 480px;
	}

	form {
		display: grid;
		gap: 24px;
		margin-top: 32px;
	}

	[role='alert']:empty {
		display: none;
	}

	.message {
		padding: 14px 16px;
		border: 1px solid var(--error);
		color: var(--error);
	}

	.footer {
		margin-top: 32px;
	}
</style>
