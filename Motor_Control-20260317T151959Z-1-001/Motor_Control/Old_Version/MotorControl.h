// MotorControl.h : main header file for the MOTORCONTROL application
//

#if !defined(AFX_MOTORCONTROL_H__62D65197_05EF_43A0_AA05_267D32C4C96C__INCLUDED_)
#define AFX_MOTORCONTROL_H__62D65197_05EF_43A0_AA05_267D32C4C96C__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#ifndef __AFXWIN_H__
	#error include 'stdafx.h' before including this file for PCH
#endif

#include "resource.h"		// main symbols

/////////////////////////////////////////////////////////////////////////////
// CMotorControlApp:
// See MotorControl.cpp for the implementation of this class
//

class CMotorControlApp : public CWinApp
{
public:
	CMotorControlApp();

// Overrides
	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CMotorControlApp)
	public:
	virtual BOOL InitInstance();
	//}}AFX_VIRTUAL

// Implementation

	//{{AFX_MSG(CMotorControlApp)
		// NOTE - the ClassWizard will add and remove member functions here.
		//    DO NOT EDIT what you see in these blocks of generated code !
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()
};


/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_MOTORCONTROL_H__62D65197_05EF_43A0_AA05_267D32C4C96C__INCLUDED_)
