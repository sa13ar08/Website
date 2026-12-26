<script lang="ts">
	import { page } from '$app/state';
	import { SITE_NAME } from '#lib/site.ts';

	const notFound = $derived(page.status === 404);
</script>

<svelte:head>
	<title>{notFound ? 'Seite nicht gefunden' : 'Fehler'} | {SITE_NAME}</title>
</svelte:head>

<div class="wrap">
	{#if notFound}
		<h1>Diese Seite gibt es nicht</h1>
		<p>Vielleicht wurde sie verschoben, oder die Adresse enthält einen Tippfehler.</p>
	{:else}
		<h1>Hier ist etwas schiefgelaufen</h1>
		<p>Bitte laden Sie die Seite in einem Moment noch einmal.</p>
	{/if}
	<a class="button" href="/">Zur Startseite</a>
</div>

<style lang="scss">
	.wrap {
		padding-block: var(--space-6) var(--space-section);
	}

	p {
		margin: var(--space-5) 0 var(--space-6);
		color: var(--ink-soft);
	}
</style>
