<script lang="ts">
	import type { SaveAddress } from '#lib/api-types.ts';
	import ActionForm from '#lib/components/ActionForm.svelte';
	import FormField from '#lib/components/FormField.svelte';
	import SelectField from '#lib/components/SelectField.svelte';
	import { COUNTRIES } from '#lib/countries.ts';

	interface Props {
		/** Gespeicherte Adresse oder die letzten Eingaben. */
		values: Partial<SaveAddress>;
		errors?: Record<string, string>;
		message?: string;
		/** Die Standardadresse lässt sich nicht abwählen, dort entfällt das Kästchen. */
		canSetDefault: boolean;
	}

	let { values, errors = {}, message, canSetDefault }: Props = $props();
</script>

<ActionForm submitLabel="Adresse speichern" {message}>
	<div class="pair">
		<FormField
			name="firstName"
			label="Vorname"
			autocomplete="given-name"
			maxlength={100}
			required
			value={values.firstName}
			error={errors.firstName}
		/>
		<FormField
			name="lastName"
			label="Nachname"
			autocomplete="family-name"
			maxlength={100}
			required
			value={values.lastName}
			error={errors.lastName}
		/>
	</div>
	<FormField
		name="company"
		label="Firma (freiwillig)"
		autocomplete="organization"
		maxlength={150}
		value={values.company}
		error={errors.company}
	/>
	<FormField
		name="street"
		label="Straße und Hausnummer"
		autocomplete="address-line1"
		maxlength={150}
		required
		value={values.street}
		error={errors.street}
	/>
	<FormField
		name="addressLine2"
		label="Adresszusatz (freiwillig)"
		hint="Zum Beispiel Stiege, Stock oder Tür."
		autocomplete="address-line2"
		maxlength={150}
		value={values.addressLine2}
		error={errors.addressLine2}
	/>
	<div class="pair city">
		<FormField
			name="postalCode"
			label="Postleitzahl"
			autocomplete="postal-code"
			inputmode="numeric"
			maxlength={10}
			required
			value={values.postalCode}
			error={errors.postalCode}
		/>
		<FormField
			name="city"
			label="Ort"
			autocomplete="address-level2"
			maxlength={100}
			required
			value={values.city}
			error={errors.city}
		/>
	</div>
	<SelectField
		name="countryCode"
		label="Land"
		autocomplete="country"
		options={COUNTRIES}
		value={values.countryCode ?? 'AT'}
		error={errors.countryCode}
	/>

	{#if canSetDefault}
		<label class="check">
			<input type="checkbox" name="isDefault" checked={values.isDefault} />
			Als Standardadresse verwenden
		</label>
	{:else}
		<p>Das ist Ihre Standardadresse.</p>
	{/if}

	{#snippet secondary()}
		<a class="button button-outline" href="/konto/adressen">Abbrechen</a>
	{/snippet}
</ActionForm>

<style lang="scss">
	@use '../../styles/breakpoints' as *;

	.pair {
		display: grid;
		gap: var(--space-5);
		align-items: start;

		@media (min-width: $tablet) {
			grid-template-columns: 1fr 1fr;
		}
	}

	.city {
		grid-template-columns: 8rem 1fr;
	}

	.check {
		display: flex;
		align-items: center;
		gap: var(--space-3);
		min-height: var(--touch);
		cursor: pointer;
	}

	input {
		flex: none;
		width: 1.25rem;
		height: 1.25rem;
		margin: 0;
		accent-color: var(--accent);
	}

	p {
		color: var(--ink-soft);
	}
</style>
