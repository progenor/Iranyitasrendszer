// MotorControlDlg.h : header file

#if !defined(AFX_MOTORCONTROLDLG_H__4364E50C_793C_47A8_B6EF_D5F0A8E93115__INCLUDED_)
#define AFX_MOTORCONTROLDLG_H__4364E50C_793C_47A8_B6EF_D5F0A8E93115__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#include "Afxtempl.h"

///////////////////////////////////////////////////////////////////////////////
/////////////////////////////// INCLUDE BEGIN /////////////////////////////////

/////////////////////////////// INCLUDE END ///////////////////////////////////
///////////////////////////////////////////////////////////////////////////////

class CMotorControlDlg : public CDialog
{
// Construction
public:
	CMotorControlDlg(CWnd* pParent = NULL);	// standard constructor

	//{{AFX_DATA(CMotorControlDlg)
	enum { IDD = IDD_MOTORCONTROL_DIALOG };
	CSliderCtrl	m_SelectControlSlider;
	CSliderCtrl	m_TISlider;
	CSliderCtrl	m_TDSlider;
	CSliderCtrl	m_KPSlider;
	//}}AFX_DATA

	// ClassWizard generated virtual function overrides
	//{{AFX_VIRTUAL(CMotorControlDlg)
	protected:
	virtual void DoDataExchange(CDataExchange* pDX);	// DDX/DDV support
	//}}AFX_VIRTUAL

protected:
	HICON m_hIcon;

	// Generated message map functions
	//{{AFX_MSG(CMotorControlDlg)
	virtual BOOL OnInitDialog();
	afx_msg void OnSysCommand(UINT nID, LPARAM lParam);
	afx_msg void OnPaint();
	afx_msg HCURSOR OnQueryDragIcon();
	afx_msg void OnClose();
	afx_msg void OnTimer(UINT nIDEvent);
	//}}AFX_MSG
	DECLARE_MESSAGE_MAP()

private:

///////////////////////////////////////////////////////////////////////////////
/////////////////// VARIABLE DECLARATION BEGIN ////////////////////////////////

///////////////////   VARIABLE DECLARATION END /////////////////////////////////
////////////////////////////////////////////////////////////////////////////////
public:
	afx_msg void OnBnClickedButton1();
};

#endif
