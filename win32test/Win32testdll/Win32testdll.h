
#define DLLEXPORT _declspec(dllexport)
#define DLLCALL _stdcall

#ifdef __cplusplus
extern "C"{
#endif

	DLLEXPORT void DLLCALL TestDllMethod();

#ifdef __cplusplus
}
#endif
