// Lädt die Fotos aus src/lib/photos.json in hoher Auflösung nach static/photos.
// Aufruf im Ordner frontend: npm.cmd run photos
// Vorhandene Dateien bleiben unverändert. Zum Erneuern die Datei löschen und den Befehl wiederholen.
import { existsSync } from 'node:fs';
import { mkdir, readFile, writeFile } from 'node:fs/promises';

const root = new URL('../', import.meta.url);
const folder = new URL('static/photos/', root);
const photos = JSON.parse(await readFile(new URL('src/lib/photos.json', root), 'utf8'));

/** Unsplash liefert Ausschnitt, Größe und Format gleich passend. */
function photoUrl({ id, width, height, focus }, scale) {
	const url = new URL(id, 'https://images.unsplash.com');
	url.search = new URLSearchParams({
		w: Math.round(width * scale),
		h: Math.round(height * scale),
		fit: 'crop',
		fm: 'webp',
		q: 78,
		...(focus && {
			crop: 'focalpoint',
			'fp-x': focus.x,
			'fp-y': focus.y,
			'fp-z': focus.zoom
		})
	});
	return url;
}

async function download(name, photo, suffix, scale) {
	const file = new URL(`${name}${suffix}.webp`, folder);
	if (existsSync(file)) return;

	const response = await fetch(photoUrl(photo, scale));
	if (!response.ok) throw new Error(`${name}: Antwort ${response.status}`);
	await writeFile(file, Buffer.from(await response.arrayBuffer()));
	console.log(`${name}${suffix}.webp`);
}

await mkdir(folder, { recursive: true });

// Jedes Foto in voller und in halber Größe. Der Browser sucht sich die passende aus.
for (const [name, photo] of Object.entries(photos)) {
	await download(name, photo, '', 1);
	await download(name, photo, '-small', 0.5);
}

console.log(`Fertig: ${Object.keys(photos).length} Fotos liegen in static/photos.`);
