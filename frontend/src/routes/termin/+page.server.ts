import { topicLabel } from '#lib/appointments.ts';
import type { Appointment, AppointmentDay, Profile } from '#lib/api-types.ts';
import { formatDate, formatTime } from '#lib/format.ts';
import { callApi } from '#lib/server/api.ts';
import { readText, toErrorPage, toFormError } from '#lib/server/forms.ts';
import type { Actions, PageServerLoad } from './$types';

export const load: PageServerLoad = async (event) => {
	const [days, profile] = await Promise.all([
		callApi<AppointmentDay[]>(event, '/appointments/slots'),
		// Buchen geht auch ohne Konto. Wer angemeldet ist, muss weniger tippen.
		event.locals.accessToken ? callApi<Profile>(event, '/me').catch(() => null) : null
	]).catch(toErrorPage);

	return {
		days: days.map(({ date, times }) => ({
			date,
			...formatDate(date),
			times: times.map((time) => ({ value: time, label: formatTime(time) }))
		})),
		contact: {
			name: profile ? `${profile.firstName} ${profile.lastName}` : '',
			email: profile?.email ?? '',
			phone: profile?.phone ?? ''
		}
	};
};

export const actions: Actions = {
	default: async (event) => {
		const form = await event.request.formData();
		const values = {
			topic: readText(form, 'topic'),
			// Browser schicken Zeilenumbrüche als zwei Zeichen, gezählt wird aber nur eines.
			message: readText(form, 'message').replaceAll('\r\n', '\n'),
			date: readText(form, 'date'),
			time: readText(form, 'time'),
			name: readText(form, 'name'),
			email: readText(form, 'email'),
			phone: readText(form, 'phone')
		};

		try {
			const booked = await callApi<Appointment>(event, '/appointments', {
				method: 'POST',
				body: {
					topic: values.topic || null,
					message: values.message || null,
					date: values.date || null,
					time: values.time || null,
					name: values.name,
					email: values.email,
					phone: values.phone || null
				}
			});

			return {
				booked: {
					day: formatDate(booked.date).long,
					time: formatTime(booked.time),
					topic: topicLabel(booked.topic)
				}
			};
		} catch (cause) {
			return toFormError(cause, values);
		}
	}
};
