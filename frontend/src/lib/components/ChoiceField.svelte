<script lang="ts">
	interface Props {
		name: string;
		legend: string;
		options: { value: string; label: string; hint?: string }[];
		value: string;
		error?: string;
		/** cards: mit Erklärung, days: wischbare Tage, times: kurze Uhrzeiten. */
		look: 'cards' | 'days' | 'times';
	}

	let { name, legend, options, value = $bindable(), error, look }: Props = $props();
</script>

<!-- tabindex, damit das Formular bei einem Fehler hierher springen kann. -->
<fieldset
	role="radiogroup"
	aria-labelledby="{name}-legend"
	aria-invalid={error ? 'true' : undefined}
	aria-describedby={error ? `${name}-error` : undefined}
	tabindex="-1"
>
	<legend id="{name}-legend">{legend}</legend>
	{#if error}
		<p id="{name}-error">{error}</p>
	{/if}
	<div class={['options', look]}>
		{#each options as option, index (option.value)}
			<label style:--index={index}>
				<input
					class="visually-hidden"
					type="radio"
					{name}
					value={option.value}
					bind:group={value}
					required
				/>
				<span class="label">{option.label}</span>
				{#if option.hint}<span class="hint">{option.hint}</span>{/if}
			</label>
		{/each}
	</div>
</fieldset>

<style lang="scss">
	@use '../../styles/breakpoints' as *;

	p {
		margin-bottom: var(--space-3);
		color: var(--error);
	}

	.options {
		display: grid;
		gap: var(--space-3);
	}

	.cards {
		grid-template-columns: repeat(auto-fit, minmax(10rem, 1fr));
	}

	.times {
		grid-template-columns: repeat(auto-fill, minmax(5rem, 1fr));
	}

	// Smartphone: eine Reihe zum Wischen. Der Rand lässt Platz für den Fokusrahmen.
	.days {
		grid-auto-columns: 5.5rem;
		grid-auto-flow: column;
		margin: calc(-1 * var(--space-2));
		padding: var(--space-2);
		overflow-x: auto;
		scroll-snap-type: x proximity;

		@media (min-width: $tablet) {
			grid-template-columns: repeat(auto-fill, minmax(5.5rem, 1fr));
			grid-auto-flow: row;
		}
	}

	label {
		position: relative;
		display: flex;
		flex-direction: column;
		justify-content: center;
		min-height: var(--field);
		padding: var(--space-2) var(--space-3);
		border: 1px solid var(--line);
		border-radius: var(--radius-m);
		background: var(--surface);
		line-height: 1.3;
		scroll-snap-align: center;
		cursor: pointer;
		transition:
			background-color var(--motion),
			border-color var(--motion),
			color var(--motion),
			transform var(--motion);

		&:hover {
			border-color: var(--ink-soft);
		}

		&:active {
			transform: scale(0.97);
		}

		&:has(:checked) {
			border-color: var(--button);
			background: var(--button);
			color: var(--on-button);

			.hint {
				color: var(--on-button-soft);
			}
		}

		&:has(:focus-visible) {
			outline: 2px solid var(--ink);
			outline-offset: 2px;
		}
	}

	.cards label {
		padding: var(--space-4);
	}

	.days label,
	.times label {
		align-items: center;
		padding-inline: var(--space-1);
		white-space: nowrap;
	}

	// Die Uhrzeiten erscheinen nacheinander, sobald ein anderer Tag gewählt wird.
	.times label {
		animation: rise var(--motion) backwards;
		animation-delay: calc(var(--index) * 15ms);
	}

	.label {
		font-weight: 600;
	}

	.hint {
		color: var(--ink-soft);
		font-size: var(--text-s);
		transition: color var(--motion);
	}

	@keyframes rise {
		from {
			opacity: 0;
			transform: translateY(var(--space-2));
		}
	}
</style>
