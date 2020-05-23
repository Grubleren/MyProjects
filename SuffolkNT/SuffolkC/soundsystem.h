#ifndef _SoundSystem
#define _SoundSystem

#include "jni.h"
#include "dll_export.h"

#ifdef __cplusplus
extern "C" {
#endif

#include "stdlib.h"
#include "string.h"
#ifndef LINUX
#include <alsa/asoundlib.h>
	DLLEXPORT void DLLCALL SoundSystemInit(snd_pcm_t** soundHandle, char* soundCard, unsigned int fs);

	DLLEXPORT void DLLCALL SoundSystemRead(snd_pcm_t* soundHandle, short* buffer, int frames);
#endif
#ifdef __cplusplus
}
#endif
#endif
