<script lang="ts">
	import ActionForm from '#lib/components/ActionForm.svelte';
	import FormField from '#lib/components/FormField.svelte';
	import { SITE_NAME } from '#lib/site.ts';
	import type { PageProps } from './$types';

	let { data, form }: PageProps = $props();

	const values = $derived(form?.values ?? data.profile);
</script>

<svelte:head>
	<title>Profil | {SITE_NAME}</title>
</svelte:head>

<h1>Profil</h1>

<ActionForm submitLabel="Speichern" message={form?.message} success={form?.success}>
	<FormField
		name="firstName"
		label="Vorname"
		autocomplete="given-name"
		maxlength={100}
		required
		value={values.firstName}
		error={form?.errors?.firstName}
	/>
	<FormField
		name="lastName"
		label="Nachname"
		autocomplete="family-name"
		maxlength={100}
		required
		value={values.lastName}
		error={form?.errors?.lastName}
	/>
	<FormField
		name="phone"
		label="Telefon (freiwillig)"
		hint="Für Rückfragen zu Ihren Maßen."
		type="tel"
		autocomplete="tel"
		maxlength={30}
		value={values.phone}
		error={form?.errors?.phone}
	/>
	<p>
		<strong>E-Mail-Adresse:</strong>
		{data.profile.email}<br />
		Sie lässt sich zurzeit nicht ändern.
	</p>
</ActionForm>

<style>
	p {
		color: var(--ink-soft);
		overflow-wrap: anywhere;
	}
</style>
