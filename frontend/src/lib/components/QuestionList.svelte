<script lang="ts">
	import Icon from '#lib/components/Icon.svelte';
	import { QUESTIONS } from '#lib/home.ts';
</script>

<div class="columns">
	<h2 id="questions-title">Häufige Fragen</h2>
	<div>
		{#each QUESTIONS as { question, answer } (question)}
			<!-- Derselbe Name: Es ist immer nur eine Antwort offen. -->
			<details name="fragen">
				<summary>{question} <Icon name="down" /></summary>
				<p>{answer}</p>
			</details>
		{/each}
	</div>
</div>

<style lang="scss">
	@use '../../styles/breakpoints' as *;

	.columns {
		display: grid;
		gap: var(--space-6) var(--space-8);

		@media (min-width: $desktop) {
			grid-template-columns: 1fr 1.6fr;
		}
	}

	details {
		interpolate-size: allow-keywords;
		border-bottom: 2px dashed var(--line);

		&::details-content {
			height: 0;
			overflow: clip;
			transition:
				height var(--motion),
				content-visibility var(--motion) allow-discrete;
		}

		&[open]::details-content {
			height: auto;
		}
	}

	summary {
		display: flex;
		align-items: center;
		justify-content: space-between;
		gap: var(--space-4);
		padding-block: var(--space-4);
		font-size: var(--text-xl);
		font-weight: 500;
		line-height: 1.3;
		cursor: pointer;

		&::-webkit-details-marker {
			display: none;
		}

		> :global(svg) {
			transition: rotate var(--motion);
		}
	}

	[open] summary > :global(svg) {
		rotate: 180deg;
	}

	p {
		max-width: var(--column-list);
		padding-bottom: var(--space-5);
		color: var(--ink-soft);
	}
</style>
