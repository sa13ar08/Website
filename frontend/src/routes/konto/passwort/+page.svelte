<script lang="ts">
	import ActionForm from '#lib/components/ActionForm.svelte';
	import FormField from '#lib/components/FormField.svelte';
	import { SITE_NAME } from '#lib/site.ts';
	import type { PageProps } from './$types';

	let { form }: PageProps = $props();
</script>

<svelte:head>
	<title>Passwort ändern | {SITE_NAME}</title>
</svelte:head>

<h1>Passwort ändern</h1>

<ActionForm submitLabel="Passwort ändern" message={form?.message} success={form?.success} reset>
	<FormField
		name="currentPassword"
		label="Aktuelles Passwort"
		type="password"
		autocomplete="current-password"
		maxlength={128}
		required
		error={form?.errors?.currentPassword}
	/>
	<FormField
		name="newPassword"
		label="Neues Passwort"
		hint="Mindestens 12 Zeichen. Ein kurzer Satz ist leicht zu merken."
		type="password"
		autocomplete="new-password"
		minlength={12}
		maxlength={128}
		required
		error={form?.errors?.newPassword}
	/>
</ActionForm>
