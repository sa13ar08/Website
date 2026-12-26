<script lang="ts">
	import photos from '#lib/photos.json';
	import type { PhotoName } from '#lib/catalog.ts';

	interface Props {
		name: PhotoName;
		/** Breite im Layout, z. B. "(min-width: 60rem) 50vw, 100vw". Danach wählt der Browser die Datei. */
		sizes: string;
		/** Steht der Inhalt schon als Text daneben, ist das Foto nur Schmuck. */
		decorative?: boolean;
		/** Für das erste große Foto einer Seite: sofort statt erst beim Scrollen laden. */
		eager?: boolean;
	}

	let { name, sizes, decorative = false, eager = false }: Props = $props();

	const photo = $derived(photos[name]);
</script>

<!-- Füllt das umgebende Element. -->
<img
	src="/photos/{name}.webp"
	srcset="/photos/{name}-small.webp {photo.width / 2}w, /photos/{name}.webp {photo.width}w"
	{sizes}
	width={photo.width}
	height={photo.height}
	alt={decorative ? '' : photo.alt}
	loading={eager ? 'eager' : 'lazy'}
	fetchpriority={eager ? 'high' : undefined}
	decoding="async"
/>

<style>
	img {
		display: block;
		width: 100%;
		height: 100%;
		object-fit: cover;
	}
</style>
