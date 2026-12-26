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
		padding-block: clamp(32px, 5vw, 72px) var(--section-gap);
	}

	p {
		margin: 20px 0 32px;
		color: var(--ink-soft);
	}
</style>
