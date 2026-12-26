<script lang="ts">
	import Icon from '#lib/components/Icon.svelte';
	import ThemeToggle from '#lib/components/ThemeToggle.svelte';
	import { MAIN_LINKS, SITE_NAME, START } from '#lib/site.ts';
	import type { Theme } from '#lib/theme.ts';

	interface Props {
		theme: Theme;
		signedIn: boolean;
		/** Helle Schrift für Seiten, die mit einer grünen Fläche beginnen. */
		onGreen?: boolean;
	}

	let { theme, signedIn, onGreen = false }: Props = $props();

	let open = $state(false);
	let toggle: HTMLButtonElement;

	const close = () => (open = false);
	const account = $derived(
		signedIn ? { label: 'Konto', href: '/konto' } : { label: 'Anmelden', href: '/anmelden' }
	);

	function closeWithEscape(event: KeyboardEvent) {
		if (event.key !== 'Escape' || !open) return;
		close();
		toggle.focus();
	}
</script>

<svelte:window onkeydown={closeWithEscape} />

<header class={{ 'on-green': onGreen }}>
	<div class="wrap">
		<a class="brand" href="/" aria-label="{SITE_NAME}, zur Startseite" onclick={close}>
			<span class="name">Haidar's</span>
			<span>Änderungsschneiderei</span>
		</a>

		<div class="controls">
			<ThemeToggle {theme} />
			<button
				class="toggle"
				type="button"
				aria-expanded={open}
				aria-controls="menu"
				bind:this={toggle}
				onclick={() => (open = !open)}
			>
				<Icon name={open ? 'close' : 'menu'} />
				<span>Menü</span>
			</button>
		</div>

		<div id="menu" class={{ open }}>
			<nav aria-label="Hauptmenü">
				<ul>
					{#each MAIN_LINKS as link (link.href)}
						<li><a class="link" href={link.href} onclick={close}>{link.label}</a></li>
					{/each}
				</ul>
			</nav>
			<div class="actions">
				<a class="link" href={account.href} onclick={close}>{account.label}</a>
				<a class={['button', onGreen && 'button-ghost']} href={START.href} onclick={close}>
					{START.label}
				</a>
			</div>
		</div>
	</div>
</header>

<style lang="scss">
	@use '../../styles/breakpoints' as *;

	.on-green {
		background: var(--section);
		color: var(--on-green);
	}

	.wrap {
		display: flex;
		flex-wrap: wrap;
		align-items: center;
		justify-content: space-between;
		gap: var(--space-4) var(--space-5);
		padding-block: var(--space-5);
	}

	.brand {
		display: flex;
		flex-direction: column;
		font-family: var(--font-display);
		font-size: 0.9375rem;
		font-stretch: 84%;
		font-weight: 500;
		line-height: 1.25;
		text-decoration: none;
	}

	// Beide Zeilen sind gleich breit, wie die Zeilen der Überschrift auf der Startseite.
	.name {
		font-size: 1.3235rem;
		font-stretch: 150%;
		font-weight: 600;
		line-height: 1;
	}

	.controls {
		display: flex;
		gap: var(--space-2);
	}

	.toggle {
		display: inline-flex;
		align-items: center;
		gap: var(--space-2);
		min-height: var(--touch);
		padding-inline: var(--space-3);
		border: 1px solid currentColor;
		border-radius: var(--radius-s);
		background: transparent;
		cursor: pointer;
	}

	// Sehr schmale Geräte: Das Symbol reicht, vorgelesen wird der Text trotzdem.
	@media (max-width: 22rem) {
		.toggle span {
			position: absolute;
			clip-path: inset(50%);
		}
	}

	#menu {
		display: none;
		flex: 1 0 100%;
		padding-top: var(--space-3);
		border-top: 1px solid currentColor;

		&.open {
			display: block;
		}
	}

	ul .link {
		display: flex;
		font-size: var(--text-l);
	}

	.actions {
		display: flex;
		flex-wrap: wrap;
		align-items: center;
		gap: var(--space-3) var(--space-5);
		margin-top: var(--space-3);
	}

	// Ohne JavaScript lässt sich das Menü nicht öffnen, dann ist es immer sichtbar.
	@media (scripting: none) {
		.toggle {
			display: none;
		}

		#menu {
			display: block;
		}
	}

	@media (min-width: $desktop) {
		.toggle {
			display: none;
		}

		.controls {
			order: 1;
		}

		.wrap {
			column-gap: clamp(var(--space-4), 1.8vw, var(--space-5));
			// Auf Tablets etwas kleiner, damit alles in eine Zeile passt.
			font-size: clamp(var(--text-xs), 1.7vw, var(--text-m));
			white-space: nowrap;
		}

		#menu,
		#menu.open {
			display: flex;
			flex: 1;
			align-items: center;
			justify-content: space-between;
			gap: var(--space-4);
			padding: 0;
			border: 0;
		}

		ul {
			display: flex;
			gap: var(--space-4) clamp(var(--space-3), 1.6vw, var(--space-5));

			.link {
				font-size: inherit;
			}
		}

		.actions {
			gap: var(--space-4);
			margin: 0;
		}
	}
</style>
