#include "Random.h"
#include "time.h"

Random::Random()
{
	time_t t;
	time(&t);
	r = (unsigned int)t;
} // Random

Random::Random(unsigned int seed)
{
	r = seed;
} // Random

void Random::rnd()
{
	for (int j = 0; j < 32; j++)
	{
		unsigned int s1 = (r & 0x1) ^ ((r >> 2) & 0x1) ^ ((r >> 7) & 0x1) ^ ((r >> 16) & 0x1);
		r >>= 1;
		r |= s1 << 31;
	}
} // rnd

double Random::RandomDouble()
{
	rnd();
	return r * c;
} // RandomDouble

double Random::RandomGauss()
{
	double sum = 0;
	for (int i = 0; i < 12; i++)
	{
		sum += RandomDouble();
	}
	sum -= 6;
	return sum;
}
