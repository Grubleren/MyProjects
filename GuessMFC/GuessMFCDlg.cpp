// GuessMFCDlg.cpp : implementation file
//

#include "stdafx.h"
#include "GuessMFC.h"
#include "GuessMFCDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CAboutDlg dialog used for App About

class CAboutDlg : public CDialog
{
public:
	CAboutDlg();

// Dialog Data
	//{{AFX_DATA(CAboutDlg)
	enum { IDD = IDD_ABOUTBOX };
	//}}AFX_DATA

	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CAboutDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
	//}}AFX_VIRTUAL

// Implementation
protected:
	//{{AFX_MSG(CAboutDlg)
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};

CAboutDlg::CAboutDlg() : CDialog(CAboutDlg::IDD)
{
	//{{AFX_DATA_INIT(CAboutDlg)
	//}}AFX_DATA_INIT
}

void CAboutDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CAboutDlg)
	//}}AFX_DATA_MAP
}

BEGIN_MESSAGE_MAP(CAboutDlg, CDialog)
	//{{AFX_MSG_MAP(CAboutDlg)
		// No message handlers
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CGuessMFCDlg dialog

CGuessMFCDlg::CGuessMFCDlg(CWnd* pParent /*=NULL*/)
	: CDialog(CGuessMFCDlg::IDD, pParent)
{
	//{{AFX_DATA_INIT(CGuessMFCDlg)
	m_Guess = 0;
	//}}AFX_DATA_INIT
	// Note that LoadIcon does not require a subsequent DestroyIcon in Win32
	m_hIcon = AfxGetApp()->LoadIcon(IDR_MAINFRAME);
}

void CGuessMFCDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CGuessMFCDlg)
	DDX_Control(pDX, IDC_ENTER, m_Enter);
	DDX_Control(pDX, IDC_HELP_NUMBER, m_HelpNumber);
	DDX_Control(pDX, IDC_TILLYKKE, m_Tillykke);
	DDX_Control(pDX, IDC_TEXT, m_Text);
	DDX_Text(pDX, IDC_GUESS, m_Guess);
	//}}AFX_DATA_MAP
}

BEGIN_MESSAGE_MAP(CGuessMFCDlg, CDialog)
	//{{AFX_MSG_MAP(CGuessMFCDlg)
	ON_WM_SYSCOMMAND()
	ON_WM_PAINT()
	ON_WM_QUERYDRAGICON()
	ON_EN_CHANGE(IDC_GUESS, OnChangeGuess)
	ON_EN_UPDATE(IDC_GUESS, OnUpdateGuess)
	ON_BN_CLICKED(IDC_ENTER, OnEnter)
	ON_BN_CLICKED(IDC_NYTTAL, OnNyttal)
	ON_BN_CLICKED(IDC_HELP1, OnHelp)
	//}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CGuessMFCDlg message handlers

BOOL CGuessMFCDlg::OnInitDialog()
{
	CDialog::OnInitDialog();

	// Add "About..." menu item to system menu.

	// IDM_ABOUTBOX must be in the system command range.
	ASSERT((IDM_ABOUTBOX & 0xFFF0) == IDM_ABOUTBOX);
	ASSERT(IDM_ABOUTBOX < 0xF000);

	CMenu* pSysMenu = GetSystemMenu(FALSE);
	if (pSysMenu != NULL)
	{
		CString strAboutMenu;
		strAboutMenu.LoadString(IDS_ABOUTBOX);
		if (!strAboutMenu.IsEmpty())
		{
			pSysMenu->AppendMenu(MF_SEPARATOR);
			pSysMenu->AppendMenu(MF_STRING, IDM_ABOUTBOX, strAboutMenu);
		}
	}

	// Set the icon for this dialog.  The framework does this automatically
	//  when the application's main window is not a dialog
	SetIcon(m_hIcon, TRUE);			// Set big icon
	SetIcon(m_hIcon, FALSE);		// Set small icon
	
	// TODO: Add extra initialization here
	 srand(time(NULL));
	 rand();
	 m_Number = (int)(rand() / 32767.0 * 99 + 1);
	 m_Snyd = false;

	m_Enter.SetFocus();
	m_Enter.EnableWindow();

	return FALSE;  // return TRUE  unless you set the focus to a control
}

