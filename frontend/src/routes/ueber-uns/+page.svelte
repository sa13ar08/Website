<script lang="ts">
	import { FACTS, HERO_PHOTOS, STORY, TEAM } from '#lib/about.ts';
	import AboutPicture from '#lib/components/AboutPicture.svelte';
	import FittedHeading from '#lib/components/FittedHeading.svelte';
	import Thread from '#lib/components/Thread.svelte';
	import { ABOUT } from '#lib/home.ts';
	import { CONTACT, SITE_NAME } from '#lib/site.ts';

	const lines = [
		{ text: 'Hinter jeder', stretch: 93.2 },
		{ text: 'Naht steckt', stretch: 94.5 },
		{ text: 'jemand.', stretch: 140 }
	];

	/** Mitte der linken und rechten Spalte. Die Fotos wechseln die Seite, der Faden folgt ihnen. */
	const LEFT = 24;
	const RIGHT = 76;
	const side = (index: number) => (index % 2 === 0 ? LEFT : RIGHT);
</script>

<svelte:head>
	<title>Über uns | {SITE_NAME}</title>
	<meta name="description" content="Wer bei {SITE_NAME} in Ried im Innkreis misst, schneidet und näht." />
</svelte:head>

<section class="hero glow" aria-labelledby="about-title">
	<div class="wrap">
		<div class="intro">
			<FittedHeading id="about-title" {lines} size={18} />
			<p>{ABOUT}</p>
		</div>
		<div class="patches">
			<div class="large"><AboutPicture photo={HERO_PHOTOS.large} /></div>
			<div class="small"><AboutPicture photo={HERO_PHOTOS.small} /></div>
		</div>
	</div>
</section>

