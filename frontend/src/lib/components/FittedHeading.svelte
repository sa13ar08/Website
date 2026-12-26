<script lang="ts">
	interface Props {
		id?: string;
		/**
		 * Jede Zeile wird auf dieselbe Breite zugeschnitten, wie Kleidung nach Maß.
		 * stretch ist die Schriftbreite in Prozent, möglich sind 50 bis 150. Bei neuem Text neu einstellen.
		 */
		lines: { text: string; stretch: number }[];
		/** Schriftgröße in Prozent der Blockbreite, sodass eine Zeile den Block genau füllt. */
		size: number;
	}

	let { id, lines, size }: Props = $props();
</script>

<h1 {id} style:--size="{size}cqi">
	{#each lines as line, index (line.text)}
		<span style:--stretch="{line.stretch}%" style:--index={index}>{line.text}</span>{' '}
	{/each}
</h1>

<!-- Das umgebende Element braucht container-type: inline-size. -->
<style>
	h1 {
		font-size: var(--size);
		line-height: 0.98;
	}

	span {
		display: block;
		font-stretch: var(--stretch);
		white-space: nowrap;
		animation: fit var(--motion-fit) calc(var(--index) * 120ms) backwards;
	}

	@keyframes fit {
		from {
			font-stretch: 50%;
		}
	}
</style>
