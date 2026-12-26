<script lang="ts">
	import { flushSync, untrack } from 'svelte';
	import { prefersReducedMotion } from 'svelte/motion';
	import Icon from '#lib/components/Icon.svelte';
	import { THEME_COOKIE, type Theme } from '#lib/theme.ts';

	/** theme ist die Ansicht beim Laden der Seite, danach entscheidet der Knopf. */
	let { theme }: { theme: Theme } = $props();

	let current = $state(untrack(() => theme));
	const next = $derived<Theme>(current === 'night' ? 'day' : 'night');

	function apply() {
		current = next;
		flushSync();
		document.documentElement.dataset.theme = current;
		// Ohne Ablaufdatum: Beim nächsten Öffnen des Browsers beginnt die Seite wieder bei Nacht.
		document.cookie = `${THEME_COOKIE}=${current}; path=/; samesite=lax`;
	}

	/** Blendet weich um, wenn der Browser das kann. */
	function toggle() {
		if (prefersReducedMotion.current || !('startViewTransition' in document)) apply();
		else document.startViewTransition(apply);
	}
</script>

<button type="button" onclick={toggle}>
	<Icon name={next === 'day' ? 'sun' : 'moon'} />
	<span class="hidden">Zu</span>
	<span class="label">{next === 'day' ? 'Tag' : 'Nacht'}</span>
	<span class="hidden">wechseln</span>
</button>

<style lang="scss">
	button {
		position: relative;
		display: inline-flex;
		align-items: center;
		justify-content: center;
		gap: var(--space-2);
		min-width: var(--touch);
		min-height: var(--touch);
		padding-inline: var(--space-2);
		border: 1px solid currentColor;
		border-radius: var(--radius-s);
		background: transparent;
		cursor: pointer;
		transition: background-color var(--motion);

		&:hover {
			background: color-mix(in srgb, currentColor 15%, transparent);
		}
	}

	// Kleine Bildschirme: nur Sonne oder Mond, vorgelesen wird der ganze Satz.
	.hidden,
	.label {
		position: absolute;
		clip-path: inset(50%);
		white-space: nowrap;
	}

	@media (min-width: 72rem) {
		.label {
			position: static;
			clip-path: none;
		}
	}

	// Umschalten braucht JavaScript.
	@media (scripting: none) {
		button {
			display: none;
		}
	}
</style>
