#include "c:\Program files\Intel\IPP\Include\ipps.h"

void main()
{
	// Filter (chebychev flat passband) for stand alone downsampling (decimation)
	// coeficients are given for each biquad (5 of them)
	int numBiQuad = 5;
	float coefLPDecim[] = 
	{
		//     b0          b1          b2          a0          a1          a2
		0.243235f,  0.472296f,  0.243235f,  1.000000f, -0.051436f,  0.010202f,
		0.275639f,  0.429199f,  0.275639f,  1.000000f, -0.106392f,  0.086870f,
		0.336208f,  0.360442f,  0.336208f,  1.000000f, -0.203763f,  0.236622f,
		0.420199f,  0.295591f,  0.420199f,  1.000000f, -0.324951f,  0.460942f,
		0.528213f,  0.272985f,  0.528213f,  1.000000f, -0.453214f,  0.782627f
	};
	
		int s;
		IppsIIRState_32f* state;
		s = ippsIIRInitAlloc_BiQuad_32f(&state, coefLPDecim, numBiQuad, 0);

		float *pin = new float[100];
		float *pout = new float[100];
		s = ippsIIR_32f(pin, pout, 100, state);

}