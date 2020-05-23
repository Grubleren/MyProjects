#include "StdAfx.h"
#include <windows.h>                 // For all that Windows stuff
#include <commctrl.h>                // Command bar includes
#include "IPPCEtest.h"                 // Program-specific stuff
#include <aygshell.h>                // Add Pocket PC includes
#include "resource.h"
#include "ippSP.h"

//----------------------------------------------------------------------
// Global data
//
const TCHAR szAppName[] = TEXT ("IPPtest");
HINSTANCE hInst;                     // Program instance handle
HWND hwndMenubar		= NULL ; // Handle to Menu Bar
HWND hwndStatic1, hwndStatic2, hwndStatic3;
// Message dispatch table for FrameWindowProc
const struct decodeUINT FrameMessages[] = {
    WM_CREATE,  DoCreateFrame,
    WM_COMMAND, DoCommandFrame,
    WM_DESTROY, DoDestroyFrame,
	WM_CHAR,    DoHandleKey

};



//======================================================================
// Program entry point
//
int WINAPI WinMain (HINSTANCE hInstance, HINSTANCE hPrevInstance,
                    LPWSTR lpCmdLine, int nCmdShow) {
    MSG msg;
    int rc = 0;
    HWND hwndFrame;
	HACCEL hAccel;

    // Initialize application.
    rc = InitApp (hInstance);
    if (rc) return rc;

    // Initialize this instance.
    hwndFrame = InitInstance (hInstance, lpCmdLine, nCmdShow);
    if (hwndFrame == 0)
        return 0x10;

	hAccel = LoadAccelerators(hInstance, MAKEINTRESOURCE (IDR_ACCELERATOR1));

    // Application message loop
    while (GetMessage (&msg, NULL, 0, 0)) 
	{
		if (!TranslateAccelerator(hwndFrame, hAccel, &msg)) 
		{
			TranslateMessage (&msg);
			DispatchMessage (&msg);
		}
    }
    // Instance cleanup
    return TermInstance (hInstance, msg.wParam);
}
//----------------------------------------------------------------------
// InitApp - Application initialization
//
int InitApp (HINSTANCE hInstance) {
    WNDCLASS wc;

#if defined(WIN32_PLATFORM_PSPC)
    // If Pocket PC, only allow one instance of the application
    HWND hWnd = FindWindow (szAppName, NULL);
    if (hWnd) {
        SetForegroundWindow ((HWND)(((DWORD)hWnd) | 0x01));    
        return -1;
    }
#endif
    // Register application frame window class.
    wc.style = 0;                             // Window style
    wc.lpfnWndProc = FrameWndProc;            // Callback function
    wc.cbClsExtra = 0;                        // Extra class data
    wc.cbWndExtra = 0;                        // Extra window data
    wc.hInstance = hInstance;                 // Owner handle
    wc.hIcon = NULL,                          // Application icon
    wc.hCursor = LoadCursor (NULL, IDC_ARROW);// Default cursor
    wc.hbrBackground = (HBRUSH) GetSysColorBrush (COLOR_STATIC);
    wc.lpszMenuName =  NULL;                  // Menu name
    wc.lpszClassName = szAppName;             // Window class name

    if (RegisterClass (&wc) == 0) return 1;

   return 0;
}
//----------------------------------------------------------------------
// InitInstance - Instance initialization
//
HWND InitInstance (HINSTANCE hInstance, LPWSTR lpCmdLine, int nCmdShow) {
    HWND hWnd;
    SHMENUBARINFO  mbi;			// For creation of menu bar

    // Save program instance handle in global variable.
    hInst = hInstance;


    // Create frame window.
    hWnd = CreateWindow (szAppName, TEXT ("My IPP test"), WS_VISIBLE,
                         CW_USEDEFAULT, CW_USEDEFAULT, CW_USEDEFAULT,         
                         CW_USEDEFAULT, NULL, NULL, hInstance, NULL); 
    // Return fail code if window not created.
    if (!IsWindow (hWnd)) return 0;

    // Standard show and update calls
    ShowWindow (hWnd, nCmdShow);
    UpdateWindow (hWnd);

    memset(&mbi, 0, sizeof(SHMENUBARINFO));
    mbi.cbSize = sizeof(SHMENUBARINFO);
    mbi.hwndParent = hWnd;
    mbi.dwFlags = SHCMBF_EMPTYBAR;          // No menu
    if (SHCreateMenuBar(&mbi))
		hwndMenubar = mbi.hwndMB;
	ShowWindow(hwndMenubar,SW_SHOW) ;

    return hWnd;
}
//----------------------------------------------------------------------
// TermInstance - Program cleanup
//
int TermInstance (HINSTANCE hInstance, int nDefRC) {

    return nDefRC;
}
//======================================================================
// Message handling procedures for FrameWindow
//
//----------------------------------------------------------------------
// FrameWndProc - Callback function for application window
//
LRESULT CALLBACK FrameWndProc (HWND hWnd, UINT wMsg, WPARAM wParam,
                               LPARAM lParam) {
    INT i;
    //
    // Search message list to see if we need to handle this
    // message.  If in list, call procedure.
    //
    for (i = 0; i < dim(FrameMessages); i++) {
        if (wMsg == FrameMessages[i].Code)
            return (*FrameMessages[i].Fxn)(hWnd, wMsg, wParam, lParam);
    }
    return DefWindowProc (hWnd, wMsg, wParam, lParam);
}
//----------------------------------------------------------------------
// DoCreateFrame - Process WM_CREATE message for window.
//
LRESULT DoCreateFrame (HWND hWnd, UINT wMsg, WPARAM wParam,
                       LPARAM lParam) {

    HWND hwndCB, hwndChild;
    INT sHeight;
    POINT ptRbtns[] = {{5, 5}, {5,35}, {5,55}, {5,75}};

   // Create a command bar and add an exit button.
    hwndCB = CommandBar_Create (hInst, hWnd, IDC_CMDBAR);
    CommandBar_AddAdornments (hwndCB, 0, 0);
    sHeight = CommandBar_Height (GetDlgItem (hWnd, IDC_CMDBAR));

    // Create the button.
        hwndChild = CreateWindow (TEXT ("BUTTON"),
                                 TEXT("Start"), BS_PUSHBUTTON |
                                 WS_VISIBLE | WS_CHILD, ptRbtns[0].x,
                                 ptRbtns[0].y + sHeight, 80, 20, hWnd, 
                                 (HMENU)(IDC_RUNBTN), hInst, NULL);

        // Destroy frame if window not created.
        if (!IsWindow (hwndChild))
		{
            DestroyWindow (hWnd);
	    }

    // Create the static text.
        hwndStatic1 = CreateWindow (TEXT ("STATIC"),
                                 TEXT("Static1"), WS_VISIBLE | WS_CHILD, ptRbtns[1].x,
                                 ptRbtns[1].y + sHeight, 200, 20, hWnd, 
                                 NULL, hInst, NULL);

        // Destroy frame if window not created.
        if (!IsWindow (hwndChild))
		{
            DestroyWindow (hWnd);
	    }

    // Create the static text.
        hwndStatic2 = CreateWindow (TEXT ("STATIC"),
                                 TEXT("Static2"), WS_VISIBLE | WS_CHILD, ptRbtns[2].x,
                                 ptRbtns[2].y + sHeight, 200, 20, hWnd, 
                                 NULL, hInst, NULL);

        // Destroy frame if window not created.
        if (!IsWindow (hwndChild))
		{
            DestroyWindow (hWnd);
	    }

    // Create the static text.
        hwndStatic3 = CreateWindow (TEXT ("STATIC"),
                                 TEXT("Static3"), WS_VISIBLE | WS_CHILD, ptRbtns[3].x,
                                 ptRbtns[3].y + sHeight, 200, 20, hWnd, 
                                 NULL, hInst, NULL);

        // Destroy frame if window not created.
        if (!IsWindow (hwndChild))
		{
            DestroyWindow (hWnd);
	    }

	return 0;
}
//----------------------------------------------------------------------
// DoDestroyFrame - Process WM_DESTROY message for window.
//
LRESULT DoDestroyFrame (HWND hWnd, UINT wMsg, WPARAM wParam,
                        LPARAM lParam) {
    PostQuitMessage (0);
    return 0;
}
//----------------------------------------------------------------------
// DoHandleKey - Process WM_CHAR message for window.
//
LRESULT DoHandleKey (HWND hWnd, UINT wMsg, WPARAM wParam,
                     LPARAM lParam) {
    short key;

    key = LOWORD (wParam);
	switch(key)
		{
		case IDC_QKEY:
		break;
		}

	SetFocus(hWnd);
    return 0;
}
//----------------------------------------------------------------------
// DoCommandFrame - Process WM_COMMAND message for window.
//
LRESULT DoCommandFrame (HWND hWnd, UINT wMsg, WPARAM wParam,
                        LPARAM lParam) {
    unsigned short cmd;
	wchar_t wtimeBuf[256];
	float totTime1, totTime2;
	Ipp16s pSrc[1024];
	Ipp32sc pDst[1024];
	short i;

    cmd = LOWORD (wParam);

	switch(cmd)
		{
		case IDC_RUNBTN:
			memset(pSrc, 0, 2048);
			pSrc[1] = 10000;
			GetDeltaTime(0, totTime1, wtimeBuf);
			for (i = 0; i< 10000; i++)
				ippsFFTFwd_RToCCSL1024_16s32sc(pSrc, pDst);
			GetDeltaTime(totTime1, totTime2, wtimeBuf);
			SetWindowText(hwndStatic1, wtimeBuf);
			SetFocus(hWnd);
		break;
		case IDM_EXIT:
		    SendMessage (hWnd, WM_CLOSE, 0, 0);
		break;
		}

    return 0;
}

void GetDeltaTime(float totTime1, float &totTime2, wchar_t *wtimeBuf)
{
	SYSTEMTIME time;
	char timeBuf[256];

	long x = GetTickCount();
	GetLocalTime(&time);
	totTime2 = (float)(time.wHour * 60 * 60 + time.wMinute * 60 + time.wSecond + time.wMilliseconds * 0.001 - totTime1);
	sprintf(timeBuf, "%10.3f", totTime2);
	mbstowcs(wtimeBuf, timeBuf, strlen(timeBuf)+1);
}