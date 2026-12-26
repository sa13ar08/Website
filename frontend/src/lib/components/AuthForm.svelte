<script lang="ts">
	import type { Snippet } from 'svelte';
	import ActionForm from '#lib/components/ActionForm.svelte';

	interface Props {
		title: string;
		submitLabel: string;
		/** Meldung für das ganze Formular, z. B. ein falsches Passwort. */
		message?: string;
		children: Snippet;
		footer: Snippet;
	}

	let { title, submitLabel, message, children, footer }: Props = $props();
</script>

<div class="wrap">
	<h1>{title}</h1>
	<ActionForm {submitLabel} {message}>{@render children()}</ActionForm>
	<p>{@render footer()}</p>
</div>

<style lang="scss">
	.wrap {
		display: grid;
		gap: var(--space-6);
		padding-block: var(--space-6) var(--space-section);
	}
</style>