<section class="wrap" aria-labelledby="story-title">
	<h2 id="story-title" class="visually-hidden">Unsere Geschichte</h2>
	{#each STORY as station, index (station.title)}
		<Thread from={index === 0 ? RIGHT : side(index - 1)} to={side(index)} />
		<div class="station">
			<div class="photo"><AboutPicture photo={station.photo} /></div>
			<div>
				<h3>{station.title}</h3>
				<p>{station.text}</p>
			</div>
		</div>
	{/each}
	<Thread from={side(STORY.length - 1)} to={50} />
</section>

<section class="wrap" aria-label="Zahlen und Fakten">
	<dl>
		{#each FACTS as fact (fact.label)}
			<div class="tag">
				<dt>{fact.label}</dt>
				<dd>{fact.value}</dd>
			</div>
		{/each}
	</dl>
</section>

<section class="wrap section" aria-labelledby="team-title">
	<h2 id="team-title">Wer Sie berät, misst und näht</h2>
	<ul>
		{#each TEAM as person, index (index)}
			<li>
				<div class="button-photo"><AboutPicture photo={person.photo} round /></div>
				<h3>{person.name}</h3>
				<p>{person.role}</p>
			</li>
		{/each}
	</ul>
</section>

<section class="visit glow" aria-labelledby="visit-title">
	<div class="wrap">
		<h2 id="visit-title">Lernen Sie uns kennen</h2>
		<p>{CONTACT.street}, {CONTACT.city}</p>
		<div class="actions">
			<a class="button button-light" href="/termin">Termin vereinbaren</a>
			<a class="button button-ghost" href="/standort">Standort und Karte</a>
		</div>
	</div>
</section>

<style lang="scss">
	@use '../../styles/breakpoints' as *;

	.hero {
		padding-block: var(--space-6) var(--space-section);

		.wrap {
			display: grid;
			gap: var(--space-7) var(--space-8);
			align-items: center;

			@media (min-width: $desktop) {
				grid-template-columns: 1.15fr 1fr;
			}
		}

		p {
			max-width: var(--column-text);
			margin-top: var(--space-6);
			color: var(--on-green-soft);
			font-size: var(--text-l);
		}
	}

	.intro {
		min-width: 0;
		container-type: inline-size;
	}

	// Zwei aufgenähte Flicken, der kleine über der Ecke des großen.
	.patches {
		position: relative;
		width: 100%;
		max-width: 32rem;
		aspect-ratio: 1;
		margin-inline: auto;
	}

	.large,
	.small {
		position: absolute;
		transition: rotate var(--motion-slow);
	}

	.large {
		inset: 2% 4% 18% 20%;
		rotate: 3deg;
	}

	.small {
		inset: 56% 50% 2% 2%;
		rotate: -6deg;
	}

	.patches:hover :is(.large, .small) {
		rotate: 0deg;
	}

	.station {
		display: grid;
		gap: var(--space-5) var(--space-8);
		align-items: center;

		p {
			max-width: var(--column-text);
			margin-top: var(--space-3);
			color: var(--ink-soft);
			font-size: var(--text-l);
		}

		@media (min-width: $tablet) {
			grid-template-columns: 1fr 1fr;

			// Jedes zweite Foto steht rechts.
			&:nth-of-type(even) .photo {
				order: 1;
			}
		}
	}

	.photo {
		aspect-ratio: 4 / 3;
	}

	.station h3 {
		font-family: var(--font-display);
		font-size: var(--heading-m);
		font-stretch: 88%;
		font-weight: 450;
		line-height: var(--leading-heading);
	}

	// Etiketten, die nebeneinander an der Fadenspitze hängen.
	dl {
		display: grid;
		gap: var(--space-6);
		margin: 0;
		padding-top: var(--space-4);
		border-top: 4px dashed var(--accent);

		@media (min-width: $tablet) {
			grid-template-columns: repeat(3, 1fr);
		}
	}

	.tag {
		position: relative;
		display: flex;
		flex-direction: column-reverse;
		justify-content: flex-end;
		padding: var(--space-7) var(--space-5) var(--space-5);
		// Abgeschnittene Ecken wie bei einem Kleideretikett.
		clip-path: polygon(14% 0, 86% 0, 100% 2.5rem, 100% 100%, 0 100%, 0 2.5rem);
		background: linear-gradient(160deg, #fbe7a6, #e9b04a);
		color: var(--on-light);
		text-align: center;
		transform-origin: 50% 1.4rem;

		// Das Loch für den Faden.
		&::before {
			position: absolute;
			top: 0.9rem;
			left: calc(50% - 0.5rem);
			width: 1rem;
			height: 1rem;
			border-radius: 50%;
			background: var(--on-light);
			content: '';
		}

		&:hover {
			animation: swing 900ms ease-out;
		}
	}

	dd {
		margin: 0;
		font-family: var(--font-display);
		font-size: var(--heading-s);
		font-weight: 500;
		line-height: var(--leading-heading);
		overflow-wrap: anywhere;
	}

	ul {
		display: grid;
		grid-template-columns: repeat(auto-fit, minmax(min(100%, 14rem), 1fr));
		gap: var(--space-7) var(--space-6);
		margin-top: var(--space-6);
		text-align: center;

		p {
			color: var(--ink-soft);
		}
	}

	// Dreht sich beim Berühren wie ein Knopf, der festgenäht wird.
	.button-photo {
		width: min(100%, 15rem);
		aspect-ratio: 1;
		margin: 0 auto var(--space-4);
		border: 0.6rem solid var(--tape);
		border-radius: 50%;
		transition: rotate var(--motion-slow);

		li:hover & {
			rotate: 8deg;
		}
	}

	.visit {
		margin-top: var(--space-section);
		padding-block: var(--space-section);

		p {
			margin-top: var(--space-3);
			color: var(--on-green-soft);
			font-size: var(--text-l);
		}
	}

	.actions {
		display: flex;
		flex-wrap: wrap;
		gap: var(--space-3);
		margin-top: var(--space-5);
	}

	@keyframes swing {
		25% {
			transform: rotate(-4deg);
		}

		55% {
			transform: rotate(3deg);
		}

		80% {
			transform: rotate(-1deg);
		}
	}
</style>
