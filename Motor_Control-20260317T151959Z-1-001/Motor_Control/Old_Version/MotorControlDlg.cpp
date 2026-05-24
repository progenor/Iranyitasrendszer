// MotorControlDlg.cpp : implementation file

#include "stdafx.h"
#include "MotorControl.h"
#include "MotorControlDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

#include "AboutDlg.h"

CMotorControlDlg::CMotorControlDlg(CWnd* pParent)
	: CDialog(CMotorControlDlg::IDD, pParent)
{
	m_hIcon = AfxGetApp()->LoadIcon(IDR_MAINFRAME);
}

void CMotorControlDlg::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);
	//{{AFX_DATA_MAP(CMotorControlDlg)
	DDX_Control(pDX, IDC_SLIDER_SELECTCONTROL, m_SelectControlSlider);
	DDX_Control(pDX, IDC_SLIDER_TI, m_TISlider);
	DDX_Control(pDX, IDC_SLIDER_TD, m_TDSlider);
	DDX_Control(pDX, IDC_SLIDER_KP, m_KPSlider);
	//}}AFX_DATA_MAP
}

BEGIN_MESSAGE_MAP(CMotorControlDlg, CDialog)
	//{{AFX_MSG_MAP(CMotorControlDlg)
	ON_WM_SYSCOMMAND()
	ON_WM_PAINT()
	ON_WM_QUERYDRAGICON()
	ON_WM_CLOSE()
	ON_WM_TIMER()
	//}}AFX_MSG_MAP
	ON_BN_CLICKED(IDC_BUTTON1, &CMotorControlDlg::OnBnClickedButton1)
END_MESSAGE_MAP()

void CMotorControlDlg::OnSysCommand(UINT nID, LPARAM lParam)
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

void CMotorControlDlg::OnPaint() 
{
	if (IsIconic())
	{
		CPaintDC dc(this);
		SendMessage(WM_ICONERASEBKGND, (WPARAM) dc.GetSafeHdc(), 0);

		int cxIcon = GetSystemMetrics(SM_CXICON);
		int cyIcon = GetSystemMetrics(SM_CYICON);
		CRect rect;
		GetClientRect(&rect);
		int x = (rect.Width() - cxIcon + 1) / 2;
		int y = (rect.Height() - cyIcon + 1) / 2;

		dc.DrawIcon(x, y, m_hIcon);
	}
	else
	{
		CDialog::OnPaint();
	}
}

HCURSOR CMotorControlDlg::OnQueryDragIcon()
{
	return (HCURSOR) m_hIcon;
}


BOOL CMotorControlDlg::OnInitDialog()
{
	CDialog::OnInitDialog();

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

	SetIcon(m_hIcon, TRUE);	
	SetIcon(m_hIcon, FALSE);
	
	/////////////////////////////////////////////////
	////////////  INTIALIZATION BEGIN ///////////////


	////////////  IMITIALIZATION END ////////////////
	//////////////////////////////////////////////////

	return TRUE;  // return TRUE  unless you set the focus to a control
}


void CMotorControlDlg::OnTimer(UINT nIDEvent) 
{
	/////////////////////////////////////////////////
	/////////////////  TIMER BEGIN //////////////////

	/////////////////  TIMER END ////////////////////
	/////////////////////////////////////////////////

	CDialog::OnTimer(nIDEvent);
}

void CMotorControlDlg::OnBnClickedButton1()
{
	/////////////////////////////////////////////////
	/////////////////  POSITION RESET BEGIN //////////

	/////////////////  POSITION RESET END ////////////
	//////////////////////////////////////////////////
}


void CMotorControlDlg::OnClose() 
{
	/////////////////////////////////////////////////
	/////////////////  CLOSE BEGIN //////////////////


	/////////////////  CLOSE END ////////////////////
	/////////////////////////////////////////////////

	CDialog::OnClose();
}
