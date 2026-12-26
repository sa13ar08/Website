<script lang="ts">
	import { SITE_NAME } from '#lib/site.ts';
	import type { PageProps } from './$types';

	let { data }: PageProps = $props();
</script>

<svelte:head>
	<title>Ihr Konto | {SITE_NAME}</title>
</svelte:head>

<h1>Guten Tag, {data.profile.firstName}</h1>

<div class="panels">
	<section class="panel-white" aria-labelledby="profile-title">
		<h2 id="profile-title">Persönliche Daten</h2>
		<p>
			{data.profile.firstName}
			{data.profile.lastName}<br />
			{data.profile.email}<br />
			{data.profile.phone ?? 'Keine Telefonnummer hinterlegt'}
		</p>
		<a class="action" href="/konto/profil">Profil bearbeiten</a>
	</section>

	<section class="panel-white" aria-labelledby="appointment-title">
		<h2 id="appointment-title">Termin</h2>
		<p>Maße nehmen, Beratung, Anprobe oder Änderung: Suchen Sie sich eine freie Zeit aus.</p>
		<a class="action" href="/termin">Termin vereinbaren</a>
	</section>
</div>

<style lang="scss">
	.panels {
		display: grid;
		grid-template-columns: repeat(auto-fit, minmax(min(100%, 18rem), 1fr));
		gap: var(--space-5);
	}

	section {
		display: flex;
		flex-direction: column;
		align-items: flex-start;
		gap: var(--space-3);
	}

	h2 {
		font-size: var(--text-xl);
		font-weight: 500;
		letter-spacing: 0;
	}

	p {
		overflow-wrap: anywhere;
	}

	// Der Link steht in beiden Feldern unten, auch wenn ein Text länger ist.
	.action {
		margin-top: auto;
	}
</style>
