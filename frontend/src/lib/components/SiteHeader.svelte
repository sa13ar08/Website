<script lang="ts">
	import Icon from '#lib/components/Icon.svelte';
	import { MAIN_LINKS, SITE_NAME, START } from '#lib/site.ts';

	interface Props {
		signedIn: boolean;
		/** Helle Schrift für Seiten, die mit einer grünen Fläche beginnen. */
		onGreen?: boolean;
	}

	let { signedIn, onGreen = false }: Props = $props();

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

		<button
			class="toggle"
			type="button"
			aria-expanded={open}
			aria-controls="menu"
			bind:this={toggle}
			onclick={() => (open = !open)}
		>
			<Icon name={open ? 'close' : 'menu'} />
			Menü
		</button>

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
		background: var(--green);
		color: var(--paper);
	}

	.wrap {
		display: flex;
		flex-wrap: wrap;
		align-items: center;
		justify-content: space-between;
		gap: var(--space-4) var(--space-6);
		padding-block: var(--space-5);
	}

	.brand {
		display: flex;
		flex-direction: column;
		font-size: var(--text-xs);
		line-height: 1.3;
		text-decoration: none;
	}

	.name {
		font-size: var(--text-xl);
		font-weight: 500;
		line-height: 1.1;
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

		#menu,
		#menu.open {
			display: flex;
			flex: 1;
			align-items: center;
			justify-content: space-between;
			gap: var(--space-6);
			padding: 0;
			border: 0;
		}

		ul {
			display: flex;
			gap: var(--space-5);

			.link {
				font-size: inherit;
			}
		}

		.actions {
			margin: 0;
		}
	}
</style>
