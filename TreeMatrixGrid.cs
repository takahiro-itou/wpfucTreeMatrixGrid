//  -*-  coding: utf-8-with-signature-unix     -*-  //
/*************************************************************************
**                                                                      **
**                  ---  WPF UserControl Library.  ---                  **
**                                                                      **
**          Copyright (C), 2026-2026, Takahiro Itou                     **
**          All Rights Reserved.                                        **
**                                                                      **
**          License: (See COPYING or LICENSE files)                     **
**          GNU Affero General Public License (AGPL) version 3,         **
**          or (at your option) any later version.                      **
**                                                                      **
*************************************************************************/

using   WpfHelper.Controls;


namespace  WpfControl.Editor  {

//========================================================================
//
//    TreeMatrixGrid  class
//

public  class  TreeMatrixGrid : ScrollFrameworkElementBase
{

//========================================================================
//
//    Constructor(s) and Destructor.
//


//========================================================================
//
//    Accessors.
//


//========================================================================
//
//    Properties (Overrides).
//

public  override  double  ExtentHeight {
    get { return  this.m_totalWidth; }
}

public  override  double  ExtentWidth  {
    get { return  this.m_totalHeight; }
}

public  override  double  SmallChangeX {
    get { return  this.m_defaultCellWidth; }
}

public  override  double  SmallChangeY {
    get { return  this.m_defaultCellHeight; }
}


//========================================================================
//
//    Properties.
//


//========================================================================
//
//    Dependency Properties.
//


//========================================================================
//
//    Protected Member Functions (Overrides).
//


//========================================================================
//
//    For Internal Use Only.
//


//========================================================================
//
//    Member Variables.
//

private   double            m_totalWidth;

private   double            m_totalHeight;

private   double            m_defaultCellWidth;

private   double            m_defaultCellHeight;


}   //  End of class  TreeMatrixGrid

}   //  End of namespace  WpfControl.Editor
