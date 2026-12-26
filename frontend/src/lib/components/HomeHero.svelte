<script lang="ts">
	import Icon from '#lib/components/Icon.svelte';
	import PatternDrawing from '#lib/components/PatternDrawing.svelte';
	import { START } from '#lib/site.ts';
</script>

<section aria-labelledby="hero-title">
	<div class="wrap">
		<div class="intro">
			<h1 id="hero-title">Ihre Maße zeichnen den Schnitt.</h1>
			<p>Hosen, Mäntel und Westen nach Maß, von Ihnen gestaltet. Gefertigt wird erst, wenn jedes Detail stimmt.</p>
			<div class="actions">
				<a class="button button-light" href={START.href}>{START.label}</a>
				<a class="link" href="/#stoffe">Stoffe ansehen <Icon name="down" /></a>
			</div>
		</div>
		<div class="drawing"><PatternDrawing /></div>
	</div>
</section>

<style lang="scss">
	section {
		background: var(--green);
		color: var(--paper);
	}

	.wrap {
		display: flex;
		flex-wrap: wrap;
		align-items: center;
		gap: var(--space-7) var(--space-8);
		padding-block: clamp(var(--space-5), 4vw, var(--space-8)) var(--space-section);
	}

	.intro {
		flex: 1 1 20rem;
		min-width: 0;
	}

	.drawing {
		flex: 1.6 1 20rem;
		min-width: 0;
	}

	h1 {
		font-size: var(--heading-xl);
		letter-spacing: -0.015em;
		line-height: var(--leading-tight);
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
</style>
