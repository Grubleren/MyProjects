	.cpu arm10tdmi
	.fpu softvfp
	.eabi_attribute 20, 1
	.eabi_attribute 21, 1
	.eabi_attribute 23, 3
	.eabi_attribute 24, 1
	.eabi_attribute 25, 1
	.eabi_attribute 26, 2
	.eabi_attribute 30, 6
	.eabi_attribute 34, 0
	.eabi_attribute 18, 4
	.file	"SIMDCE-Test.cpp"
	.text
	.align	2
	.global	vecmulClassic
	.type	vecmulClassic, %function
vecmulClassic:
	.fnstart
.LFB234:
	@ args = 0, pretend = 0, frame = 16
	@ frame_needed = 1, uses_anonymous_args = 0
	@ link register save eliminated.
	stmdb       sp!, {r4 - r10, lr}
	
	@ 9    : 	for (int i = 0; i < length; i++)

	cmp         r0, #0
	ble         vecmulClas1
	sub         r4, r1, r2
	sub         r5, r3, r2
vecmulClas3:

@ 10   : 		z[i] = ((long long)x[i] * y[i]) >> 32;

	ldr         lr, [r4, +r2]
	ldr         r3, [r2]
	subs        r0, r0, #1
	smull       r1, r3, lr, r3
	str         r3, [r5, +r2]
	add         r2, r2, #4
	bne         vecmulClas3
vecmulClas1:

@ 11   : }

	ldmia       sp!, {r4 - r10, pc}
	.cantunwind
	.fnend
	.size	vecmulClassic, .-vecmulClassic
	.ident	"GCC: (Linaro GCC 4.7-2013.02-01) 4.7.3 20130205 (prerelease)"
	.section	.note.GNU-stack,"",%progbits
