<script lang="ts">
	import { SITE_NAME } from '#lib/site.ts';
</script>

<footer>
	<div class="tape" aria-hidden="true"></div>
	<div class="wrap">
		<p>{SITE_NAME}</p>
	</div>
</footer>

<style lang="scss">
	footer {
		background: var(--green);
		color: var(--paper);
	}

	// Maßband mit Strichen alle 10 und 100 Pixel.
	.tape {
		height: 30px;
		background-color: var(--tape);
		background-image:
			repeating-linear-gradient(90deg, var(--ink) 0 1.5px, transparent 1.5px 100px),
			repeating-linear-gradient(90deg, var(--ink) 0 1px, transparent 1px 10px);
		background-repeat: no-repeat;
		background-size:
			100% 22px,
			100% 10px;
	}

	.wrap {
		padding-block: 48px 56px;
	}

	p {
		font-size: 1.5rem;
		font-weight: 500;
	}
</style>
