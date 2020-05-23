#include "TcpServer.h"

int TcpServer()
{
	SOCKET* clientSocket;
	int bufferLength = 3 * 9600;
	char buffer[3 * 9600];
	int port = 1815;

	if (!CreateAccept(&clientSocket, port))
		return FALSE;

	Receive(clientSocket, buffer, bufferLength);
	MessageBox (NULL, TEXT("read"), TEXT("Server"), MB_OK);
	Send(clientSocket, buffer, bufferLength);
	MessageBox (NULL, TEXT("send"), TEXT("Server"), MB_OK);
	Shutdown(clientSocket);

	return TRUE;
}

int _tmain(int argc, _TCHAR* argv[])
{
	TcpServer();

	return 0;
}

