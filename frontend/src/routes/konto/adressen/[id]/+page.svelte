<script lang="ts">
	import AddressForm from '#lib/components/AddressForm.svelte';
	import { SITE_NAME } from '#lib/site.ts';
	import type { PageProps } from './$types';

	let { data, form }: PageProps = $props();
</script>

<svelte:head>
	<title>Adresse bearbeiten | {SITE_NAME}</title>
</svelte:head>

<h1>Adresse bearbeiten</h1>

<AddressForm
	values={form?.values ?? data.address}
	errors={form?.errors}
	message={form?.message}
	canSetDefault={!data.address.isDefault}
/>
