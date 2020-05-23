#ifndef _FILEOPEN_
#define _FILEOPEN_

#include <windows.h>

#define UNTITLED TEXT ("(untitled)")

OPENFILENAME ofn ;

void PopFileInitialize (HWND) ;
BOOL PopFileOpenDlg    (HWND, PTSTR, PTSTR) ;
BOOL PopFileRead (HWND, PTSTR);
void OkMessage (HWND, TCHAR *, TCHAR *);
void DoCaption (HWND, TCHAR *);

#endif // _FILEOPEN_