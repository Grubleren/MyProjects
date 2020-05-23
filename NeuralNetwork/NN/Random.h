#ifndef _Random_
#define _Random_

class Random
{
public:
	/// <summary>
	/// Used to generate a random seed
	/// </summary>
	Random();

	/// <summary>
	/// Used when a fixed seed is wanted
	/// </summary>
	/// <param name="seed"></param>
	Random(unsigned int seed);
private:
	/// <summary>
	/// Here we generate the 32 bit random number
	/// </summary>
	void rnd();
public:
	/// <summary>
	/// Scales the random number to a double between 0 and 1
	/// </summary>
	/// <returns> The random number between 0 and 1</returns>
	double RandomDouble();

	double RandomGauss();
private:
	const double c = 1.0 / 0x100000000;
	unsigned int r;
}; // Random

#endif