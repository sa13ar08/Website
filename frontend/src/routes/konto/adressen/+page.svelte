<script lang="ts">
	import { enhance, type SubmitFunction } from '$app/forms';
	import AddressBlock from '#lib/components/AddressBlock.svelte';
	import { SITE_NAME } from '#lib/site.ts';
	import type { PageProps } from './$types';

	let { data, form }: PageProps = $props();

	let notice: HTMLElement | null;

	// Der angeklickte Knopf ist danach oft verschwunden, deshalb bekommt die Meldung den Fokus.
	const submit: SubmitFunction = () =>
		async ({ update }) => {
			await update();
			// Nach einer Weiterleitung zur Anmeldung gibt es die Meldung nicht mehr.
			notice?.focus();
		};
</script>

<svelte:head>
	<title>Adressen | {SITE_NAME}</title>
</svelte:head>

<h1>Adressen</h1>

<p class={{ notice: true, error: form?.message }} role="status" tabindex="-1" bind:this={notice}>
	{form?.message ?? form?.success}
</p>

{#if data.addresses.length > 0}
	<ul class="addresses">
		{#each data.addresses as address (address.id)}
			{const context = $derived(`${address.street}, ${address.city}`)}
			<li class="panel-white">
				{#if address.isDefault}<p class="default">Standardadresse</p>{/if}
				<AddressBlock {address} />

				<div class="actions">
					<a class="action" href="/konto/adressen/{address.id}">
						Bearbeiten<span class="visually-hidden">: {context}</span>
					</a>

					{#if !address.isDefault}
						<form method="POST" action="?/standard" {@attach enhance(submit)}>
							<input type="hidden" name="id" value={address.id} />
							<button class="action">
								Als Standard<span class="visually-hidden">: {context}</span>
							</button>
						</form>
					{/if}

					<!-- Aufklappen als Rückfrage: funktioniert auch ohne JavaScript. -->
					<details>
						<summary class="action">
							<span class="closed">Löschen</span><span class="opened">Abbrechen</span>
							<span class="visually-hidden">: {context}</span>
						</summary>
						<form method="POST" action="?/loeschen" {@attach enhance(submit)}>
							<input type="hidden" name="id" value={address.id} />
							<button class="button delete">
								Endgültig löschen<span class="visually-hidden">: {context}</span>
							</button>
						</form>
					</details>
				</div>
			</li>
		{/each}
	</ul>
{:else}
	<p>Sie haben noch keine Adresse gespeichert.</p>
{/if}

<div><a class="button" href="/konto/adressen/neu">Adresse hinzufügen</a></div>

<style lang="scss">
	.notice {
		padding: var(--space-3) var(--space-4);
		border: 1px solid var(--accent);
		border-radius: var(--radius-s);

		&:empty {
			display: none;
		}
	}

	.error {
		border-color: var(--error);
		color: var(--error);
	}

	.addresses {
		display: grid;
		grid-template-columns: repeat(auto-fill, minmax(min(100%, 20rem), 1fr));
		gap: var(--space-5);
	}

	li {
		display: flex;
		flex-direction: column;
	}

	.default {
		margin-bottom: var(--space-2);
		color: var(--accent);
		font-weight: 600;
	}

	.actions {
		display: flex;
		flex-wrap: wrap;
		align-items: flex-start;
		gap: 0 var(--space-5);
		margin-top: auto;
		padding-top: var(--space-3);
	}

	summary {
		list-style: none;

		&::-webkit-details-marker {
			display: none;
		}
	}

	details[open] .closed,
	details:not([open]) .opened {
		display: none;
	}

	.delete {
		margin-top: var(--space-2);
		border-color: var(--error-fill);
		background: var(--error-fill);
		color: var(--on-green);

		&:hover {
			background: color-mix(in srgb, var(--error-fill) 85%, black);
		}
	}
</style>
