<script module lang="ts">
	export type GarmentKind = 'trousers' | 'coat' | 'waistcoat' | 'shirt' | 'button';

	/** Umriss des Mantels, auch als Ausschnitt für Fotos. Der Ärmel wird an der Mitte gespiegelt. */
	export const COAT_SLEEVE =
		'M170 116C142 128 128 152 122 190C110 280 98 380 92 470C108 478 128 480 144 476C154 400 168 320 180 250C172 205 168 160 170 116Z';
	export const COAT_BODY =
		'M256 78L170 116C168 160 172 205 180 250C188 290 192 320 190 350C182 460 164 600 152 700C200 712 250 714 300 714C350 714 400 712 448 700C436 600 418 460 410 350C408 320 412 290 420 250C428 205 432 160 430 116L344 78Z';
</script>

<script lang="ts">
	interface Props {
		kind: GarmentKind;
		/** Farbe der Innenseite am Ausschnitt. Ohne Angabe wie der Stoff. */
		inside?: string;
		/** Farbe der Knöpfe. Ohne Angabe wie der Stoff. */
		button?: string;
	}

	let { kind, inside, button }: Props = $props();

	/** Breite des Zeichenfelds, an deren Mitte gespiegelt wird. */
	const width = $derived(kind === 'coat' ? 600 : 400);
</script>

{#snippet pair(d: string)}
	<path {d} />
	<path {d} transform="translate({width} 0) scale(-1 1)" />
{/snippet}

<!-- Reine Zeichnung für ein umgebendes <svg>. Füllung und Linienfarbe kommen von außen. -->
{#if kind === 'trousers'}
	{@render pair('M116 66C104 150 98 240 104 340C108 430 112 510 116 590L184 590C188 480 194 330 200 210V66Z')}
	<path d="M118 40H282L284 66H116Z" />
	<path
		d="M134 66L109 146M266 66L291 146M160 66V104M240 66V104M214 66V160C214 182 206 192 200 198M200 40V66M150 36V70M250 36V70"
		fill="none"
	/>
	<path
		d="M151 120C146 280 148 440 150 588M249 120C254 280 252 440 250 588"
		fill="none"
		stroke-dasharray="5 6"
		opacity=".6"
	/>
	<circle cx="200" cy="53" r="4.5" fill={button} />
{:else if kind === 'coat'}
	{@render pair(COAT_SLEEVE)}
	<path d={COAT_BODY} />
	<path d="M288 332V713" fill="none" />
	<path d="M262 70C280 62 320 62 338 70L306 330H294Z" fill={inside} />
	<path d="M268 90C286 99 314 99 332 90" fill="none" />
	{@render pair('M262 70L234 92L220 140L236 150L270 135Z')}
	{@render pair('M270 135L236 150L208 158C220 220 258 285 294 330Z')}
	{@render pair('M196 452L262 446L263 470L197 477Z')}
	<path d="M100 440L148 445M500 440L452 445" fill="none" />
	{#each [362, 440, 518] as cy (cy)}
		<circle cx="300" {cy} r="7" fill={button} />
	{/each}
{:else if kind === 'waistcoat'}
	<path d="M152 40C180 30 220 30 248 40L200 176Z" fill={inside} />
	<path
		d="M152 40L106 60C118 100 116 146 86 180C90 230 96 280 92 338L164 386L200 352L236 386L308 338C304 280 310 230 314 180C284 146 282 100 294 60L248 40L200 176Z"
	/>
	<path d="M192 178V358M140 196V252M260 196V252M168 48C182 54 218 54 232 48" fill="none" />
	{@render pair('M112 262L160 254L161 264L113 272Z')}
	{#each [196, 230, 264, 298, 332] as cy (cy)}
		<circle cx="202" {cy} r="4.6" fill={button} />
	{/each}
{:else if kind === 'shirt'}
	{@render pair('M118 92C92 102 80 122 74 156C64 210 56 268 52 330L92 336C98 290 108 240 120 200C116 165 116 130 118 92Z')}
	<path
		d="M160 62L118 92C116 130 116 165 120 200C122 270 120 330 116 392C170 402 230 402 284 392C280 330 278 270 280 200C284 165 284 130 282 92L240 62Z"
	/>
	<path d="M160 62C180 72 220 72 240 62M192 100V399M208 100V399M226 152H262V188L244 196L226 188Z" fill="none" />
	{@render pair('M160 62L150 84L178 118L200 96Z')}
	{@render pair('M55 306L95 311')}
	{#each [132, 184, 236, 288, 340] as cy (cy)}
		<circle cx="200" {cy} r="4.6" fill={button} />
	{/each}
{:else}
	<circle cx="200" cy="200" r="78" />
	<circle cx="200" cy="200" r="60" fill="none" />
	{#each [172, 228] as cx (cx)}
		{#each [172, 228] as cy (cy)}
			<circle {cx} {cy} r="9" />
		{/each}
	{/each}
	<!-- Knopflöcher oben und unten, geflickte Stellen links und rechts. -->
	<path d="M120 98H280V114H120ZM120 286H280V302H120Z" />
	<path d="M78 172H106V228H78ZM294 172H322V228H294Z" stroke-dasharray="6 5" />
{/if}
