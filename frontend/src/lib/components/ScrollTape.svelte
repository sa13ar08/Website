<!-- Ein Maßband am Rand rollt sich beim Scrollen ab und zeigt, wie weit man auf der Seite ist. -->
<div aria-hidden="true"></div>

<style lang="scss">
	@use '../../styles/breakpoints' as *;

	div {
		display: none;
	}

	// Browser ohne diese Technik und Geräte mit „weniger Bewegung“ zeigen das Band nicht.
	@supports (animation-timeline: scroll()) {
		@media (prefers-reduced-motion: no-preference) {
			div {
				display: block;
				position: fixed;
				z-index: 2;
				inset-block: 0;
				inset-inline-end: 0;
				width: var(--space-2);
				// Lange und kurze Striche wie auf einem Maßband.
				background-image:
					repeating-linear-gradient(var(--on-light) 0 1.5px, transparent 1.5px 6.25rem),
					repeating-linear-gradient(var(--on-light) 0 1.5px, transparent 1.5px 0.625rem);
				background-position: right;
				background-repeat: no-repeat;
				background-size:
					100% 100%,
					45% 100%;
				background-color: var(--tape);
				pointer-events: none;
				animation: unroll linear both;
				animation-timeline: scroll(root);

				@media (min-width: $desktop) {
					width: var(--space-5);
				}
			}
		}
	}

	@keyframes unroll {
		from {
			clip-path: inset(0 0 100% 0);
		}

		to {
			clip-path: inset(0);
		}
	}
</style>
