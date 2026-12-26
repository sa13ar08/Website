<script lang="ts">
	import { CONTACT } from '#lib/site.ts';

	interface Props {
		/** Ausgeschriebener Tag, z. B. "Dienstag, 29. Dezember 2026". */
		day: string;
		time: string;
		topic: string;
	}

	let { day, time, topic }: Props = $props();

	/** Nach oben gleiten und die Überschrift fokussieren, damit Screenreader sie sofort vorlesen. */
	function announce(heading: HTMLElement) {
		heading.focus({ preventScroll: true });
		scrollTo({ top: 0 });
	}
</script>

<div class="confirmation">
	<svg viewBox="0 0 48 48" aria-hidden="true">
		<circle cx="24" cy="24" r="22" pathLength="1" />
		<path d="M14 25l7 7 14-15" pathLength="1" />
	</svg>

	<h1 tabindex="-1" {@attach announce}>Ihr Termin ist eingetragen</h1>

	<p class="when tabular">{day}, {time} Uhr</p>
	<p>Anliegen: {topic}</p>
	<p>
		Bitte notieren Sie sich den Termin. Wenn Ihnen etwas dazwischenkommt, geben Sie uns kurz
		Bescheid: <a href={CONTACT.phoneLink}>{CONTACT.phone}</a>
	</p>
	<a class="button" href="/">Zur Startseite</a>
</div>

<style lang="scss">
	.confirmation {
		display: grid;
		justify-items: start;
		gap: var(--space-4);
		max-width: var(--column-list);
	}

	svg {
		width: var(--space-8);
		fill: none;
		stroke: var(--accent);
		stroke-linecap: round;
		stroke-linejoin: round;
		stroke-width: 2;
	}

	// Erst zeichnet sich der Kreis, dann das Häkchen.
	circle,
	path {
		stroke-dasharray: 1;
		animation: draw var(--motion-slow) backwards;
	}

	path {
		animation-delay: 300ms;
	}

	h1:focus {
		outline: none;
	}

	.when {
		font-size: var(--text-xl);
		font-weight: 500;
	}

	@keyframes draw {
		from {
			stroke-dashoffset: 1;
		}
	}
</style>
