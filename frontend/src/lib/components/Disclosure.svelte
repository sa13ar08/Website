<script lang="ts">
	import type { Snippet } from 'svelte';
	import Icon from '#lib/components/Icon.svelte';

	interface Props {
		/** Von allen mit demselben Namen ist immer nur einer offen. */
		name: string;
		title: string;
		open?: boolean;
		children: Snippet;
	}

	let { name, title, open = false, children }: Props = $props();
</script>

<!-- Aufklappbarer Bereich, funktioniert auch ohne JavaScript. -->
<details {name} {open}>
	<summary>{title} <Icon name="down" /></summary>
	{@render children()}
</details>

<style lang="scss">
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
</style>
