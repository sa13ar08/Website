<script lang="ts">
	import { PRICE_FACTORS, WORK_GROUPS } from '#lib/alterations.ts';
	import Disclosure from '#lib/components/Disclosure.svelte';
	import FittedHeading from '#lib/components/FittedHeading.svelte';
	import Photo from '#lib/components/Photo.svelte';
	import PriceList from '#lib/components/PriceList.svelte';
	import WorkList from '#lib/components/WorkList.svelte';
	import Zipper from '#lib/components/Zipper.svelte';
	import { ALTERATION_STEPS } from '#lib/home.ts';
	import { SITE_NAME } from '#lib/site.ts';

	const lines = [
		{ text: 'Passt nicht,', stretch: 96 },
		{ text: 'gibt’s nicht.', stretch: 99.2 }
	];
</script>

<svelte:head>
	<title>Änderungen und Preise | {SITE_NAME}</title>
	<meta
		name="description"
		content="Hosen, Mäntel, Westen, Blusen und Hemden ändern lassen in Ried im Innkreis. Alle Arbeiten und ungefähre Preise."
	/>
</svelte:head>

<section class="hero glow" aria-labelledby="page-title">
	<div class="wrap">
		<div class="intro">
			<FittedHeading id="page-title" {lines} size={18} />
			<p>Kürzen, enger machen, flicken: Bringen Sie Ihr Stück vorbei. Wir stecken es ab und nennen Ihnen den Preis, bevor wir anfangen.</p>
			<div class="actions">
				<a class="button button-light" href="/termin">Termin vereinbaren</a>
				<a class="button button-ghost" href="#preise">Preise ansehen</a>
			</div>
		</div>
		<div class="photo"><Photo name="sewing" sizes="(min-width: 60rem) 40vw, 100vw" eager /></div>
	</div>
</section>
<Zipper {...ALTERATION_STEPS} above="var(--section)" />

<section class="wrap section" aria-labelledby="works-title">
	<h2 id="works-title">Was wir für Sie ändern</h2>
	<p class="lead">Wählen Sie eine Arbeit, dann steht sie schon im Terminformular.</p>
	<div class="groups">
		{#each WORK_GROUPS as group, index (group.name)}
			<Disclosure name="arbeiten" title={group.name} open={index === 0}>
				<WorkList {group} />
			</Disclosure>
		{/each}
	</div>
</section>

<section id="preise" class="wrap section prices" aria-labelledby="prices-title">
	<div>
		<h2 id="prices-title">Was es ungefähr kostet</h2>
		<p class="lead">Die Preise sind Richtwerte. Den genauen Preis nennen wir Ihnen, sobald wir Ihr Stück gesehen haben. Bezahlen können Sie im Geschäft bar oder mit Karte.</p>
	</div>
	<div>
		<PriceList />
		<h3>Wovon der Preis abhängt</h3>
		<dl>
			{#each PRICE_FACTORS as factor (factor.name)}
				<div>
					<dt>{factor.name}</dt>
					<dd>{factor.text}</dd>
				</div>
			{/each}
		</dl>
	</div>
</section>

<style lang="scss">
	@use '../../styles/breakpoints' as *;

	.hero {
		padding-block: var(--space-6) var(--space-7);

		.wrap {
			display: grid;
			gap: var(--space-7) var(--space-8);
			align-items: center;

			@media (min-width: $desktop) {
				grid-template-columns: 1.3fr 1fr;
			}
		}

		p {
			max-width: var(--column-text);
			margin-top: var(--space-5);
			color: var(--on-green-soft);
			font-size: var(--text-l);
		}
	}

	.intro {
		min-width: 0;
		container-type: inline-size;
	}

	.actions {
		display: flex;
		flex-wrap: wrap;
		gap: var(--space-3);
		margin-top: var(--space-6);
	}

	// Aufgenähtes Foto mit Steppnaht, wie auf der Seite „Über uns“.
	.photo {
		position: relative;
		aspect-ratio: 4 / 3;
		box-shadow: var(--shadow-raised);
		rotate: 2deg;
		transition: rotate var(--motion-slow);

		&:hover {
			rotate: 0deg;
		}

		&::after {
			position: absolute;
			inset: 0.6rem;
			border: 2px dashed var(--tape-on-green);
			content: '';
			pointer-events: none;
		}
	}

	.lead {
		max-width: var(--column-list);
		margin-top: var(--space-4);
		color: var(--ink-soft);
		font-size: var(--text-l);
	}

	.groups {
		margin-top: var(--space-5);
		border-top: 2px dashed var(--line);
	}

	.prices {
		display: grid;
		gap: var(--space-6) var(--space-8);
		padding-bottom: var(--space-section);

		@media (min-width: $desktop) {
			grid-template-columns: 1fr 1.3fr;
		}
	}

	h3 {
		margin-top: var(--space-7);
	}

	dl {
		display: grid;
		gap: var(--space-5);
		margin: var(--space-4) 0 0;

		@media (min-width: $tablet) {
			grid-template-columns: repeat(3, 1fr);
		}
	}

	dt {
		color: var(--accent);
		font-size: var(--text-l);
		font-weight: 600;
	}

	dd {
		margin: var(--space-1) 0 0;
		color: var(--ink-soft);
	}
</style>
