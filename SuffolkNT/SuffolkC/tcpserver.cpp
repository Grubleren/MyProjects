#include "tcpserver.h"

#ifndef LINUX
DLLEXPORT void DLLCALL TcpServerInit(int* sock, int* conn, int port)
{
	struct sockaddr_in serv_addr, client_addr;
	*sock = socket(AF_INET, SOCK_STREAM, 0);
	bzero((char *)&serv_addr, sizeof(serv_addr));
	serv_addr.sin_family = AF_INET;
	serv_addr.sin_addr.s_addr = INADDR_ANY;
	serv_addr.sin_port = htons(port);

	bind(*sock, (struct sockaddr *)&serv_addr, sizeof(serv_addr));
	listen(*sock, 5);
	int size = sizeof(client_addr);
	*conn = accept(*sock, (struct sockaddr *)&client_addr,  (socklen_t*)&size);
}

DLLEXPORT void DLLCALL TcpServerSend(int conn, char* buffer, int length)
{
	send(conn, buffer, 1,	length);
}

DLLEXPORT void DLLCALL TcpServerRead(int conn, char* buffer, int length)
{
	read(conn, buffer, length);
}

DLLEXPORT void DLLCALL TcpServerClose(int sock, int conn)
{
	close(conn);
	close(sock);
}
#endif
