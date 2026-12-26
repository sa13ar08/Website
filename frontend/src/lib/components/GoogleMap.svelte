<script lang="ts">
	import Icon from '#lib/components/Icon.svelte';

	let { query }: { query: string } = $props();

	// Die Karte lädt erst nach einem Klick. Vorher erfährt Google nichts vom Besuch der Seite.
	let loaded = $state(false);

	const place = $derived(encodeURIComponent(query));
</script>

<div class="map">
	{#if loaded}
		<iframe
			title="Google Maps: Lage des Geschäfts"
			src="https://www.google.com/maps?q={place}&output=embed"
			referrerpolicy="no-referrer-when-downgrade"
			allowfullscreen
		></iframe>
	{:else}
		<div class="consent">
			<h2>Karte anzeigen</h2>
			<p>
				Die Karte kommt von Google Maps. Beim Laden werden Daten wie Ihre IP-Adresse an Google
				übertragen. Mehr dazu unter <a href="/datenschutz">Datenschutz</a>.
			</p>
			<button class="button" type="button" onclick={() => (loaded = true)}>Google Maps laden</button>
		</div>
	{/if}
</div>
<a
	class="link"
	href="https://www.google.com/maps/search/?api=1&query={place}"
	target="_blank"
	rel="noreferrer"
>
	In Google Maps öffnen <Icon name="right" />
</a>

<style lang="scss">
	@use '../../styles/breakpoints' as *;

	.map {
		display: grid;
		min-height: 26rem;
		background: var(--paper-shade);

		@media (min-width: $desktop) {
			min-height: 36rem;
		}
	}

	iframe {
		width: 100%;
		height: 100%;
		border: 0;
	}

	.consent {
		display: grid;
		justify-items: start;
		align-content: center;
		gap: var(--space-4);
		max-width: var(--column-form);
		margin: auto;
		padding: var(--space-5);
	}

	h2 {
		font-size: var(--heading-s);
	}

	// Ohne JavaScript bleibt der Link unter der Karte.
	@media (scripting: none) {
		button {
			display: none;
		}
	}
</style>
