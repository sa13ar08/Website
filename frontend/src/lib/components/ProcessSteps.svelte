<script lang="ts">
	import Icon from '#lib/components/Icon.svelte';
	import { START } from '#lib/site.ts';

	let { signedIn }: { signedIn: boolean } = $props();

	const steps = [
		{ title: 'Gestalten', text: 'Kleidungsstück, Stoff, Schnitt und Details auswählen. Der Preis steht immer dabei.' },
		{ title: 'Messen', text: 'Maße Schritt für Schritt eingeben oder ein gespeichertes Profil verwenden.' },
		{ title: 'Anfertigen lassen', text: 'Alles noch einmal prüfen und bestellen. Den Stand sehen Sie in Ihrem Konto.' }
	];
</script>

<div class="columns">
	<div>
		<h2 id="process-title">Einmal messen, immer passend bestellen</h2>
		<p class="lead">
			Zu jedem Maß zeigen wir ein Bild und erklären, wo das Band anliegt. Ihr Maßprofil bleibt
			gespeichert und gilt für Hose, Mantel und Weste.
		</p>
		<div class="actions">
			<a class="button" href={START.href}>{START.label}</a>
			{#if !signedIn}
				<a class="link" href="/registrieren">Konto anlegen <Icon name="right" /></a>
			{/if}
		</div>
	</div>

	<ol>
		{#each steps as step, index (step.title)}
			<li>
				<span class="number tabular" aria-hidden="true">{index + 1}</span>
				<div>
					<h3>{step.title}</h3>
					<p>{step.text}</p>
				</div>
			</li>
		{/each}
	</ol>
</div>

<style lang="scss">
	@use '../../styles/breakpoints' as *;

	.columns {
		display: grid;
		gap: var(--space-7) var(--space-8);

		@media (min-width: $desktop) {
			grid-template-columns: 1fr 1fr;
		}
	}

	p {
		color: var(--ink-soft);
	}

	.lead {
		max-width: var(--column-text);
		margin-top: var(--space-5);
		font-size: var(--text-l);
	}

	.actions {
		display: flex;
		flex-wrap: wrap;
		align-items: center;
		gap: var(--space-4) var(--space-6);
		margin-top: var(--space-6);
	}

	li {
		display: flex;
		gap: var(--space-5);
		padding-block: var(--space-5);

		&:first-child {
			padding-top: 0;
		}

		& + li {
			border-top: 1px solid var(--line);
		}
	}

	.number {
		flex: 0 0 var(--space-6);
		font-size: var(--heading-m);
		font-weight: 300;
		line-height: 1;
	}
</style>
