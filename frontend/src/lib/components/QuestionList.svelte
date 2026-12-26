<script lang="ts">
	import Disclosure from '#lib/components/Disclosure.svelte';
	import { QUESTIONS } from '#lib/home.ts';
</script>

<div class="columns">
	<h2 id="questions-title">Häufige Fragen</h2>
	<div>
		{#each QUESTIONS as { question, answer } (question)}
			<Disclosure name="fragen" title={question}><p>{answer}</p></Disclosure>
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

	p {
		max-width: var(--column-list);
		padding-bottom: var(--space-5);
		color: var(--ink-soft);
	}
</style>
