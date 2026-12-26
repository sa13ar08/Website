<script lang="ts">
	import { CONTACT } from '#lib/site.ts';
</script>

<!-- Adresse, Kontakt und Öffnungszeiten, für Startseite und Standortseite. -->
<div class="details">
	<address>
		{CONTACT.street}<br />
		{CONTACT.city}<br />
		<a href={CONTACT.phoneLink}>{CONTACT.phone}</a><br />
		<span>{CONTACT.email}</span>
	</address>
	<dl class="tabular">
		{#each CONTACT.openingHours as entry (entry.days)}
			<div>
				<dt>{entry.days}</dt>
				<dd>{entry.hours}</dd>
			</div>
		{/each}
	</dl>
</div>

<style lang="scss">
	.details {
		display: grid;
		gap: var(--space-5);
	}

	address {
		font-style: normal;
	}

	span {
		overflow-wrap: anywhere;
	}

	dl {
		margin: 0;

		div {
			display: flex;
			flex-wrap: wrap;
			justify-content: space-between;
			gap: 0 var(--space-4);
			padding-block: var(--space-2);
			border-top: 2px dashed var(--line);
		}
	}

	dd {
		margin: 0;
	}
</style>
