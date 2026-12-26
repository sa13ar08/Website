/** Anliegen für einen Termin. Die Werte entsprechen AppointmentTopic im Backend. */
export const TOPICS = [
	{ value: 'Measuring', label: 'Maße nehmen', hint: 'Für Hose, Mantel oder Weste' },
	{ value: 'Consultation', label: 'Beratung', hint: 'Zu Stoff, Schnitt und Details' },
	{ value: 'Fitting', label: 'Anprobe', hint: 'Ein Stück anprobieren, das wir für Sie schneidern' },
	{ value: 'Alteration', label: 'Änderung', hint: 'Ein vorhandenes Stück anpassen' },
	{ value: 'Other', label: 'Etwas anderes', hint: 'Bitte unten kurz beschreiben' }
];

export const topicLabel = (value: string): string =>
	TOPICS.find((topic) => topic.value === value)?.label ?? value;
