<script lang="ts">
	import { fabricPhoto } from '#lib/catalog.ts';
	import Photo from '#lib/components/Photo.svelte';

	interface Props {
		/** Code des Stoffs aus der API. */
		code: string;
		sizes: string;
	}

	let { code, sizes }: Props = $props();

	const photo = $derived(fabricPhoto(code));
</script>

<!-- Stoffmuster mit gezackten Kanten. Der Name des Stoffs steht immer als Text daneben. -->
<span class="sample">
	<span>{#if photo}<Photo name={photo} {sizes} decorative />{/if}</span>
</span>

<style lang="scss">
	@use '../../styles/edges' as *;

	span {
		display: block;
		height: 100%;
	}

	.sample {
		@include pinked-block;

		> span {
			@include pinked-inline;

			background: var(--paper-shade);
		}
	}
</style>
