	#ifndef TCPSERVER_H
	#define TCPSERVER_H

	#include "windows.h"
	#include <winsock2.h>

	#define DLLEXPORT __declspec(dllexport)
	#define DLLCALL _cdecl

	#define MAX_PENDING_CONNECTS  4       // Maximum length of the queue 

	#ifdef __cplusplus
	extern "C" {
	#endif

	DLLEXPORT int DLLCALL CreateAccept(SOCKET** clientSocket, int port);

	DLLEXPORT int DLLCALL Receive(SOCKET* clientSocket, char* buffer, int bufferLength);

	DLLEXPORT int DLLCALL Send(SOCKET* clientSocket, char* buffer, int bufferLength);

	DLLEXPORT void DLLCALL Shutdown(SOCKET* clientSocket);

	#ifdef __cplusplus
	}
	#endif
	#endif
