<script lang="ts">
	import { SITE_NAME } from '#lib/site.ts';
	import type { PageProps } from './$types';

	let { data }: PageProps = $props();
</script>

<svelte:head>
	<title>{data.title} | {SITE_NAME}</title>
	<!-- Entfernen, sobald der endgültige Text eingetragen ist. -->
	<meta name="robots" content="noindex" />
</svelte:head>

<div class="wrap">
	<h1>{data.title}</h1>
	<p>Dieser Text wird vor der Eröffnung des Shops ergänzt.</p>
</div>

<style lang="scss">
	.wrap {
		padding-block: var(--space-6) var(--space-section);
	}

	p {
		margin-top: var(--space-5);
		color: var(--ink-soft);
	}
</style>
