
#ifdef PLATFORM_NT
#define DLLEXPORT __declspec(dllexport)
#else
#define DLLEXPORT JNIEXPORT
#endif
