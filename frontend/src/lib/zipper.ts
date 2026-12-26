/** Berechnet die Form eines waagrechten Reißverschlusses. Links vom Schieber ist er offen. */

/** Höhe des geschlossenen Reißverschlusses. */
export const CLOSED_HEIGHT = 56;

/** Abstand des Schiebers zum Fensterrand, ganz offen und ganz geschlossen. */
export const MARGIN = 48;

const TOOTH_PITCH = 14;
const TOOTH_WIDTH = 8;
const TOOTH_LENGTH = 15;
const CURVE_STEP = 12;

const clamp = (value: number) => Math.min(1, Math.max(0, value));
const smooth = (t: number) => t * t * (3 - 2 * t);
const mix = (from: number, to: number, t: number) => from + (to - from) * t;

/**
 * @param width Breite in Pixeln
 * @param content Höhe des Inhalts, der ganz offen sichtbar ist
 * @param progress 0 ist geschlossen, 1 ist offen
 */
export function zipperShape(width: number, content: number, progress: number) {
	const slider = mix(MARGIN, width - MARGIN, progress);

	// Am Anfang klafft der Stoff in einem langen Bogen, am Ende fast senkrecht.
	const taper = mix(Math.min(width * 0.55, 640), MARGIN * 1.6, progress);
	const started = clamp((slider - MARGIN) / 120);
	const gap = (x: number) => content * started * smooth(clamp((slider - x) / taper));

	const height = CLOSED_HEIGHT + gap(0);
	const middle = height / 2;
	const edge = (x: number, side: 1 | -1) => middle + (side * gap(x)) / 2;

	const curve = (side: 1 | -1, offset = 0) => {
		const points: string[] = [];
		for (let x = 0; x <= width + CURVE_STEP; x += CURVE_STEP) {
			points.push(`${x} ${(edge(x, side) + side * offset).toFixed(1)}`);
		}
		return points;
	};

	const teeth = (side: 1 | -1) => {
		let path = '';
		// Von rechts gezählt, damit der geschlossene Teil beim Ziehen ruhig liegt.
		// Die Zähne beider Seiten greifen versetzt ineinander.
		let sinceLast = side === 1 ? TOOTH_PITCH / 2 : 0;
		for (let x = width; x >= 0; x--) {
			// Entlang der Kurve gemessen, damit der Abstand auch an steilen Stellen gleich bleibt.
			sinceLast += Math.hypot(1, edge(x, side) - edge(x + 1, side));
			if (sinceLast < TOOTH_PITCH) continue;
			sinceLast = 0;

			const slope = Math.atan((edge(x + 2, side) - edge(x - 2, side)) / 4);
			const [cos, sin] = [Math.cos(slope), Math.sin(slope)];
			const corner = (along: number, across: number) =>
				`${(x + along * cos - across * sin).toFixed(1)} ${(edge(x, side) + along * sin + across * cos).toFixed(1)}`;
			const half = TOOTH_WIDTH / 2;
			const [root, tip] = [side * (TOOTH_LENGTH - 5), side * -5];
			path += `M${corner(-half, root)}L${corner(half, root)}L${corner(half, tip)}L${corner(-half, tip)}Z`;
		}
		return path;
	};

	const top = curve(-1);
	const bottom = curve(1);

	return {
		height,
		middle,
		slider,
		above: `M0 0H${width}L${curve(-1).reverse().join('L')}Z`,
		below: `M0 ${height}H${width}L${curve(1).reverse().join('L')}Z`,
		opening: `M${top.join('L')}L${bottom.reverse().join('L')}Z`,
		tapes: `M${curve(-1, 12).join('L')}M${curve(1, 12).join('L')}`,
		teeth: teeth(-1) + teeth(1)
	};
}
