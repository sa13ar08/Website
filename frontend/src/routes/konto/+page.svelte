<script lang="ts">
	import { enhance } from '$app/forms';
	import { SITE_NAME } from '#lib/site.ts';
	import type { PageProps } from './$types';

	let { data }: PageProps = $props();
</script>

<svelte:head>
	<title>Ihr Konto | {SITE_NAME}</title>
</svelte:head>

<div class="wrap">
	<h1>Guten Tag, {data.profile.firstName}</h1>

	<dl>
		<div>
			<dt>Name</dt>
			<dd>{data.profile.firstName} {data.profile.lastName}</dd>
		</div>
		<div>
			<dt>E-Mail-Adresse</dt>
			<dd>{data.profile.email}</dd>
		</div>
	</dl>

	<form method="POST" action="?/abmelden" {@attach enhance()}>
		<button class="button">Abmelden</button>
	</form>
</div>

<style lang="scss">
	.wrap {
		padding-block: clamp(32px, 5vw, 72px) var(--section-gap);
	}

	h1 {
		overflow-wrap: anywhere;
	}

	dl {
		max-width: 640px;
		margin: 40px 0;
		border-top: 1px solid var(--line);

		div {
			display: flex;
			flex-wrap: wrap;
			gap: 0 24px;
			padding-block: 14px;
			border-bottom: 1px solid var(--line);
		}
	}

	dt {
		flex: 0 0 160px;
		color: var(--ink-soft);
	}

	dd {
		min-width: 0;
		margin: 0;
		overflow-wrap: anywhere;
	}
</style>
