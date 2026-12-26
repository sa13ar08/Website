<script lang="ts">
	import { untrack } from 'svelte';
	import { page } from '$app/state';
	import { findWork } from '#lib/alterations.ts';
	import { TOPICS } from '#lib/appointments.ts';
	import ActionForm from '#lib/components/ActionForm.svelte';
	import BookingConfirmation from '#lib/components/BookingConfirmation.svelte';
	import ChoiceField from '#lib/components/ChoiceField.svelte';
	import FormField from '#lib/components/FormField.svelte';
	import TapeProgress from '#lib/components/TapeProgress.svelte';
	import TextAreaField from '#lib/components/TextAreaField.svelte';
	import { CONTACT, SITE_NAME } from '#lib/site.ts';
	import type { PageProps } from './$types';

	let { data, form }: PageProps = $props();

	// Von der Seite „Änderungen“ kommt die gewählte Arbeit mit.
	const work = untrack(() => findWork(page.url.searchParams.get('arbeit')));

	// Startwerte: die letzten Eingaben, falls es einen Fehler gab, sonst der erste freie Tag.
	let topic = $state(untrack(() => form?.values?.topic ?? (work ? 'Alteration' : '')));
	let date = $state(untrack(() => form?.values?.date || (data.days[0]?.date ?? '')));
	let time = $state(untrack(() => form?.values?.time ?? ''));

	const booked = $derived(form?.booked);
	const day = $derived(data.days.find((candidate) => candidate.date === date));
	const chosenTime = $derived(day?.times.find((candidate) => candidate.value === time));

	const steps = $derived([
		{ label: 'Anliegen', done: Boolean(booked || topic) },
		{ label: 'Zeit', done: Boolean(booked || chosenTime) },
		{ label: 'Kontakt', done: Boolean(booked) }
	]);
</script>

<svelte:head>
	<title>Termin vereinbaren | {SITE_NAME}</title>
	<meta name="description" content="Vereinbaren Sie einen Termin: Maße nehmen, Beratung, Anprobe oder Änderung." />
</svelte:head>

<div class="wrap">
	<TapeProgress {steps} />

	{#if booked}
		<BookingConfirmation {...booked} />
	{:else}
		<div>
			<h1>Termin vereinbaren</h1>
			<p class="lead">Sagen Sie uns, worum es geht, und wählen Sie eine freie Zeit.</p>
		</div>

		{#if data.days.length === 0}
			<p>Zurzeit ist kein Termin frei. Bitte rufen Sie uns an: <a href={CONTACT.phoneLink}>{CONTACT.phone}</a></p>
		{:else}
			<ActionForm submitLabel="Termin vereinbaren" message={form?.message}>
				<ChoiceField
					name="topic"
					legend="Worum geht es?"
					look="cards"
					options={TOPICS}
					bind:value={topic}
					error={form?.errors?.topic}
				/>
				<div class="message">
					<TextAreaField
						name="message"
						label={topic === 'Other' ? 'Ihr Anliegen' : 'Ihr Anliegen genauer (freiwillig)'}
						hint="Zum Beispiel: Die Hose ist am Bund zu weit."
						maxlength={1000}
						required={topic === 'Other'}
						value={form?.values?.message ?? work}
						error={form?.errors?.message}
					/>
				</div>

				<ChoiceField
					name="date"
					legend="Welcher Tag passt Ihnen?"
					look="days"
					options={data.days.map((d) => ({ value: d.date, label: d.weekday, hint: d.short }))}
					bind:value={date}
					error={form?.errors?.date}
				/>
				{#if day}
					{#key date}
						<ChoiceField
							name="time"
							legend="Um welche Uhrzeit?"
							look="times"
							options={day.times}
							bind:value={time}
							error={form?.errors?.time}
						/>
					{/key}
				{:else}
					<p>An diesem Tag ist nichts mehr frei. Bitte wählen Sie einen anderen.</p>
				{/if}

				<fieldset>
					<legend>Wie erreichen wir Sie?</legend>
					<div class="contact">
						<FormField
							name="name"
							label="Name"
							autocomplete="name"
							maxlength={200}
							required
							value={form?.values?.name ?? data.contact.name}
							error={form?.errors?.name}
						/>
						<FormField
							name="email"
							label="E-Mail-Adresse"
							type="email"
							autocomplete="email"
							maxlength={256}
							required
							value={form?.values?.email ?? data.contact.email}
							error={form?.errors?.email}
						/>
						<FormField
							name="phone"
							label="Telefon (freiwillig)"
							type="tel"
							autocomplete="tel"
							maxlength={30}
							value={form?.values?.phone ?? data.contact.phone}
							error={form?.errors?.phone}
						/>
					</div>
				</fieldset>

				<div>
					<p class="summary tabular" aria-live="polite">
						{#if day && chosenTime}
							Ihr Termin: {day.long}, {chosenTime.label} Uhr
						{:else}
							Bitte wählen Sie noch eine Uhrzeit.
						{/if}
					</p>
					<p class="privacy">
						Wir verwenden Ihre Angaben nur für diesen Termin. Mehr dazu unter
						<a href="/datenschutz">Datenschutz</a>.
					</p>
				</div>
			</ActionForm>
		{/if}
	{/if}
</div>

<style lang="scss">
	.wrap {
		--form-width: none;
		--form-gap: var(--space-6);

		display: grid;
		gap: var(--space-6);
		padding-block: var(--space-4) var(--space-section);
	}

	.lead {
		margin-top: var(--space-3);
		color: var(--ink-soft);
		font-size: var(--text-l);
	}

	.message {
		max-width: var(--column-list);
	}

	.contact {
		display: grid;
		grid-template-columns: repeat(auto-fit, minmax(min(100%, 16rem), 1fr));
		gap: var(--space-5);
		align-items: start;
	}

	.summary {
		font-size: var(--text-l);
		font-weight: 500;
	}

	.privacy {
		margin-top: var(--space-2);
		color: var(--ink-soft);
	}
</style>
