#include "TcpServer.h"

DLLEXPORT int DLLCALL CreateAccept(SOCKET** sock, int port)
{
	TCHAR message[100];                 // Error message string
	SOCKET* clientSocket = (SOCKET*)malloc(sizeof(SOCKET));
	*sock = clientSocket;
	SOCKET WinSocket;
	SOCKADDR_IN local_sin;              // Local socket address
	SOCKADDR_IN	accept_sin;             // Receives the address of the 
	int accept_sin_len;                 // Length of accept_sin
	WSADATA WSAData;                    // Contains details of the Winsock
	int Status = TRUE;

	// Initialize Winsock.
	if (WSAStartup (MAKEWORD(1,1), &WSAData) != 0) 
	{
		wsprintf (message, TEXT("WSAStartup failed. Error: %d"), WSAGetLastError ());
		MessageBox (NULL, message, TEXT("Error"), MB_OK);
		return FALSE;
	}

	// Create a TCP/IP socket, WinSocket.
	if ((WinSocket = socket (AF_INET, SOCK_STREAM, 0)) == INVALID_SOCKET) 
	{
		wsprintf (message, TEXT("Allocating socket failed. Error: %d"), WSAGetLastError ());
		MessageBox (NULL, message, TEXT("Error"), MB_OK);
		WSACleanup ();
		return FALSE;
	}

	// Fill out the local socket's address information.
	local_sin.sin_family = AF_INET;
	local_sin.sin_port = htons (port);  
	local_sin.sin_addr.s_addr = htonl (INADDR_ANY);

	// Associate the local address with WinSocket.
	if (bind (WinSocket, (struct sockaddr *) &local_sin, sizeof(local_sin)) == SOCKET_ERROR) 
	{
		wsprintf (message, TEXT("Binding socket failed. Error: %d"), WSAGetLastError ());
		MessageBox (NULL, message, TEXT("Error"), MB_OK);
		closesocket (WinSocket);
		Status = FALSE;
		goto Close;
	}

	// Establish a socket to listen for incoming connections.
	if (listen (WinSocket, MAX_PENDING_CONNECTS) == SOCKET_ERROR) 
	{
		wsprintf (message, TEXT("Listening to the client failed. Error: %d"),WSAGetLastError ());
		MessageBox (NULL, message, TEXT("Error"), MB_OK);
		Status = FALSE;
		goto Close;
	}

	accept_sin_len = sizeof (accept_sin);

	// Accept an incoming connection attempt on WinSocket.
	*clientSocket = accept (WinSocket, (struct sockaddr *) &accept_sin, (int *) &accept_sin_len);

	// Stop listening for connections from clients.
	closesocket (WinSocket);

	if (*clientSocket == INVALID_SOCKET) 
	{
		wsprintf (message, TEXT("Accepting connection with client failed. Error: %d"), WSAGetLastError ());
		MessageBox (NULL, message, TEXT("Error"), MB_OK);
		return FALSE;
	}

	return TRUE;

Close:
	closesocket (*clientSocket);
	WSACleanup ();
	return Status;
}

DLLEXPORT int DLLCALL Receive(SOCKET* clientSocket, char* buffer, int bufferLength)
{
	if (recv (*clientSocket, buffer, bufferLength, 0) == SOCKET_ERROR)
		return FALSE;

	return TRUE;
}

DLLEXPORT int DLLCALL Send(SOCKET* clientSocket, char* buffer, int bufferLength)
{
	if (send (*clientSocket, buffer, bufferLength, 0) == SOCKET_ERROR) 
		return FALSE;

	return TRUE;
}

DLLEXPORT void DLLCALL Shutdown(SOCKET* clientSocket)
{
	// Disable both sending and receiving on ClientSock.
	shutdown (*clientSocket, 0x02); 
	closesocket (*clientSocket);
	WSACleanup ();
}
