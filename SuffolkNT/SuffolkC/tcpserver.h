#ifndef _TcpServer
#define _TcpServer
#include <stdio.h>
#include <stdlib.h>
#include <string.h>


#include "jni.h"
#include "dll_export.h"

#ifdef __cplusplus
extern "C" {
#endif

#include "stdlib.h"
#include "string.h"
#ifndef LINUX
#include <unistd.h>
#include <sys/socket.h>
#include <sys/types.h>
#include <netinet/in.h>
	DLLEXPORT void DLLCALL TcpServerInit(int* sock, int* conn, int port);

	DLLEXPORT void DLLCALL TcpServerSend(int conn, char* buffer, int length);

	DLLEXPORT void DLLCALL TcpServerRead(int conn, char* buffer, int length);

	DLLEXPORT void DLLCALL TcpServerClose(int sock, int conn);
#endif
#ifdef __cplusplus
}
#endif
#endif