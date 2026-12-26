<script lang="ts">
	import FittedHeading from '#lib/components/FittedHeading.svelte';
	import Icon from '#lib/components/Icon.svelte';
	import PatternDrawing from '#lib/components/PatternDrawing.svelte';
	import TapeMeasure from '#lib/components/TapeMeasure.svelte';
	import { START } from '#lib/site.ts';

	const lines = [
		{ text: 'Kleidung,', stretch: 111 },
		{ text: 'die nur Ihnen', stretch: 81.5 },
		{ text: 'passt.', stretch: 149 }
	];
</script>

<section class="glow" aria-labelledby="hero-title">
	<div class="wrap">
		<div class="intro">
			<FittedHeading id="hero-title" {lines} size={20.2} />
			<div class="tape"><TapeMeasure /></div>
			<p>Hosen, Mäntel und Westen nach Maß, von Ihnen gestaltet. Geschnitten wird erst, wenn jedes Detail stimmt.</p>
			<div class="actions">
				<a class="button button-light" href={START.href}>{START.label}</a>
				<a class="link" href="/#stoffe">Stoffe ansehen <Icon name="down" /></a>
			</div>
		</div>
		<PatternDrawing />
	</div>
</section>

<style lang="scss">
	@use '../../styles/breakpoints' as *;

	section {
		padding-block: var(--space-6) var(--space-7);
	}

	.wrap {
		display: grid;
		gap: var(--space-7) var(--space-8);
		align-items: center;

		@media (min-width: $desktop) {
			grid-template-columns: 1fr 1.25fr;
		}
	}

	.intro {
		min-width: 0;
		container-type: inline-size;
	}

	// Rollt sich unter der Überschrift aus und misst ihre Breite nach.
	.tape {
		margin-top: var(--space-4);
		animation: roll-out var(--motion-fit) 500ms backwards;
	}

	p {
		max-width: var(--column-text);
		margin-top: var(--space-5);
		color: var(--on-green-soft);
		font-size: var(--text-l);
	}

	.actions {
		display: flex;
		flex-wrap: wrap;
		align-items: center;
		gap: var(--space-4) var(--space-6);
		margin-top: var(--space-6);
	}

	@keyframes roll-out {
		from {
			clip-path: inset(0 100% 0 0);
		}
	}
</style>
