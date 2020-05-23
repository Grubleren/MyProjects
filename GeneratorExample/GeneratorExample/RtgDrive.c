
#include "RtgDrive.h"

struct RtgAbstraction g_Generator;
pGenerator generator;

struct SineGenerator g_SineGenerator;
pSineGenerator sineGenerator;

struct LSweepGenerator g_LSweepGenerator;
pLSweepGenerator lSweepGenerator;

pGenerator GetGenerator()
{
	return generator;
} // GetGenerator

pSineGenerator GetSineGenerator()
{
	return sineGenerator;
} // GetSineGenerator

pLSweepGenerator GetLSweepGenerator()
{
	return lSweepGenerator;
} // GetLSweepGenerator

void RtgInitialSignalGeneration(pGenerator generator)
{
	generator->Init(generator);

	f32_t* item = NULL;

	generator->buffer = (f32_t*)item;
	generator->GenerateNextBuffer(generator);
	// _proceed(item);
} // RtgInitialSignalGeneration

static void RtgDriveCreate()
{
	generator = &g_Generator;
	NewGenerator(generator);

	sineGenerator = &g_SineGenerator;
	NewSineGenerator(sineGenerator);

	lSweepGenerator = &g_LSweepGenerator;
	NewLSweepGenerator(lSweepGenerator);
} // RtgDriveCreate

static void RtgDriveInit()
{
	generator->Attach(generator, (pGenerator)sineGenerator);

	generator->Init(generator);

} // RtgDriveInit

static void GetItems()
{
	for (;;)
	{
		//kiss_t *item = _waititem();
		f32_t* item = NULL;

		//if (ITEM_TYPE(item) == M_DATA)
		{
			generator->buffer = (f32_t*)item;
			generator->GenerateNextBuffer(generator);

			//SET_ITEM_REPLY(item, 0);
			//_swaponly(item);
		}
	}
} // GetItems

void RtgDrive()
{
	RtgDriveCreate();
	RtgDriveInit();

	GetItems();
} // RtgDrive
