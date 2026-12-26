<script lang="ts">
	import type { Address } from '#lib/api-types.ts';
	import { countryName } from '#lib/countries.ts';

	let { address }: { address: Address } = $props();
</script>

<p>
	{address.firstName}
	{address.lastName}<br />
	{#if address.company}{address.company}<br />{/if}
	{address.street}<br />
	{#if address.addressLine2}{address.addressLine2}<br />{/if}
	{address.postalCode}
	{address.city}<br />
	{countryName(address.countryCode)}
</p>

<style>
	p {
		overflow-wrap: anywhere;
	}
</style>
