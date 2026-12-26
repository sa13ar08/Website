<script lang="ts">
	import type { FabricKind } from '#lib/components/FabricPattern.svelte';
	import FabricSwatch from '#lib/components/FabricSwatch.svelte';
	import GarmentDrawing from '#lib/components/GarmentDrawing.svelte';
	import type { GarmentKind } from '#lib/components/GarmentShape.svelte';
	import PatternDrawing from '#lib/components/PatternDrawing.svelte';
	import { formatPrice } from '#lib/format.ts';
	import { SITE_NAME } from '#lib/site.ts';
	import type { PageProps } from './$types';

	let { data }: PageProps = $props();

	const drawings: Partial<Record<string, GarmentKind>> = {
		hosen: 'trousers',
		maentel: 'coat',
		westen: 'waistcoat'
	};

	const fabrics: { kind: FabricKind; name: string; text: string }[] = [
		{ kind: 'flannel', name: 'Flanell, grau', text: 'Weich, leicht aufgeraut' },
		{ kind: 'herringbone', name: 'Fischgrat, anthrazit', text: 'Dicht gewebt, feine Zeichnung' },
		{ kind: 'loden', name: 'Loden, dunkelgrün', text: 'Warm und wetterfest' },
		{ kind: 'tweed', name: 'Tweed, braun', text: 'Griffig, mit farbigen Noppen' }
	];

	const steps = [
		{ title: 'Gestalten', text: 'Stoff, Schnitt und Details auswählen. Der Preis steht immer dabei.' },
		{ title: 'Messen', text: 'Maße Schritt für Schritt eingeben oder ein gespeichertes Profil verwenden.' },
		{ title: 'Anfertigen lassen', text: 'Alles noch einmal prüfen und bestellen. Den Stand sehen Sie in Ihrem Konto.' }
	];
</script>

<svelte:head>
	<title>{SITE_NAME} | Hosen, Mäntel und Westen nach Maß</title>
	<meta
		name="description"
		content="Hose, Mantel und Weste nach Ihren Maßen. Stoff, Schnitt und Details wählen Sie selbst."
	/>
</svelte:head>

<section class="hero">
	<div class="wrap">
		<div class="intro">
			<h1>Ihre Maße zeichnen den Schnitt.</h1>
			<p>Hose, Mantel und Weste, von Ihnen gestaltet. Gefertigt wird erst, wenn jedes Detail stimmt.</p>
			<div class="actions">
				<a class="button" href="#stuecke">Kleidung ansehen</a>
				<a class="text-link" href="#stoffe">Stoffe ansehen</a>
			</div>
		</div>
		<div class="drawing"><PatternDrawing /></div>
	</div>
</section>

