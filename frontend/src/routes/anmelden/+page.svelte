<script lang="ts">
	import AuthForm from '#lib/components/AuthForm.svelte';
	import FormField from '#lib/components/FormField.svelte';
	import { SITE_NAME } from '#lib/site.ts';
	import type { PageProps } from './$types';

	let { data, form }: PageProps = $props();
</script>

<svelte:head>
	<title>Anmelden | {SITE_NAME}</title>
</svelte:head>

<AuthForm title="Anmelden" submitLabel="Anmelden" message={form?.message}>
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
		type="password"
		autocomplete="current-password"
		maxlength={128}
		required
		error={form?.errors.password}
	/>

	{#snippet footer()}
		Noch kein Konto? <a href="/registrieren{data.query}">Konto anlegen</a>
	{/snippet}
</AuthForm>
