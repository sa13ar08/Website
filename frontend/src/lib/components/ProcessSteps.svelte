<script lang="ts">
	import ProcessScene from '#lib/components/ProcessScene.svelte';

	const steps = [
		{
			title: 'Gestalten',
			text: 'Sie wählen Kleidungsstück, Stoff, Schnitt und Details. Der ungefähre Preis steht immer dabei.',
			scene: 'design'
		},
		{
			title: 'Messen',
			text: 'Wir nehmen Ihre Maße bei einem Termin im Geschäft. Sie gelten für Hose, Mantel und Weste.',
			scene: 'measure'
		},
		{
			title: 'Schneidern',
			text: 'Erst jetzt wird Ihr Stoff zugeschnitten und genäht. Bei der Anprobe prüfen wir den Sitz.',
			scene: 'sew'
		}
	] as const;

	/** Welche Schritte die Mitte des Fensters schon erreicht haben. Der letzte davon ist aktiv. */
	const reached = $state(steps.map(() => false));
	const active = $derived(Math.max(0, reached.lastIndexOf(true)));

	const watch = (index: number) => (element: HTMLElement) => {
		const observer = new IntersectionObserver(
			([entry]) => (reached[index] = entry!.isIntersecting),
			// Alles oberhalb der Fenstermitte zählt, auch was schnell überscrollt wurde.
			{ rootMargin: '100000px 0px -50% 0px' }
		);
		observer.observe(element);
		return () => observer.disconnect();
	};
</script>

<div class="columns">
	<!-- Großer Bildschirm: Die Szene bleibt stehen und wechselt mit dem Schritt. -->
	<div class="stage">
		{#each steps as step, index (step.title)}
			<div class={{ shown: index === active }}>
				<ProcessScene scene={step.scene} active={index === active} />
			</div>
		{/each}
	</div>

	<ol>
		{#each steps as step, index (step.title)}
			<li class={{ active: index === active }} {@attach watch(index)}>
				<div class="inline"><ProcessScene scene={step.scene} active={index <= active} /></div>
				<span class="number tabular" aria-hidden="true">{index + 1}</span>
				<h3>{step.title}</h3>
				<p>{step.text}</p>
			</li>
		{/each}
	</ol>
</div>

<style lang="scss">
	@use '../../styles/breakpoints' as *;

	.stage {
		display: none;
	}

	ol {
		display: grid;
		gap: var(--space-7);
	}

	.inline {
		aspect-ratio: 1;
		margin-bottom: var(--space-6);
	}

	.number {
		display: block;
		color: var(--tape-on-green);
		font-family: var(--font-display);
		font-size: var(--heading-m);
		font-stretch: 150%;
		line-height: 1;
	}

	h3 {
		margin-top: var(--space-3);
		font-family: var(--font-display);
		font-size: var(--heading-m);
		font-stretch: 100%;
		font-weight: 450;
		line-height: var(--leading-heading);
	}

	p {
		max-width: var(--column-text);
		margin-top: var(--space-3);
		color: var(--on-green-soft);
		font-size: var(--text-l);
	}

	@media (min-width: $desktop) {
		.columns {
			display: grid;
			grid-template-columns: 1fr 1fr;
			gap: var(--space-8);
		}

		.stage {
			position: sticky;
			top: 10vh;
			display: grid;
			height: 80vh;

			> div {
				grid-area: 1 / 1;
				min-height: 0;
				opacity: 0;
				transform: translateY(3rem) scale(0.94);
				transition:
					opacity var(--motion-slow),
					transform var(--motion-slow);

				&.shown {
					opacity: 1;
					transform: none;
				}
			}
		}

		.inline {
			display: none;
		}

		ol {
			gap: 0;
		}

		li {
			display: flex;
			flex-direction: column;
			justify-content: center;
			min-height: 80vh;
		}

		h3 {
			font-stretch: 65%;
			transition: font-stretch var(--motion-slow);
		}

		.active h3 {
			font-stretch: 125%;
		}
	}
</style>