<section id="stuecke" class="wrap">
	<h2>Was dürfen wir für Sie schneidern?</h2>
	{#if data.products}
		<ul class="products">
			{#each data.products as product (product.slug)}
				{const drawing = $derived(drawings[product.categorySlug])}
				<li>
					<div class="panel">
						{#if drawing}<GarmentDrawing kind={drawing} />{/if}
					</div>
					<div class="product-title">
						<h3>{product.name}</h3>
						<span>ab {formatPrice(product.fromPrice)}</span>
					</div>
					<p>{product.shortDescription}</p>
				</li>
			{/each}
		</ul>
	{:else}
		<p class="notice">Unsere Kleidung lässt sich gerade nicht laden. Bitte versuchen Sie es gleich noch einmal.</p>
	{/if}
</section>

<section id="stoffe" class="wrap">
	<div class="heading">
		<h2>Vier Stoffe zum Anfang</h2>
		<p>Der Stoff bestimmt, wie ein Stück fällt, wie warm es ist und wie es altert.</p>
	</div>
	<ul class="fabrics">
		{#each fabrics as fabric (fabric.kind)}
			<li>
				<FabricSwatch kind={fabric.kind} />
				<h3>{fabric.name}</h3>
				<p>{fabric.text}</p>
			</li>
		{/each}
	</ul>
</section>

<section id="ablauf" class="wrap process">
	<div>
		<h2>Einmal messen, immer passend bestellen</h2>
		<p>
			Zu jedem Maß zeigen wir ein Bild und erklären, wo das Band anliegt. Ihr Maßprofil bleibt
			gespeichert und gilt für Hose, Mantel und Weste.
		</p>
	</div>
	<ol>
		{#each steps as step, index (step.title)}
			<li>
				<span aria-hidden="true">{index + 1}</span>
				<div>
					<h3>{step.title}</h3>
					<p>{step.text}</p>
				</div>
			</li>
		{/each}
	</ol>
</section>

<style lang="scss">
	section {
		p {
			color: var(--ink-soft);
		}

		&.wrap {
			padding-top: var(--section-gap);
		}
	}

	ul,
	ol {
		margin: 0;
		padding: 0;
		list-style: none;
	}

	.hero {
		background: var(--green);
		color: var(--paper);

		.wrap {
			display: flex;
			flex-wrap: wrap;
			align-items: center;
			gap: 40px 64px;
			padding-block: clamp(24px, 4vw, 56px) clamp(48px, 6vw, 88px);
		}

		h1 {
			font-size: clamp(2.875rem, 5.2vw, 4.75rem);
			letter-spacing: -0.015em;
			line-height: 1.02;
		}

		p {
			max-width: 440px;
			margin-top: 28px;
			color: var(--on-green-soft);
			font-size: 1.375rem;
			line-height: 1.45;
		}

		.button {
			border-color: var(--paper);
			background: var(--paper);
			color: var(--ink);

			&:hover {
				background: var(--on-green-soft);
			}

			&:focus-visible {
				outline-color: var(--paper);
			}
		}
	}

	.intro {
		flex: 1 1 340px;
		min-width: 0;
	}

	.drawing {
		flex: 1.7 1 340px;
		min-width: 0;
	}

	.actions {
		display: flex;
		flex-wrap: wrap;
		align-items: center;
		gap: 16px 32px;
		margin-top: 28px;
	}

	.text-link {
		line-height: var(--touch);
	}

	.products {
		display: grid;
		grid-template-columns: repeat(auto-fit, minmax(min(100%, 300px), 1fr));
		gap: 40px 4px;
		margin-top: 40px;
	}

	.panel {
		min-height: 512px;
		padding: 36px 24px;
		background: var(--paper-shade);
	}

	.product-title {
		display: flex;
		align-items: baseline;
		justify-content: space-between;
		gap: 16px;
		padding: 16px 20px 2px 0;

		span {
			flex: none;
			font-size: 1.25rem;
		}
	}

	.notice {
		margin-top: 24px;
	}

	.heading {
		display: flex;
		flex-wrap: wrap;
		align-items: flex-end;
		justify-content: space-between;
		gap: 16px 64px;

		p {
			max-width: 420px;
		}
	}

	.fabrics {
		display: grid;
		grid-template-columns: repeat(auto-fit, minmax(min(100%, 160px), 1fr));
		gap: 32px 4px;
		margin-top: 40px;

		h3 {
			padding: 14px 12px 0 0;
			font-size: 1.375rem;
		}

		p {
			padding-right: 12px;
		}
	}

	.process {
		display: flex;
		flex-wrap: wrap;
		gap: 40px 96px;
		padding-bottom: var(--section-gap);

		> div {
			flex: 1 1 320px;
			min-width: 0;

			> p {
				max-width: 460px;
				margin-top: 24px;
				font-size: 1.3125rem;
			}
		}

		ol {
			flex: 1.3 1 340px;
			min-width: 0;
		}

		li {
			display: flex;
			gap: 24px;
			padding-block: 26px;

			&:first-child {
				padding-top: 0;
			}

			& + li {
				border-top: 1px solid var(--line);
			}

			> span {
				flex: 0 0 34px;
				font-size: 2.125rem;
				font-weight: 300;
				line-height: 1.1;
			}
		}
	}
</style>
