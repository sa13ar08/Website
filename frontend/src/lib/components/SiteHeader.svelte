<script lang="ts">
	interface Props {
		signedIn: boolean;
		/** Helle Schrift für Seiten, die mit einer grünen Fläche beginnen. */
		onGreen?: boolean;
	}

	let { signedIn, onGreen = false }: Props = $props();
</script>

<header class={{ 'on-green': onGreen }}>
	<div class="wrap">
		<a class="brand" href="/">
			<span class="name">Haidar's</span>
			<span>Änderungsschneiderei</span>
		</a>

		<nav aria-label="Konto">
			{#if signedIn}
				<a href="/konto">Konto</a>
			{:else}
				<a href="/anmelden">Anmelden</a>
			{/if}
		</nav>

		<nav class="main" aria-label="Hauptmenü">
			<a href="/#stuecke">Kleidung</a>
			<a href="/#stoffe">Stoffe</a>
			<a href="/#ablauf">Ablauf</a>
		</nav>
	</div>
</header>

<style lang="scss">
	.on-green {
		background: var(--green);
		color: var(--paper);
	}

	.wrap {
		display: flex;
		flex-wrap: wrap;
		align-items: center;
		justify-content: space-between;
		gap: 8px 16px;
		padding-block: 24px;
	}

	a {
		text-decoration: none;
	}

	.brand {
		display: flex;
		flex-direction: column;
		font-size: 1rem;
		line-height: 1.3;
	}

	.name {
		font-size: 1.75rem;
		font-weight: 500;
		line-height: 1.1;
	}

	nav {
		display: flex;
		flex-wrap: wrap;
		gap: 0 28px;

		a {
			line-height: var(--touch);

			&:hover {
				text-decoration: underline;
				text-decoration-thickness: 1px;
			}
		}
	}

	.main {
		flex: 1 0 100%;
	}
</style>
