<script lang="ts">
	import '@fontsource-variable/anybody/wdth.css';
	import '@fontsource-variable/ysabeau-office/wght.css';
	import '../styles/global.scss';
	import { prefersReducedMotion } from 'svelte/motion';
	import { onNavigate } from '$app/navigation';
	import { page } from '$app/state';
	import ScrollTape from '#lib/components/ScrollTape.svelte';
	import SiteFooter from '#lib/components/SiteFooter.svelte';
	import SiteHeader from '#lib/components/SiteHeader.svelte';
	import type { LayoutProps } from './$types';

	let { data, children }: LayoutProps = $props();

	/** Seiten, die mit einer großen dunklen Fläche beginnen. */
	const onGreen = $derived(!page.error && ['/', '/aenderungen', '/ueber-uns'].includes(page.route.id ?? ''));

	// Weicher Übergang zwischen zwei Seiten. Browser, die das nicht können, wechseln sofort.
	onNavigate((navigation) => {
		const samePage = navigation.from?.url.pathname === navigation.to?.url.pathname;
		if (samePage || prefersReducedMotion.current || !('startViewTransition' in document)) return;

		return new Promise((resolve) => {
			document.startViewTransition(async () => {
				resolve();
				await navigation.complete;
			});
		});
	});
</script>

<a class="skip" href="#inhalt">Zum Inhalt springen</a>

<ScrollTape />
<div class="page">
	<SiteHeader theme={data.theme} signedIn={data.signedIn} {onGreen} />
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
		padding: var(--space-3) var(--space-5);
		background: var(--paper);
		transform: translateY(-110%);

		&:focus {
			transform: none;
		}
	}
</style>
