<script lang="ts">
	import '@fontsource-variable/ysabeau-office/wght.css';
	import '../styles/global.scss';
	import { page } from '$app/state';
	import SiteFooter from '#lib/components/SiteFooter.svelte';
	import SiteHeader from '#lib/components/SiteHeader.svelte';
	import type { LayoutProps } from './$types';

	let { data, children }: LayoutProps = $props();
</script>

<a class="skip" href="#inhalt">Zum Inhalt springen</a>

<div class="page">
	<SiteHeader signedIn={data.signedIn} onGreen={page.route.id === '/' && !page.error} />
	<main id="inhalt" tabindex="-1">
		{@render children()}
	</main>
	<SiteFooter />
</div>

<style lang="scss">
	.page {
		display: flex;
		flex-direction: column;
		min-height: 100vh;
		min-height: 100dvh;
	}

	main {
		flex: 1;

		&:focus {
			outline: none;
		}
	}

	// Nur sichtbar, wenn jemand mit der Tastatur navigiert.
	.skip {
		position: absolute;
		z-index: 1;
		top: 0;
		left: 0;
		padding: 12px 20px;
		background: var(--paper);
		transform: translateY(-110%);

		&:focus {
			transform: none;
		}
	}
</style>
