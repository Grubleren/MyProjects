#include "soundsystem.h"

#ifndef LINUX
DLLEXPORT void DLLCALL SoundSystemInit(snd_pcm_t** handle, char* soundCard, unsigned int fs)
{
	snd_pcm_t* soundHandle;
	snd_pcm_hw_params_t *hw_params;
	snd_pcm_format_t format = SND_PCM_FORMAT_S16_LE;

	  snd_pcm_open (&soundHandle, soundCard, SND_PCM_STREAM_CAPTURE, 0);
	  *handle = soundHandle;
	  snd_pcm_hw_params_malloc (&hw_params);
	  snd_pcm_hw_params_any(soundHandle, hw_params);
	  snd_pcm_hw_params_set_access(soundHandle, hw_params, SND_PCM_ACCESS_RW_INTERLEAVED);
	  snd_pcm_hw_params_set_format(soundHandle, hw_params, format);
	  snd_pcm_hw_params_set_rate_near(soundHandle, hw_params, &fs, 0);
	  snd_pcm_hw_params_set_channels(soundHandle, hw_params, 2);
	  snd_pcm_hw_params(soundHandle, hw_params);
	  snd_pcm_hw_params_free (hw_params);
	  unsigned int val;
	  snd_pcm_hw_params_get_channels (hw_params, &val);
	  printf("channels %d\n", val);
}

DLLEXPORT void DLLCALL SoundSystemRead(snd_pcm_t* soundHandle, short* buffer, int frames)
{
	int read = snd_pcm_readi (soundHandle, buffer, frames/2);
}
#endif