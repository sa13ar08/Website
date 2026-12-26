<script lang="ts">
	import type { AboutPhoto } from '#lib/about.ts';

	interface Props {
		photo: AboutPhoto;
		/** Rundes Bild mit Rand wie ein Knopf. */
		round?: boolean;
	}

	let { photo, round = false }: Props = $props();
</script>

<!-- Aufgenähtes Foto. Solange keines eingetragen ist, liegt dort ein Stück Stoff mit Etikett. -->
<div class={['picture', photo.fabric, { round }]}>
	{#if photo.file}
		<img src="/photos/ueber-uns/{photo.file}" alt={photo.alt} loading="lazy" decoding="async" />
	{:else}
		<p><strong>Foto folgt</strong> {photo.alt}</p>
	{/if}
</div>

<style lang="scss">
	.picture {
		position: relative;
		display: grid;
		place-items: center;
		width: 100%;
		height: 100%;
		overflow: hidden;
		// Feines Gewebe über dem Farbverlauf.
		background:
			repeating-linear-gradient(45deg, rgb(255 255 255 / 0.09) 0 2px, transparent 2px 7px),
			repeating-linear-gradient(-45deg, rgb(0 0 0 / 0.12) 0 2px, transparent 2px 7px),
			linear-gradient(135deg, var(--from), var(--to));
		box-shadow: var(--shadow-raised);

		// Steppnaht rundherum.
		&::after {
			position: absolute;
			inset: 0.6rem;
			border: 2px dashed var(--tape-on-green);
			border-radius: inherit;
			content: '';
			pointer-events: none;
		}
	}

	.copper {
		--from: #c46a2f;
		--to: #7c2f3f;
	}

	.wine {
		--from: #8f2f4d;
		--to: #4a2352;
	}

	.petrol {
		--from: #1f7a80;
		--to: #1c3f5c;
	}

	.olive {
		--from: #7d8a35;
		--to: #2f5d4a;
	}

	.round {
		border-radius: 50%;

		&::after {
			inset: 0.8rem;
		}
	}

	img {
		width: 100%;
		height: 100%;
		object-fit: cover;
	}

	p {
		max-width: 75%;
		padding: var(--space-2) var(--space-4);
		background: var(--on-green);
		color: var(--on-light);
		font-size: var(--text-xs);
		line-height: 1.3;
		text-align: center;
	}

	strong {
		display: block;
		font-weight: 600;
	}
</style>
