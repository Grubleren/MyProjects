// Returns number of elements
#define dim(x) (sizeof(x) / sizeof(x[0]))
//----------------------------------------------------------------------
// Generic defines and data types
//
struct decodeUINT {                             // Structure associates
    UINT Code;                                  // messages
                                                // with a function.
    LRESULT (*Fxn)(HWND, UINT, WPARAM, LPARAM);
};

//----------------------------------------------------------------------
// Generic defines used by application

#define  IDC_CMDBAR         2                   // Command bar ID

// Run button ID
#define  IDC_RUNBTN         10                  // Starting ID of

// Q key ID
#define  IDC_QKEY          113                  // Starting ID of
                                                // radio buttons

//----------------------------------------------------------------------
// Function prototypes
//
int InitApp (HINSTANCE);
HWND InitInstance (HINSTANCE, LPWSTR, int);
int TermInstance (HINSTANCE, int);

// Window procedures
LRESULT CALLBACK FrameWndProc (HWND, UINT, WPARAM, LPARAM);

// Message handlers
LRESULT DoCreateFrame (HWND, UINT, WPARAM, LPARAM);
LRESULT DoCommandFrame (HWND, UINT, WPARAM, LPARAM);
LRESULT DoDestroyFrame (HWND, UINT, WPARAM, LPARAM);
LRESULT DoHandleKey (HWND, UINT, WPARAM, LPARAM);

void GetDeltaTime(float totTime1, float &totTime2, wchar_t *wtimeBuf);
