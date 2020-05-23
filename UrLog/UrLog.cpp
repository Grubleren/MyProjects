// UrLog.cpp : Defines the entry point for the application.
//

#include "stdafx.h"

int APIENTRY WinMain(HINSTANCE hInstance,
                     HINSTANCE hPrevInstance,
                     LPSTR     lpCmdLine,
                     int       nCmdShow)
{
	MSG         msg ;

	FILE * fp;

	char * path = "C:/UrLog.txt";

	time_t t;

	fp = fopen(path, "a");

	time(&t);
	fprintf(fp, "Start time: %s", ctime(&t));
	
	fclose(fp);
	

	while (GetMessage (&msg, NULL, 0, 0))
    {
		TranslateMessage (&msg) ;
        DispatchMessage (&msg) ;
	}

	fp = fopen(path, "a");

	time(&t);
	fprintf(fp, "Stop time: %s", ctime(&t));
	
	fclose(fp);
	

	return msg.wParam ;
}


LRESULT CALLBACK WndProc (HWND hwnd, UINT iMsg, WPARAM wParam, LPARAM lParam)
{
     switch (iMsg)
	{
		case WM_DESTROY :
			PostQuitMessage (0) ;
            return 0 ;
    }

     return DefWindowProc (hwnd, iMsg, wParam, lParam) ;
}