void CGuessMFCDlg::OnSysCommand(UINT nID, LPARAM lParam)
{
	if ((nID & 0xFFF0) == IDM_ABOUTBOX)
	{
		CAboutDlg dlgAbout;
		dlgAbout.DoModal();
	}
	else
	{
		CDialog::OnSysCommand(nID, lParam);
	}
}

// If you add a minimize button to your dialog, you will need the code below
//  to draw the icon.  For MFC applications using the document/view model,
//  this is automatically done for you by the framework.

void CGuessMFCDlg::OnPaint() 
{
	if (IsIconic())
	{
		CPaintDC dc(this); // device context for painting

		SendMessage(WM_ICONERASEBKGND, (WPARAM) dc.GetSafeHdc(), 0);

		// Center icon in client rectangle
		int cxIcon = GetSystemMetrics(SM_CXICON);
		int cyIcon = GetSystemMetrics(SM_CYICON);
		CRect rect;
		GetClientRect(&rect);
		int x = (rect.Width() - cxIcon + 1) / 2;
		int y = (rect.Height() - cyIcon + 1) / 2;

		// Draw the icon
		dc.DrawIcon(x, y, m_hIcon);
	}
	else
	{
		CBitmap bm;
		bm.LoadBitmap(ANDERS);
		DIBSECTION ds;
		bm.GetObject(sizeof(DIBSECTION), &ds);
		CPoint size;
		size.x = ds.dsBm.bmWidth;
		size.y = ds.dsBm.bmHeight;
	
		CClientDC dc(this);
		CDC dcMem;
		dcMem.CreateCompatibleDC(&dc);
		dcMem.SelectObject(&bm);
		dc.SetStretchBltMode(HALFTONE);
		dc.StretchBlt(180, 170, (int)(size.x*0.7), (int)(size.y*0.7), &dcMem, 0, 0, size.x, size.y, SRCCOPY);
		CDialog::OnPaint();
	}
}

// The system calls this to obtain the cursor to display while the user drags
//  the minimized window.
HCURSOR CGuessMFCDlg::OnQueryDragIcon()
{
	return (HCURSOR) m_hIcon;
}

void CGuessMFCDlg::OnChangeGuess() 
{	
}

void CGuessMFCDlg::OnUpdateGuess() 
{
}

void CGuessMFCDlg::OnEnter() 
{
	UpdateData();
	if (m_Guess > m_Number)
		m_Text.SetWindowText(L"Tallet er for stort") ;
	if (m_Guess < m_Number)
		m_Text.SetWindowText(L"Tallet er for lille") ;
	if (m_Guess == m_Number) 
	{	
		CFont font ;
		font.CreatePointFont(200,L"Times New Roman") ;
		m_Tillykke.SetFont(&font) ;

		m_Text.SetWindowText(L"") ;
		if (m_Snyd)
			m_Tillykke.SetWindowText(L"Flot Du Kunne Læse Snyder!!! ");
		else
			m_Tillykke.SetWindowText(L"Tillykke Du Har Vundet");
	}

}

void CGuessMFCDlg::OnNyttal() 
{
	m_Tillykke.SetWindowText(L"");
	m_Number = (int)(rand() / 32767.0 * 99 + 1);
	m_HelpNumber.SetWindowText(L"");
	m_Snyd = false ;
}

void CGuessMFCDlg::OnHelp() 
{

	CString string;
	string.Format(L"%d", m_Number);
	m_HelpNumber.SetWindowText(string);
	m_Snyd = true;
}
