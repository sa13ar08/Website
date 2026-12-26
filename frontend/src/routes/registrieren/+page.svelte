<script lang="ts">
	import AuthForm from '#lib/components/AuthForm.svelte';
	import FormField from '#lib/components/FormField.svelte';
	import { SITE_NAME } from '#lib/site.ts';
	import type { PageProps } from './$types';

	let { data, form }: PageProps = $props();
</script>

<svelte:head>
	<title>Konto anlegen | {SITE_NAME}</title>
</svelte:head>

<AuthForm title="Konto anlegen" submitLabel="Konto anlegen" message={form?.message}>
	<FormField
		name="firstName"
		label="Vorname"
		autocomplete="given-name"
		maxlength={100}
		required
		value={form?.values.firstName}
		error={form?.errors.firstName}
	/>
	<FormField
		name="lastName"
		label="Nachname"
		autocomplete="family-name"
		maxlength={100}
		required
		value={form?.values.lastName}
		error={form?.errors.lastName}
	/>
	<FormField
		name="email"
		label="E-Mail-Adresse"
		type="email"
		autocomplete="username"
		maxlength={256}
		required
		value={form?.values.email}
		error={form?.errors.email}
	/>
	<FormField
		name="password"
		label="Passwort"
		hint="Mindestens 12 Zeichen. Ein kurzer Satz ist leicht zu merken."
		type="password"
		autocomplete="new-password"
		minlength={12}
		maxlength={128}
		required
		error={form?.errors.password}
	/>

	{#snippet footer()}
		Sie haben schon ein Konto? <a href="/anmelden{data.query}">Anmelden</a>
	{/snippet}
</AuthForm>
