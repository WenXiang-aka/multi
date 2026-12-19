/************************************************************************
 * 项目名称 :  Mars.SP.Vision.Halcon
 * 项目描述 :     
 * 类 名 称 :  MHalcon
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/6/30 18:50:59
 * 更新时间 :  2025/6/30 18:50:59
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using HalconDotNet;
using Mars.SP.MControl.WPFControlLibrary;
using Mars.SP.Vision.Core;
using MvCameraControl;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace Mars.SP.Vision.Halcon
{
    public class MHalcon
    {
        //public int PatStartAngle = -30;
        //public int PatAngleExtent = 60;
        //public bool IsSaveLineRect = true;
        //public bool IsSetLineThreshold = false;
        //public int LineThreshold = 20;
        public bool IsOnlyUseModel = false;

        public FindModelParameter FindModelParam;
        public FindLineParameter FindLineParam;
        public FindCircleParameter FindCircleParam;

        public string ModelFileName = "SH.shm";
        // Procedures 
        // External procedures 
        public void CalMultiLineCenter(HTuple hv_LineList, HTuple hv_Num, HTuple hv_Phi,
            HTuple hv_window, HTuple hv_lineIndexList, HTuple hv_lineForwardDirectionAngleList,
            HTuple hv_isClose, out HTuple hv_LineInterRPos, out HTuple hv_LineInterCPos,
            out HTuple hv_MeanR, out HTuple hv_MeanC, out HTuple hv_MeanPhi)
        {



            // Local iconic variables 

            // Local control variables 

            HTuple hv_OutInt = new HTuple(), hv_n = new HTuple();
            HTuple hv_Rpos = new HTuple(), hv_Cpos = new HTuple();
            HTuple hv_IsOverlapping = new HTuple(), hv_angleList = new HTuple();
            HTuple hv_angleListDeg = new HTuple(), hv_i = new HTuple();
            HTuple hv_index = new HTuple(), hv_angle = new HTuple();
            HTuple hv_Deg = new HTuple(), hv_Exception = new HTuple();
            // Initialize local and output iconic variables 
            hv_LineInterRPos = new HTuple();
            hv_LineInterCPos = new HTuple();
            hv_MeanR = new HTuple();
            hv_MeanC = new HTuple();
            hv_MeanPhi = new HTuple();
            try
            {
                try
                {
                    hv_OutInt.Dispose();
                    hv_OutInt = 1;
                    //乘以4是因为，线段两个点，4个坐标
                    if ((int)(new HTuple(hv_Num.TupleGreaterEqual(2))) != 0)
                    {
                        if ((int)(new HTuple((new HTuple(hv_LineList.TupleLength())).TupleEqual(
                            hv_Num * 4))) != 0)
                        {
                            hv_LineInterRPos.Dispose();
                            hv_LineInterRPos = new HTuple();
                            hv_LineInterCPos.Dispose();
                            hv_LineInterCPos = new HTuple();
                            HTuple end_val7 = hv_Num - 2;
                            HTuple step_val7 = 1;
                            for (hv_n = 0; hv_n.Continue(end_val7, step_val7); hv_n = hv_n.TupleAdd(step_val7))
                            {
                                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                                {
                                    hv_Rpos.Dispose(); hv_Cpos.Dispose(); hv_IsOverlapping.Dispose();
                                    HOperatorSet.IntersectionLines(hv_LineList.TupleSelect(hv_n * 4), hv_LineList.TupleSelect(
                                        (hv_n * 4) + 1), hv_LineList.TupleSelect((hv_n * 4) + 2), hv_LineList.TupleSelect(
                                        (hv_n * 4) + 3), hv_LineList.TupleSelect((hv_n + 1) * 4), hv_LineList.TupleSelect(
                                        ((hv_n + 1) * 4) + 1), hv_LineList.TupleSelect(((hv_n + 1) * 4) + 2), hv_LineList.TupleSelect(
                                        ((hv_n + 1) * 4) + 3), out hv_Rpos, out hv_Cpos, out hv_IsOverlapping);
                                }

                                if (hv_LineInterRPos == null)
                                    hv_LineInterRPos = new HTuple();
                                hv_LineInterRPos[hv_n] = hv_Rpos;
                                if (hv_LineInterCPos == null)
                                    hv_LineInterCPos = new HTuple();
                                hv_LineInterCPos[hv_n] = hv_Cpos;
                            }

                            if ((int)(hv_isClose) != 0)
                            {
                                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                                {
                                    hv_Rpos.Dispose(); hv_Cpos.Dispose(); hv_IsOverlapping.Dispose();
                                    HOperatorSet.IntersectionLines(hv_LineList.TupleSelect(0), hv_LineList.TupleSelect(
                                        1), hv_LineList.TupleSelect(2), hv_LineList.TupleSelect(3), hv_LineList.TupleSelect(
                                        (hv_Num - 1) * 4), hv_LineList.TupleSelect(((hv_Num - 1) * 4) + 1), hv_LineList.TupleSelect(
                                        ((hv_Num - 1) * 4) + 2), hv_LineList.TupleSelect(((hv_Num - 1) * 4) + 3), out hv_Rpos,
                                        out hv_Cpos, out hv_IsOverlapping);
                                }
                                if (hv_LineInterRPos == null)
                                    hv_LineInterRPos = new HTuple();
                                hv_LineInterRPos[hv_Num - 1] = hv_Rpos;
                                if (hv_LineInterCPos == null)
                                    hv_LineInterCPos = new HTuple();
                                hv_LineInterCPos[hv_Num - 1] = hv_Cpos;
                            }

                            hv_MeanR.Dispose();
                            HOperatorSet.TupleMean(hv_LineInterRPos, out hv_MeanR);
                            hv_MeanC.Dispose();
                            HOperatorSet.TupleMean(hv_LineInterCPos, out hv_MeanC);

                            //计算直线角度
                            hv_angleList.Dispose();
                            hv_angleList = new HTuple();
                            hv_angleListDeg.Dispose();
                            hv_angleListDeg = new HTuple();
                            if ((int)(new HTuple((new HTuple(hv_lineForwardDirectionAngleList.TupleLength()
                                )).TupleEqual(new HTuple(hv_lineIndexList.TupleLength())))) != 0)
                            {
                                for (hv_i = 0; (int)hv_i <= (int)((new HTuple(hv_lineIndexList.TupleLength()
                                    )) - 1); hv_i = (int)hv_i + 1)
                                {
                                    hv_index.Dispose();
                                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                                    {
                                        hv_index = hv_lineIndexList.TupleSelect(
                                            hv_i);
                                    }
                                    if ((int)(new HTuple(hv_i.TupleLessEqual(hv_Num - 1))) != 0)
                                    {
                                        if ((int)(hv_lineForwardDirectionAngleList.TupleSelect(hv_i)) != 0)
                                        {
                                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                                            {
                                                hv_angle.Dispose();
                                                HOperatorSet.AngleLx(hv_LineList.TupleSelect(hv_index * 4), hv_LineList.TupleSelect(
                                                    (hv_index * 4) + 1), hv_LineList.TupleSelect((hv_index * 4) + 2),
                                                    hv_LineList.TupleSelect((hv_index * 4) + 3), out hv_angle);
                                            }
                                        }
                                        else
                                        {
                                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                                            {
                                                hv_angle.Dispose();
                                                HOperatorSet.AngleLx(hv_LineList.TupleSelect((hv_index * 4) + 2),
                                                    hv_LineList.TupleSelect((hv_index * 4) + 3), hv_LineList.TupleSelect(
                                                    hv_index * 4), hv_LineList.TupleSelect((hv_index * 4) + 1), out hv_angle);
                                            }
                                        }

                                        if (hv_angleList == null)
                                            hv_angleList = new HTuple();
                                        hv_angleList[hv_i] = hv_angle;
                                        hv_Deg.Dispose();
                                        HOperatorSet.TupleDeg(hv_angle, out hv_Deg);
                                        if (hv_angleListDeg == null)
                                            hv_angleListDeg = new HTuple();
                                        hv_angleListDeg[hv_i] = hv_Deg;
                                    }
                                }
                            }

                            hv_MeanPhi.Dispose();
                            HOperatorSet.TupleMean(hv_angleList, out hv_MeanPhi);
                            hv_OutInt.Dispose();
                            hv_OutInt = 0;
                        }
                    }


                    hv_OutInt.Dispose();
                    hv_n.Dispose();
                    hv_Rpos.Dispose();
                    hv_Cpos.Dispose();
                    hv_IsOverlapping.Dispose();
                    hv_angleList.Dispose();
                    hv_angleListDeg.Dispose();
                    hv_i.Dispose();
                    hv_index.Dispose();
                    hv_angle.Dispose();
                    hv_Deg.Dispose();
                    hv_Exception.Dispose();

                    return;
                }
                // catch (Exception) 
                catch (HalconException HDevExpDefaultException1)
                {
                    HDevExpDefaultException1.ToHTuple(out hv_Exception);
                    hv_OutInt.Dispose();
                    hv_OutInt = 1;

                    hv_OutInt.Dispose();
                    hv_n.Dispose();
                    hv_Rpos.Dispose();
                    hv_Cpos.Dispose();
                    hv_IsOverlapping.Dispose();
                    hv_angleList.Dispose();
                    hv_angleListDeg.Dispose();
                    hv_i.Dispose();
                    hv_index.Dispose();
                    hv_angle.Dispose();
                    hv_Deg.Dispose();
                    hv_Exception.Dispose();

                    return;
                }


                hv_OutInt.Dispose();
                hv_n.Dispose();
                hv_Rpos.Dispose();
                hv_Cpos.Dispose();
                hv_IsOverlapping.Dispose();
                hv_angleList.Dispose();
                hv_angleListDeg.Dispose();
                hv_i.Dispose();
                hv_index.Dispose();
                hv_angle.Dispose();
                hv_Deg.Dispose();
                hv_Exception.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {

                hv_OutInt.Dispose();
                hv_n.Dispose();
                hv_Rpos.Dispose();
                hv_Cpos.Dispose();
                hv_IsOverlapping.Dispose();
                hv_angleList.Dispose();
                hv_angleListDeg.Dispose();
                hv_i.Dispose();
                hv_index.Dispose();
                hv_angle.Dispose();
                hv_Deg.Dispose();
                hv_Exception.Dispose();

                throw HDevExpDefaultException;
            }
        }

        // Chapter: Graphics / Text
        // Short Description: This procedure writes a text message. 
        public void disp_message(HTuple hv_WindowHandle, HTuple hv_String, HTuple hv_CoordSystem,
            HTuple hv_Row, HTuple hv_Column, HTuple hv_Color, HTuple hv_Box)
        {



            // Local iconic variables 

            // Local control variables 

            HTuple hv_Red = new HTuple(), hv_Green = new HTuple();
            HTuple hv_Blue = new HTuple(), hv_Row1Part = new HTuple();
            HTuple hv_Column1Part = new HTuple(), hv_Row2Part = new HTuple();
            HTuple hv_Column2Part = new HTuple(), hv_RowWin = new HTuple();
            HTuple hv_ColumnWin = new HTuple(), hv_WidthWin = new HTuple();
            HTuple hv_HeightWin = new HTuple(), hv_MaxAscent = new HTuple();
            HTuple hv_MaxDescent = new HTuple(), hv_MaxWidth = new HTuple();
            HTuple hv_MaxHeight = new HTuple(), hv_R1 = new HTuple();
            HTuple hv_C1 = new HTuple(), hv_FactorRow = new HTuple();
            HTuple hv_FactorColumn = new HTuple(), hv_UseShadow = new HTuple();
            HTuple hv_ShadowColor = new HTuple(), hv_Exception = new HTuple();
            HTuple hv_Width = new HTuple(), hv_Index = new HTuple();
            HTuple hv_Ascent = new HTuple(), hv_Descent = new HTuple();
            HTuple hv_W = new HTuple(), hv_H = new HTuple(), hv_FrameHeight = new HTuple();
            HTuple hv_FrameWidth = new HTuple(), hv_R2 = new HTuple();
            HTuple hv_C2 = new HTuple(), hv_DrawMode = new HTuple();
            HTuple hv_CurrentColor = new HTuple();
            HTuple hv_Box_COPY_INP_TMP = new HTuple(hv_Box);
            HTuple hv_Color_COPY_INP_TMP = new HTuple(hv_Color);
            HTuple hv_Column_COPY_INP_TMP = new HTuple(hv_Column);
            HTuple hv_Row_COPY_INP_TMP = new HTuple(hv_Row);
            HTuple hv_String_COPY_INP_TMP = new HTuple(hv_String);

            // Initialize local and output iconic variables 
            try
            {
                //This procedure displays text in a graphics window.
                //
                //Input parameters:
                //WindowHandle: The WindowHandle of the graphics window, where
                //   the message should be displayed
                //String: A tuple of strings containing the text message to be displayed
                //CoordSystem: If set to 'window', the text position is given
                //   with respect to the window coordinate system.
                //   If set to 'image', image coordinates are used.
                //   (This may be useful in zoomed images.)
                //Row: The row coordinate of the desired text position
                //   If set to -1, a default value of 12 is used.
                //Column: The column coordinate of the desired text position
                //   If set to -1, a default value of 12 is used.
                //Color: defines the color of the text as string.
                //   If set to [], '' or 'auto' the currently set color is used.
                //   If a tuple of strings is passed, the colors are used cyclically
                //   for each new textline.
                //Box: If Box[0] is set to 'true', the text is written within an orange box.
                //     If set to' false', no box is displayed.
                //     If set to a color string (e.g. 'white', '#FF00CC', etc.),
                //       the text is written in a box of that color.
                //     An optional second value for Box (Box[1]) controls if a shadow is displayed:
                //       'true' -> display a shadow in a default color
                //       'false' -> display no shadow (same as if no second value is given)
                //       otherwise -> use given string as color string for the shadow color
                //
                //Prepare window
                hv_Red.Dispose(); hv_Green.Dispose(); hv_Blue.Dispose();
                HOperatorSet.GetRgb(hv_WindowHandle, out hv_Red, out hv_Green, out hv_Blue);
                hv_Row1Part.Dispose(); hv_Column1Part.Dispose(); hv_Row2Part.Dispose(); hv_Column2Part.Dispose();
                HOperatorSet.GetPart(hv_WindowHandle, out hv_Row1Part, out hv_Column1Part,
                    out hv_Row2Part, out hv_Column2Part);
                hv_RowWin.Dispose(); hv_ColumnWin.Dispose(); hv_WidthWin.Dispose(); hv_HeightWin.Dispose();
                HOperatorSet.GetWindowExtents(hv_WindowHandle, out hv_RowWin, out hv_ColumnWin,
                    out hv_WidthWin, out hv_HeightWin);
                HOperatorSet.SetPart(hv_WindowHandle, 0, 0, hv_HeightWin - 1, hv_WidthWin - 1);
                //
                //default settings
                if ((int)(new HTuple(hv_Row_COPY_INP_TMP.TupleEqual(-1))) != 0)
                {
                    hv_Row_COPY_INP_TMP.Dispose();
                    hv_Row_COPY_INP_TMP = 12;
                }
                if ((int)(new HTuple(hv_Column_COPY_INP_TMP.TupleEqual(-1))) != 0)
                {
                    hv_Column_COPY_INP_TMP.Dispose();
                    hv_Column_COPY_INP_TMP = 12;
                }
                if ((int)(new HTuple(hv_Color_COPY_INP_TMP.TupleEqual(new HTuple()))) != 0)
                {
                    hv_Color_COPY_INP_TMP.Dispose();
                    hv_Color_COPY_INP_TMP = "";
                }
                //
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    {
                        HTuple
                          ExpTmpLocalVar_String = ((("" + hv_String_COPY_INP_TMP) + "")).TupleSplit(
                            "\n");
                        hv_String_COPY_INP_TMP.Dispose();
                        hv_String_COPY_INP_TMP = ExpTmpLocalVar_String;
                    }
                }
                //
                //Estimate extentions of text depending on font size.
                hv_MaxAscent.Dispose(); hv_MaxDescent.Dispose(); hv_MaxWidth.Dispose(); hv_MaxHeight.Dispose();
                HOperatorSet.GetFontExtents(hv_WindowHandle, out hv_MaxAscent, out hv_MaxDescent,
                    out hv_MaxWidth, out hv_MaxHeight);
                if ((int)(new HTuple(hv_CoordSystem.TupleEqual("window"))) != 0)
                {
                    hv_R1.Dispose();
                    hv_R1 = new HTuple(hv_Row_COPY_INP_TMP);
                    hv_C1.Dispose();
                    hv_C1 = new HTuple(hv_Column_COPY_INP_TMP);
                }
                else
                {
                    //Transform image to window coordinates
                    hv_FactorRow.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_FactorRow = (1.0 * hv_HeightWin) / ((hv_Row2Part - hv_Row1Part) + 1);
                    }
                    hv_FactorColumn.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_FactorColumn = (1.0 * hv_WidthWin) / ((hv_Column2Part - hv_Column1Part) + 1);
                    }
                    hv_R1.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_R1 = ((hv_Row_COPY_INP_TMP - hv_Row1Part) + 0.5) * hv_FactorRow;
                    }
                    hv_C1.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_C1 = ((hv_Column_COPY_INP_TMP - hv_Column1Part) + 0.5) * hv_FactorColumn;
                    }
                }
                //
                //Display text box depending on text size
                hv_UseShadow.Dispose();
                hv_UseShadow = 1;
                hv_ShadowColor.Dispose();
                hv_ShadowColor = "gray";
                if ((int)(new HTuple(((hv_Box_COPY_INP_TMP.TupleSelect(0))).TupleEqual("true"))) != 0)
                {
                    if (hv_Box_COPY_INP_TMP == null)
                        hv_Box_COPY_INP_TMP = new HTuple();
                    hv_Box_COPY_INP_TMP[0] = "#fce9d4";
                    hv_ShadowColor.Dispose();
                    hv_ShadowColor = "#f28d26";
                }
                if ((int)(new HTuple((new HTuple(hv_Box_COPY_INP_TMP.TupleLength())).TupleGreater(
                    1))) != 0)
                {
                    if ((int)(new HTuple(((hv_Box_COPY_INP_TMP.TupleSelect(1))).TupleEqual("true"))) != 0)
                    {
                        //Use default ShadowColor set above
                    }
                    else if ((int)(new HTuple(((hv_Box_COPY_INP_TMP.TupleSelect(1))).TupleEqual(
                        "false"))) != 0)
                    {
                        hv_UseShadow.Dispose();
                        hv_UseShadow = 0;
                    }
                    else
                    {
                        hv_ShadowColor.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_ShadowColor = hv_Box_COPY_INP_TMP.TupleSelect(
                                1);
                        }
                        //Valid color?
                        try
                        {
                            HOperatorSet.SetColor(hv_WindowHandle, hv_Box_COPY_INP_TMP.TupleSelect(
                                1));
                        }
                        // catch (Exception) 
                        catch (HalconException HDevExpDefaultException1)
                        {
                            HDevExpDefaultException1.ToHTuple(out hv_Exception);
                            hv_Exception.Dispose();
                            hv_Exception = new HTuple("Wrong value of control parameter Box[1] (must be a 'true', 'false', or a valid color string)");
                            throw new HalconException(hv_Exception);
                        }
                    }
                }
                if ((int)(new HTuple(((hv_Box_COPY_INP_TMP.TupleSelect(0))).TupleNotEqual("false"))) != 0)
                {
                    //Valid color?
                    try
                    {
                        HOperatorSet.SetColor(hv_WindowHandle, hv_Box_COPY_INP_TMP.TupleSelect(
                            0));
                    }
                    // catch (Exception) 
                    catch (HalconException HDevExpDefaultException1)
                    {
                        HDevExpDefaultException1.ToHTuple(out hv_Exception);
                        hv_Exception.Dispose();
                        hv_Exception = new HTuple("Wrong value of control parameter Box[0] (must be a 'true', 'false', or a valid color string)");
                        throw new HalconException(hv_Exception);
                    }
                    //Calculate box extents
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_String = (" " + hv_String_COPY_INP_TMP) + " ";
                            hv_String_COPY_INP_TMP.Dispose();
                            hv_String_COPY_INP_TMP = ExpTmpLocalVar_String;
                        }
                    }
                    hv_Width.Dispose();
                    hv_Width = new HTuple();
                    for (hv_Index = 0; (int)hv_Index <= (int)((new HTuple(hv_String_COPY_INP_TMP.TupleLength()
                        )) - 1); hv_Index = (int)hv_Index + 1)
                    {
                        hv_Ascent.Dispose(); hv_Descent.Dispose(); hv_W.Dispose(); hv_H.Dispose();
                        HOperatorSet.GetStringExtents(hv_WindowHandle, hv_String_COPY_INP_TMP.TupleSelect(
                            hv_Index), out hv_Ascent, out hv_Descent, out hv_W, out hv_H);
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_Width = hv_Width.TupleConcat(
                                    hv_W);
                                hv_Width.Dispose();
                                hv_Width = ExpTmpLocalVar_Width;
                            }
                        }
                    }
                    hv_FrameHeight.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_FrameHeight = hv_MaxHeight * (new HTuple(hv_String_COPY_INP_TMP.TupleLength()
                            ));
                    }
                    hv_FrameWidth.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_FrameWidth = (((new HTuple(0)).TupleConcat(
                            hv_Width))).TupleMax();
                    }
                    hv_R2.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_R2 = hv_R1 + hv_FrameHeight;
                    }
                    hv_C2.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_C2 = hv_C1 + hv_FrameWidth;
                    }
                    //Display rectangles
                    hv_DrawMode.Dispose();
                    HOperatorSet.GetDraw(hv_WindowHandle, out hv_DrawMode);
                    HOperatorSet.SetDraw(hv_WindowHandle, "fill");
                    //Set shadow color
                    HOperatorSet.SetColor(hv_WindowHandle, hv_ShadowColor);
                    if ((int)(hv_UseShadow) != 0)
                    {
                        HOperatorSet.DispRectangle1(hv_WindowHandle, hv_R1 + 1, hv_C1 + 1, hv_R2 + 1,
                            hv_C2 + 1);
                    }
                    //Set box color
                    HOperatorSet.SetColor(hv_WindowHandle, hv_Box_COPY_INP_TMP.TupleSelect(0));
                    HOperatorSet.DispRectangle1(hv_WindowHandle, hv_R1, hv_C1, hv_R2, hv_C2);
                    HOperatorSet.SetDraw(hv_WindowHandle, hv_DrawMode);
                }
                //Write text.
                for (hv_Index = 0; (int)hv_Index <= (int)((new HTuple(hv_String_COPY_INP_TMP.TupleLength()
                    )) - 1); hv_Index = (int)hv_Index + 1)
                {
                    hv_CurrentColor.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_CurrentColor = hv_Color_COPY_INP_TMP.TupleSelect(
                            hv_Index % (new HTuple(hv_Color_COPY_INP_TMP.TupleLength())));
                    }
                    if ((int)((new HTuple(hv_CurrentColor.TupleNotEqual(""))).TupleAnd(new HTuple(hv_CurrentColor.TupleNotEqual(
                        "auto")))) != 0)
                    {
                        HOperatorSet.SetColor(hv_WindowHandle, hv_CurrentColor);
                    }
                    else
                    {
                        HOperatorSet.SetRgb(hv_WindowHandle, hv_Red, hv_Green, hv_Blue);
                    }
                    hv_Row_COPY_INP_TMP.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_Row_COPY_INP_TMP = hv_R1 + (hv_MaxHeight * hv_Index);
                    }
                    HOperatorSet.SetTposition(hv_WindowHandle, hv_Row_COPY_INP_TMP, hv_C1);
                    HOperatorSet.WriteString(hv_WindowHandle, hv_String_COPY_INP_TMP.TupleSelect(
                        hv_Index));
                }
                //Reset changed window settings
                HOperatorSet.SetRgb(hv_WindowHandle, hv_Red, hv_Green, hv_Blue);
                HOperatorSet.SetPart(hv_WindowHandle, hv_Row1Part, hv_Column1Part, hv_Row2Part,
                    hv_Column2Part);

                hv_Box_COPY_INP_TMP.Dispose();
                hv_Color_COPY_INP_TMP.Dispose();
                hv_Column_COPY_INP_TMP.Dispose();
                hv_Row_COPY_INP_TMP.Dispose();
                hv_String_COPY_INP_TMP.Dispose();
                hv_Red.Dispose();
                hv_Green.Dispose();
                hv_Blue.Dispose();
                hv_Row1Part.Dispose();
                hv_Column1Part.Dispose();
                hv_Row2Part.Dispose();
                hv_Column2Part.Dispose();
                hv_RowWin.Dispose();
                hv_ColumnWin.Dispose();
                hv_WidthWin.Dispose();
                hv_HeightWin.Dispose();
                hv_MaxAscent.Dispose();
                hv_MaxDescent.Dispose();
                hv_MaxWidth.Dispose();
                hv_MaxHeight.Dispose();
                hv_R1.Dispose();
                hv_C1.Dispose();
                hv_FactorRow.Dispose();
                hv_FactorColumn.Dispose();
                hv_UseShadow.Dispose();
                hv_ShadowColor.Dispose();
                hv_Exception.Dispose();
                hv_Width.Dispose();
                hv_Index.Dispose();
                hv_Ascent.Dispose();
                hv_Descent.Dispose();
                hv_W.Dispose();
                hv_H.Dispose();
                hv_FrameHeight.Dispose();
                hv_FrameWidth.Dispose();
                hv_R2.Dispose();
                hv_C2.Dispose();
                hv_DrawMode.Dispose();
                hv_CurrentColor.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {

                hv_Box_COPY_INP_TMP.Dispose();
                hv_Color_COPY_INP_TMP.Dispose();
                hv_Column_COPY_INP_TMP.Dispose();
                hv_Row_COPY_INP_TMP.Dispose();
                hv_String_COPY_INP_TMP.Dispose();
                hv_Red.Dispose();
                hv_Green.Dispose();
                hv_Blue.Dispose();
                hv_Row1Part.Dispose();
                hv_Column1Part.Dispose();
                hv_Row2Part.Dispose();
                hv_Column2Part.Dispose();
                hv_RowWin.Dispose();
                hv_ColumnWin.Dispose();
                hv_WidthWin.Dispose();
                hv_HeightWin.Dispose();
                hv_MaxAscent.Dispose();
                hv_MaxDescent.Dispose();
                hv_MaxWidth.Dispose();
                hv_MaxHeight.Dispose();
                hv_R1.Dispose();
                hv_C1.Dispose();
                hv_FactorRow.Dispose();
                hv_FactorColumn.Dispose();
                hv_UseShadow.Dispose();
                hv_ShadowColor.Dispose();
                hv_Exception.Dispose();
                hv_Width.Dispose();
                hv_Index.Dispose();
                hv_Ascent.Dispose();
                hv_Descent.Dispose();
                hv_W.Dispose();
                hv_H.Dispose();
                hv_FrameHeight.Dispose();
                hv_FrameWidth.Dispose();
                hv_R2.Dispose();
                hv_C2.Dispose();
                hv_DrawMode.Dispose();
                hv_CurrentColor.Dispose();

                throw HDevExpDefaultException;
            }
        }

        public void Draw_Tuple1(HTuple hv_FilePath, HTuple hv_FileName, HTuple hv_window,
            out HTuple hv_OutInt)
        {



            // Local iconic variables 

            HObject ho_Rectangle = null, ho_Rectangle1 = null;

            // Local control variables 

            HTuple hv_Tuple = new HTuple(), hv_Row11 = new HTuple();
            HTuple hv_Column11 = new HTuple(), hv_Row2 = new HTuple();
            HTuple hv_Column2 = new HTuple(), hv_Tuple4 = new HTuple();
            HTuple hv_Exception2 = new HTuple(), hv_Exception1 = new HTuple();
            HTuple hv_Exception = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_Rectangle);
            HOperatorSet.GenEmptyObj(out ho_Rectangle1);
            hv_OutInt = new HTuple();
            try
            {

                try
                {
                    try
                    {
                        hv_Tuple.Dispose();
                        HOperatorSet.ReadTuple(((hv_FilePath + "\\") + hv_FileName) + ".tup", out hv_Tuple);
                        HOperatorSet.SetColor(hv_window, "blue");
                        ho_Rectangle.Dispose();
                        HOperatorSet.GenRectangle1(out ho_Rectangle, hv_Tuple.TupleSelect(0), hv_Tuple.TupleSelect(
                            1), hv_Tuple.TupleSelect(2), hv_Tuple.TupleSelect(3));
                        HOperatorSet.DispObj(ho_Rectangle, hv_window);
                        HOperatorSet.SetColor(hv_window, "red");
                        try
                        {
                            hv_Row11.Dispose(); hv_Column11.Dispose(); hv_Row2.Dispose(); hv_Column2.Dispose();
                            HOperatorSet.DrawRectangle1Mod(hv_window, hv_Tuple.TupleSelect(0), hv_Tuple.TupleSelect(
                                1), hv_Tuple.TupleSelect(2), hv_Tuple.TupleSelect(3), out hv_Row11,
                                out hv_Column11, out hv_Row2, out hv_Column2);
                            ho_Rectangle1.Dispose();
                            HOperatorSet.GenRectangle1(out ho_Rectangle1, hv_Row11, hv_Column11,
                                hv_Row2, hv_Column2);
                            HOperatorSet.SetColor(hv_window, "green");
                            HOperatorSet.DispObj(ho_Rectangle1, hv_window);
                            //set_color (window, 'white')
                            //disp_obj (Rectangle, window)
                            hv_Tuple4.Dispose();
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_Tuple4 = new HTuple();
                                hv_Tuple4 = hv_Tuple4.TupleConcat(hv_Row11);
                                hv_Tuple4 = hv_Tuple4.TupleConcat(hv_Column11);
                                hv_Tuple4 = hv_Tuple4.TupleConcat(hv_Row2);
                                hv_Tuple4 = hv_Tuple4.TupleConcat(hv_Column2);
                            }
                            HOperatorSet.WriteTuple(hv_Tuple4, ((hv_FilePath + "\\") + hv_FileName) + ".tup");
                            hv_OutInt.Dispose();
                            hv_OutInt = 0;
                            ho_Rectangle.Dispose();
                            ho_Rectangle1.Dispose();

                            hv_Tuple.Dispose();
                            hv_Row11.Dispose();
                            hv_Column11.Dispose();
                            hv_Row2.Dispose();
                            hv_Column2.Dispose();
                            hv_Tuple4.Dispose();
                            hv_Exception2.Dispose();
                            hv_Exception1.Dispose();
                            hv_Exception.Dispose();

                            return;
                        }
                        // catch (Exception2) 
                        catch (HalconException HDevExpDefaultException3)
                        {
                            HDevExpDefaultException3.ToHTuple(out hv_Exception2);
                            hv_OutInt.Dispose();
                            hv_OutInt = 1;
                            ho_Rectangle.Dispose();
                            ho_Rectangle1.Dispose();

                            hv_Tuple.Dispose();
                            hv_Row11.Dispose();
                            hv_Column11.Dispose();
                            hv_Row2.Dispose();
                            hv_Column2.Dispose();
                            hv_Tuple4.Dispose();
                            hv_Exception2.Dispose();
                            hv_Exception1.Dispose();
                            hv_Exception.Dispose();

                            return;
                        }
                    }
                    // catch (Exception1) 
                    catch (HalconException HDevExpDefaultException2)
                    {
                        HDevExpDefaultException2.ToHTuple(out hv_Exception1);
                        HOperatorSet.SetColor(hv_window, "red");
                        try
                        {
                            hv_Row11.Dispose(); hv_Column11.Dispose(); hv_Row2.Dispose(); hv_Column2.Dispose();
                            HOperatorSet.DrawRectangle1(hv_window, out hv_Row11, out hv_Column11,
                                out hv_Row2, out hv_Column2);
                            ho_Rectangle1.Dispose();
                            HOperatorSet.GenRectangle1(out ho_Rectangle1, hv_Row11, hv_Column11,
                                hv_Row2, hv_Column2);
                            HOperatorSet.SetColor(hv_window, "blue");
                            hv_Tuple4.Dispose();
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_Tuple4 = new HTuple();
                                hv_Tuple4 = hv_Tuple4.TupleConcat(hv_Row11);
                                hv_Tuple4 = hv_Tuple4.TupleConcat(hv_Column11);
                                hv_Tuple4 = hv_Tuple4.TupleConcat(hv_Row2);
                                hv_Tuple4 = hv_Tuple4.TupleConcat(hv_Column2);
                            }
                            HOperatorSet.WriteTuple(hv_Tuple4, ((hv_FilePath + "\\") + hv_FileName) + ".tup");
                            hv_OutInt.Dispose();
                            hv_OutInt = 0;
                            ho_Rectangle.Dispose();
                            ho_Rectangle1.Dispose();

                            hv_Tuple.Dispose();
                            hv_Row11.Dispose();
                            hv_Column11.Dispose();
                            hv_Row2.Dispose();
                            hv_Column2.Dispose();
                            hv_Tuple4.Dispose();
                            hv_Exception2.Dispose();
                            hv_Exception1.Dispose();
                            hv_Exception.Dispose();

                            return;
                        }
                        // catch (Exception2) 
                        catch (HalconException HDevExpDefaultException3)
                        {
                            HDevExpDefaultException3.ToHTuple(out hv_Exception2);
                            hv_OutInt.Dispose();
                            hv_OutInt = 1;
                            ho_Rectangle.Dispose();
                            ho_Rectangle1.Dispose();

                            hv_Tuple.Dispose();
                            hv_Row11.Dispose();
                            hv_Column11.Dispose();
                            hv_Row2.Dispose();
                            hv_Column2.Dispose();
                            hv_Tuple4.Dispose();
                            hv_Exception2.Dispose();
                            hv_Exception1.Dispose();
                            hv_Exception.Dispose();

                            return;
                        }

                    }

                }
                // catch (Exception) 
                catch (HalconException HDevExpDefaultException1)
                {
                    HDevExpDefaultException1.ToHTuple(out hv_Exception);
                    disp_message(hv_window, (((hv_FilePath + "\\") + hv_FileName) + ".tup") + "失敗",
                        "image", 100, 0, "red", "true");
                    hv_OutInt.Dispose();
                    hv_OutInt = 1;
                    ho_Rectangle.Dispose();
                    ho_Rectangle1.Dispose();

                    hv_Tuple.Dispose();
                    hv_Row11.Dispose();
                    hv_Column11.Dispose();
                    hv_Row2.Dispose();
                    hv_Column2.Dispose();
                    hv_Tuple4.Dispose();
                    hv_Exception2.Dispose();
                    hv_Exception1.Dispose();
                    hv_Exception.Dispose();

                    return;
                }


            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_Rectangle.Dispose();
                ho_Rectangle1.Dispose();

                hv_Tuple.Dispose();
                hv_Row11.Dispose();
                hv_Column11.Dispose();
                hv_Row2.Dispose();
                hv_Column2.Dispose();
                hv_Tuple4.Dispose();
                hv_Exception2.Dispose();
                hv_Exception1.Dispose();
                hv_Exception.Dispose();

                throw HDevExpDefaultException;
            }
        }

        public void Draw_Tuple2(HTuple hv_FilePath, HTuple hv_FileName, HTuple hv_window,
            out HTuple hv_OutInt, out HTuple hv_Rect2Tuple)
        {



            // Local iconic variables 

            HObject ho_Rectangle = null, ho_Rect2 = null;

            // Local control variables 

            HTuple hv_Tuple = new HTuple(), hv_Row = new HTuple();
            HTuple hv_Column = new HTuple(), hv_Phi = new HTuple();
            HTuple hv_L1 = new HTuple(), hv_L2 = new HTuple(), hv_Exception2 = new HTuple();
            HTuple hv_Exception1 = new HTuple(), hv_Exception = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_Rectangle);
            HOperatorSet.GenEmptyObj(out ho_Rect2);
            hv_OutInt = new HTuple();
            hv_Rect2Tuple = new HTuple();
            try
            {
                try
                {
                    try
                    {
                        hv_Tuple.Dispose();
                        HOperatorSet.ReadTuple(((hv_FilePath + "\\") + hv_FileName) + ".tup", out hv_Tuple);
                        HOperatorSet.SetColor(hv_window, "blue");
                        ho_Rectangle.Dispose();
                        HOperatorSet.GenRectangle2(out ho_Rectangle, hv_Tuple.TupleSelect(0), hv_Tuple.TupleSelect(
                            1), hv_Tuple.TupleSelect(2), hv_Tuple.TupleSelect(3), hv_Tuple.TupleSelect(
                            4));
                        HOperatorSet.DispObj(ho_Rectangle, hv_window);
                        HOperatorSet.SetColor(hv_window, "red");
                        try
                        {
                            hv_Row.Dispose(); hv_Column.Dispose(); hv_Phi.Dispose(); hv_L1.Dispose(); hv_L2.Dispose();
                            HOperatorSet.DrawRectangle2Mod(hv_window, hv_Tuple.TupleSelect(0), hv_Tuple.TupleSelect(
                                1), hv_Tuple.TupleSelect(2), hv_Tuple.TupleSelect(3), hv_Tuple.TupleSelect(
                                4), out hv_Row, out hv_Column, out hv_Phi, out hv_L1, out hv_L2);
                            ho_Rect2.Dispose();
                            HOperatorSet.GenRectangle2(out ho_Rect2, hv_Row, hv_Column, hv_Phi, hv_L1,
                                hv_L2);
                            HOperatorSet.SetColor(hv_window, "green");
                            HOperatorSet.DispObj(ho_Rect2, hv_window);
                            //set_color (window, 'white')
                            //disp_obj (Rectangle, window)
                            hv_Rect2Tuple.Dispose();
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_Rect2Tuple = new HTuple();
                                hv_Rect2Tuple = hv_Rect2Tuple.TupleConcat(hv_Row);
                                hv_Rect2Tuple = hv_Rect2Tuple.TupleConcat(hv_Column);
                                hv_Rect2Tuple = hv_Rect2Tuple.TupleConcat(hv_Phi);
                                hv_Rect2Tuple = hv_Rect2Tuple.TupleConcat(hv_L1);
                                hv_Rect2Tuple = hv_Rect2Tuple.TupleConcat(hv_L2);
                            }
                            HOperatorSet.WriteTuple(hv_Rect2Tuple, ((hv_FilePath + "\\") + hv_FileName) + ".tup");
                            hv_OutInt.Dispose();
                            hv_OutInt = 0;
                            ho_Rectangle.Dispose();
                            ho_Rect2.Dispose();

                            hv_Tuple.Dispose();
                            hv_Row.Dispose();
                            hv_Column.Dispose();
                            hv_Phi.Dispose();
                            hv_L1.Dispose();
                            hv_L2.Dispose();
                            hv_Exception2.Dispose();
                            hv_Exception1.Dispose();
                            hv_Exception.Dispose();

                            return;
                        }
                        // catch (Exception2) 
                        catch (HalconException HDevExpDefaultException3)
                        {
                            HDevExpDefaultException3.ToHTuple(out hv_Exception2);
                            hv_OutInt.Dispose();
                            hv_OutInt = 1;
                            ho_Rectangle.Dispose();
                            ho_Rect2.Dispose();

                            hv_Tuple.Dispose();
                            hv_Row.Dispose();
                            hv_Column.Dispose();
                            hv_Phi.Dispose();
                            hv_L1.Dispose();
                            hv_L2.Dispose();
                            hv_Exception2.Dispose();
                            hv_Exception1.Dispose();
                            hv_Exception.Dispose();

                            return;
                        }
                    }
                    // catch (Exception1) 
                    catch (HalconException HDevExpDefaultException2)
                    {
                        HDevExpDefaultException2.ToHTuple(out hv_Exception1);
                        HOperatorSet.SetColor(hv_window, "red");
                        try
                        {
                            hv_Row.Dispose(); hv_Column.Dispose(); hv_Phi.Dispose(); hv_L1.Dispose(); hv_L2.Dispose();
                            HOperatorSet.DrawRectangle2(hv_window, out hv_Row, out hv_Column, out hv_Phi,
                                out hv_L1, out hv_L2);
                            ho_Rect2.Dispose();
                            HOperatorSet.GenRectangle2(out ho_Rect2, hv_Row, hv_Column, hv_Phi, hv_L1,
                                hv_L2);
                            HOperatorSet.SetColor(hv_window, "blue");
                            HOperatorSet.DispObj(ho_Rect2, hv_window);
                            hv_Rect2Tuple.Dispose();
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_Rect2Tuple = new HTuple();
                                hv_Rect2Tuple = hv_Rect2Tuple.TupleConcat(hv_Row);
                                hv_Rect2Tuple = hv_Rect2Tuple.TupleConcat(hv_Column);
                                hv_Rect2Tuple = hv_Rect2Tuple.TupleConcat(hv_Phi);
                                hv_Rect2Tuple = hv_Rect2Tuple.TupleConcat(hv_L1);
                                hv_Rect2Tuple = hv_Rect2Tuple.TupleConcat(hv_L2);
                            }
                            HOperatorSet.WriteTuple(hv_Rect2Tuple, ((hv_FilePath + "\\") + hv_FileName) + ".tup");
                            hv_OutInt.Dispose();
                            hv_OutInt = 0;
                            ho_Rectangle.Dispose();
                            ho_Rect2.Dispose();

                            hv_Tuple.Dispose();
                            hv_Row.Dispose();
                            hv_Column.Dispose();
                            hv_Phi.Dispose();
                            hv_L1.Dispose();
                            hv_L2.Dispose();
                            hv_Exception2.Dispose();
                            hv_Exception1.Dispose();
                            hv_Exception.Dispose();

                            return;
                        }
                        // catch (Exception2) 
                        catch (HalconException HDevExpDefaultException3)
                        {
                            HDevExpDefaultException3.ToHTuple(out hv_Exception2);
                            hv_OutInt.Dispose();
                            hv_OutInt = 1;
                            ho_Rectangle.Dispose();
                            ho_Rect2.Dispose();

                            hv_Tuple.Dispose();
                            hv_Row.Dispose();
                            hv_Column.Dispose();
                            hv_Phi.Dispose();
                            hv_L1.Dispose();
                            hv_L2.Dispose();
                            hv_Exception2.Dispose();
                            hv_Exception1.Dispose();
                            hv_Exception.Dispose();

                            return;
                        }
                    }
                }
                // catch (Exception) 
                catch (HalconException HDevExpDefaultException1)
                {
                    HDevExpDefaultException1.ToHTuple(out hv_Exception);
                    disp_message(hv_window, hv_Exception, "image", 100, 0, "red", "true");
                    hv_OutInt.Dispose();
                    hv_OutInt = 1;
                    ho_Rectangle.Dispose();
                    ho_Rect2.Dispose();

                    hv_Tuple.Dispose();
                    hv_Row.Dispose();
                    hv_Column.Dispose();
                    hv_Phi.Dispose();
                    hv_L1.Dispose();
                    hv_L2.Dispose();
                    hv_Exception2.Dispose();
                    hv_Exception1.Dispose();
                    hv_Exception.Dispose();

                    return;
                }

            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_Rectangle.Dispose();
                ho_Rect2.Dispose();

                hv_Tuple.Dispose();
                hv_Row.Dispose();
                hv_Column.Dispose();
                hv_Phi.Dispose();
                hv_L1.Dispose();
                hv_L2.Dispose();
                hv_Exception2.Dispose();
                hv_Exception1.Dispose();
                hv_Exception.Dispose();

                throw HDevExpDefaultException;
            }
        }

        public void Find_Shape_Model(HObject ho_Image, HObject ho_ROI, out HObject ho_TransContours,
            HTuple hv_window, HTuple hv_ModelID, HTuple hv_TimeOut, HTuple hv_AngleStar,
            HTuple hv_AngleExtent, HTuple hv_MinScore, HTuple hv_NumMatches, HTuple hv_MaxOverLap,
            HTuple hv_Greediness, out HTuple hv_ModelRow, out HTuple hv_ModelColumn, out HTuple hv_ModelAngle,
            out HTuple hv_HomMat, out HTuple hv_OutErr)
        {




            // Stack for temporary objects 
            HObject[] OTemp = new HObject[20];

            // Local iconic variables 

            HObject ho_ImageReduced = null, ho_ModelContours = null;
            HObject ho_TempTransContours, ho_Region = null, ho_RegionUnion = null;

            // Local control variables 

            HTuple hv_S1 = new HTuple(), hv_ModelScore = new HTuple();
            HTuple hv_S2 = new HTuple(), hv_time = new HTuple(), hv_Exception = new HTuple();
            HTuple hv_Length = new HTuple(), hv_MatchingObjIdx = new HTuple();
            HTuple hv_Greediness_COPY_INP_TMP = new HTuple(hv_Greediness);
            HTuple hv_MaxOverLap_COPY_INP_TMP = new HTuple(hv_MaxOverLap);

            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_TransContours);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced);
            HOperatorSet.GenEmptyObj(out ho_ModelContours);
            HOperatorSet.GenEmptyObj(out ho_TempTransContours);
            HOperatorSet.GenEmptyObj(out ho_Region);
            HOperatorSet.GenEmptyObj(out ho_RegionUnion);
            hv_ModelRow = new HTuple();
            hv_ModelColumn = new HTuple();
            hv_ModelAngle = new HTuple();
            hv_HomMat = new HTuple();
            hv_OutErr = new HTuple();
            try
            {
                HOperatorSet.SetShapeModelParam(hv_ModelID, "timeout", hv_TimeOut);
                HOperatorSet.SetSystem("timer_mode", "multimedia_timer");

                if ((int)(new HTuple(hv_MaxOverLap_COPY_INP_TMP.TupleEqual(""))) != 0)
                {
                    hv_MaxOverLap_COPY_INP_TMP.Dispose();
                    hv_MaxOverLap_COPY_INP_TMP = 0.5;
                }

                if ((int)(new HTuple(hv_Greediness_COPY_INP_TMP.TupleEqual(""))) != 0)
                {
                    hv_Greediness_COPY_INP_TMP.Dispose();
                    hv_Greediness_COPY_INP_TMP = 0.9;
                }

                try
                {
                    ho_ImageReduced.Dispose();
                    HOperatorSet.ReduceDomain(ho_Image, ho_ROI, out ho_ImageReduced);
                    ho_ModelContours.Dispose();
                    HOperatorSet.GetShapeModelContours(out ho_ModelContours, hv_ModelID, 1);
                    hv_S1.Dispose();
                    HOperatorSet.CountSeconds(out hv_S1);
                    hv_ModelRow.Dispose(); hv_ModelColumn.Dispose(); hv_ModelAngle.Dispose(); hv_ModelScore.Dispose();
                    HOperatorSet.FindShapeModel(ho_ImageReduced, hv_ModelID, hv_AngleStar, hv_AngleExtent,
                        hv_MinScore, hv_NumMatches, hv_MaxOverLap_COPY_INP_TMP, "least_squares",
                        (new HTuple(4)).TupleConcat(1), hv_Greediness_COPY_INP_TMP, out hv_ModelRow, out hv_ModelColumn, out hv_ModelAngle,
                        out hv_ModelScore);
                    hv_S2.Dispose();
                    HOperatorSet.CountSeconds(out hv_S2);
                    hv_time.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_time = (hv_S2 - hv_S1) * 1000.0;
                    }
                    //disp_message (window, '找模版时间=' + time +'ms', 'image', 0, 0, 'red', 'false')
                }
                // catch (Exception) 
                catch (HalconException HDevExpDefaultException1)
                {
                    HDevExpDefaultException1.ToHTuple(out hv_Exception);
                    hv_S2.Dispose();
                    HOperatorSet.CountSeconds(out hv_S2);
                    hv_time.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_time = (hv_S2 - hv_S1) * 1000.0;
                    }
                    disp_message(hv_window, ("找模版时间过长Time：=" + hv_time) + "ms", "image",
                        0, 0, "red", "false");
                    hv_OutErr.Dispose();
                    hv_OutErr = 1;
                    ho_ImageReduced.Dispose();
                    ho_ModelContours.Dispose();
                    ho_TempTransContours.Dispose();
                    ho_Region.Dispose();
                    ho_RegionUnion.Dispose();

                    hv_Greediness_COPY_INP_TMP.Dispose();
                    hv_MaxOverLap_COPY_INP_TMP.Dispose();
                    hv_S1.Dispose();
                    hv_ModelScore.Dispose();
                    hv_S2.Dispose();
                    hv_time.Dispose();
                    hv_Exception.Dispose();
                    hv_Length.Dispose();
                    hv_MatchingObjIdx.Dispose();

                    return;
                }
                hv_Length.Dispose();
                HOperatorSet.TupleLength(hv_ModelScore, out hv_Length);
                ho_TransContours.Dispose();
                HOperatorSet.GenEmptyObj(out ho_TransContours);
                ho_TempTransContours.Dispose();
                HOperatorSet.GenEmptyObj(out ho_TempTransContours);
                if ((int)(new HTuple(hv_Length.TupleGreaterEqual(1))) != 0)
                {
                    for (hv_MatchingObjIdx = 0; (int)hv_MatchingObjIdx <= (int)((new HTuple(hv_ModelScore.TupleLength()
                        )) - 1); hv_MatchingObjIdx = (int)hv_MatchingObjIdx + 1)
                    {
                        hv_HomMat.Dispose();
                        HOperatorSet.HomMat2dIdentity(out hv_HomMat);
                        {
                            HTuple ExpTmpOutVar_0;
                            HOperatorSet.HomMat2dRotate(hv_HomMat, hv_ModelAngle.TupleSelect(hv_MatchingObjIdx),
                                0, 0, out ExpTmpOutVar_0);
                            hv_HomMat.Dispose();
                            hv_HomMat = ExpTmpOutVar_0;
                        }
                        {
                            HTuple ExpTmpOutVar_0;
                            HOperatorSet.HomMat2dTranslate(hv_HomMat, hv_ModelRow.TupleSelect(hv_MatchingObjIdx),
                                hv_ModelColumn.TupleSelect(hv_MatchingObjIdx), out ExpTmpOutVar_0);
                            hv_HomMat.Dispose();
                            hv_HomMat = ExpTmpOutVar_0;
                        }
                        ho_TempTransContours.Dispose();
                        HOperatorSet.AffineTransContourXld(ho_ModelContours, out ho_TempTransContours,
                            hv_HomMat);
                        if (HDevWindowStack.IsOpen())
                        {
                            //dev_display (TransContours)
                        }
                        ho_Region.Dispose();
                        HOperatorSet.GenRegionContourXld(ho_TempTransContours, out ho_Region, "filled");
                        ho_RegionUnion.Dispose();
                        HOperatorSet.Union1(ho_Region, out ho_RegionUnion);
                        {
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.ConcatObj(ho_TransContours, ho_RegionUnion, out ExpTmpOutVar_0
                                );
                            ho_TransContours.Dispose();
                            ho_TransContours = ExpTmpOutVar_0;
                        }
                    }
                    //disp_obj (TransContours, window)
                }
                else
                {
                    hv_OutErr.Dispose();
                    hv_OutErr = 1;
                    disp_message(hv_window, "找模版失败！", "image", 100, 0, "red", "false");
                    ho_ImageReduced.Dispose();
                    ho_ModelContours.Dispose();
                    ho_TempTransContours.Dispose();
                    ho_Region.Dispose();
                    ho_RegionUnion.Dispose();

                    hv_Greediness_COPY_INP_TMP.Dispose();
                    hv_MaxOverLap_COPY_INP_TMP.Dispose();
                    hv_S1.Dispose();
                    hv_ModelScore.Dispose();
                    hv_S2.Dispose();
                    hv_time.Dispose();
                    hv_Exception.Dispose();
                    hv_Length.Dispose();
                    hv_MatchingObjIdx.Dispose();

                    return;
                }
                hv_OutErr.Dispose();
                hv_OutErr = 0;
                ho_ImageReduced.Dispose();
                ho_ModelContours.Dispose();
                ho_TempTransContours.Dispose();
                ho_Region.Dispose();
                ho_RegionUnion.Dispose();

                hv_Greediness_COPY_INP_TMP.Dispose();
                hv_MaxOverLap_COPY_INP_TMP.Dispose();
                hv_S1.Dispose();
                hv_ModelScore.Dispose();
                hv_S2.Dispose();
                hv_time.Dispose();
                hv_Exception.Dispose();
                hv_Length.Dispose();
                hv_MatchingObjIdx.Dispose();

                return;


            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_ImageReduced.Dispose();
                ho_ModelContours.Dispose();
                ho_TempTransContours.Dispose();
                ho_Region.Dispose();
                ho_RegionUnion.Dispose();

                hv_Greediness_COPY_INP_TMP.Dispose();
                hv_MaxOverLap_COPY_INP_TMP.Dispose();
                hv_S1.Dispose();
                hv_ModelScore.Dispose();
                hv_S2.Dispose();
                hv_time.Dispose();
                hv_Exception.Dispose();
                hv_Length.Dispose();
                hv_MatchingObjIdx.Dispose();

                throw HDevExpDefaultException;
            }
        }
        public void Find_Scale_Shape_Model(HObject ho_Image, HObject ho_ROI, out HObject ho_ContoursAffinTrans,
            HTuple hv_window, HTuple hv_ModelID, HTuple hv_TimeOut, HTuple hv_AngleStar,
            HTuple hv_AngleExtent, HTuple hv_SacleMin, HTuple hv_SacleMax, HTuple hv_MinScore,
            HTuple hv_NumMatches, HTuple hv_MaxOverLap, HTuple hv_Greediness, out HTuple hv_ModelRow,
            out HTuple hv_ModelColumn, out HTuple hv_ModelAngle, out HTuple hv_ModelScale,
            out HTuple hv_HomMat2D, out HTuple hv_OutInt)
        {




            // Stack for temporary objects 
            HObject[] OTemp = new HObject[20];

            // Local iconic variables 

            HObject ho_ImageReduced = null, ho_ModelContours = null;
            HObject ho_TempAffinTrans = null;

            // Local control variables 

            HTuple hv_S1 = new HTuple(), hv_ModelScore = new HTuple();
            HTuple hv_S2 = new HTuple(), hv_time = new HTuple(), hv_Exception = new HTuple();
            HTuple hv_Length = new HTuple(), hv_i = new HTuple(), hv_HomMat2DIdentity = new HTuple();
            HTuple hv_HomMat2DCompose = new HTuple();
            HTuple hv_Greediness_COPY_INP_TMP = new HTuple(hv_Greediness);
            HTuple hv_MaxOverLap_COPY_INP_TMP = new HTuple(hv_MaxOverLap);

            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_ContoursAffinTrans);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced);
            HOperatorSet.GenEmptyObj(out ho_ModelContours);
            HOperatorSet.GenEmptyObj(out ho_TempAffinTrans);
            hv_ModelRow = new HTuple();
            hv_ModelColumn = new HTuple();
            hv_ModelAngle = new HTuple();
            hv_ModelScale = new HTuple();
            hv_HomMat2D = new HTuple();
            hv_OutInt = new HTuple();
            try
            {
                HOperatorSet.SetShapeModelParam(hv_ModelID, "timeout", hv_TimeOut);
                HOperatorSet.SetSystem("timer_mode", "multimedia_timer");

                if ((int)(new HTuple(hv_MaxOverLap_COPY_INP_TMP.TupleEqual(""))) != 0)
                {
                    hv_MaxOverLap_COPY_INP_TMP.Dispose();
                    hv_MaxOverLap_COPY_INP_TMP = 0.5;
                }

                if ((int)(new HTuple(hv_Greediness_COPY_INP_TMP.TupleEqual(""))) != 0)
                {
                    hv_Greediness_COPY_INP_TMP.Dispose();
                    hv_Greediness_COPY_INP_TMP = 0.9;
                }

                HTuple hv_MatchResultID = new HTuple();
                try
                {
                    ho_ImageReduced.Dispose();
                    HOperatorSet.ReduceDomain(ho_Image, ho_ROI, out ho_ImageReduced);
                    ho_ModelContours.Dispose();
                    HOperatorSet.GetShapeModelContours(out ho_ModelContours, hv_ModelID, 1);
                    hv_S1.Dispose();
                    HOperatorSet.CountSeconds(out hv_S1);
                    hv_ModelRow.Dispose(); hv_ModelColumn.Dispose(); hv_ModelAngle.Dispose(); hv_ModelScale.Dispose(); hv_ModelScore.Dispose();
                    HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "border_shape_models", "false");
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "angle_start", hv_AngleStar
                            );
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "angle_end", hv_AngleStar + hv_AngleExtent
                            );
                    }
                    HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "min_score", this.FindModelParam.mMinScore.Value);
                    HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "num_matches", this.FindModelParam.mNumMatches.Value);
                    HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "subpixel", this.FindModelParam.mSubpixelEnum.Value.ToString());
                    HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "greediness", this.FindModelParam.mGreediness.Value);
                    HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "pyramid_level_lowest", this.FindModelParam.mLastPyramidLevel.Value);

                    hv_MatchResultID.Dispose();

                    HOperatorSet.FindGenericShapeModel(ho_ImageReduced, hv_ModelID, out hv_MatchResultID,
                        out hv_Length);

                    if (hv_Length.Length > 0)
                    {
                        HTuple hv_I = new HTuple(0);
                        HOperatorSet.GetGenericShapeModelResult(hv_MatchResultID, hv_I, "row", out hv_ModelRow);
                        HOperatorSet.GetGenericShapeModelResult(hv_MatchResultID, hv_I, "column", out hv_ModelColumn);
                        HOperatorSet.GetGenericShapeModelResult(hv_MatchResultID, hv_I, "angle", out hv_ModelAngle);
                        HOperatorSet.GetGenericShapeModelResult(hv_MatchResultID, hv_I, "scale_row", out hv_ModelScale);
                        HOperatorSet.GetGenericShapeModelResult(hv_MatchResultID, hv_I, "scale_column", out hv_ModelScale);
                        HOperatorSet.GetGenericShapeModelResult(hv_MatchResultID, hv_I, "hom_mat_2d", out hv_HomMat2D);
                        HOperatorSet.GetGenericShapeModelResult(hv_MatchResultID, hv_I, "score", out hv_ModelScore);
                    }

                    hv_MatchResultID.Dispose();
                    hv_S2.Dispose();
                    HOperatorSet.CountSeconds(out hv_S2);
                    hv_time.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_time = (hv_S2 - hv_S1) * 1000.0;
                    }
                    //disp_message (window, '找模版时间=' + time +'ms', 'image', 0, 0, 'red', 'false')
                }
                // catch (Exception) 
                catch (HalconException HDevExpDefaultException1)
                {
                    HDevExpDefaultException1.ToHTuple(out hv_Exception);
                    hv_S2.Dispose();
                    HOperatorSet.CountSeconds(out hv_S2);
                    hv_time.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_time = (hv_S2 - hv_S1) * 1000.0;
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        disp_message(hv_window, ("找模版时间过长Time：=" + hv_time) + "ms", "image",
                            0, 0, "red", "false");
                    }
                    hv_OutInt.Dispose();
                    hv_OutInt = 1;
                    ho_ImageReduced.Dispose();
                    ho_ModelContours.Dispose();
                    ho_TempAffinTrans.Dispose();

                    hv_Greediness_COPY_INP_TMP.Dispose();
                    hv_MaxOverLap_COPY_INP_TMP.Dispose();
                    hv_S1.Dispose();
                    hv_ModelScore.Dispose();
                    hv_S2.Dispose();
                    hv_time.Dispose();
                    hv_Exception.Dispose();
                    hv_Length.Dispose();
                    hv_i.Dispose();
                    hv_HomMat2DIdentity.Dispose();
                    hv_HomMat2DCompose.Dispose();
                    hv_MatchResultID.Dispose();

                    return;
                }
                hv_Length.Dispose();
                HOperatorSet.TupleLength(hv_ModelScore, out hv_Length);
                ho_ContoursAffinTrans.Dispose();
                HOperatorSet.GenEmptyObj(out ho_ContoursAffinTrans);
                if ((int)(new HTuple(hv_Length.TupleGreaterEqual(1))) != 0)
                {
                    for (hv_i = 0; (int)hv_i <= (int)((new HTuple(hv_ModelScore.TupleLength())) - 1); hv_i = (int)hv_i + 1)
                    {
                        hv_HomMat2DIdentity.Dispose();
                        HOperatorSet.HomMat2dIdentity(out hv_HomMat2DIdentity);
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            HTuple ExpTmpOutVar_0;
                            HOperatorSet.HomMat2dScale(hv_HomMat2DIdentity, hv_ModelScale.TupleSelect(
                                hv_i), hv_ModelScale.TupleSelect(hv_i), 0, 0, out ExpTmpOutVar_0);
                            hv_HomMat2DIdentity.Dispose();
                            hv_HomMat2DIdentity = ExpTmpOutVar_0;
                        }
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_HomMat2D.Dispose();
                            HOperatorSet.VectorAngleToRigid(0, 0, 0, hv_ModelRow.TupleSelect(hv_i),
                                hv_ModelColumn.TupleSelect(hv_i), hv_ModelAngle.TupleSelect(hv_i),
                                out hv_HomMat2D);
                        }
                        hv_HomMat2DCompose.Dispose();
                        HOperatorSet.HomMat2dCompose(hv_HomMat2D, hv_HomMat2DIdentity, out hv_HomMat2DCompose);
                        ho_TempAffinTrans.Dispose();
                        HOperatorSet.AffineTransContourXld(ho_ModelContours, out ho_TempAffinTrans,
                            hv_HomMat2DCompose);
                        {
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.ConcatObj(ho_ContoursAffinTrans, ho_TempAffinTrans, out ExpTmpOutVar_0
                                );
                            ho_ContoursAffinTrans.Dispose();
                            ho_ContoursAffinTrans = ExpTmpOutVar_0;
                        }
                    }
                    HOperatorSet.DispObj(ho_ContoursAffinTrans, hv_window);
                }
                else
                {
                    hv_OutInt.Dispose();
                    hv_OutInt = 1;
                    disp_message(hv_window, "找模版失败！", "image", 100, 0, "red", "false");
                    ho_ImageReduced.Dispose();
                    ho_ModelContours.Dispose();
                    ho_TempAffinTrans.Dispose();

                    hv_Greediness_COPY_INP_TMP.Dispose();
                    hv_MaxOverLap_COPY_INP_TMP.Dispose();
                    hv_S1.Dispose();
                    hv_ModelScore.Dispose();
                    hv_S2.Dispose();
                    hv_time.Dispose();
                    hv_Exception.Dispose();
                    hv_Length.Dispose();
                    hv_i.Dispose();
                    hv_HomMat2DIdentity.Dispose();
                    hv_HomMat2DCompose.Dispose();

                    return;
                }
                hv_OutInt.Dispose();
                hv_OutInt = 0;
                ho_ImageReduced.Dispose();
                ho_ModelContours.Dispose();
                ho_TempAffinTrans.Dispose();

                hv_Greediness_COPY_INP_TMP.Dispose();
                hv_MaxOverLap_COPY_INP_TMP.Dispose();
                hv_S1.Dispose();
                hv_ModelScore.Dispose();
                hv_S2.Dispose();
                hv_time.Dispose();
                hv_Exception.Dispose();
                hv_Length.Dispose();
                hv_i.Dispose();
                hv_HomMat2DIdentity.Dispose();
                hv_HomMat2DCompose.Dispose();

                return;


            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_ImageReduced.Dispose();
                ho_ModelContours.Dispose();
                ho_TempAffinTrans.Dispose();

                hv_Greediness_COPY_INP_TMP.Dispose();
                hv_MaxOverLap_COPY_INP_TMP.Dispose();
                hv_S1.Dispose();
                hv_ModelScore.Dispose();
                hv_S2.Dispose();
                hv_time.Dispose();
                hv_Exception.Dispose();
                hv_Length.Dispose();
                hv_i.Dispose();
                hv_HomMat2DIdentity.Dispose();
                hv_HomMat2DCompose.Dispose();

                throw HDevExpDefaultException;
            }
        }

        public void FindLineByModel(HObject ho_Image, out HObject ho_ObjectsConcat, HTuple hv_ParamPath, HTuple hv_IsFollowMode,
            HTuple hv_HomMat, HTuple hv_HomMatStandard, HTuple hv_Rect2, HTuple hv_Sigma,
            HTuple hv_Threshold, HTuple hv_Transition, HTuple hv_Select, HTuple hv_ClipIndex,
            HTuple hv_DispRect2, HTuple hv_DispCross, HTuple hv_window, out HTuple hv_RowBegin,
            out HTuple hv_ColBegin, out HTuple hv_RowEnd, out HTuple hv_ColEnd, out HTuple hv_Result,
            out HTuple hv_LineList)
        {




            // Local iconic variables 

            HObject ho_Rectangle = null, ho_Cross = null, ho_Contour = null;

            // Local control variables 

            HTuple hv_RowOut = new HTuple(), hv_ColOut = new HTuple();
            HTuple hv_PhiOut = new HTuple(), hv_L1 = new HTuple();
            HTuple hv_L2 = new HTuple(), hv_HomMat2DInvert = new HTuple();
            HTuple hv_Qx = new HTuple(), hv_Qy = new HTuple(), hv_Qx1 = new HTuple();
            HTuple hv_Qy1 = new HTuple(), hv_SSx = new HTuple(), hv_SSy = new HTuple();
            HTuple hv_SPhi1 = new HTuple(), hv_STheta = new HTuple();
            HTuple hv_STx = new HTuple(), hv_STy = new HTuple(), hv_Sx = new HTuple();
            HTuple hv_Sy = new HTuple(), hv_Phi1 = new HTuple(), hv_Theta = new HTuple();
            HTuple hv_Tx = new HTuple(), hv_Ty = new HTuple(), hv_RowResult = new HTuple();
            HTuple hv_ColResult = new HTuple(), hv_R = new HTuple();
            HTuple hv_C = new HTuple(), hv_OutInt = new HTuple(), hv_Exception = new HTuple();
            HTuple hv_HomMatStandard_COPY_INP_TMP = new HTuple(hv_HomMatStandard);
            HTuple hv_Rect2_COPY_INP_TMP = new HTuple(hv_Rect2);

            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_ObjectsConcat);
            HOperatorSet.GenEmptyObj(out ho_Rectangle);
            HOperatorSet.GenEmptyObj(out ho_Cross);
            HOperatorSet.GenEmptyObj(out ho_Contour);
            hv_RowBegin = new HTuple();
            hv_ColBegin = new HTuple();
            hv_RowEnd = new HTuple();
            hv_ColEnd = new HTuple();
            hv_Result = new HTuple();
            hv_LineList = new HTuple();
            try
            {
                try
                {
                    hv_RowOut.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_RowOut = hv_Rect2_COPY_INP_TMP.TupleSelect(
                            0);
                    }
                    hv_ColOut.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_ColOut = hv_Rect2_COPY_INP_TMP.TupleSelect(
                            1);
                    }
                    hv_PhiOut.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_PhiOut = hv_Rect2_COPY_INP_TMP.TupleSelect(
                            2);
                    }
                    hv_L1.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_L1 = hv_Rect2_COPY_INP_TMP.TupleSelect(
                            3);
                    }
                    hv_L2.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_L2 = hv_Rect2_COPY_INP_TMP.TupleSelect(
                            4);
                    }
                    if ((int)(new HTuple(hv_IsFollowMode.TupleEqual(1))) != 0)
                    {
                        hv_HomMatStandard_COPY_INP_TMP.Dispose();
                        HOperatorSet.ReadTuple(hv_ParamPath + "\\" + "HomMat", out hv_HomMatStandard_COPY_INP_TMP);
                        hv_HomMat2DInvert.Dispose();
                        HOperatorSet.HomMat2dInvert(hv_HomMatStandard_COPY_INP_TMP, out hv_HomMat2DInvert);
                        hv_Qx.Dispose(); hv_Qy.Dispose();
                        HOperatorSet.AffineTransPoint2d(hv_HomMat2DInvert, hv_RowOut, hv_ColOut,
                            out hv_Qx, out hv_Qy);
                        //gen_rectangle2 (Rectangle, Qx, Qy, Rect2[2], Rect2[3], Rect2[4])
                        //disp_obj (Rectangle, window)
                        hv_Qx1.Dispose(); hv_Qy1.Dispose();
                        HOperatorSet.AffineTransPoint2d(hv_HomMat, hv_Qx, hv_Qy, out hv_Qx1, out hv_Qy1);
                        hv_SSx.Dispose(); hv_SSy.Dispose(); hv_SPhi1.Dispose(); hv_STheta.Dispose(); hv_STx.Dispose(); hv_STy.Dispose();
                        HOperatorSet.HomMat2dToAffinePar(hv_HomMatStandard_COPY_INP_TMP, out hv_SSx,
                            out hv_SSy, out hv_SPhi1, out hv_STheta, out hv_STx, out hv_STy);
                        hv_Sx.Dispose(); hv_Sy.Dispose(); hv_Phi1.Dispose(); hv_Theta.Dispose(); hv_Tx.Dispose(); hv_Ty.Dispose();
                        HOperatorSet.HomMat2dToAffinePar(hv_HomMat, out hv_Sx, out hv_Sy, out hv_Phi1,
                            out hv_Theta, out hv_Tx, out hv_Ty);
                        //RowOut := RowOut+(Tx-STx)
                        //ColOut := ColOut+(Ty-STy)
                        hv_RowOut.Dispose();
                        hv_RowOut = new HTuple(hv_Qx1);
                        hv_ColOut.Dispose();
                        hv_ColOut = new HTuple(hv_Qy1);
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_PhiOut = hv_PhiOut + (hv_Phi1 - hv_Theta);
                                hv_PhiOut.Dispose();
                                hv_PhiOut = ExpTmpLocalVar_PhiOut;
                            }
                        }
                    }

                    hv_Rect2_COPY_INP_TMP.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_Rect2_COPY_INP_TMP = new HTuple();
                        hv_Rect2_COPY_INP_TMP = hv_Rect2_COPY_INP_TMP.TupleConcat(hv_RowOut);
                        hv_Rect2_COPY_INP_TMP = hv_Rect2_COPY_INP_TMP.TupleConcat(hv_ColOut);
                        hv_Rect2_COPY_INP_TMP = hv_Rect2_COPY_INP_TMP.TupleConcat(hv_PhiOut);
                        hv_Rect2_COPY_INP_TMP = hv_Rect2_COPY_INP_TMP.TupleConcat(hv_L1);
                        hv_Rect2_COPY_INP_TMP = hv_Rect2_COPY_INP_TMP.TupleConcat(hv_L2);
                    }
                    ho_Rectangle.Dispose();
                    HOperatorSet.GenRectangle2(out ho_Rectangle, hv_Rect2_COPY_INP_TMP.TupleSelect(
                        0), hv_Rect2_COPY_INP_TMP.TupleSelect(1), hv_Rect2_COPY_INP_TMP.TupleSelect(
                        2), hv_Rect2_COPY_INP_TMP.TupleSelect(3), hv_Rect2_COPY_INP_TMP.TupleSelect(
                        4));
                    HOperatorSet.DispObj(ho_Rectangle, hv_window);
                    hv_RowBegin.Dispose(); hv_ColBegin.Dispose(); hv_RowEnd.Dispose(); hv_ColEnd.Dispose(); hv_RowResult.Dispose(); hv_ColResult.Dispose(); hv_Result.Dispose();
                    FitLine(ho_Image, hv_Rect2_COPY_INP_TMP, hv_Sigma, hv_Threshold, hv_Transition,
                        hv_Select, hv_ClipIndex, hv_DispRect2, hv_DispCross, hv_window, out hv_RowBegin,
                        out hv_ColBegin, out hv_RowEnd, out hv_ColEnd, out hv_RowResult, out hv_ColResult,
                        out hv_Result);
                    if ((int)(new HTuple(hv_Result.TupleEqual(0))) != 0)
                    {
                        //乘以4是因为，线段两个点，4个坐标
                        if (hv_LineList == null)
                            hv_LineList = new HTuple();
                        hv_LineList[0] = hv_RowBegin;
                        if (hv_LineList == null)
                            hv_LineList = new HTuple();
                        hv_LineList[1] = hv_ColBegin;
                        if (hv_LineList == null)
                            hv_LineList = new HTuple();
                        hv_LineList[2] = hv_RowEnd;
                        if (hv_LineList == null)
                            hv_LineList = new HTuple();
                        hv_LineList[3] = hv_ColEnd;
                        HOperatorSet.DispLine(hv_window, hv_RowBegin, hv_ColBegin, hv_RowEnd, hv_ColEnd);
                        hv_R.Dispose();
                        hv_R = new HTuple();
                        hv_C.Dispose();
                        hv_C = new HTuple();
                        if (HDevWindowStack.IsOpen())
                        {
                            HOperatorSet.SetColor(HDevWindowStack.GetActive(), "green");
                        }
                        //disp_cross (window, RowResult, ColResult, 50, PhiOut+rad(45))
                        ho_Cross.Dispose();
                        HOperatorSet.GenCrossContourXld(out ho_Cross, hv_RowResult, hv_ColResult,
                            30, hv_PhiOut + ((new HTuple(45)).TupleRad()));

                        hv_R.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_R = new HTuple();
                            hv_R = hv_R.TupleConcat(hv_RowBegin);
                            hv_R = hv_R.TupleConcat(hv_RowEnd);
                        }
                        hv_C.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_C = new HTuple();
                            hv_C = hv_C.TupleConcat(hv_ColBegin);
                            hv_C = hv_C.TupleConcat(hv_ColEnd);
                        }
                        if (HDevWindowStack.IsOpen())
                        {
                            HOperatorSet.SetColor(HDevWindowStack.GetActive(), "green");
                        }
                        ho_Contour.Dispose();
                        HOperatorSet.GenContourPolygonXld(out ho_Contour, hv_R, hv_C);
                        ho_ObjectsConcat.Dispose();
                        HOperatorSet.ConcatObj(ho_Cross, ho_Contour, out ho_ObjectsConcat);
                    }
                    else
                    {
                        disp_message(hv_window, "找线错误！", "window", 0, 0, "red", "true");
                        hv_OutInt.Dispose();
                        hv_OutInt = 1;
                        ho_Rectangle.Dispose();
                        ho_Cross.Dispose();
                        ho_Contour.Dispose();

                        hv_HomMatStandard_COPY_INP_TMP.Dispose();
                        hv_Rect2_COPY_INP_TMP.Dispose();
                        hv_RowOut.Dispose();
                        hv_ColOut.Dispose();
                        hv_PhiOut.Dispose();
                        hv_L1.Dispose();
                        hv_L2.Dispose();
                        hv_HomMat2DInvert.Dispose();
                        hv_Qx.Dispose();
                        hv_Qy.Dispose();
                        hv_Qx1.Dispose();
                        hv_Qy1.Dispose();
                        hv_SSx.Dispose();
                        hv_SSy.Dispose();
                        hv_SPhi1.Dispose();
                        hv_STheta.Dispose();
                        hv_STx.Dispose();
                        hv_STy.Dispose();
                        hv_Sx.Dispose();
                        hv_Sy.Dispose();
                        hv_Phi1.Dispose();
                        hv_Theta.Dispose();
                        hv_Tx.Dispose();
                        hv_Ty.Dispose();
                        hv_RowResult.Dispose();
                        hv_ColResult.Dispose();
                        hv_R.Dispose();
                        hv_C.Dispose();
                        hv_OutInt.Dispose();
                        hv_Exception.Dispose();

                        return;
                    }
                    hv_OutInt.Dispose();
                    hv_OutInt = 0;
                    ho_Rectangle.Dispose();
                    ho_Cross.Dispose();
                    ho_Contour.Dispose();

                    hv_HomMatStandard_COPY_INP_TMP.Dispose();
                    hv_Rect2_COPY_INP_TMP.Dispose();
                    hv_RowOut.Dispose();
                    hv_ColOut.Dispose();
                    hv_PhiOut.Dispose();
                    hv_L1.Dispose();
                    hv_L2.Dispose();
                    hv_HomMat2DInvert.Dispose();
                    hv_Qx.Dispose();
                    hv_Qy.Dispose();
                    hv_Qx1.Dispose();
                    hv_Qy1.Dispose();
                    hv_SSx.Dispose();
                    hv_SSy.Dispose();
                    hv_SPhi1.Dispose();
                    hv_STheta.Dispose();
                    hv_STx.Dispose();
                    hv_STy.Dispose();
                    hv_Sx.Dispose();
                    hv_Sy.Dispose();
                    hv_Phi1.Dispose();
                    hv_Theta.Dispose();
                    hv_Tx.Dispose();
                    hv_Ty.Dispose();
                    hv_RowResult.Dispose();
                    hv_ColResult.Dispose();
                    hv_R.Dispose();
                    hv_C.Dispose();
                    hv_OutInt.Dispose();
                    hv_Exception.Dispose();

                    return;
                }
                // catch (Exception) 
                catch (HalconException HDevExpDefaultException1)
                {
                    HDevExpDefaultException1.ToHTuple(out hv_Exception);
                    hv_OutInt.Dispose();
                    hv_OutInt = 1;
                    ho_Rectangle.Dispose();
                    ho_Cross.Dispose();
                    ho_Contour.Dispose();

                    hv_HomMatStandard_COPY_INP_TMP.Dispose();
                    hv_Rect2_COPY_INP_TMP.Dispose();
                    hv_RowOut.Dispose();
                    hv_ColOut.Dispose();
                    hv_PhiOut.Dispose();
                    hv_L1.Dispose();
                    hv_L2.Dispose();
                    hv_HomMat2DInvert.Dispose();
                    hv_Qx.Dispose();
                    hv_Qy.Dispose();
                    hv_Qx1.Dispose();
                    hv_Qy1.Dispose();
                    hv_SSx.Dispose();
                    hv_SSy.Dispose();
                    hv_SPhi1.Dispose();
                    hv_STheta.Dispose();
                    hv_STx.Dispose();
                    hv_STy.Dispose();
                    hv_Sx.Dispose();
                    hv_Sy.Dispose();
                    hv_Phi1.Dispose();
                    hv_Theta.Dispose();
                    hv_Tx.Dispose();
                    hv_Ty.Dispose();
                    hv_RowResult.Dispose();
                    hv_ColResult.Dispose();
                    hv_R.Dispose();
                    hv_C.Dispose();
                    hv_OutInt.Dispose();
                    hv_Exception.Dispose();

                    return;
                }
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_Rectangle.Dispose();
                ho_Cross.Dispose();
                ho_Contour.Dispose();

                hv_HomMatStandard_COPY_INP_TMP.Dispose();
                hv_Rect2_COPY_INP_TMP.Dispose();
                hv_RowOut.Dispose();
                hv_ColOut.Dispose();
                hv_PhiOut.Dispose();
                hv_L1.Dispose();
                hv_L2.Dispose();
                hv_HomMat2DInvert.Dispose();
                hv_Qx.Dispose();
                hv_Qy.Dispose();
                hv_Qx1.Dispose();
                hv_Qy1.Dispose();
                hv_SSx.Dispose();
                hv_SSy.Dispose();
                hv_SPhi1.Dispose();
                hv_STheta.Dispose();
                hv_STx.Dispose();
                hv_STy.Dispose();
                hv_Sx.Dispose();
                hv_Sy.Dispose();
                hv_Phi1.Dispose();
                hv_Theta.Dispose();
                hv_Tx.Dispose();
                hv_Ty.Dispose();
                hv_RowResult.Dispose();
                hv_ColResult.Dispose();
                hv_R.Dispose();
                hv_C.Dispose();
                hv_OutInt.Dispose();
                hv_Exception.Dispose();

                throw HDevExpDefaultException;
            }
        }

        public void FitLine(HObject ho_Image, HTuple hv_Rect2, HTuple hv_Sigma, HTuple hv_Threshold,
            HTuple hv_Transition, HTuple hv_Select, HTuple hv_ClipIndex, HTuple hv_DispClipRect2,
            HTuple hv_DispCross, HTuple hv_window, out HTuple hv_RowBegin, out HTuple hv_ColBegin,
            out HTuple hv_RowEnd, out HTuple hv_ColEnd, out HTuple hv_RowResult, out HTuple hv_ColResult,
            out HTuple hv_OutInt)
        {




            // Local iconic variables 

            HObject ho_Rectangle1 = null, ho_Contour = null;

            // Local control variables 

            HTuple hv_Rectangle2 = new HTuple(), hv_Row = new HTuple();
            HTuple hv_Column = new HTuple(), hv_Phi = new HTuple();
            HTuple hv_Length1 = new HTuple(), hv_Length2 = new HTuple();
            HTuple hv_P = new HTuple(), hv_L1 = new HTuple(), hv_L2 = new HTuple();
            HTuple hv_Width = new HTuple(), hv_Height = new HTuple();
            HTuple hv_i = new HTuple(), hv_R = new HTuple(), hv_C = new HTuple();
            HTuple hv_MeasureHandle = new HTuple(), hv_RowEdge = new HTuple();
            HTuple hv_ColumnEdge = new HTuple(), hv_Amplitude = new HTuple();
            HTuple hv_Distance = new HTuple(), hv_Length = new HTuple();
            HTuple hv_P1 = new HTuple(), hv_Length3 = new HTuple();
            HTuple hv_Nr = new HTuple(), hv_Nc = new HTuple(), hv_Dist = new HTuple();
            HTuple hv_Exception1 = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_Rectangle1);
            HOperatorSet.GenEmptyObj(out ho_Contour);
            hv_RowBegin = new HTuple();
            hv_ColBegin = new HTuple();
            hv_RowEnd = new HTuple();
            hv_ColEnd = new HTuple();
            hv_RowResult = new HTuple();
            hv_ColResult = new HTuple();
            hv_OutInt = new HTuple();
            try
            {

                try
                {
                    if (HDevWindowStack.IsOpen())
                    {
                        HOperatorSet.SetColor(HDevWindowStack.GetActive(), "green");
                    }
                    hv_Rectangle2.Dispose();
                    hv_Rectangle2 = new HTuple();
                    hv_RowResult.Dispose();
                    hv_RowResult = new HTuple();
                    hv_ColResult.Dispose();
                    hv_ColResult = new HTuple();


                    hv_Row.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_Row = hv_Rect2.TupleSelect(
                            0);
                    }
                    hv_Column.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_Column = hv_Rect2.TupleSelect(
                            1);
                    }
                    hv_Phi.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_Phi = hv_Rect2.TupleSelect(
                            2);
                    }
                    hv_Length1.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_Length1 = hv_Rect2.TupleSelect(
                            3);
                    }
                    hv_Length2.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_Length2 = hv_Rect2.TupleSelect(
                            4);
                    }
                    hv_P.Dispose();
                    hv_P = new HTuple(hv_Phi);
                    hv_L1.Dispose();
                    hv_L1 = new HTuple(hv_Length1);
                    hv_L2.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_L2 = (hv_Length2 * 2) / hv_ClipIndex;
                    }
                    hv_Width.Dispose(); hv_Height.Dispose();
                    HOperatorSet.GetImageSize(ho_Image, out hv_Width, out hv_Height);
                    HTuple end_val17 = 1;
                    HTuple step_val17 = -2;
                    for (hv_i = hv_ClipIndex; hv_i.Continue(end_val17, step_val17); hv_i = hv_i.TupleAdd(step_val17))
                    {
                        hv_R.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_R = (hv_Row - ((hv_Phi.TupleCos()
                                ) * hv_Length2)) + (((hv_Phi.TupleCos()) * hv_L2) * hv_i);
                        }
                        hv_C.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_C = (hv_Column - ((hv_Phi.TupleSin()
                                ) * hv_Length2)) + (((hv_Phi.TupleSin()) * hv_L2) * hv_i);
                        }

                        hv_MeasureHandle.Dispose();
                        HOperatorSet.GenMeasureRectangle2(hv_R, hv_C, hv_P, hv_L1, hv_L2, hv_Width,
                            hv_Height, "nearest_neighbor", out hv_MeasureHandle);
                        hv_RowEdge.Dispose(); hv_ColumnEdge.Dispose(); hv_Amplitude.Dispose(); hv_Distance.Dispose();
                        HOperatorSet.MeasurePos(ho_Image, hv_MeasureHandle, hv_Sigma, hv_Threshold,
                            hv_Transition, hv_Select, out hv_RowEdge, out hv_ColumnEdge, out hv_Amplitude,
                            out hv_Distance);
                        if ((int)(new HTuple(hv_DispClipRect2.TupleEqual(1))) != 0)
                        {
                            if (HDevWindowStack.IsOpen())
                            {
                                HOperatorSet.SetColor(HDevWindowStack.GetActive(), "green");
                            }
                            ho_Rectangle1.Dispose();
                            HOperatorSet.GenRectangle2(out ho_Rectangle1, hv_R, hv_C, hv_P, hv_L1,
                                hv_L2);
                            if (HDevWindowStack.IsOpen())
                            {
                                HOperatorSet.DispObj(ho_Rectangle1, HDevWindowStack.GetActive());
                            }
                        }

                        hv_Length.Dispose();
                        HOperatorSet.TupleLength(hv_RowEdge, out hv_Length);
                        if ((int)(new HTuple(hv_Length.TupleGreaterEqual(1))) != 0)
                        {
                            if ((int)(new HTuple(hv_DispCross.TupleEqual(1))) != 0)
                            {
                                if (HDevWindowStack.IsOpen())
                                {
                                    HOperatorSet.SetColor(HDevWindowStack.GetActive(), "green");
                                }
                                hv_P1.Dispose();
                                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                                {
                                    hv_P1 = hv_Phi + ((new HTuple(45)).TupleRad()
                                        );
                                }
                                HOperatorSet.DispCross(hv_window, hv_RowEdge, hv_ColumnEdge, 50, hv_P1);
                            }
                            {
                                HTuple ExpTmpOutVar_0;
                                HOperatorSet.TupleConcat(hv_RowResult, hv_RowEdge, out ExpTmpOutVar_0);
                                hv_RowResult.Dispose();
                                hv_RowResult = ExpTmpOutVar_0;
                            }
                            {
                                HTuple ExpTmpOutVar_0;
                                HOperatorSet.TupleConcat(hv_ColResult, hv_ColumnEdge, out ExpTmpOutVar_0);
                                hv_ColResult.Dispose();
                                hv_ColResult = ExpTmpOutVar_0;
                            }
                        }
                        HOperatorSet.CloseMeasure(hv_MeasureHandle);
                    }

                    hv_Length3.Dispose();
                    HOperatorSet.TupleLength(hv_RowResult, out hv_Length3);
                    if ((int)(new HTuple(hv_Length3.TupleGreaterEqual(5))) != 0)
                    {
                        ho_Contour.Dispose();
                        HOperatorSet.GenContourNurbsXld(out ho_Contour, hv_RowResult, hv_ColResult,
                            "auto", "auto", 3, 1, 5);
                        hv_RowBegin.Dispose(); hv_ColBegin.Dispose(); hv_RowEnd.Dispose(); hv_ColEnd.Dispose(); hv_Nr.Dispose(); hv_Nc.Dispose(); hv_Dist.Dispose();
                        HOperatorSet.FitLineContourXld(ho_Contour, "tukey", -1, 0, 5, 2, out hv_RowBegin,
                            out hv_ColBegin, out hv_RowEnd, out hv_ColEnd, out hv_Nr, out hv_Nc,
                            out hv_Dist);
                    }
                    else
                    {
                        hv_OutInt.Dispose();
                        hv_OutInt = 1;
                        ho_Rectangle1.Dispose();
                        ho_Contour.Dispose();

                        hv_Rectangle2.Dispose();
                        hv_Row.Dispose();
                        hv_Column.Dispose();
                        hv_Phi.Dispose();
                        hv_Length1.Dispose();
                        hv_Length2.Dispose();
                        hv_P.Dispose();
                        hv_L1.Dispose();
                        hv_L2.Dispose();
                        hv_Width.Dispose();
                        hv_Height.Dispose();
                        hv_i.Dispose();
                        hv_R.Dispose();
                        hv_C.Dispose();
                        hv_MeasureHandle.Dispose();
                        hv_RowEdge.Dispose();
                        hv_ColumnEdge.Dispose();
                        hv_Amplitude.Dispose();
                        hv_Distance.Dispose();
                        hv_Length.Dispose();
                        hv_P1.Dispose();
                        hv_Length3.Dispose();
                        hv_Nr.Dispose();
                        hv_Nc.Dispose();
                        hv_Dist.Dispose();
                        hv_Exception1.Dispose();

                        return;
                    }

                    hv_OutInt.Dispose();
                    hv_OutInt = 0;
                    ho_Rectangle1.Dispose();
                    ho_Contour.Dispose();

                    hv_Rectangle2.Dispose();
                    hv_Row.Dispose();
                    hv_Column.Dispose();
                    hv_Phi.Dispose();
                    hv_Length1.Dispose();
                    hv_Length2.Dispose();
                    hv_P.Dispose();
                    hv_L1.Dispose();
                    hv_L2.Dispose();
                    hv_Width.Dispose();
                    hv_Height.Dispose();
                    hv_i.Dispose();
                    hv_R.Dispose();
                    hv_C.Dispose();
                    hv_MeasureHandle.Dispose();
                    hv_RowEdge.Dispose();
                    hv_ColumnEdge.Dispose();
                    hv_Amplitude.Dispose();
                    hv_Distance.Dispose();
                    hv_Length.Dispose();
                    hv_P1.Dispose();
                    hv_Length3.Dispose();
                    hv_Nr.Dispose();
                    hv_Nc.Dispose();
                    hv_Dist.Dispose();
                    hv_Exception1.Dispose();

                    return;
                }
                // catch (Exception1) 
                catch (HalconException HDevExpDefaultException1)
                {
                    HDevExpDefaultException1.ToHTuple(out hv_Exception1);
                    hv_OutInt.Dispose();
                    hv_OutInt = 1;
                    if (HDevWindowStack.IsOpen())
                    {
                        HOperatorSet.ClearWindow(HDevWindowStack.GetActive());
                    }
                    if (HDevWindowStack.IsOpen())
                    {
                        HOperatorSet.DispObj(ho_Image, HDevWindowStack.GetActive());
                    }
                    ho_Rectangle1.Dispose();
                    ho_Contour.Dispose();

                    hv_Rectangle2.Dispose();
                    hv_Row.Dispose();
                    hv_Column.Dispose();
                    hv_Phi.Dispose();
                    hv_Length1.Dispose();
                    hv_Length2.Dispose();
                    hv_P.Dispose();
                    hv_L1.Dispose();
                    hv_L2.Dispose();
                    hv_Width.Dispose();
                    hv_Height.Dispose();
                    hv_i.Dispose();
                    hv_R.Dispose();
                    hv_C.Dispose();
                    hv_MeasureHandle.Dispose();
                    hv_RowEdge.Dispose();
                    hv_ColumnEdge.Dispose();
                    hv_Amplitude.Dispose();
                    hv_Distance.Dispose();
                    hv_Length.Dispose();
                    hv_P1.Dispose();
                    hv_Length3.Dispose();
                    hv_Nr.Dispose();
                    hv_Nc.Dispose();
                    hv_Dist.Dispose();
                    hv_Exception1.Dispose();

                    return;
                }

            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_Rectangle1.Dispose();
                ho_Contour.Dispose();

                hv_Rectangle2.Dispose();
                hv_Row.Dispose();
                hv_Column.Dispose();
                hv_Phi.Dispose();
                hv_Length1.Dispose();
                hv_Length2.Dispose();
                hv_P.Dispose();
                hv_L1.Dispose();
                hv_L2.Dispose();
                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_i.Dispose();
                hv_R.Dispose();
                hv_C.Dispose();
                hv_MeasureHandle.Dispose();
                hv_RowEdge.Dispose();
                hv_ColumnEdge.Dispose();
                hv_Amplitude.Dispose();
                hv_Distance.Dispose();
                hv_Length.Dispose();
                hv_P1.Dispose();
                hv_Length3.Dispose();
                hv_Nr.Dispose();
                hv_Nc.Dispose();
                hv_Dist.Dispose();
                hv_Exception1.Dispose();

                throw HDevExpDefaultException;
            }
        }

        public void GetInspectRect1(out HObject ho_InspectROI, HTuple hv_window, HTuple hv_ParamPath,
             HTuple hv_IsDrawInspectRect, out HTuple hv_OutInt, out HTuple hv_Rect)
        {



            // Local iconic variables 

            // Local control variables 

            HTuple hv_Exception = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_InspectROI);
            hv_OutInt = new HTuple();
            hv_Rect = new HTuple();
            try
            {
                try
                {
                    //绘制检测框
                    if ((int)(new HTuple(hv_IsDrawInspectRect.TupleEqual(1))) != 0)
                    {
                        disp_message(hv_window, "请画检测矩形，左键画，右键结束", "window", 0,
                            0, "red", "true");
                        hv_OutInt.Dispose();
                        Draw_Tuple1(hv_ParamPath, "Rect", hv_window, out hv_OutInt);
                        //return ()
                    }
                    hv_Rect.Dispose(); hv_OutInt.Dispose();
                    Read_Tuple1(hv_ParamPath, "Rect", out hv_Rect, out hv_OutInt);
                    ho_InspectROI.Dispose();
                    HOperatorSet.GenRectangle1(out ho_InspectROI, hv_Rect.TupleSelect(0), hv_Rect.TupleSelect(
                        1), hv_Rect.TupleSelect(2), hv_Rect.TupleSelect(3));
                    hv_OutInt.Dispose();
                    hv_OutInt = 0;

                    hv_Exception.Dispose();

                    return;
                }
                // catch (Exception) 
                catch (HalconException HDevExpDefaultException1)
                {
                    HDevExpDefaultException1.ToHTuple(out hv_Exception);
                    hv_OutInt.Dispose();
                    hv_OutInt = 1;
                }


                hv_Exception.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {

                hv_Exception.Dispose();

                throw HDevExpDefaultException;
            }
        }

        public void GetLineInspectRect2(HObject ho_Image, HTuple hv_IsDrawROI, HTuple hv_window,
            HTuple hv_ParamPath, HTuple hv_RectName, out HTuple hv_Rect2, out HTuple hv_OutInt)
        {




            // Local iconic variables 

            // Local control variables 

            HTuple hv_Exception = new HTuple();
            // Initialize local and output iconic variables 
            hv_Rect2 = new HTuple();
            hv_OutInt = new HTuple();
            try
            {
                try
                {
                    if ((int)(new HTuple(hv_IsDrawROI.TupleEqual(1))) != 0)
                    {
                        disp_message(hv_window, "请按箭头方向画检测矩形，左键画，右键结束", "window",
                            12, 12, "red", "true");
                        hv_OutInt.Dispose(); hv_Rect2.Dispose();
                        Draw_Tuple2(hv_ParamPath, hv_RectName, hv_window, out hv_OutInt, out hv_Rect2);
                    }
                    else if ((int)(new HTuple(hv_IsDrawROI.TupleEqual(0))) != 0)
                    {
                        hv_Rect2.Dispose(); hv_OutInt.Dispose();
                        Read_Tuple2(hv_ParamPath, hv_RectName, out hv_Rect2, out hv_OutInt);
                        if ((int)(new HTuple(hv_OutInt.TupleNotEqual(0))) != 0)
                        {
                            if (HDevWindowStack.IsOpen())
                            {
                                HOperatorSet.ClearWindow(HDevWindowStack.GetActive());
                            }
                            HOperatorSet.DispObj(ho_Image, hv_window);
                            disp_message(hv_window, "读取ROI失败！", "window", 12, 12, "red", "true");

                            hv_Exception.Dispose();

                            return;
                        }
                    }
                    hv_OutInt.Dispose();
                    hv_OutInt = 0;

                    hv_Exception.Dispose();

                    return;
                }
                // catch (Exception) 
                catch (HalconException HDevExpDefaultException1)
                {
                    HDevExpDefaultException1.ToHTuple(out hv_Exception);
                    hv_OutInt.Dispose();
                    hv_OutInt = 1;

                    hv_Exception.Dispose();

                    return;
                }
            }
            catch (HalconException HDevExpDefaultException)
            {

                hv_Exception.Dispose();

                throw HDevExpDefaultException;
            }
        }

        public void GetShapModel(HObject ho_Image, out HObject ho_InspectROI, out HObject ho_ModelContours,
            HTuple hv_ModelFiePath, HTuple hv_ParamPath, HTuple hv_IsSetModel, HTuple hv_window,
            out HTuple hv_ModelID, out HTuple hv_OutInt, out HTuple hv_HomMatStandard)
        {




            // Local iconic variables 

            HObject ho_ContoursAffinTrans = null;

            // Local control variables 

            HTuple hv_ModelParam = new HTuple(), hv_OutInt2 = new HTuple();
            HTuple hv_Rect = new HTuple(), hv_NumLevels = new HTuple();
            HTuple hv_SHAngleStart = new HTuple(), hv_SHAngleExtent = new HTuple();
            HTuple hv_TimeOut = new HTuple(), hv_SHMinScore = new HTuple();
            HTuple hv_SHNumMatchs = new HTuple(), hv_SHMaxOverLap = new HTuple();
            HTuple hv_SHGreediness = new HTuple(), hv_ModelRow = new HTuple();
            HTuple hv_ModelColumn = new HTuple(), hv_ModelAngle = new HTuple();
            HTuple hv_Exception = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_InspectROI);
            HOperatorSet.GenEmptyObj(out ho_ModelContours);
            HOperatorSet.GenEmptyObj(out ho_ContoursAffinTrans);
            hv_ModelID = new HTuple();
            hv_OutInt = new HTuple();
            hv_HomMatStandard = new HTuple();
            try
            {
                try
                {
                    //读取模板文件
                    hv_ModelID.Dispose(); hv_ModelParam.Dispose(); hv_OutInt2.Dispose();
                    Read_Shape_Model(hv_ModelFiePath, out hv_ModelID, out hv_ModelParam, out hv_OutInt2);
                    hv_Rect.Dispose(); hv_OutInt.Dispose();
                    Read_Tuple1(hv_ParamPath, "Rect", out hv_Rect, out hv_OutInt);
                    ho_InspectROI.Dispose();
                    HOperatorSet.GenRectangle1(out ho_InspectROI, hv_Rect.TupleSelect(0), hv_Rect.TupleSelect(
                        1), hv_Rect.TupleSelect(2), hv_Rect.TupleSelect(3));
                    ho_ModelContours.Dispose();
                    HOperatorSet.GetShapeModelContours(out ho_ModelContours, hv_ModelID, 1);

                    if ((int)(hv_IsSetModel) != 0)
                    {
                        hv_NumLevels.Dispose();
                        hv_NumLevels = 3;
                        hv_SHAngleStart.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_SHAngleStart = (new HTuple(-30)).TupleRad()
                                ;
                        }
                        hv_SHAngleExtent.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_SHAngleExtent = (new HTuple(60)).TupleRad()
                                ;
                        }
                        hv_TimeOut.Dispose();
                        hv_TimeOut = 1000;
                        hv_SHMinScore.Dispose();
                        hv_SHMinScore = 0.4;
                        hv_SHNumMatchs.Dispose();
                        hv_SHNumMatchs = 1;
                        hv_SHMaxOverLap.Dispose();
                        hv_SHMaxOverLap = "";
                        hv_SHGreediness.Dispose();
                        hv_SHGreediness = 0.75;

                        ho_ContoursAffinTrans.Dispose(); hv_ModelRow.Dispose(); hv_ModelColumn.Dispose(); hv_ModelAngle.Dispose(); hv_HomMatStandard.Dispose(); hv_OutInt.Dispose();
                        Find_Scale_Shape_Model(ho_Image, ho_InspectROI, out ho_ContoursAffinTrans, hv_window,
                hv_ModelID, hv_TimeOut, hv_SHAngleStart, hv_SHAngleExtent, 0.8, 1.2, hv_SHMinScore,
                hv_SHNumMatchs, hv_SHMaxOverLap, hv_SHGreediness, out hv_ModelRow, out hv_ModelColumn,
                out hv_ModelAngle, out var hv_ModelScale, out hv_HomMatStandard, out hv_OutInt);
                        //Find_Shape_Model(ho_Image, ho_InspectROI, out ho_ContoursAffinTrans, hv_window,
                        //    hv_ModelID, hv_TimeOut, hv_SHAngleStart, hv_SHAngleExtent, hv_SHMinScore,
                        //    hv_SHNumMatchs, hv_SHMaxOverLap, hv_SHGreediness, out hv_ModelRow,
                        //    out hv_ModelColumn, out hv_ModelAngle, out hv_HomMatStandard, out hv_OutInt);
                        HOperatorSet.WriteTuple(hv_HomMatStandard, hv_ParamPath + "\\" + "HomMat");
                    }
                    hv_OutInt.Dispose();
                    hv_OutInt = 0;
                    ho_ContoursAffinTrans.Dispose();

                    hv_ModelParam.Dispose();
                    hv_OutInt2.Dispose();
                    hv_Rect.Dispose();
                    hv_NumLevels.Dispose();
                    hv_SHAngleStart.Dispose();
                    hv_SHAngleExtent.Dispose();
                    hv_TimeOut.Dispose();
                    hv_SHMinScore.Dispose();
                    hv_SHNumMatchs.Dispose();
                    hv_SHMaxOverLap.Dispose();
                    hv_SHGreediness.Dispose();
                    hv_ModelRow.Dispose();
                    hv_ModelColumn.Dispose();
                    hv_ModelAngle.Dispose();
                    hv_Exception.Dispose();

                    return;
                }
                // catch (Exception) 
                catch (HalconException HDevExpDefaultException1)
                {
                    HDevExpDefaultException1.ToHTuple(out hv_Exception);
                    hv_OutInt.Dispose();
                    hv_OutInt = 1;
                    ho_ContoursAffinTrans.Dispose();

                    hv_ModelParam.Dispose();
                    hv_OutInt2.Dispose();
                    hv_Rect.Dispose();
                    hv_NumLevels.Dispose();
                    hv_SHAngleStart.Dispose();
                    hv_SHAngleExtent.Dispose();
                    hv_TimeOut.Dispose();
                    hv_SHMinScore.Dispose();
                    hv_SHNumMatchs.Dispose();
                    hv_SHMaxOverLap.Dispose();
                    hv_SHGreediness.Dispose();
                    hv_ModelRow.Dispose();
                    hv_ModelColumn.Dispose();
                    hv_ModelAngle.Dispose();
                    hv_Exception.Dispose();

                    return;
                }
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_ContoursAffinTrans.Dispose();

                hv_ModelParam.Dispose();
                hv_OutInt2.Dispose();
                hv_Rect.Dispose();
                hv_NumLevels.Dispose();
                hv_SHAngleStart.Dispose();
                hv_SHAngleExtent.Dispose();
                hv_TimeOut.Dispose();
                hv_SHMinScore.Dispose();
                hv_SHNumMatchs.Dispose();
                hv_SHMaxOverLap.Dispose();
                hv_SHGreediness.Dispose();
                hv_ModelRow.Dispose();
                hv_ModelColumn.Dispose();
                hv_ModelAngle.Dispose();
                hv_Exception.Dispose();

                throw HDevExpDefaultException;
            }
        }

        public void Read_Shape_Model(HTuple hv_AllFilePath, out HTuple hv_ModelID, out HTuple hv_ModelParam,
            out HTuple hv_OutInt)
        {



            // Local iconic variables 

            // Local control variables 

            HTuple hv_Exception = new HTuple();
            // Initialize local and output iconic variables 
            hv_ModelID = new HTuple();
            hv_ModelParam = new HTuple();
            hv_OutInt = new HTuple();
            try
            {
                try
                {

                    hv_ModelID.Dispose();
                    HOperatorSet.ReadShapeModel(hv_AllFilePath + ".shm", out hv_ModelID);
                    hv_ModelParam.Dispose();
                    HOperatorSet.ReadTuple(hv_AllFilePath + ".tup", out hv_ModelParam);
                    hv_OutInt.Dispose();
                    hv_OutInt = 0;

                    hv_Exception.Dispose();

                    return;
                }
                // catch (Exception) 
                catch (HalconException HDevExpDefaultException1)
                {
                    HDevExpDefaultException1.ToHTuple(out hv_Exception);
                    hv_OutInt.Dispose();
                    hv_OutInt = 1;

                    hv_Exception.Dispose();

                    return;
                }

            }
            catch (HalconException HDevExpDefaultException)
            {

                hv_Exception.Dispose();

                throw HDevExpDefaultException;
            }
        }

        public void Read_Tuple1(HTuple hv_FilePath, HTuple hv_FileName, out HTuple hv_Tuple,
            out HTuple hv_OutInt)
        {



            // Local iconic variables 

            // Local control variables 

            HTuple hv_Exception = new HTuple();
            // Initialize local and output iconic variables 
            hv_Tuple = new HTuple();
            hv_OutInt = new HTuple();
            try
            {
                try
                {
                    hv_Tuple.Dispose();
                    HOperatorSet.ReadTuple(((hv_FilePath + "\\") + hv_FileName) + ".tup", out hv_Tuple);
                    hv_OutInt.Dispose();
                    hv_OutInt = 0;

                    hv_Exception.Dispose();

                    return;
                }
                // catch (Exception) 
                catch (HalconException HDevExpDefaultException1)
                {
                    HDevExpDefaultException1.ToHTuple(out hv_Exception);
                    hv_OutInt.Dispose();
                    hv_OutInt = 1;

                    hv_Exception.Dispose();

                    return;
                }
            }
            catch (HalconException HDevExpDefaultException)
            {

                hv_Exception.Dispose();

                throw HDevExpDefaultException;
            }
        }

        public void Read_Tuple2(HTuple hv_FilePath, HTuple hv_FileName, out HTuple hv_Tuple,
            out HTuple hv_OutInt)
        {



            // Local iconic variables 

            // Local control variables 

            HTuple hv_Exception = new HTuple();
            // Initialize local and output iconic variables 
            hv_Tuple = new HTuple();
            hv_OutInt = new HTuple();
            try
            {
                try
                {
                    hv_Tuple.Dispose();
                    HOperatorSet.ReadTuple(((hv_FilePath + "\\") + hv_FileName) + ".tup", out hv_Tuple);
                    hv_OutInt.Dispose();
                    hv_OutInt = 0;

                    hv_Exception.Dispose();

                    return;
                }
                // catch (Exception) 
                catch (HalconException HDevExpDefaultException1)
                {
                    HDevExpDefaultException1.ToHTuple(out hv_Exception);
                    hv_OutInt.Dispose();
                    hv_OutInt = 1;

                    hv_Exception.Dispose();

                    return;
                }
            }
            catch (HalconException HDevExpDefaultException)
            {

                hv_Exception.Dispose();

                throw HDevExpDefaultException;
            }
        }

        public void GetModelCenter(HTuple hv_window, HObject ho_Image, string paramPath, string imageFilePath, bool isDrawInspectRect, bool isShowUI,
            out double x, out double y, out double phi, out HTuple hv_HomMat, out HObject ho_ObjectsConcatOut, bool isSetModel = false)
        {

            x = 0;
            y = 0;
            phi = 0;
            // Local iconic variables 

            HObject ho_InspectROI, ho_ModelContours;
            HObject ho_ContoursAffinTrans, ho_ObjectsConcat = null, ho_Cross = null;

            // Local control variables 

            //hv_window = new HTuple();
            HTuple hv_IsDrawInspectRect = new HTuple(isDrawInspectRect);
            HTuple hv_IsSetModel = new HTuple(isSetModel);
            //hv_IsDrawROI = new HTuple();
            HTuple hv_ImageFilePath = new HTuple(imageFilePath);
            HTuple hv_ParamPath = new HTuple(paramPath);
            HTuple hv_Width = new HTuple();
            HTuple hv_Height = new HTuple();
            HTuple hv_OutInt = new HTuple();
            HTuple hv_Rect = new HTuple(), hv_ModelName = new HTuple();
            HTuple hv_ModelFiePath = new HTuple();

            HTuple hv_ModelID = new HTuple(), hv_HomMatStandard = new HTuple();
            HTuple hv_TimeOut = new HTuple(), hv_SHAngleStart = new HTuple();
            HTuple hv_SHAngleExtent = new HTuple(), hv_SHMinScore = new HTuple();
            HTuple hv_SHNumMatchs = new HTuple(), hv_SHMaxOverLap = new HTuple();
            HTuple hv_SHGreediness = new HTuple(), hv_ModelRow = new HTuple();
            HTuple hv_ModelColumn = new HTuple(), hv_ModelAngle = new HTuple();
            hv_HomMat = new HTuple();
            HTuple hv_ModelScale = new HTuple();
            HTuple hv_j = new HTuple(), hv_RectName = new HTuple();

            // Initialize local and output iconic variables 
            //HOperatorSet.GenEmptyObj(out ho_Image);
            HOperatorSet.GenEmptyObj(out ho_InspectROI);
            HOperatorSet.GenEmptyObj(out ho_ModelContours);
            HOperatorSet.GenEmptyObj(out ho_ContoursAffinTrans);
            HOperatorSet.GenEmptyObj(out ho_ObjectsConcat);
            HOperatorSet.GenEmptyObj(out ho_Cross);
            HOperatorSet.GenEmptyObj(out ho_ObjectsConcatOut);
            try
            {
                if (HDevWindowStack.IsOpen())
                {
                    //HOperatorSet.CloseWindow(HDevWindowStack.Pop());
                }
                HOperatorSet.SetWindowAttr("background_color", "black");
                //HOperatorSet.OpenWindow(0, 0, 1000, 1000, 0, "visible", "", out hv_window);
                HDevWindowStack.Push(hv_window);
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.SetDraw(HDevWindowStack.GetActive(), "margin");
                }
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.SetLineWidth(HDevWindowStack.GetActive(), 2);
                }
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.SetColor(HDevWindowStack.GetActive(), "green");
                }



                //HOperatorSet.ReadImage(out ho_Image, hv_ImageFilePath);
                hv_Width.Dispose(); hv_Height.Dispose();
                HOperatorSet.GetImageSize(ho_Image, out hv_Width, out hv_Height);
                HOperatorSet.DispImage(ho_Image, hv_window);
                //hv_ParamPath.Dispose();
                //hv_ParamPath = "Image";

                //读取搜索区域
                //hv_IsDrawInspectRect.Dispose();
                //hv_IsDrawInspectRect = 0;
                ho_InspectROI.Dispose(); hv_OutInt.Dispose(); hv_Rect.Dispose();
                GetInspectRect1(out ho_InspectROI, hv_window, hv_ParamPath, new HTuple(hv_IsDrawInspectRect),
                    out hv_OutInt, out hv_Rect);

                hv_ModelName.Dispose();
                hv_ModelName = "SH";
                hv_ModelFiePath.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_ModelFiePath = (hv_ParamPath + "\\") + hv_ModelName;
                }

                ho_InspectROI.Dispose(); ho_ModelContours.Dispose(); hv_ModelID.Dispose(); hv_OutInt.Dispose(); hv_HomMatStandard.Dispose();
                GetShapModel(ho_Image, out ho_InspectROI, out ho_ModelContours, hv_ModelFiePath,
                   hv_ParamPath, hv_IsSetModel, hv_window, out hv_ModelID, out hv_OutInt,
                   out hv_HomMatStandard);


                hv_TimeOut.Dispose();
                hv_TimeOut = 2000;
                hv_SHAngleStart.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_SHAngleStart = (new HTuple(this.FindModelParam.mAngleStart.Value)).TupleRad()
                        ;
                }
                hv_SHAngleExtent.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_SHAngleExtent = (new HTuple(this.FindModelParam.mAngleExtent.Value)).TupleRad()
                        ;
                }

                hv_TimeOut.Dispose();
                hv_TimeOut = 2000;
                hv_SHMinScore.Dispose();
                hv_SHMinScore = FindModelParam.mMinScore.Value;//0.4;
                hv_SHNumMatchs.Dispose();
                hv_SHNumMatchs = 1;
                hv_SHMaxOverLap.Dispose();
                hv_SHMaxOverLap = this.FindModelParam.mMaxOverlap.Value;//"";
                hv_SHGreediness.Dispose();
                hv_SHGreediness = this.FindModelParam.mGreediness.Value;//0.5;
                ho_ContoursAffinTrans.Dispose(); hv_ModelRow.Dispose(); hv_ModelColumn.Dispose(); hv_ModelAngle.Dispose(); hv_HomMat.Dispose(); hv_OutInt.Dispose();
                ;
                Find_Scale_Shape_Model(ho_Image, ho_InspectROI, out ho_ContoursAffinTrans, hv_window,
                 hv_ModelID, hv_TimeOut, hv_SHAngleStart, hv_SHAngleExtent, 0.8, 1.2, hv_SHMinScore,
                 hv_SHNumMatchs, hv_SHMaxOverLap, hv_SHGreediness, out hv_ModelRow, out hv_ModelColumn,
                 out hv_ModelAngle, out hv_ModelScale, out hv_HomMat, out hv_OutInt);
                HOperatorSet.TupleDeg(hv_ModelAngle, out HTuple deg);
                Debug.WriteLine($"样图匹配角度:{deg}");

                if ((int)(new HTuple(hv_OutInt.TupleNotEqual(0))) != 0)
                {
                    if (HDevWindowStack.IsOpen())
                    {
                        HOperatorSet.ClearWindow(HDevWindowStack.GetActive());
                    }
                    HOperatorSet.DispObj(ho_Image, hv_window);
                    disp_message(hv_window, "找模版出错！", "window", 0, 0, "red", "true");
                    ho_Image.Dispose();
                    ho_InspectROI.Dispose();
                    ho_ModelContours.Dispose();
                    ho_ContoursAffinTrans.Dispose();
                    ho_ObjectsConcat.Dispose();
                    ho_Cross.Dispose();
                    ho_ObjectsConcatOut.Dispose();

                    //hv_window.Dispose();
                    hv_ImageFilePath.Dispose();
                    hv_Width.Dispose();
                    hv_Height.Dispose();
                    hv_ParamPath.Dispose();
                    hv_IsDrawInspectRect.Dispose();
                    hv_IsSetModel.Dispose();
                    hv_OutInt.Dispose();
                    hv_Rect.Dispose();
                    hv_ModelName.Dispose();
                    hv_ModelFiePath.Dispose();
                    hv_ModelID.Dispose();
                    hv_HomMatStandard.Dispose();
                    hv_TimeOut.Dispose();
                    hv_SHAngleStart.Dispose();
                    hv_SHAngleExtent.Dispose();
                    hv_SHMinScore.Dispose();
                    hv_SHNumMatchs.Dispose();
                    hv_SHMaxOverLap.Dispose();
                    hv_SHGreediness.Dispose();
                    hv_ModelRow.Dispose();
                    hv_ModelColumn.Dispose();
                    hv_ModelAngle.Dispose();
                    hv_HomMat.Dispose();
                    hv_ModelScale.Dispose();
                    hv_j.Dispose();
                    hv_RectName.Dispose();
                    return;
                }

                //HOperatorSet.SetColored(hv_window, 3);
                HOperatorSet.GenCrossContourXld(out ho_Cross, hv_ModelRow, hv_ModelColumn, 60, hv_ModelAngle);
                HOperatorSet.ConcatObj(ho_Cross, ho_ContoursAffinTrans, out ho_ObjectsConcatOut);
                HOperatorSet.ConcatObj(ho_InspectROI, ho_ObjectsConcatOut, out ho_ObjectsConcatOut);
                HOperatorSet.DispObj(ho_ObjectsConcatOut, hv_window);
                if (hv_ModelColumn.Length > 0) x = hv_ModelColumn.D;
                if (hv_ModelRow.Length > 0) y = hv_ModelRow.D;
                if (hv_ModelAngle.Length > 0) phi = hv_ModelAngle.D;
                return;

            }
            catch (HalconException HDevExpDefaultException)
            {
                throw HDevExpDefaultException;
            }
            finally
            {
                //ho_Image.Dispose();
                ho_InspectROI.Dispose();
                ho_ModelContours.Dispose();
                ho_ContoursAffinTrans.Dispose();
                ho_ObjectsConcat.Dispose();
                ho_Cross.Dispose();
                //ho_ObjectsConcatOut.Dispose();

                //hv_window.Dispose();
                hv_ImageFilePath.Dispose();
                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_ParamPath.Dispose();
                hv_IsDrawInspectRect.Dispose();
                hv_IsSetModel.Dispose();
                hv_OutInt.Dispose();
                hv_Rect.Dispose();
                hv_ModelName.Dispose();
                hv_ModelFiePath.Dispose(); ;
                hv_ModelID.Dispose();
                hv_HomMatStandard.Dispose();
                hv_TimeOut.Dispose();
                hv_SHAngleStart.Dispose();
                hv_SHAngleExtent.Dispose();
                hv_SHMinScore.Dispose();
                hv_SHNumMatchs.Dispose();
                hv_SHMaxOverLap.Dispose();
                hv_SHGreediness.Dispose();
                hv_ModelRow.Dispose();
                hv_ModelColumn.Dispose();
                hv_ModelAngle.Dispose();
                hv_HomMat.Dispose();
                hv_ModelScale.Dispose();
                hv_j.Dispose();
                hv_RectName.Dispose();
            }
        }

        public void GetCirclesCenterByModel(HTuple hv_window, HObject ho_Image, string hv_ParamPath, string hv_ImageFilePath, bool hv_IsDrawInspectRect, bool hv_IsSetModel, bool isDrawROI, bool isShowUI,
           int circleNum, out List<PointF> pointFs, out HTuple hv_LineList, out List<double> diameters, out double x, out double y, out double phi)
        {
            HObject ho_InspectROI, ho_ModelContours;
            HObject ho_ContoursAffinTrans, ho_InspectRects, ho_InspectRectsList, ho_Circles;
            HObject ho_Crosses, ho_Circle = null, ho_ObjectsConcat = null;
            HObject ho_Cross1 = null, ho_Circle1 = null, ho_Cross = null;
            HObject ho_ObjectsConcatOut = null;

            HTuple hv_j = new HTuple();
            HTuple hv_CircleName = new HTuple();
            HTuple hv_IsDrawROI = new HTuple(isDrawROI);
            HTuple hv_IsFollowMode = new HTuple();

            HTuple hv_RowResult = new HTuple(), hv_ColResult = new HTuple();
            HTuple hv_RowCircle = new HTuple(), hv_CloumnCircle = new HTuple(), hv_RadiusCircle = new HTuple();

            HTuple hv_OutInt = new HTuple();

            HTuple hv_CircleRowList = new HTuple(), hv_CircleColList = new HTuple();
            HTuple hv_MeanR = new HTuple(), hv_MeanC = new HTuple();

            HOperatorSet.GenEmptyObj(out ho_InspectROI);
            HOperatorSet.GenEmptyObj(out ho_ModelContours);
            HOperatorSet.GenEmptyObj(out ho_ContoursAffinTrans);
            HOperatorSet.GenEmptyObj(out ho_InspectRects);
            HOperatorSet.GenEmptyObj(out ho_InspectRectsList);
            HOperatorSet.GenEmptyObj(out ho_Circles);
            HOperatorSet.GenEmptyObj(out ho_Crosses);
            HOperatorSet.GenEmptyObj(out ho_Circle);
            HOperatorSet.GenEmptyObj(out ho_ObjectsConcat);
            HOperatorSet.GenEmptyObj(out ho_Cross1);
            HOperatorSet.GenEmptyObj(out ho_Circle1);
            HOperatorSet.GenEmptyObj(out ho_Cross);
            HOperatorSet.GenEmptyObj(out ho_ObjectsConcatOut);
            x = 0;
            y = 0;
            phi = 0;
            pointFs = new List<PointF>();
            hv_LineList = new HTuple();
            diameters = new List<double>();

            try
            {
                GetModelCenter(hv_window, ho_Image, hv_ParamPath, hv_ImageFilePath, hv_IsDrawInspectRect, isShowUI, out double modelx, out double modely, out double modelphi, out HTuple hv_HomMat, out HObject ho_ObjectsConcatOut1, hv_IsSetModel);
                if (IsOnlyUseModel)
                {
                    x = modelx;
                    y = modely;
                    phi = modelphi;
                    return;
                }
                //读取写或绘制矩形，1为绘制，0为读取

                HOperatorSet.GenEmptyObj(out ho_InspectRects);
                ho_Circles.Dispose();
                HOperatorSet.GenEmptyObj(out ho_Circles);
                ho_Crosses.Dispose();
                HOperatorSet.GenEmptyObj(out ho_Crosses);

                HTuple end_val54 = circleNum - 1;
                HTuple step_val54 = 1;
                for (hv_j = 0; hv_j.Continue(end_val54, step_val54); hv_j = hv_j.TupleAdd(step_val54))
                {
                    hv_CircleName.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_CircleName = "Circle" + hv_j;
                    }
                    //是否跟随样图匹配结果，1为跟随
                    hv_IsFollowMode.Dispose();
                    hv_IsFollowMode = hv_IsSetModel ? 0 : 1;
                    GetClipCirle(hv_window, ho_Image, hv_ParamPath, hv_ImageFilePath, hv_IsDrawROI, hv_CircleName, hv_IsFollowMode, hv_HomMat, isShowUI,
                     out hv_RowCircle, out hv_CloumnCircle, out hv_RadiusCircle, out hv_RowResult, out hv_ColResult, out ho_InspectRects, out hv_OutInt);
                    if ((int)(new HTuple(hv_OutInt.TupleEqual(0))) != 0)
                    {
                        diameters.Add(hv_RadiusCircle.Length > 0 ? hv_RadiusCircle.D * 2 : 0);
                        if (hv_CircleRowList == null)
                            hv_CircleRowList = new HTuple();
                        hv_CircleRowList[hv_j] = hv_RowCircle;
                        if (hv_CircleColList == null)
                            hv_CircleColList = new HTuple();
                        hv_CircleColList[hv_j] = hv_CloumnCircle;
                        {
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.ConcatObj(ho_InspectRectsList, ho_InspectRects, out ExpTmpOutVar_0
                                );
                            ho_InspectRectsList.Dispose();
                            ho_InspectRectsList = ExpTmpOutVar_0;
                        }
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            ho_Cross1.Dispose();
                            HOperatorSet.GenCrossContourXld(out ho_Cross1, hv_RowResult, hv_ColResult,
                                50, (new HTuple(45)).TupleRad());
                        }
                        {
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.ConcatObj(ho_Cross1, ho_Crosses, out ExpTmpOutVar_0);
                            ho_Crosses.Dispose();
                            ho_Crosses = ExpTmpOutVar_0;
                        }
                        ho_Circle1.Dispose();
                        HOperatorSet.GenCircle(out ho_Circle1, hv_RowCircle, hv_CloumnCircle, hv_RadiusCircle);
                        {
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.ConcatObj(ho_Circle1, ho_Circles, out ExpTmpOutVar_0);
                            ho_Circles.Dispose();
                            ho_Circles = ExpTmpOutVar_0;
                        }
                    }
                }

                if (hv_CircleRowList?.Length > 0 && hv_CircleRowList.Length == hv_CircleColList.Length)
                {
                    for (int i = 0; i < hv_CircleRowList.Length; i++)
                    {
                        float x1 = (float)hv_CircleColList[i].D;
                        float y1 = (float)hv_CircleRowList[i].D;
                        pointFs.Add(new PointF(x1, y1));
                    }
                }

                hv_MeanR.Dispose();
                HOperatorSet.TupleMean(hv_CircleRowList, out hv_MeanR);
                hv_MeanC.Dispose();
                HOperatorSet.TupleMean(hv_CircleColList, out hv_MeanC);
                x = hv_MeanC?.Length > 0 ? hv_MeanC.D : 0;
                y = hv_MeanR?.Length > 0 ? hv_MeanR.D : 0;
                phi = 0;



                if (isShowUI)
                {
                    if (HDevWindowStack.IsOpen())
                    {
                        //dev_clear_window ()
                    }
                    //gen_cross_contour_xld (Cross, MeanR, MeanC, 60, Phi+rad(45))
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_Cross.Dispose();
                        HOperatorSet.GenCrossContourXld(out ho_Cross, hv_MeanR, hv_MeanC, 100, (new HTuple(45)).TupleRad()
                            );
                    }

                    ho_ObjectsConcatOut.Dispose();

                    HOperatorSet.ConcatObj(ho_Cross, ho_ObjectsConcat, out ho_ObjectsConcatOut
                        );
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ConcatObj(ho_InspectRectsList, ho_ObjectsConcatOut, out ExpTmpOutVar_0
                            );
                        ho_ObjectsConcatOut.Dispose();
                        ho_ObjectsConcatOut = ExpTmpOutVar_0;
                    }
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ConcatObj(ho_Crosses, ho_ObjectsConcatOut, out ExpTmpOutVar_0
                            );
                        ho_ObjectsConcatOut.Dispose();
                        ho_ObjectsConcatOut = ExpTmpOutVar_0;
                    }
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ConcatObj(ho_Circles, ho_ObjectsConcatOut, out ExpTmpOutVar_0
                            );
                        ho_ObjectsConcatOut.Dispose();
                        ho_ObjectsConcatOut = ExpTmpOutVar_0;
                    }
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ConcatObj(ho_Image, ho_ObjectsConcatOut, out ExpTmpOutVar_0
                                              );
                        ho_ObjectsConcatOut.Dispose();
                        ho_ObjectsConcatOut = ExpTmpOutVar_0;
                    }
                    HOperatorSet.ConcatObj(ho_ObjectsConcatOut, ho_ObjectsConcatOut1, out ho_ObjectsConcatOut);
                    HOperatorSet.DispObj(ho_ObjectsConcatOut, hv_window);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally

            {
                ho_InspectROI.Dispose(); ho_ModelContours.Dispose();
                ho_ContoursAffinTrans.Dispose(); ho_InspectRects.Dispose(); ho_Circles.Dispose();
                ho_Crosses.Dispose(); ho_Circle.Dispose(); ho_ObjectsConcat.Dispose();
                ho_Cross1.Dispose(); ho_Circle1.Dispose(); ho_Cross.Dispose();
                ho_ObjectsConcatOut.Dispose();

                hv_j.Dispose();
                hv_CircleName.Dispose();
                hv_IsDrawROI.Dispose();
                hv_IsFollowMode.Dispose();

                hv_RowResult.Dispose(); hv_ColResult.Dispose();
                hv_RowCircle.Dispose(); hv_CloumnCircle.Dispose(); hv_RadiusCircle.Dispose();

                hv_OutInt.Dispose();

                hv_CircleRowList.Dispose(); hv_CircleColList.Dispose();
                hv_MeanR.Dispose(); hv_MeanC.Dispose();
            }
        }

        public void GetClipCirle(HTuple hv_window, HObject ho_Image, HTuple hv_ParamPath, HTuple hv_ImageFilePath, HTuple hv_IsDrawROI, HTuple hv_CircleName,
           HTuple hv_IsFollowMode, HTuple hv_HomMat, bool isShowResult,
           out HTuple hv_RowCircle, out HTuple hv_ColumnCircle, out HTuple hv_RadiusCircle,
           out HTuple hv_RowResult, out HTuple hv_ColResult, out HObject ho_InspectRects, out HTuple hv_OutInt)
        {
            HObject ho_InspectROI, ho_ModelContours;
            HObject ho_ContoursAffinTrans, ho_Circles;
            HObject ho_Crosses, ho_Circle = null, ho_ObjectsConcat = null;
            HObject ho_Cross1 = null, ho_Circle1 = null, ho_Cross = null;
            HObject ho_ObjectsConcatOut = null;
            HTuple hv_HomMatStandard = new HTuple();

            HTuple hv_ColCenter = new HTuple(), hv_Radius = new HTuple(), hv_RowCenter = new HTuple();

            HTuple hv_Width = new HTuple(), hv_Height = new HTuple();
            HTuple hv_ClipIndex = new HTuple(), hv_ProStartAngle = new HTuple();
            HTuple hv_ProEndAngle = new HTuple(), hv_Sigma = new HTuple();
            HTuple hv_Threshold = new HTuple(), hv_Transition = new HTuple();
            HTuple hv_Select = new HTuple(), hv_Debug = new HTuple();
            HTuple hv_Derection = new HTuple(), hv_ClipL1 = new HTuple();
            HTuple hv_ClipL2 = new HTuple();
            hv_RowResult = new HTuple();
            hv_ColResult = new HTuple();
            hv_RowCircle = new HTuple();
            hv_ColumnCircle = new HTuple();
            hv_RadiusCircle = new HTuple();
            hv_OutInt = new HTuple();

            HOperatorSet.GenEmptyObj(out ho_InspectROI);
            HOperatorSet.GenEmptyObj(out ho_ModelContours);
            HOperatorSet.GenEmptyObj(out ho_ContoursAffinTrans);
            HOperatorSet.GenEmptyObj(out ho_InspectRects);
            HOperatorSet.GenEmptyObj(out ho_Circles);
            HOperatorSet.GenEmptyObj(out ho_Crosses);
            HOperatorSet.GenEmptyObj(out ho_Circle);
            HOperatorSet.GenEmptyObj(out ho_ObjectsConcat);
            HOperatorSet.GenEmptyObj(out ho_Cross1);
            HOperatorSet.GenEmptyObj(out ho_Circle1);
            HOperatorSet.GenEmptyObj(out ho_Cross);
            HOperatorSet.GenEmptyObj(out ho_ObjectsConcatOut);

            try
            {
                hv_Width.Dispose(); hv_Height.Dispose();
                HOperatorSet.GetImageSize(ho_Image, out hv_Width, out hv_Height);

                ho_Circles.Dispose();
                HOperatorSet.GenEmptyObj(out ho_Circles);
                GetInspectCircle(ho_Image, out ho_Circle, hv_window, hv_IsDrawROI, hv_ParamPath, hv_CircleName,
                    out hv_RowCenter, out hv_ColCenter, out hv_Radius);

                hv_ClipIndex.Dispose();
                hv_ClipIndex = this.FindCircleParam.ClipCount.Value;
                hv_ProStartAngle.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_ProStartAngle = (new HTuple(this.FindCircleParam.ProStartAngle.Value)).TupleRad()
                        ;
                }
                hv_ProEndAngle.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_ProEndAngle = (new HTuple(this.FindCircleParam.ProEndAngle.Value)).TupleRad()
                        ;
                }
                hv_Sigma.Dispose();
                hv_Sigma = this.FindCircleParam.Sigma.Value;
                hv_Threshold.Dispose();
                hv_Threshold = this.FindCircleParam.Threshold.Value;
                hv_Transition.Dispose();
                hv_Transition = this.FindCircleParam.TransitionType.Value.ToString();//"positive";
                                                                                     //hv_Transition = "negative";
                                                                                     //hv_Transition = "positive"; // 黑到白
                hv_Select.Dispose();
                hv_Select = "first";
                hv_Debug.Dispose();
                hv_Debug = new HTuple(isShowResult);
                //搜索方向,0从内而外，1从外而内
                hv_Derection.Dispose();
                hv_Derection = (int)this.FindCircleParam.DirectionType.Value;
                //分割矩形的L1L2
                hv_ClipL1.Dispose();
                hv_ClipL1 = this.FindCircleParam.ClipL1.Value;
                hv_ClipL2.Dispose();
                hv_ClipL2 = this.FindCircleParam.ClipL2.Value; ;

                hv_HomMatStandard.Dispose();
                HOperatorSet.ReadTuple(hv_ParamPath + "\\" + "HomMat", out hv_HomMatStandard);
                FindCircleByModel(ho_Image, out ho_ObjectsConcat, hv_ParamPath, hv_IsFollowMode, hv_HomMat,
                    hv_HomMatStandard, hv_RowCenter, hv_ColCenter, hv_Radius, hv_ProStartAngle,
                    hv_ProEndAngle, hv_ClipIndex, hv_Sigma, hv_Threshold, hv_Transition,
                    hv_Select, hv_ClipL1, hv_ClipL2, hv_Width, hv_Height, hv_window, hv_Derection,
                    hv_Debug, out hv_RowResult, out hv_ColResult, out hv_RowCircle, out hv_ColumnCircle,
                    out hv_RadiusCircle, out hv_OutInt);

                if ((int)(new HTuple(hv_OutInt.TupleEqual(0))) != 0)
                {

                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ConcatObj(ho_ObjectsConcat, ho_InspectRects, out ExpTmpOutVar_0
                            );
                        ho_InspectRects.Dispose();
                        ho_InspectRects = ExpTmpOutVar_0;
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_Cross1.Dispose();
                        HOperatorSet.GenCrossContourXld(out ho_Cross1, hv_RowResult, hv_ColResult,
                            50, (new HTuple(45)).TupleRad());
                    }
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ConcatObj(ho_Cross1, ho_Crosses, out ExpTmpOutVar_0);
                        ho_Crosses.Dispose();
                        ho_Crosses = ExpTmpOutVar_0;
                    }
                    ho_Circle1.Dispose();
                    HOperatorSet.GenCircle(out ho_Circle1, hv_RowCircle, hv_ColumnCircle, hv_RadiusCircle);
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ConcatObj(ho_Circle1, ho_Circles, out ExpTmpOutVar_0);
                        ho_Circles.Dispose();
                        ho_Circles = ExpTmpOutVar_0;
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }

            finally
            {
                ho_InspectROI.Dispose();
                ho_ModelContours.Dispose();
                ho_ContoursAffinTrans.Dispose();
                ho_Circles.Dispose();
                ho_Crosses.Dispose();
                ho_Circle.Dispose();
                ho_ObjectsConcat.Dispose();
                ho_Cross1.Dispose();
                ho_Circle1.Dispose();
                ho_Cross.Dispose();
                ho_ObjectsConcatOut.Dispose();

                hv_ImageFilePath.Dispose();
                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_ParamPath.Dispose();
                hv_HomMatStandard.Dispose();

                hv_HomMat.Dispose();

                hv_IsDrawROI.Dispose();
                hv_CircleName.Dispose();
                hv_RowCenter.Dispose();
                hv_ColCenter.Dispose();
                hv_Radius.Dispose();
                hv_ClipIndex.Dispose();
                hv_ProStartAngle.Dispose();
                hv_ProEndAngle.Dispose();
                hv_Sigma.Dispose();
                hv_Threshold.Dispose();
                hv_Transition.Dispose();
                hv_Select.Dispose();
                hv_Debug.Dispose();
                hv_Derection.Dispose();
                hv_ClipL1.Dispose();
                hv_ClipL2.Dispose();
                hv_IsFollowMode.Dispose();
            }
        }
        public bool GetCornerByTwoLines(HTuple window, HObject image, string paramPath, string lineName1, string lineName2, HTuple currentHomMat, bool isDrawRoi, double cornerAngleTolerance, out PointF corner)
        {
            corner = PointF.Empty;

            HTuple lineRect1 = new HTuple(), lineRect2 = new HTuple();
            HTuple roiResult1 = new HTuple(), roiResult2 = new HTuple();
            HTuple line1Row1 = new HTuple(), line1Col1 = new HTuple(), line1Row2 = new HTuple(), line1Col2 = new HTuple();
            HTuple line2Row1 = new HTuple(), line2Col1 = new HTuple(), line2Row2 = new HTuple(), line2Col2 = new HTuple();
            HTuple findResult1 = new HTuple(), findResult2 = new HTuple();
            HTuple lineList1 = new HTuple(), lineList2 = new HTuple();
            HTuple cornerRow = new HTuple(), cornerCol = new HTuple(), overlap = new HTuple();
            HTuple angle = new HTuple(), standardHomMat = new HTuple();
            HObject lineObject1 = null, lineObject2 = null;

            try
            {
                GetLineInspectRect2(image, new HTuple(isDrawRoi), window, paramPath, lineName1, out lineRect1, out roiResult1);
                GetLineInspectRect2(image, new HTuple(isDrawRoi), window, paramPath, lineName2, out lineRect2, out roiResult2);

                if (isDrawRoi || roiResult1.Length <= 0 || roiResult2.Length <= 0 || roiResult1.I != 0 || roiResult2.I != 0) return false;
                if (currentHomMat == null || currentHomMat.Length <= 0) return false;

                string homMatFile = Path.Combine(paramPath, "HomMat");
                if (!File.Exists(homMatFile)) return false;

                HOperatorSet.ReadTuple(homMatFile, out standardHomMat);

                FindLineByModel(image, out lineObject1, paramPath, 1, currentHomMat, standardHomMat, lineRect1, FindLineParam.Sigma.Value, FindLineParam.Threshold.Value, "all", "first", FindLineParam.ClipCount.Value, 0, 0, window, out line1Row1, out line1Col1, out line1Row2, out line1Col2, out findResult1, out lineList1);
                FindLineByModel(image, out lineObject2, paramPath, 1, currentHomMat, standardHomMat, lineRect2, FindLineParam.Sigma.Value, FindLineParam.Threshold.Value, "all", "first", FindLineParam.ClipCount.Value, 0, 0, window, out line2Row1, out line2Col1, out line2Row2, out line2Col2, out findResult2, out lineList2);
                //HOperatorSet.SetColor(window, "red");
                //HOperatorSet.DispLine(window, lineList1[0], lineList1[1], lineList1[2], lineList1[3]);
                //HOperatorSet.SetColor(window, "blue");
                //HOperatorSet.DispLine(window, lineList2[0], lineList2[1], lineList2[2], lineList2[3]);
                //if (lineList1.Length >= 4) { HOperatorSet.SetColor(window, "red"); HOperatorSet.DispLine(window, lineList1[0], lineList1[1], lineList1[2], lineList1[3]); }
                //if (lineList2.Length >= 4) { HOperatorSet.SetColor(window, "blue"); HOperatorSet.DispLine(window, lineList2[0], lineList2[1], lineList2[2], lineList2[3]); }

                if (findResult1.Length <= 0 || findResult2.Length <= 0 || findResult1.I != 0 || findResult2.I != 0) return false;
                if (line1Row1.Length <= 0 || line1Row2.Length <= 0 || line2Row1.Length <= 0 || line2Row2.Length <= 0) return false;

                HOperatorSet.IntersectionLines(line1Row1[0], line1Col1[0], line1Row2[0], line1Col2[0], line2Row1[0], line2Col1[0], line2Row2[0], line2Col2[0], out cornerRow, out cornerCol, out overlap);
                if (cornerRow.Length <= 0 || cornerCol.Length <= 0 || overlap.Length > 0 && overlap.I != 0) return false;

                HOperatorSet.AngleLl(line1Row1[0], line1Col1[0], line1Row2[0], line1Col2[0], line2Row1[0], line2Col1[0], line2Row2[0], line2Col2[0], out angle);

                double angleValue = Math.Abs(angle.TupleDeg().D);
                if (angleValue > 90) angleValue = 180 - angleValue;

                if (Math.Abs(90 - angleValue) > cornerAngleTolerance)
                {
                    HOperatorSet.SetColor(window, "red");
                    HOperatorSet.DispCross(window, cornerRow, cornerCol, 30, 0);
                    return false;
                }

                corner = new PointF((float)cornerCol.D, (float)cornerRow.D);
                return true;
            }
            finally
            {
                lineObject1?.Dispose();
                lineObject2?.Dispose();
                lineRect1.Dispose();
                lineRect2.Dispose();
                roiResult1.Dispose();
                roiResult2.Dispose();
                line1Row1.Dispose();
                line1Col1.Dispose();
                line1Row2.Dispose();
                line1Col2.Dispose();
                line2Row1.Dispose();
                line2Col1.Dispose();
                line2Row2.Dispose();
                line2Col2.Dispose();
                findResult1.Dispose();
                findResult2.Dispose();
                lineList1.Dispose();
                lineList2.Dispose();
                cornerRow.Dispose();
                cornerCol.Dispose();
                overlap.Dispose();
                angle.Dispose();
                standardHomMat.Dispose();
            }
        }

        public void GetRectCenterByModelAndLine(HTuple hv_window, HObject ho_Image, string hv_ParamPath, string hv_ImageFilePath, bool hv_IsDrawInspectRect, bool hv_IsSetModel, bool hv_IsDrawROI, bool isShowUI,
            int lineNum, bool isLineClose, List<int> indexListLine, List<bool> lineForwardDirectionAngleList,
            out List<PointF> pointFs, out HTuple hv_LineList, out double x, out double y, out double phi)
        {
            x = 0;
            y = 0;
            phi = 0;
            HTuple hv_LineInterRPos = new HTuple();
            HTuple hv_LineInterCPo = new HTuple();
            HTuple hv_LineInterCPos = new HTuple();
            HTuple lineForwardDirectionAngleListTuple = new HTuple();
            hv_LineList = new HTuple();

            for (int i = 0; i < lineForwardDirectionAngleList.Count; i++)
            {
                lineForwardDirectionAngleListTuple[i] = lineForwardDirectionAngleList[i] ? 1 : 0;
            }

            if (ho_Image != null) GetRectCenterByModelAndLine(hv_window, ho_Image, new HTuple(hv_ParamPath), new HTuple(hv_ImageFilePath), new HTuple(hv_IsDrawInspectRect), new HTuple(hv_IsSetModel), new HTuple(hv_IsDrawROI), isShowUI, new HTuple(lineNum), new HTuple(isLineClose),
                  new HTuple(indexListLine.ToArray()), lineForwardDirectionAngleListTuple, out hv_LineList, out hv_LineInterRPos, out hv_LineInterCPos, out x, out y, out phi);
            pointFs = new List<PointF>();
            if (hv_LineInterRPos.Length > 0 && hv_LineInterRPos.Length == hv_LineInterCPos.Length)
            {
                for (int i = 0; i < hv_LineInterRPos.Length; i++)
                {
                    float x1 = (float)hv_LineInterCPos[i].D;
                    float y1 = (float)hv_LineInterRPos[i].D;
                    pointFs.Add(new PointF(x1, y1));
                }
            }

            hv_LineInterRPos.Dispose();
            hv_LineInterCPo.Dispose();
            hv_LineInterCPos.Dispose();
            lineForwardDirectionAngleListTuple.Dispose();
        }

        private void GetRectCenterByModelAndLine(HTuple hv_window, HObject ho_Image, HTuple hv_ParamPath, HTuple hv_ImageFilePath, HTuple hv_IsDrawInspectRect, HTuple hv_IsSetModel, HTuple hv_IsDrawROI, bool isShowUI,
            HTuple hv_Num, HTuple hv_isClose, HTuple hv_indexListLine, HTuple hv_lineForwardDirectionAngleList,
            out HTuple hv_LineList, out HTuple hv_LineInterRPos, out HTuple hv_LineInterCPos, out double x, out double y, out double phi)
        {
            x = 0;
            y = 0;
            phi = 0;
            // Local iconic variables 

            HObject ho_InspectROI, ho_ModelContours;
            HObject ho_ContoursAffinTrans, ho_ObjectsConcat = null, ho_Cross = null;
            HObject ho_ObjectsConcatOut = null;

            // Local control variables 

            //hv_window = new HTuple();
            //hv_IsDrawInspectRect = new HTuple();
            //hv_IsSetModel = new HTuple();
            //hv_IsDrawROI = new HTuple();
            //hv_ImageFilePath = new HTuple();
            //hv_ParamPath = new HTuple();
            HTuple hv_Width = new HTuple();
            HTuple hv_Height = new HTuple();
            HTuple hv_OutInt = new HTuple();
            HTuple hv_Rect = new HTuple(), hv_ModelName = new HTuple();
            HTuple hv_ModelFiePath = new HTuple();

            HTuple hv_ModelID = new HTuple(), hv_HomMatStandard = new HTuple();
            HTuple hv_TimeOut = new HTuple(), hv_SHAngleStart = new HTuple();
            HTuple hv_SHAngleExtent = new HTuple(), hv_SHMinScore = new HTuple();
            HTuple hv_SHNumMatchs = new HTuple(), hv_SHMaxOverLap = new HTuple();
            HTuple hv_SHGreediness = new HTuple(), hv_ModelRow = new HTuple();
            HTuple hv_ModelColumn = new HTuple(), hv_ModelAngle = new HTuple();
            HTuple hv_HomMat = new HTuple();
            HTuple hv_ModelScale = new HTuple();
            HTuple hv_j = new HTuple(), hv_RectName = new HTuple();
            HTuple hv_Rect2 = new HTuple(), hv_Row = new HTuple();
            HTuple hv_Col = new HTuple(), hv_Phi = new HTuple(), hv_L1 = new HTuple();
            HTuple hv_L2 = new HTuple(), hv_DispRect2 = new HTuple();
            HTuple hv_DispCross = new HTuple(), hv_Sigma = new HTuple();
            HTuple hv_Threshold = new HTuple(), hv_Transition = new HTuple();
            HTuple hv_Select = new HTuple(), hv_ClipIndex = new HTuple();
            HTuple hv_IsFollowMode = new HTuple(), hv_RowBegin = new HTuple();
            HTuple hv_ColBegin = new HTuple(), hv_RowEnd = new HTuple();
            HTuple hv_ColEnd = new HTuple(), hv_Result = new HTuple();
            HTuple hv_LineList1 = new HTuple(), hv_IsShow = new HTuple();
            HTuple hv_MeanR = new HTuple(), hv_MeanC = new HTuple();
            HTuple hv_angleAverage = new HTuple();
            hv_LineList = new HTuple();
            hv_LineInterRPos = new HTuple();
            hv_LineInterCPos = new HTuple();
            // Initialize local and output iconic variables 
            //HOperatorSet.GenEmptyObj(out ho_Image);
            HOperatorSet.GenEmptyObj(out ho_InspectROI);
            HOperatorSet.GenEmptyObj(out ho_ModelContours);
            HOperatorSet.GenEmptyObj(out ho_ContoursAffinTrans);
            HOperatorSet.GenEmptyObj(out ho_ObjectsConcat);
            HOperatorSet.GenEmptyObj(out ho_Cross);
            HOperatorSet.GenEmptyObj(out ho_ObjectsConcatOut);
            try
            {
                if (HDevWindowStack.IsOpen())
                {
                    //HOperatorSet.CloseWindow(HDevWindowStack.Pop());
                }
                HOperatorSet.SetWindowAttr("background_color", "black");
                //HOperatorSet.OpenWindow(0, 0, 1000, 1000, 0, "visible", "", out hv_window);
                HDevWindowStack.Push(hv_window);
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.SetDraw(hv_window, "margin");
                }
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.SetLineWidth(hv_window, 2);
                }
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.SetColor(hv_window, "red");
                }



                //HOperatorSet.ReadImage(out ho_Image, hv_ImageFilePath);
                hv_Width.Dispose(); hv_Height.Dispose();
                HOperatorSet.GetImageSize(ho_Image, out hv_Width, out hv_Height);
                //HOperatorSet.SetPart(hv_window, 0, 0, hv_Height - 1, hv_Width - 1);
                HOperatorSet.DispImage(ho_Image, hv_window);
                //hv_ParamPath.Dispose();
                //hv_ParamPath = "Image";

                //读取搜索区域
                //hv_IsDrawInspectRect.Dispose();
                //hv_IsDrawInspectRect = 0;
                ho_InspectROI.Dispose(); hv_OutInt.Dispose(); hv_Rect.Dispose();
                GetInspectRect1(out ho_InspectROI, hv_window, hv_ParamPath, hv_IsDrawInspectRect,
                    out hv_OutInt, out hv_Rect);

                hv_ModelName.Dispose();
                hv_ModelName = "SH";
                hv_ModelFiePath.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_ModelFiePath = (hv_ParamPath + "\\") + hv_ModelName;
                }

                //是否设置模板
                //hv_IsSetModel.Dispose();
                //hv_IsSetModel = 0;

                ho_InspectROI.Dispose(); ho_ModelContours.Dispose(); hv_ModelID.Dispose(); hv_OutInt.Dispose(); hv_HomMatStandard.Dispose();
                GetShapModel(ho_Image, out ho_InspectROI, out ho_ModelContours, hv_ModelFiePath,
                    hv_ParamPath, hv_IsSetModel, hv_window, out hv_ModelID, out hv_OutInt,
                    out hv_HomMatStandard);


                hv_TimeOut.Dispose();
                hv_TimeOut = 2000;
                hv_SHAngleStart.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_SHAngleStart = (new HTuple(this.FindModelParam.mAngleStart.Value)).TupleRad()
                        ;
                }
                hv_SHAngleExtent.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_SHAngleExtent = (new HTuple(this.FindModelParam.mAngleExtent.Value)).TupleRad()
                        ;
                }
                HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "border_shape_models", "false");
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "angle_start", hv_SHAngleStart
                        );
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "angle_end", hv_SHAngleStart + hv_SHAngleExtent
                        );
                }
                hv_TimeOut.Dispose();
                hv_TimeOut = 2000;
                hv_SHMinScore.Dispose();
                hv_SHMinScore = FindModelParam.mMinScore.Value;//0.4;
                hv_SHNumMatchs.Dispose();
                hv_SHNumMatchs = 1;
                hv_SHMaxOverLap.Dispose();
                hv_SHMaxOverLap = this.FindModelParam.mMaxOverlap.Value;//"";
                hv_SHGreediness.Dispose();
                hv_SHGreediness = this.FindModelParam.mGreediness.Value;//0.5;
                ho_ContoursAffinTrans.Dispose(); hv_ModelRow.Dispose(); hv_ModelColumn.Dispose(); hv_ModelAngle.Dispose(); hv_HomMat.Dispose(); hv_OutInt.Dispose();
                //Find_Shape_Model(ho_Image, ho_InspectROI, out ho_ContoursAffinTrans, hv_window,
                //    hv_ModelID, hv_TimeOut, hv_SHAngleStart, hv_SHAngleExtent, hv_SHMinScore,
                //    hv_SHNumMatchs, hv_SHMaxOverLap, hv_SHGreediness, out hv_ModelRow, out hv_ModelColumn,
                //    out hv_ModelAngle, out hv_HomMat, out hv_OutInt);
                Find_Scale_Shape_Model(ho_Image, ho_InspectROI, out ho_ContoursAffinTrans, hv_window,
                 hv_ModelID, hv_TimeOut, hv_SHAngleStart, hv_SHAngleExtent, 0.8, 1.2, hv_SHMinScore,
                 hv_SHNumMatchs, hv_SHMaxOverLap, hv_SHGreediness, out hv_ModelRow, out hv_ModelColumn,
                 out hv_ModelAngle, out hv_ModelScale, out hv_HomMat, out hv_OutInt);
                HOperatorSet.TupleDeg(hv_ModelAngle, out HTuple deg);
                Debug.WriteLine($"样图匹配角度:{deg}");

                if ((int)(new HTuple(hv_OutInt.TupleNotEqual(0))) != 0)
                {
                    if (HDevWindowStack.IsOpen())
                    {
                        HOperatorSet.ClearWindow(hv_window);
                    }
                    HOperatorSet.DispObj(ho_Image, hv_window);
                    disp_message(hv_window, "找模版出错！", "window", 0, 0, "red", "true");
                    ho_Image.Dispose();
                    ho_InspectROI.Dispose();
                    ho_ModelContours.Dispose();
                    ho_ContoursAffinTrans.Dispose();
                    ho_ObjectsConcat.Dispose();
                    ho_Cross.Dispose();
                    ho_ObjectsConcatOut.Dispose();

                    //hv_window.Dispose();
                    hv_ImageFilePath.Dispose();
                    hv_Width.Dispose();
                    hv_Height.Dispose();
                    hv_ParamPath.Dispose();
                    hv_IsDrawInspectRect.Dispose();
                    hv_OutInt.Dispose();
                    hv_Rect.Dispose();
                    hv_ModelName.Dispose();
                    hv_ModelFiePath.Dispose();
                    hv_IsSetModel.Dispose();
                    hv_ModelID.Dispose();
                    hv_HomMatStandard.Dispose();
                    hv_TimeOut.Dispose();
                    hv_SHAngleStart.Dispose();
                    hv_SHAngleExtent.Dispose();
                    hv_SHMinScore.Dispose();
                    hv_SHNumMatchs.Dispose();
                    hv_SHMaxOverLap.Dispose();
                    hv_SHGreediness.Dispose();
                    hv_ModelRow.Dispose();
                    hv_ModelColumn.Dispose();
                    hv_ModelAngle.Dispose();
                    hv_HomMat.Dispose();
                    hv_ModelScale.Dispose();
                    hv_LineList.Dispose();
                    hv_Num.Dispose();
                    hv_j.Dispose();
                    hv_RectName.Dispose();
                    hv_Rect2.Dispose();
                    hv_Row.Dispose();
                    hv_Col.Dispose();
                    hv_Phi.Dispose();
                    hv_L1.Dispose();
                    hv_L2.Dispose();
                    hv_DispRect2.Dispose();
                    hv_DispCross.Dispose();
                    hv_Sigma.Dispose();
                    hv_Threshold.Dispose();
                    hv_Transition.Dispose();
                    hv_Select.Dispose();
                    hv_ClipIndex.Dispose();
                    hv_IsFollowMode.Dispose();
                    hv_RowBegin.Dispose();
                    hv_ColBegin.Dispose();
                    hv_RowEnd.Dispose();
                    hv_ColEnd.Dispose();
                    hv_Result.Dispose();
                    hv_LineList1.Dispose();
                    hv_IsShow.Dispose();
                    hv_MeanR.Dispose();
                    hv_MeanC.Dispose();

                    return;
                }
                //stop ()

                if (IsOnlyUseModel)
                {
                    HOperatorSet.GenCrossContourXld(out ho_Cross, hv_ModelRow, hv_ModelColumn, 60, hv_ModelAngle);
                    HOperatorSet.ConcatObj(ho_Cross, ho_ContoursAffinTrans, out ho_ObjectsConcatOut
                       );
                    HOperatorSet.DispObj(ho_ObjectsConcatOut, hv_window);
                    if (hv_ModelColumn.Length > 0) x = hv_ModelColumn.D;
                    if (hv_ModelRow.Length > 0) y = hv_ModelRow.D;
                    if (hv_ModelAngle.Length > 0) phi = hv_ModelAngle.D;
                    return;
                }

                hv_LineList.Dispose();
                hv_LineList = new HTuple();


                //读取写或绘制矩形，1为绘制，0为读取
                //hv_IsDrawROI.Dispose();
                //hv_IsDrawROI = 0;


                HTuple end_val55 = hv_Num - 1;
                HTuple step_val55 = 1;
                for (hv_j = 0; hv_j.Continue(end_val55, step_val55); hv_j = hv_j.TupleAdd(step_val55))
                {
                    hv_RectName.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_RectName = "RectLine" + hv_j;
                    }
                    hv_Rect2.Dispose(); hv_OutInt.Dispose();
                    GetLineInspectRect2(ho_Image, hv_IsDrawROI, hv_window, hv_ParamPath, hv_RectName,
                        out hv_Rect2, out hv_OutInt);

                    hv_Row.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_Row = hv_Rect2.TupleSelect(
                            0);
                    }
                    hv_Col.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_Col = hv_Rect2.TupleSelect(
                            1);
                    }
                    hv_Phi.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_Phi = hv_Rect2.TupleSelect(
                            2);
                    }
                    hv_L1.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_L1 = hv_Rect2.TupleSelect(
                            3);
                    }
                    hv_L2.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_L2 = hv_Rect2.TupleSelect(
                            4);
                    }
                    if (HDevWindowStack.IsOpen())
                    {
                        //dev_set_color ('red')
                    }
                    //gen_rectangle2 (Rectangle, Row, Col, Phi, L1, L2)
                    //disp_obj (Rectangle, window)

                    //是否显示检测小矩形
                    hv_DispRect2.Dispose();
                    hv_DispRect2 = 0;
                    hv_DispCross.Dispose();
                    hv_DispCross = 0;
                    hv_Sigma.Dispose();
                    hv_Sigma = 1;
                    hv_Threshold.Dispose();
                    hv_Threshold = this.FindLineParam.Threshold.Value;//IsSetLineThreshold ? this.LineThreshold : 20;
                    //方向，positive黑到白，negative白到黑
                    hv_Transition.Dispose();
                    hv_Transition = this.FindLineParam.TransitionType.Value.ToString();//"positive";
                    hv_Select.Dispose();
                    hv_Select = "first";
                    hv_ClipIndex.Dispose();
                    hv_ClipIndex = this.FindLineParam.ClipCount.Value;// 50;


                    //是否跟随样图匹配结果，1为跟随
                    hv_IsFollowMode.Dispose();
                    hv_IsFollowMode = hv_IsSetModel.I == 1 ? 0 : 1;
                    hv_HomMatStandard.Dispose();
                    HOperatorSet.ReadTuple(hv_ParamPath + "\\" + "HomMat", out hv_HomMatStandard);
                    ho_ObjectsConcat.Dispose(); hv_RowBegin.Dispose(); hv_ColBegin.Dispose(); hv_RowEnd.Dispose(); hv_ColEnd.Dispose(); hv_Result.Dispose(); hv_LineList1.Dispose();
                    FindLineByModel(ho_Image, out ho_ObjectsConcat, hv_ParamPath, hv_IsFollowMode, hv_HomMat,
                        hv_HomMatStandard, hv_Rect2, hv_Sigma, hv_Threshold, hv_Transition, hv_Select,
                        hv_ClipIndex, hv_DispRect2, hv_DispCross, hv_window, out hv_RowBegin,
                        out hv_ColBegin, out hv_RowEnd, out hv_ColEnd, out hv_Result, out hv_LineList1);
                    {
                        HTuple ExpTmpOutVar_0;
                        HOperatorSet.TupleConcat(hv_LineList, hv_LineList1, out ExpTmpOutVar_0);
                        hv_LineList.Dispose();
                        hv_LineList = ExpTmpOutVar_0;
                    }
                }

                hv_IsShow.Dispose();
                hv_IsShow = 1;
                hv_MeanR.Dispose(); hv_MeanC.Dispose();
                CalMultiLineCenter(hv_LineList, hv_Num, hv_Phi, hv_window, hv_indexListLine,
          hv_lineForwardDirectionAngleList, hv_isClose, out hv_LineInterRPos, out hv_LineInterCPos,
          out hv_MeanR, out hv_MeanC, out hv_angleAverage);
                x = hv_MeanC.Length > 0 ? hv_MeanC.D : 0;
                y = hv_MeanR.Length > 0 ? hv_MeanR.D : 0;
                phi = hv_angleAverage.Length > 0 ? hv_angleAverage.D : 0;
                if ((int)(hv_IsShow) != 0)
                {
                    ho_Cross.Dispose();
                    HOperatorSet.GenCrossContourXld(out ho_Cross, hv_MeanR, hv_MeanC, 60, hv_Phi + ((new HTuple(45)).TupleRad()
                        ));
                    ho_ObjectsConcatOut.Dispose();
                    HOperatorSet.ConcatObj(ho_Cross, ho_ObjectsConcat, out ho_ObjectsConcatOut
                        );
                    HOperatorSet.DispObj(ho_ObjectsConcatOut, hv_window);

                }
                //stop ()
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_Image.Dispose();
                ho_InspectROI.Dispose();
                ho_ModelContours.Dispose();
                ho_ContoursAffinTrans.Dispose();
                ho_ObjectsConcat.Dispose();
                ho_Cross.Dispose();
                ho_ObjectsConcatOut.Dispose();

                //hv_window.Dispose();
                hv_ImageFilePath.Dispose();
                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_ParamPath.Dispose();
                hv_IsDrawInspectRect.Dispose();
                hv_OutInt.Dispose();
                hv_Rect.Dispose();
                hv_ModelName.Dispose();
                hv_ModelFiePath.Dispose();
                hv_IsSetModel.Dispose();
                hv_ModelID.Dispose();
                hv_HomMatStandard.Dispose();
                hv_TimeOut.Dispose();
                hv_SHAngleStart.Dispose();
                hv_SHAngleExtent.Dispose();
                hv_SHMinScore.Dispose();
                hv_SHNumMatchs.Dispose();
                hv_SHMaxOverLap.Dispose();
                hv_SHGreediness.Dispose();
                hv_ModelRow.Dispose();
                hv_ModelColumn.Dispose();
                hv_ModelAngle.Dispose();
                hv_HomMat.Dispose();
                hv_ModelScale.Dispose();
                hv_LineList.Dispose();
                hv_Num.Dispose();
                hv_IsDrawROI.Dispose();
                hv_j.Dispose();
                hv_RectName.Dispose();
                hv_Rect2.Dispose();
                hv_Row.Dispose();
                hv_Col.Dispose();
                hv_Phi.Dispose();
                hv_L1.Dispose();
                hv_L2.Dispose();
                hv_DispRect2.Dispose();
                hv_DispCross.Dispose();
                hv_Sigma.Dispose();
                hv_Threshold.Dispose();
                hv_Transition.Dispose();
                hv_Select.Dispose();
                hv_ClipIndex.Dispose();
                hv_IsFollowMode.Dispose();
                hv_RowBegin.Dispose();
                hv_ColBegin.Dispose();
                hv_RowEnd.Dispose();
                hv_ColEnd.Dispose();
                hv_Result.Dispose();
                hv_LineList1.Dispose();
                hv_IsShow.Dispose();
                hv_MeanR.Dispose();
                hv_MeanC.Dispose();
                hv_angleAverage.Dispose();
                hv_LineInterRPos.Dispose();
                hv_LineInterCPos.Dispose();
                hv_indexListLine.Dispose();
                hv_lineForwardDirectionAngleList.Dispose();
                throw HDevExpDefaultException;
            }
            ho_Image.Dispose();
            ho_InspectROI.Dispose();
            ho_ModelContours.Dispose();
            ho_ContoursAffinTrans.Dispose();
            ho_ObjectsConcat.Dispose();
            ho_Cross.Dispose();
            ho_ObjectsConcatOut.Dispose();

            //hv_window.Dispose();
            hv_ImageFilePath.Dispose();
            hv_Width.Dispose();
            hv_Height.Dispose();
            hv_ParamPath.Dispose();
            hv_IsDrawInspectRect.Dispose();
            hv_OutInt.Dispose();
            hv_Rect.Dispose();
            hv_ModelName.Dispose();
            hv_ModelFiePath.Dispose();
            hv_IsSetModel.Dispose();
            hv_ModelID.Dispose();
            hv_HomMatStandard.Dispose();
            hv_TimeOut.Dispose();
            hv_SHAngleStart.Dispose();
            hv_SHAngleExtent.Dispose();
            hv_SHMinScore.Dispose();
            hv_SHNumMatchs.Dispose();
            hv_SHMaxOverLap.Dispose();
            hv_SHGreediness.Dispose();
            hv_ModelRow.Dispose();
            hv_ModelColumn.Dispose();
            hv_ModelAngle.Dispose();
            hv_HomMat.Dispose();
            hv_ModelScale.Dispose();
            hv_LineList.Dispose();
            hv_Num.Dispose();
            hv_IsDrawROI.Dispose();
            hv_j.Dispose();
            hv_RectName.Dispose();
            hv_Rect2.Dispose();
            hv_Row.Dispose();
            hv_Col.Dispose();
            hv_Phi.Dispose();
            hv_L1.Dispose();
            hv_L2.Dispose();
            hv_DispRect2.Dispose();
            hv_DispCross.Dispose();
            hv_Sigma.Dispose();
            hv_Threshold.Dispose();
            hv_Transition.Dispose();
            hv_Select.Dispose();
            hv_ClipIndex.Dispose();
            hv_IsFollowMode.Dispose();
            hv_RowBegin.Dispose();
            hv_ColBegin.Dispose();
            hv_RowEnd.Dispose();
            hv_ColEnd.Dispose();
            hv_Result.Dispose();
            hv_LineList1.Dispose();
            hv_IsShow.Dispose();
            hv_MeanR.Dispose();
            hv_MeanC.Dispose();
            hv_angleAverage.Dispose();
            hv_LineInterRPos.Dispose();
            hv_LineInterCPos.Dispose();
            hv_indexListLine.Dispose();
            hv_lineForwardDirectionAngleList.Dispose();
        }


        public bool FitCircle(List<PointF> points, out double x, out double y, out double radius, out HObject ho_ContCircle)
        {
            bool rtn = false;
            x = 0;
            y = 0;
            radius = 0;

            HTuple hv_Row = new HTuple(), hv_Col = new HTuple();
            HTuple hv_Row_C = new HTuple(), hv_Column_C = new HTuple();
            HTuple hv_Radius_C = new HTuple(), hv_StartPhi_C = new HTuple();
            HTuple hv_EndPhi_C = new HTuple(), hv_PointOrder_C = new HTuple();
            HObject ho_Contour;
            HOperatorSet.GenEmptyObj(out ho_Contour);
            HOperatorSet.GenEmptyObj(out ho_ContCircle);
            try
            {
                if (points != null && points.Count >= 3)
                {
                    for (int i = 0; i < points.Count; i++)
                    {
                        hv_Row.Append(points[i].Y);
                        hv_Col.Append(points[i].X);
                    }
                }

                HOperatorSet.GenContourPolygonXld(out ho_Contour, hv_Row, hv_Col);
                HOperatorSet.FitCircleContourXld(ho_Contour, "geotukey", -1, 0, 0, 3, 2, out hv_Row_C,
                    out hv_Column_C, out hv_Radius_C, out hv_StartPhi_C, out hv_EndPhi_C, out hv_PointOrder_C);
                if (hv_Row_C.Length > 0) y = hv_Row_C.D;
                if (hv_Column_C.Length > 0) x = hv_Column_C.D;
                if (hv_Radius_C.Length > 0) radius = hv_Radius_C.D;
                if (HDevWindowStack.IsOpen())
                {
                    HOperatorSet.SetColor(HDevWindowStack.GetActive(), "blue");
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    HObject hObject = new HObject();
                    HObject hObject1 = new HObject();
                    HObject hObject2 = new HObject();
                    HOperatorSet.GenEmptyObj(out hObject);
                    HOperatorSet.GenEmptyObj(out hObject1);
                    HOperatorSet.GenEmptyObj(out hObject2);
                    ho_ContCircle.Dispose();
                    HOperatorSet.GenCrossContourXld(out hObject1, hv_Row, hv_Col, 50, (new HTuple(45)).TupleRad());


                    HOperatorSet.GenCircleContourXld(out ho_ContCircle, hv_Row_C, hv_Column_C, hv_Radius_C,
                        0, 4 * ((new HTuple(0)).TupleAcos()), "positive", 1);
                    HOperatorSet.ConcatObj(hObject1, ho_ContCircle, out hObject2);
                    ho_ContCircle = hObject2;
                }

                rtn = true;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {

                ho_Contour.Dispose();
                //ho_ContCircle.Dispose();

                hv_Row.Dispose();
                hv_Col.Dispose();
                hv_Row_C.Dispose();
                hv_Column_C.Dispose();
                hv_Radius_C.Dispose();
                hv_StartPhi_C.Dispose();
                hv_EndPhi_C.Dispose();
                hv_PointOrder_C.Dispose();
            }

            return rtn;
        }

        public PointF GetRotatePointByOnePoint(PointF centerPoint, PointF targetPoint, double phi, bool isRelPos = true)
        {
            HTuple hv_HomMat2DIdentity = new HTuple();
            HTuple hv_HomMat2DRotate = new HTuple();
            HTuple x = new HTuple(), y = new HTuple();
            PointF point = new PointF();
            try
            {
                //旋转,绕一个点选择后的坐标
                HOperatorSet.HomMat2dIdentity(out hv_HomMat2DIdentity);

                HOperatorSet.HomMat2dRotate(hv_HomMat2DIdentity, new HTuple(phi), centerPoint.X, centerPoint.Y,
                    out hv_HomMat2DRotate);
                HOperatorSet.AffineTransPoint2d(hv_HomMat2DRotate,
                    new HTuple(targetPoint.X), new HTuple(targetPoint.Y), out x, out y);

                if (isRelPos)
                    point = new PointF((float)x.D - centerPoint.X, (float)y.D - centerPoint.Y);
                else
                    point = new PointF((float)x.D, (float)y.D);
                return point;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                hv_HomMat2DRotate.Dispose();
                hv_HomMat2DIdentity.Dispose();
                x.Dispose();
                y.Dispose();
            }
        }

        public PointF GetRotatePointByOnePointAbs(PointF centerPoint, PointF targetPoint, double phi)
        {
            HTuple hv_HomMat2DIdentity = new HTuple();
            HTuple hv_HomMat2DRotate = new HTuple();
            HTuple x = new HTuple(), y = new HTuple();
            PointF point = new PointF();
            try
            {
                //旋转,绕一个点选择后的坐标
                HOperatorSet.HomMat2dIdentity(out hv_HomMat2DIdentity);

                HOperatorSet.HomMat2dRotate(hv_HomMat2DIdentity, new HTuple(phi), centerPoint.X, centerPoint.Y,
                    out hv_HomMat2DRotate);
                HOperatorSet.AffineTransPoint2d(hv_HomMat2DRotate,
                    new HTuple(targetPoint.X), new HTuple(targetPoint.Y), out x, out y);

                point = new PointF((float)x.D, (float)y.D);
                return point;
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                hv_HomMat2DRotate.Dispose();
                hv_HomMat2DIdentity.Dispose();
                x.Dispose();
                y.Dispose();
            }
        }


        // Procedures 
        // External procedures 
        public void CalMultiLineCenter(HTuple hv_LineList, HTuple hv_Num, HTuple hv_Phi,
             HTuple hv_indexListLine, HTuple hv_isClose, out HTuple hv_LineInterRPos,
            out HTuple hv_LineInterCPos, out HTuple hv_MeanR, out HTuple hv_MeanC, out HTuple hv_MeanPhi)
        {



            // Local iconic variables 

            // Local control variables 

            HTuple hv_OutInt = new HTuple(), hv_n = new HTuple();
            HTuple hv_Rpos = new HTuple(), hv_Cpos = new HTuple();
            HTuple hv_IsOverlapping = new HTuple(), hv_angleList = new HTuple();
            HTuple hv_angleListDeg = new HTuple(), hv_i = new HTuple();
            HTuple hv_index = new HTuple(), hv_angle = new HTuple();
            HTuple hv_Deg = new HTuple(), hv_Exception = new HTuple();
            // Initialize local and output iconic variables 
            hv_LineInterRPos = new HTuple();
            hv_LineInterCPos = new HTuple();
            hv_MeanR = new HTuple();
            hv_MeanC = new HTuple();
            hv_MeanPhi = new HTuple();
            try
            {
                try
                {
                    hv_OutInt.Dispose();
                    hv_OutInt = 1;
                    //乘以4是因为，线段两个点，4个坐标
                    if ((int)(new HTuple(hv_Num.TupleGreaterEqual(2))) != 0)
                    {
                        if ((int)(new HTuple((new HTuple(hv_LineList.TupleLength())).TupleEqual(
                            hv_Num * 4))) != 0)
                        {
                            hv_LineInterRPos.Dispose();
                            hv_LineInterRPos = new HTuple();
                            hv_LineInterCPos.Dispose();
                            hv_LineInterCPos = new HTuple();
                            HTuple end_val7 = hv_Num - 2;
                            HTuple step_val7 = 1;
                            for (hv_n = 0; hv_n.Continue(end_val7, step_val7); hv_n = hv_n.TupleAdd(step_val7))
                            {
                                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                                {
                                    hv_Rpos.Dispose(); hv_Cpos.Dispose(); hv_IsOverlapping.Dispose();
                                    HOperatorSet.IntersectionLines(hv_LineList.TupleSelect(hv_n * 4), hv_LineList.TupleSelect(
                                        (hv_n * 4) + 1), hv_LineList.TupleSelect((hv_n * 4) + 2), hv_LineList.TupleSelect(
                                        (hv_n * 4) + 3), hv_LineList.TupleSelect((hv_n + 1) * 4), hv_LineList.TupleSelect(
                                        ((hv_n + 1) * 4) + 1), hv_LineList.TupleSelect(((hv_n + 1) * 4) + 2), hv_LineList.TupleSelect(
                                        ((hv_n + 1) * 4) + 3), out hv_Rpos, out hv_Cpos, out hv_IsOverlapping);
                                }

                                if (hv_LineInterRPos == null)
                                    hv_LineInterRPos = new HTuple();
                                hv_LineInterRPos[hv_n] = hv_Rpos;
                                if (hv_LineInterCPos == null)
                                    hv_LineInterCPos = new HTuple();
                                hv_LineInterCPos[hv_n] = hv_Cpos;
                            }

                            if ((int)(hv_isClose) != 0)
                            {
                                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                                {
                                    hv_Rpos.Dispose(); hv_Cpos.Dispose(); hv_IsOverlapping.Dispose();
                                    HOperatorSet.IntersectionLines(hv_LineList.TupleSelect(0), hv_LineList.TupleSelect(
                                        1), hv_LineList.TupleSelect(2), hv_LineList.TupleSelect(3), hv_LineList.TupleSelect(
                                        (hv_Num - 1) * 4), hv_LineList.TupleSelect(((hv_Num - 1) * 4) + 1), hv_LineList.TupleSelect(
                                        ((hv_Num - 1) * 4) + 2), hv_LineList.TupleSelect(((hv_Num - 1) * 4) + 3), out hv_Rpos,
                                        out hv_Cpos, out hv_IsOverlapping);
                                }
                                if (hv_LineInterRPos == null)
                                    hv_LineInterRPos = new HTuple();
                                hv_LineInterRPos[hv_Num - 1] = hv_Rpos;
                                if (hv_LineInterCPos == null)
                                    hv_LineInterCPos = new HTuple();
                                hv_LineInterCPos[hv_Num - 1] = hv_Cpos;
                            }

                            hv_MeanR.Dispose();
                            HOperatorSet.TupleMean(hv_LineInterRPos, out hv_MeanR);
                            hv_MeanC.Dispose();
                            HOperatorSet.TupleMean(hv_LineInterCPos, out hv_MeanC);

                            //计算直线角度
                            hv_angleList.Dispose();
                            hv_angleList = new HTuple();
                            hv_angleListDeg.Dispose();
                            hv_angleListDeg = new HTuple();
                            for (hv_i = 0; (int)hv_i <= (int)((new HTuple(hv_indexListLine.TupleLength()
                                )) - 1); hv_i = (int)hv_i + 1)
                            {
                                hv_index.Dispose();
                                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                                {
                                    hv_index = hv_indexListLine.TupleSelect(
                                        hv_i);
                                }
                                if ((int)(new HTuple(hv_i.TupleLessEqual(hv_Num - 1))) != 0)
                                {
                                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                                    {
                                        hv_angle.Dispose();
                                        HOperatorSet.AngleLx(hv_LineList.TupleSelect(hv_index * 4), hv_LineList.TupleSelect(
                                            (hv_index * 4) + 1), hv_LineList.TupleSelect((hv_index * 4) + 2), hv_LineList.TupleSelect(
                                            (hv_index * 4) + 3), out hv_angle);
                                    }
                                    if (hv_angleList == null)
                                        hv_angleList = new HTuple();
                                    hv_angleList[hv_i] = hv_angle;
                                    hv_Deg.Dispose();
                                    HOperatorSet.TupleDeg(hv_angle, out hv_Deg);
                                    if (hv_angleListDeg == null)
                                        hv_angleListDeg = new HTuple();
                                    hv_angleListDeg[hv_i] = hv_Deg;
                                }
                            }
                            hv_MeanPhi.Dispose();
                            HOperatorSet.TupleMean(hv_angleList, out hv_MeanPhi);
                            hv_OutInt.Dispose();
                            hv_OutInt = 0;
                        }
                    }


                    hv_OutInt.Dispose();
                    hv_n.Dispose();
                    hv_Rpos.Dispose();
                    hv_Cpos.Dispose();
                    hv_IsOverlapping.Dispose();
                    hv_angleList.Dispose();
                    hv_angleListDeg.Dispose();
                    hv_i.Dispose();
                    hv_index.Dispose();
                    hv_angle.Dispose();
                    hv_Deg.Dispose();
                    hv_Exception.Dispose();

                    return;
                }
                // catch (Exception) 
                catch (HalconException HDevExpDefaultException1)
                {
                    HDevExpDefaultException1.ToHTuple(out hv_Exception);
                    hv_OutInt.Dispose();
                    hv_OutInt = 1;

                    hv_OutInt.Dispose();
                    hv_n.Dispose();
                    hv_Rpos.Dispose();
                    hv_Cpos.Dispose();
                    hv_IsOverlapping.Dispose();
                    hv_angleList.Dispose();
                    hv_angleListDeg.Dispose();
                    hv_i.Dispose();
                    hv_index.Dispose();
                    hv_angle.Dispose();
                    hv_Deg.Dispose();
                    hv_Exception.Dispose();

                    return;
                }


                hv_OutInt.Dispose();
                hv_n.Dispose();
                hv_Rpos.Dispose();
                hv_Cpos.Dispose();
                hv_IsOverlapping.Dispose();
                hv_angleList.Dispose();
                hv_angleListDeg.Dispose();
                hv_i.Dispose();
                hv_index.Dispose();
                hv_angle.Dispose();
                hv_Deg.Dispose();
                hv_Exception.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {

                hv_OutInt.Dispose();
                hv_n.Dispose();
                hv_Rpos.Dispose();
                hv_Cpos.Dispose();
                hv_IsOverlapping.Dispose();
                hv_angleList.Dispose();
                hv_angleListDeg.Dispose();
                hv_i.Dispose();
                hv_index.Dispose();
                hv_angle.Dispose();
                hv_Deg.Dispose();
                hv_Exception.Dispose();

                throw HDevExpDefaultException;
            }
        }

        // Chapter: Graphics / Text
        // Short Description: This procedure writes a text message. 


        public void Draw_Tuple2(HTuple hv_FilePath, HTuple hv_FileName,
            out HTuple hv_OutInt, out HTuple hv_Rect2Tuple)
        {



            // Local iconic variables 

            HObject ho_Rectangle = null, ho_Rect2 = null;

            // Local control variables 

            HTuple hv_Tuple = new HTuple(), hv_Row = new HTuple();
            HTuple hv_Column = new HTuple(), hv_Phi = new HTuple();
            HTuple hv_L1 = new HTuple(), hv_L2 = new HTuple(), hv_Exception2 = new HTuple();
            HTuple hv_Exception1 = new HTuple(), hv_Exception = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_Rectangle);
            HOperatorSet.GenEmptyObj(out ho_Rect2);
            hv_OutInt = new HTuple();
            hv_Rect2Tuple = new HTuple();
            try
            {
                try
                {
                    try
                    {
                        hv_Tuple.Dispose();
                        HOperatorSet.ReadTuple(((hv_FilePath + "\\") + hv_FileName) + ".tup", out hv_Tuple);

                        ho_Rectangle.Dispose();
                        HOperatorSet.GenRectangle2(out ho_Rectangle, hv_Tuple.TupleSelect(0), hv_Tuple.TupleSelect(
                            1), hv_Tuple.TupleSelect(2), hv_Tuple.TupleSelect(3), hv_Tuple.TupleSelect(
                            4));

                        try
                        {
                            hv_Row.Dispose(); hv_Column.Dispose(); hv_Phi.Dispose(); hv_L1.Dispose(); hv_L2.Dispose();

                            ho_Rect2.Dispose();
                            HOperatorSet.GenRectangle2(out ho_Rect2, hv_Row, hv_Column, hv_Phi, hv_L1,
                                hv_L2);

                            //set_color (window, 'white')
                            //disp_obj (Rectangle, window)
                            hv_Rect2Tuple.Dispose();
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_Rect2Tuple = new HTuple();
                                hv_Rect2Tuple = hv_Rect2Tuple.TupleConcat(hv_Row);
                                hv_Rect2Tuple = hv_Rect2Tuple.TupleConcat(hv_Column);
                                hv_Rect2Tuple = hv_Rect2Tuple.TupleConcat(hv_Phi);
                                hv_Rect2Tuple = hv_Rect2Tuple.TupleConcat(hv_L1);
                                hv_Rect2Tuple = hv_Rect2Tuple.TupleConcat(hv_L2);
                            }
                            HOperatorSet.WriteTuple(hv_Rect2Tuple, ((hv_FilePath + "\\") + hv_FileName) + ".tup");
                            hv_OutInt.Dispose();
                            hv_OutInt = 0;
                            ho_Rectangle.Dispose();
                            ho_Rect2.Dispose();

                            hv_Tuple.Dispose();
                            hv_Row.Dispose();
                            hv_Column.Dispose();
                            hv_Phi.Dispose();
                            hv_L1.Dispose();
                            hv_L2.Dispose();
                            hv_Exception2.Dispose();
                            hv_Exception1.Dispose();
                            hv_Exception.Dispose();

                            return;
                        }
                        // catch (Exception2) 
                        catch (HalconException HDevExpDefaultException3)
                        {
                            HDevExpDefaultException3.ToHTuple(out hv_Exception2);
                            hv_OutInt.Dispose();
                            hv_OutInt = 1;
                            ho_Rectangle.Dispose();
                            ho_Rect2.Dispose();

                            hv_Tuple.Dispose();
                            hv_Row.Dispose();
                            hv_Column.Dispose();
                            hv_Phi.Dispose();
                            hv_L1.Dispose();
                            hv_L2.Dispose();
                            hv_Exception2.Dispose();
                            hv_Exception1.Dispose();
                            hv_Exception.Dispose();

                            return;
                        }
                    }
                    // catch (Exception1) 
                    catch (HalconException HDevExpDefaultException2)
                    {
                        HDevExpDefaultException2.ToHTuple(out hv_Exception1);

                        try
                        {
                            hv_Row.Dispose(); hv_Column.Dispose(); hv_Phi.Dispose(); hv_L1.Dispose(); hv_L2.Dispose();

                            hv_Rect2Tuple.Dispose();
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_Rect2Tuple = new HTuple();
                                hv_Rect2Tuple = hv_Rect2Tuple.TupleConcat(hv_Row);
                                hv_Rect2Tuple = hv_Rect2Tuple.TupleConcat(hv_Column);
                                hv_Rect2Tuple = hv_Rect2Tuple.TupleConcat(hv_Phi);
                                hv_Rect2Tuple = hv_Rect2Tuple.TupleConcat(hv_L1);
                                hv_Rect2Tuple = hv_Rect2Tuple.TupleConcat(hv_L2);
                            }
                            HOperatorSet.WriteTuple(hv_Rect2Tuple, ((hv_FilePath + "\\") + hv_FileName) + ".tup");
                            hv_OutInt.Dispose();
                            hv_OutInt = 0;
                            ho_Rectangle.Dispose();
                            ho_Rect2.Dispose();

                            hv_Tuple.Dispose();
                            hv_Row.Dispose();
                            hv_Column.Dispose();
                            hv_Phi.Dispose();
                            hv_L1.Dispose();
                            hv_L2.Dispose();
                            hv_Exception2.Dispose();
                            hv_Exception1.Dispose();
                            hv_Exception.Dispose();

                            return;
                        }
                        // catch (Exception2) 
                        catch (HalconException HDevExpDefaultException3)
                        {
                            HDevExpDefaultException3.ToHTuple(out hv_Exception2);
                            hv_OutInt.Dispose();
                            hv_OutInt = 1;
                            ho_Rectangle.Dispose();
                            ho_Rect2.Dispose();

                            hv_Tuple.Dispose();
                            hv_Row.Dispose();
                            hv_Column.Dispose();
                            hv_Phi.Dispose();
                            hv_L1.Dispose();
                            hv_L2.Dispose();
                            hv_Exception2.Dispose();
                            hv_Exception1.Dispose();
                            hv_Exception.Dispose();

                            return;
                        }
                    }
                }
                // catch (Exception) 
                catch (HalconException HDevExpDefaultException1)
                {
                    HDevExpDefaultException1.ToHTuple(out hv_Exception);

                    hv_OutInt.Dispose();
                    hv_OutInt = 1;
                    ho_Rectangle.Dispose();
                    ho_Rect2.Dispose();

                    hv_Tuple.Dispose();
                    hv_Row.Dispose();
                    hv_Column.Dispose();
                    hv_Phi.Dispose();
                    hv_L1.Dispose();
                    hv_L2.Dispose();
                    hv_Exception2.Dispose();
                    hv_Exception1.Dispose();
                    hv_Exception.Dispose();

                    return;
                }

            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_Rectangle.Dispose();
                ho_Rect2.Dispose();

                hv_Tuple.Dispose();
                hv_Row.Dispose();
                hv_Column.Dispose();
                hv_Phi.Dispose();
                hv_L1.Dispose();
                hv_L2.Dispose();
                hv_Exception2.Dispose();
                hv_Exception1.Dispose();
                hv_Exception.Dispose();

                throw HDevExpDefaultException;
            }
        }

        public void Find_Shape_Model(HObject ho_Image, HObject ho_ROI, out HObject ho_TransContours,
            HTuple hv_ModelID, HTuple hv_TimeOut, HTuple hv_AngleStar,
            HTuple hv_AngleExtent, HTuple hv_MinScore, HTuple hv_NumMatches, HTuple hv_MaxOverLap,
            HTuple hv_Greediness, out HTuple hv_ModelRow, out HTuple hv_ModelColumn, out HTuple hv_ModelAngle,
            out HTuple hv_HomMat, out HTuple hv_OutErr)
        {




            // Stack for temporary objects 
            HObject[] OTemp = new HObject[20];

            // Local iconic variables 

            HObject ho_ImageReduced = null, ho_ModelContours = null;
            HObject ho_TempTransContours, ho_Region = null, ho_RegionUnion = null;

            // Local control variables 

            HTuple hv_S1 = new HTuple(), hv_ModelScore = new HTuple();
            HTuple hv_S2 = new HTuple(), hv_time = new HTuple(), hv_Exception = new HTuple();
            HTuple hv_Length = new HTuple(), hv_MatchingObjIdx = new HTuple();
            HTuple hv_Greediness_COPY_INP_TMP = new HTuple(hv_Greediness);
            HTuple hv_MaxOverLap_COPY_INP_TMP = new HTuple(hv_MaxOverLap);

            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_TransContours);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced);
            HOperatorSet.GenEmptyObj(out ho_ModelContours);
            HOperatorSet.GenEmptyObj(out ho_TempTransContours);
            HOperatorSet.GenEmptyObj(out ho_Region);
            HOperatorSet.GenEmptyObj(out ho_RegionUnion);
            hv_ModelRow = new HTuple();
            hv_ModelColumn = new HTuple();
            hv_ModelAngle = new HTuple();
            hv_HomMat = new HTuple();
            hv_OutErr = new HTuple();
            try
            {
                HOperatorSet.SetShapeModelParam(hv_ModelID, "timeout", hv_TimeOut);
                HOperatorSet.SetSystem("timer_mode", "multimedia_timer");

                if ((int)(new HTuple(hv_MaxOverLap_COPY_INP_TMP.TupleEqual(""))) != 0)
                {
                    hv_MaxOverLap_COPY_INP_TMP.Dispose();
                    hv_MaxOverLap_COPY_INP_TMP = 0.5;
                }

                if ((int)(new HTuple(hv_Greediness_COPY_INP_TMP.TupleEqual(""))) != 0)
                {
                    hv_Greediness_COPY_INP_TMP.Dispose();
                    hv_Greediness_COPY_INP_TMP = 0.9;
                }

                try
                {
                    ho_ImageReduced.Dispose();
                    HOperatorSet.ReduceDomain(ho_Image, ho_ROI, out ho_ImageReduced);
                    ho_ModelContours.Dispose();
                    HOperatorSet.GetShapeModelContours(out ho_ModelContours, hv_ModelID, 1);
                    hv_S1.Dispose();
                    HOperatorSet.CountSeconds(out hv_S1);
                    hv_ModelRow.Dispose(); hv_ModelColumn.Dispose(); hv_ModelAngle.Dispose(); hv_ModelScore.Dispose();
                    HOperatorSet.FindShapeModel(ho_ImageReduced, hv_ModelID, hv_AngleStar, hv_AngleExtent,
                        hv_MinScore, hv_NumMatches, hv_MaxOverLap_COPY_INP_TMP, "least_squares",
                        (new HTuple(4)).TupleConcat(1), hv_Greediness_COPY_INP_TMP, out hv_ModelRow, out hv_ModelColumn, out hv_ModelAngle,
                        out hv_ModelScore);
                    hv_S2.Dispose();
                    HOperatorSet.CountSeconds(out hv_S2);
                    hv_time.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_time = (hv_S2 - hv_S1) * 1000.0;
                    }
                    //disp_message (window, '找模版时间=' + time +'ms', 'image', 0, 0, 'red', 'false')
                }
                // catch (Exception) 
                catch (HalconException HDevExpDefaultException1)
                {
                    HDevExpDefaultException1.ToHTuple(out hv_Exception);
                    hv_S2.Dispose();
                    HOperatorSet.CountSeconds(out hv_S2);
                    hv_time.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_time = (hv_S2 - hv_S1) * 1000.0;
                    }
                    //disp_message(hv_window, ("找模版时间过长Time：=" + hv_time) + "ms", "image",
                    //    0, 0, "red", "false");
                    hv_OutErr.Dispose();
                    hv_OutErr = 1;
                    ho_ImageReduced.Dispose();
                    ho_ModelContours.Dispose();
                    ho_TempTransContours.Dispose();
                    ho_Region.Dispose();
                    ho_RegionUnion.Dispose();

                    hv_Greediness_COPY_INP_TMP.Dispose();
                    hv_MaxOverLap_COPY_INP_TMP.Dispose();
                    hv_S1.Dispose();
                    hv_ModelScore.Dispose();
                    hv_S2.Dispose();
                    hv_time.Dispose();
                    hv_Exception.Dispose();
                    hv_Length.Dispose();
                    hv_MatchingObjIdx.Dispose();

                    return;
                }
                hv_Length.Dispose();
                HOperatorSet.TupleLength(hv_ModelScore, out hv_Length);
                ho_TransContours.Dispose();
                HOperatorSet.GenEmptyObj(out ho_TransContours);
                ho_TempTransContours.Dispose();
                HOperatorSet.GenEmptyObj(out ho_TempTransContours);
                if ((int)(new HTuple(hv_Length.TupleGreaterEqual(1))) != 0)
                {
                    for (hv_MatchingObjIdx = 0; (int)hv_MatchingObjIdx <= (int)((new HTuple(hv_ModelScore.TupleLength()
                        )) - 1); hv_MatchingObjIdx = (int)hv_MatchingObjIdx + 1)
                    {
                        hv_HomMat.Dispose();
                        HOperatorSet.HomMat2dIdentity(out hv_HomMat);
                        {
                            HTuple ExpTmpOutVar_0;
                            HOperatorSet.HomMat2dRotate(hv_HomMat, hv_ModelAngle.TupleSelect(hv_MatchingObjIdx),
                                0, 0, out ExpTmpOutVar_0);
                            hv_HomMat.Dispose();
                            hv_HomMat = ExpTmpOutVar_0;
                        }
                        {
                            HTuple ExpTmpOutVar_0;
                            HOperatorSet.HomMat2dTranslate(hv_HomMat, hv_ModelRow.TupleSelect(hv_MatchingObjIdx),
                                hv_ModelColumn.TupleSelect(hv_MatchingObjIdx), out ExpTmpOutVar_0);
                            hv_HomMat.Dispose();
                            hv_HomMat = ExpTmpOutVar_0;
                        }
                        ho_TempTransContours.Dispose();
                        HOperatorSet.AffineTransContourXld(ho_ModelContours, out ho_TempTransContours,
                            hv_HomMat);
                        if (HDevWindowStack.IsOpen())
                        {
                            //dev_display (TransContours)
                        }
                        ho_Region.Dispose();
                        HOperatorSet.GenRegionContourXld(ho_TempTransContours, out ho_Region, "filled");
                        ho_RegionUnion.Dispose();
                        HOperatorSet.Union1(ho_Region, out ho_RegionUnion);
                        {
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.ConcatObj(ho_TransContours, ho_RegionUnion, out ExpTmpOutVar_0
                                );
                            ho_TransContours.Dispose();
                            ho_TransContours = ExpTmpOutVar_0;
                        }
                    }
                    //disp_obj (TransContours, window)
                }
                else
                {
                    hv_OutErr.Dispose();
                    hv_OutErr = 1;
                    //disp_message(hv_window, "找模版失败！", "image", 100, 0, "red", "false");
                    ho_ImageReduced.Dispose();
                    ho_ModelContours.Dispose();
                    ho_TempTransContours.Dispose();
                    ho_Region.Dispose();
                    ho_RegionUnion.Dispose();

                    hv_Greediness_COPY_INP_TMP.Dispose();
                    hv_MaxOverLap_COPY_INP_TMP.Dispose();
                    hv_S1.Dispose();
                    hv_ModelScore.Dispose();
                    hv_S2.Dispose();
                    hv_time.Dispose();
                    hv_Exception.Dispose();
                    hv_Length.Dispose();
                    hv_MatchingObjIdx.Dispose();

                    return;
                }
                hv_OutErr.Dispose();
                hv_OutErr = 0;
                ho_ImageReduced.Dispose();
                ho_ModelContours.Dispose();
                ho_TempTransContours.Dispose();
                ho_Region.Dispose();
                ho_RegionUnion.Dispose();

                hv_Greediness_COPY_INP_TMP.Dispose();
                hv_MaxOverLap_COPY_INP_TMP.Dispose();
                hv_S1.Dispose();
                hv_ModelScore.Dispose();
                hv_S2.Dispose();
                hv_time.Dispose();
                hv_Exception.Dispose();
                hv_Length.Dispose();
                hv_MatchingObjIdx.Dispose();

                return;


            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_ImageReduced.Dispose();
                ho_ModelContours.Dispose();
                ho_TempTransContours.Dispose();
                ho_Region.Dispose();
                ho_RegionUnion.Dispose();

                hv_Greediness_COPY_INP_TMP.Dispose();
                hv_MaxOverLap_COPY_INP_TMP.Dispose();
                hv_S1.Dispose();
                hv_ModelScore.Dispose();
                hv_S2.Dispose();
                hv_time.Dispose();
                hv_Exception.Dispose();
                hv_Length.Dispose();
                hv_MatchingObjIdx.Dispose();

                throw HDevExpDefaultException;
            }
        }

        public void FindLineByModel(HObject ho_Image, out HObject ho_ObjectsConcat, HTuple hv_ParamPath, HTuple hv_IsFollowMode,
            HTuple hv_HomMat, HTuple hv_HomMatStandard, HTuple hv_Rect2, HTuple hv_Sigma,
            HTuple hv_Threshold, HTuple hv_Transition, HTuple hv_Select, HTuple hv_ClipIndex,
            HTuple hv_DispRect2, HTuple hv_DispCross, out HTuple hv_RowBegin,
            out HTuple hv_ColBegin, out HTuple hv_RowEnd, out HTuple hv_ColEnd, out HTuple hv_Result,
            out HTuple hv_LineList)
        {




            // Local iconic variables 

            HObject ho_Rectangle = null, ho_Cross = null, ho_Contour = null;

            // Local control variables 

            HTuple hv_RowOut = new HTuple(), hv_ColOut = new HTuple();
            HTuple hv_PhiOut = new HTuple(), hv_L1 = new HTuple();
            HTuple hv_L2 = new HTuple(), hv_HomMat2DInvert = new HTuple();
            HTuple hv_Qx = new HTuple(), hv_Qy = new HTuple(), hv_Qx1 = new HTuple();
            HTuple hv_Qy1 = new HTuple(), hv_SSx = new HTuple(), hv_SSy = new HTuple();
            HTuple hv_SPhi1 = new HTuple(), hv_STheta = new HTuple();
            HTuple hv_STx = new HTuple(), hv_STy = new HTuple(), hv_Sx = new HTuple();
            HTuple hv_Sy = new HTuple(), hv_Phi1 = new HTuple(), hv_Theta = new HTuple();
            HTuple hv_Tx = new HTuple(), hv_Ty = new HTuple(), hv_RowResult = new HTuple();
            HTuple hv_ColResult = new HTuple(), hv_R = new HTuple();
            HTuple hv_C = new HTuple(), hv_OutInt = new HTuple(), hv_Exception = new HTuple();
            HTuple hv_HomMatStandard_COPY_INP_TMP = new HTuple(hv_HomMatStandard);
            HTuple hv_Rect2_COPY_INP_TMP = new HTuple(hv_Rect2);

            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_ObjectsConcat);
            HOperatorSet.GenEmptyObj(out ho_Rectangle);
            HOperatorSet.GenEmptyObj(out ho_Cross);
            HOperatorSet.GenEmptyObj(out ho_Contour);
            hv_RowBegin = new HTuple();
            hv_ColBegin = new HTuple();
            hv_RowEnd = new HTuple();
            hv_ColEnd = new HTuple();
            hv_Result = new HTuple();
            hv_LineList = new HTuple();
            try
            {
                try
                {
                    hv_RowOut.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_RowOut = hv_Rect2_COPY_INP_TMP.TupleSelect(
                            0);
                    }
                    hv_ColOut.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_ColOut = hv_Rect2_COPY_INP_TMP.TupleSelect(
                            1);
                    }
                    hv_PhiOut.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_PhiOut = hv_Rect2_COPY_INP_TMP.TupleSelect(
                            2);
                    }
                    hv_L1.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_L1 = hv_Rect2_COPY_INP_TMP.TupleSelect(
                            3);
                    }
                    hv_L2.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_L2 = hv_Rect2_COPY_INP_TMP.TupleSelect(
                            4);
                    }
                    if ((int)(new HTuple(hv_IsFollowMode.TupleEqual(1))) != 0)
                    {
                        hv_HomMatStandard_COPY_INP_TMP.Dispose();
                        HOperatorSet.ReadTuple(hv_ParamPath + "\\" + "HomMat", out hv_HomMatStandard_COPY_INP_TMP);
                        hv_HomMat2DInvert.Dispose();
                        HOperatorSet.HomMat2dInvert(hv_HomMatStandard_COPY_INP_TMP, out hv_HomMat2DInvert);
                        hv_Qx.Dispose(); hv_Qy.Dispose();
                        HOperatorSet.AffineTransPoint2d(hv_HomMat2DInvert, hv_RowOut, hv_ColOut,
                            out hv_Qx, out hv_Qy);
                        //gen_rectangle2 (Rectangle, Qx, Qy, Rect2[2], Rect2[3], Rect2[4])
                        //disp_obj (Rectangle, window)
                        hv_Qx1.Dispose(); hv_Qy1.Dispose();
                        HOperatorSet.AffineTransPoint2d(hv_HomMat, hv_Qx, hv_Qy, out hv_Qx1, out hv_Qy1);
                        hv_SSx.Dispose(); hv_SSy.Dispose(); hv_SPhi1.Dispose(); hv_STheta.Dispose(); hv_STx.Dispose(); hv_STy.Dispose();
                        HOperatorSet.HomMat2dToAffinePar(hv_HomMatStandard_COPY_INP_TMP, out hv_SSx,
                            out hv_SSy, out hv_SPhi1, out hv_STheta, out hv_STx, out hv_STy);
                        hv_Sx.Dispose(); hv_Sy.Dispose(); hv_Phi1.Dispose(); hv_Theta.Dispose(); hv_Tx.Dispose(); hv_Ty.Dispose();
                        HOperatorSet.HomMat2dToAffinePar(hv_HomMat, out hv_Sx, out hv_Sy, out hv_Phi1,
                            out hv_Theta, out hv_Tx, out hv_Ty);
                        //RowOut := RowOut+(Tx-STx)
                        //ColOut := ColOut+(Ty-STy)
                        hv_RowOut.Dispose();
                        hv_RowOut = new HTuple(hv_Qx1);
                        hv_ColOut.Dispose();
                        hv_ColOut = new HTuple(hv_Qy1);
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            {
                                HTuple
                                  ExpTmpLocalVar_PhiOut = hv_PhiOut + (hv_Phi1 - hv_Theta);
                                hv_PhiOut.Dispose();
                                hv_PhiOut = ExpTmpLocalVar_PhiOut;
                            }
                        }
                    }

                    hv_Rect2_COPY_INP_TMP.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_Rect2_COPY_INP_TMP = new HTuple();
                        hv_Rect2_COPY_INP_TMP = hv_Rect2_COPY_INP_TMP.TupleConcat(hv_RowOut);
                        hv_Rect2_COPY_INP_TMP = hv_Rect2_COPY_INP_TMP.TupleConcat(hv_ColOut);
                        hv_Rect2_COPY_INP_TMP = hv_Rect2_COPY_INP_TMP.TupleConcat(hv_PhiOut);
                        hv_Rect2_COPY_INP_TMP = hv_Rect2_COPY_INP_TMP.TupleConcat(hv_L1);
                        hv_Rect2_COPY_INP_TMP = hv_Rect2_COPY_INP_TMP.TupleConcat(hv_L2);
                    }
                    ho_Rectangle.Dispose();
                    HOperatorSet.GenRectangle2(out ho_Rectangle, hv_Rect2_COPY_INP_TMP.TupleSelect(
                        0), hv_Rect2_COPY_INP_TMP.TupleSelect(1), hv_Rect2_COPY_INP_TMP.TupleSelect(
                        2), hv_Rect2_COPY_INP_TMP.TupleSelect(3), hv_Rect2_COPY_INP_TMP.TupleSelect(
                        4));

                    hv_RowBegin.Dispose(); hv_ColBegin.Dispose(); hv_RowEnd.Dispose(); hv_ColEnd.Dispose(); hv_RowResult.Dispose(); hv_ColResult.Dispose(); hv_Result.Dispose();
                    FitLine(ho_Image, hv_Rect2_COPY_INP_TMP, hv_Sigma, hv_Threshold, hv_Transition,
                        hv_Select, hv_ClipIndex, hv_DispRect2, hv_DispCross, out hv_RowBegin,
                        out hv_ColBegin, out hv_RowEnd, out hv_ColEnd, out hv_RowResult, out hv_ColResult,
                        out hv_Result);
                    if ((int)(new HTuple(hv_Result.TupleEqual(0))) != 0)
                    {
                        //乘以4是因为，线段两个点，4个坐标
                        if (hv_LineList == null)
                            hv_LineList = new HTuple();
                        hv_LineList[0] = hv_RowBegin;
                        if (hv_LineList == null)
                            hv_LineList = new HTuple();
                        hv_LineList[1] = hv_ColBegin;
                        if (hv_LineList == null)
                            hv_LineList = new HTuple();
                        hv_LineList[2] = hv_RowEnd;
                        if (hv_LineList == null)
                            hv_LineList = new HTuple();
                        hv_LineList[3] = hv_ColEnd;
                        //HOperatorSet.DispLine(hv_window, hv_RowBegin, hv_ColBegin, hv_RowEnd, hv_ColEnd);
                        hv_R.Dispose();
                        hv_R = new HTuple();
                        hv_C.Dispose();
                        hv_C = new HTuple();
                        if (HDevWindowStack.IsOpen())
                        {
                            HOperatorSet.SetColor(HDevWindowStack.GetActive(), "green");
                        }
                        //disp_cross (window, RowResult, ColResult, 50, PhiOut+rad(45))
                        ho_Cross.Dispose();
                        HOperatorSet.GenCrossContourXld(out ho_Cross, hv_RowResult, hv_ColResult,
                            30, hv_PhiOut + ((new HTuple(45)).TupleRad()));

                        hv_R.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_R = new HTuple();
                            hv_R = hv_R.TupleConcat(hv_RowBegin);
                            hv_R = hv_R.TupleConcat(hv_RowEnd);
                        }
                        hv_C.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_C = new HTuple();
                            hv_C = hv_C.TupleConcat(hv_ColBegin);
                            hv_C = hv_C.TupleConcat(hv_ColEnd);
                        }
                        if (HDevWindowStack.IsOpen())
                        {
                            HOperatorSet.SetColor(HDevWindowStack.GetActive(), "green");
                        }
                        ho_Contour.Dispose();
                        HOperatorSet.GenContourPolygonXld(out ho_Contour, hv_R, hv_C);
                        ho_ObjectsConcat.Dispose();
                        HOperatorSet.ConcatObj(ho_Cross, ho_Contour, out ho_ObjectsConcat);
                    }
                    else
                    {
                        //disp_message(hv_window, "找线错误！", "window", 0, 0, "red", "true");
                        hv_OutInt.Dispose();
                        hv_OutInt = 1;
                        ho_Rectangle.Dispose();
                        ho_Cross.Dispose();
                        ho_Contour.Dispose();

                        hv_HomMatStandard_COPY_INP_TMP.Dispose();
                        hv_Rect2_COPY_INP_TMP.Dispose();
                        hv_RowOut.Dispose();
                        hv_ColOut.Dispose();
                        hv_PhiOut.Dispose();
                        hv_L1.Dispose();
                        hv_L2.Dispose();
                        hv_HomMat2DInvert.Dispose();
                        hv_Qx.Dispose();
                        hv_Qy.Dispose();
                        hv_Qx1.Dispose();
                        hv_Qy1.Dispose();
                        hv_SSx.Dispose();
                        hv_SSy.Dispose();
                        hv_SPhi1.Dispose();
                        hv_STheta.Dispose();
                        hv_STx.Dispose();
                        hv_STy.Dispose();
                        hv_Sx.Dispose();
                        hv_Sy.Dispose();
                        hv_Phi1.Dispose();
                        hv_Theta.Dispose();
                        hv_Tx.Dispose();
                        hv_Ty.Dispose();
                        hv_RowResult.Dispose();
                        hv_ColResult.Dispose();
                        hv_R.Dispose();
                        hv_C.Dispose();
                        hv_OutInt.Dispose();
                        hv_Exception.Dispose();

                        return;
                    }
                    hv_OutInt.Dispose();
                    hv_OutInt = 0;
                    ho_Rectangle.Dispose();
                    ho_Cross.Dispose();
                    ho_Contour.Dispose();

                    hv_HomMatStandard_COPY_INP_TMP.Dispose();
                    hv_Rect2_COPY_INP_TMP.Dispose();
                    hv_RowOut.Dispose();
                    hv_ColOut.Dispose();
                    hv_PhiOut.Dispose();
                    hv_L1.Dispose();
                    hv_L2.Dispose();
                    hv_HomMat2DInvert.Dispose();
                    hv_Qx.Dispose();
                    hv_Qy.Dispose();
                    hv_Qx1.Dispose();
                    hv_Qy1.Dispose();
                    hv_SSx.Dispose();
                    hv_SSy.Dispose();
                    hv_SPhi1.Dispose();
                    hv_STheta.Dispose();
                    hv_STx.Dispose();
                    hv_STy.Dispose();
                    hv_Sx.Dispose();
                    hv_Sy.Dispose();
                    hv_Phi1.Dispose();
                    hv_Theta.Dispose();
                    hv_Tx.Dispose();
                    hv_Ty.Dispose();
                    hv_RowResult.Dispose();
                    hv_ColResult.Dispose();
                    hv_R.Dispose();
                    hv_C.Dispose();
                    hv_OutInt.Dispose();
                    hv_Exception.Dispose();

                    return;
                }
                // catch (Exception) 
                catch (HalconException HDevExpDefaultException1)
                {
                    HDevExpDefaultException1.ToHTuple(out hv_Exception);
                    hv_OutInt.Dispose();
                    hv_OutInt = 1;
                    ho_Rectangle.Dispose();
                    ho_Cross.Dispose();
                    ho_Contour.Dispose();

                    hv_HomMatStandard_COPY_INP_TMP.Dispose();
                    hv_Rect2_COPY_INP_TMP.Dispose();
                    hv_RowOut.Dispose();
                    hv_ColOut.Dispose();
                    hv_PhiOut.Dispose();
                    hv_L1.Dispose();
                    hv_L2.Dispose();
                    hv_HomMat2DInvert.Dispose();
                    hv_Qx.Dispose();
                    hv_Qy.Dispose();
                    hv_Qx1.Dispose();
                    hv_Qy1.Dispose();
                    hv_SSx.Dispose();
                    hv_SSy.Dispose();
                    hv_SPhi1.Dispose();
                    hv_STheta.Dispose();
                    hv_STx.Dispose();
                    hv_STy.Dispose();
                    hv_Sx.Dispose();
                    hv_Sy.Dispose();
                    hv_Phi1.Dispose();
                    hv_Theta.Dispose();
                    hv_Tx.Dispose();
                    hv_Ty.Dispose();
                    hv_RowResult.Dispose();
                    hv_ColResult.Dispose();
                    hv_R.Dispose();
                    hv_C.Dispose();
                    hv_OutInt.Dispose();
                    hv_Exception.Dispose();

                    return;
                }
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_Rectangle.Dispose();
                ho_Cross.Dispose();
                ho_Contour.Dispose();

                hv_HomMatStandard_COPY_INP_TMP.Dispose();
                hv_Rect2_COPY_INP_TMP.Dispose();
                hv_RowOut.Dispose();
                hv_ColOut.Dispose();
                hv_PhiOut.Dispose();
                hv_L1.Dispose();
                hv_L2.Dispose();
                hv_HomMat2DInvert.Dispose();
                hv_Qx.Dispose();
                hv_Qy.Dispose();
                hv_Qx1.Dispose();
                hv_Qy1.Dispose();
                hv_SSx.Dispose();
                hv_SSy.Dispose();
                hv_SPhi1.Dispose();
                hv_STheta.Dispose();
                hv_STx.Dispose();
                hv_STy.Dispose();
                hv_Sx.Dispose();
                hv_Sy.Dispose();
                hv_Phi1.Dispose();
                hv_Theta.Dispose();
                hv_Tx.Dispose();
                hv_Ty.Dispose();
                hv_RowResult.Dispose();
                hv_ColResult.Dispose();
                hv_R.Dispose();
                hv_C.Dispose();
                hv_OutInt.Dispose();
                hv_Exception.Dispose();

                throw HDevExpDefaultException;
            }
        }

        public void FitLine(HObject ho_Image, HTuple hv_Rect2, HTuple hv_Sigma, HTuple hv_Threshold,
            HTuple hv_Transition, HTuple hv_Select, HTuple hv_ClipIndex, HTuple hv_DispClipRect2,
            HTuple hv_DispCross, out HTuple hv_RowBegin, out HTuple hv_ColBegin,
            out HTuple hv_RowEnd, out HTuple hv_ColEnd, out HTuple hv_RowResult, out HTuple hv_ColResult,
            out HTuple hv_OutInt)
        {




            // Local iconic variables 

            HObject ho_Rectangle1 = null, ho_Contour = null;

            // Local control variables 

            HTuple hv_Rectangle2 = new HTuple(), hv_Row = new HTuple();
            HTuple hv_Column = new HTuple(), hv_Phi = new HTuple();
            HTuple hv_Length1 = new HTuple(), hv_Length2 = new HTuple();
            HTuple hv_P = new HTuple(), hv_L1 = new HTuple(), hv_L2 = new HTuple();
            HTuple hv_Width = new HTuple(), hv_Height = new HTuple();
            HTuple hv_i = new HTuple(), hv_R = new HTuple(), hv_C = new HTuple();
            HTuple hv_MeasureHandle = new HTuple(), hv_RowEdge = new HTuple();
            HTuple hv_ColumnEdge = new HTuple(), hv_Amplitude = new HTuple();
            HTuple hv_Distance = new HTuple(), hv_Length = new HTuple();
            HTuple hv_P1 = new HTuple(), hv_Length3 = new HTuple();
            HTuple hv_Nr = new HTuple(), hv_Nc = new HTuple(), hv_Dist = new HTuple();
            HTuple hv_Exception1 = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_Rectangle1);
            HOperatorSet.GenEmptyObj(out ho_Contour);
            hv_RowBegin = new HTuple();
            hv_ColBegin = new HTuple();
            hv_RowEnd = new HTuple();
            hv_ColEnd = new HTuple();
            hv_RowResult = new HTuple();
            hv_ColResult = new HTuple();
            hv_OutInt = new HTuple();
            try
            {

                try
                {
                    if (HDevWindowStack.IsOpen())
                    {
                        HOperatorSet.SetColor(HDevWindowStack.GetActive(), "green");
                    }
                    hv_Rectangle2.Dispose();
                    hv_Rectangle2 = new HTuple();
                    hv_RowResult.Dispose();
                    hv_RowResult = new HTuple();
                    hv_ColResult.Dispose();
                    hv_ColResult = new HTuple();


                    hv_Row.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_Row = hv_Rect2.TupleSelect(
                            0);
                    }
                    hv_Column.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_Column = hv_Rect2.TupleSelect(
                            1);
                    }
                    hv_Phi.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_Phi = hv_Rect2.TupleSelect(
                            2);
                    }
                    hv_Length1.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_Length1 = hv_Rect2.TupleSelect(
                            3);
                    }
                    hv_Length2.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_Length2 = hv_Rect2.TupleSelect(
                            4);
                    }
                    hv_P.Dispose();
                    hv_P = new HTuple(hv_Phi);
                    hv_L1.Dispose();
                    hv_L1 = new HTuple(hv_Length1);
                    hv_L2.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_L2 = (hv_Length2 * 2) / hv_ClipIndex;
                    }
                    hv_Width.Dispose(); hv_Height.Dispose();
                    HOperatorSet.GetImageSize(ho_Image, out hv_Width, out hv_Height);
                    HTuple end_val17 = 1;
                    HTuple step_val17 = -2;
                    for (hv_i = hv_ClipIndex; hv_i.Continue(end_val17, step_val17); hv_i = hv_i.TupleAdd(step_val17))
                    {
                        hv_R.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_R = (hv_Row - ((hv_Phi.TupleCos()
                                ) * hv_Length2)) + (((hv_Phi.TupleCos()) * hv_L2) * hv_i);
                        }
                        hv_C.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_C = (hv_Column - ((hv_Phi.TupleSin()
                                ) * hv_Length2)) + (((hv_Phi.TupleSin()) * hv_L2) * hv_i);
                        }

                        hv_MeasureHandle.Dispose();
                        HOperatorSet.GenMeasureRectangle2(hv_R, hv_C, hv_P, hv_L1, hv_L2, hv_Width,
                            hv_Height, "nearest_neighbor", out hv_MeasureHandle);
                        hv_RowEdge.Dispose(); hv_ColumnEdge.Dispose(); hv_Amplitude.Dispose(); hv_Distance.Dispose();
                        HOperatorSet.MeasurePos(ho_Image, hv_MeasureHandle, hv_Sigma, hv_Threshold,
                            hv_Transition, hv_Select, out hv_RowEdge, out hv_ColumnEdge, out hv_Amplitude,
                            out hv_Distance);
                        if ((int)(new HTuple(hv_DispClipRect2.TupleEqual(1))) != 0)
                        {
                            if (HDevWindowStack.IsOpen())
                            {
                                HOperatorSet.SetColor(HDevWindowStack.GetActive(), "green");
                            }
                            ho_Rectangle1.Dispose();
                            HOperatorSet.GenRectangle2(out ho_Rectangle1, hv_R, hv_C, hv_P, hv_L1,
                                hv_L2);
                            if (HDevWindowStack.IsOpen())
                            {
                                HOperatorSet.DispObj(ho_Rectangle1, HDevWindowStack.GetActive());
                            }
                        }

                        hv_Length.Dispose();
                        HOperatorSet.TupleLength(hv_RowEdge, out hv_Length);
                        if ((int)(new HTuple(hv_Length.TupleGreaterEqual(1))) != 0)
                        {
                            if ((int)(new HTuple(hv_DispCross.TupleEqual(1))) != 0)
                            {
                                if (HDevWindowStack.IsOpen())
                                {
                                    HOperatorSet.SetColor(HDevWindowStack.GetActive(), "green");
                                }
                                hv_P1.Dispose();
                                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                                {
                                    hv_P1 = hv_Phi + ((new HTuple(45)).TupleRad()
                                        );
                                }
                                //HOperatorSet.DispCross(hv_window, hv_RowEdge, hv_ColumnEdge, 50, hv_P1);
                            }
                            {
                                HTuple ExpTmpOutVar_0;
                                HOperatorSet.TupleConcat(hv_RowResult, hv_RowEdge, out ExpTmpOutVar_0);
                                hv_RowResult.Dispose();
                                hv_RowResult = ExpTmpOutVar_0;
                            }
                            {
                                HTuple ExpTmpOutVar_0;
                                HOperatorSet.TupleConcat(hv_ColResult, hv_ColumnEdge, out ExpTmpOutVar_0);
                                hv_ColResult.Dispose();
                                hv_ColResult = ExpTmpOutVar_0;
                            }
                        }
                        HOperatorSet.CloseMeasure(hv_MeasureHandle);
                    }

                    hv_Length3.Dispose();
                    HOperatorSet.TupleLength(hv_RowResult, out hv_Length3);
                    if ((int)(new HTuple(hv_Length3.TupleGreaterEqual(5))) != 0)
                    {
                        ho_Contour.Dispose();
                        HOperatorSet.GenContourNurbsXld(out ho_Contour, hv_RowResult, hv_ColResult,
                            "auto", "auto", 3, 1, 5);
                        hv_RowBegin.Dispose(); hv_ColBegin.Dispose(); hv_RowEnd.Dispose(); hv_ColEnd.Dispose(); hv_Nr.Dispose(); hv_Nc.Dispose(); hv_Dist.Dispose();
                        HOperatorSet.FitLineContourXld(ho_Contour, "tukey", -1, 0, 5, 2, out hv_RowBegin,
                            out hv_ColBegin, out hv_RowEnd, out hv_ColEnd, out hv_Nr, out hv_Nc,
                            out hv_Dist);
                    }
                    else
                    {
                        hv_OutInt.Dispose();
                        hv_OutInt = 1;
                        ho_Rectangle1.Dispose();
                        ho_Contour.Dispose();

                        hv_Rectangle2.Dispose();
                        hv_Row.Dispose();
                        hv_Column.Dispose();
                        hv_Phi.Dispose();
                        hv_Length1.Dispose();
                        hv_Length2.Dispose();
                        hv_P.Dispose();
                        hv_L1.Dispose();
                        hv_L2.Dispose();
                        hv_Width.Dispose();
                        hv_Height.Dispose();
                        hv_i.Dispose();
                        hv_R.Dispose();
                        hv_C.Dispose();
                        hv_MeasureHandle.Dispose();
                        hv_RowEdge.Dispose();
                        hv_ColumnEdge.Dispose();
                        hv_Amplitude.Dispose();
                        hv_Distance.Dispose();
                        hv_Length.Dispose();
                        hv_P1.Dispose();
                        hv_Length3.Dispose();
                        hv_Nr.Dispose();
                        hv_Nc.Dispose();
                        hv_Dist.Dispose();
                        hv_Exception1.Dispose();

                        return;
                    }

                    hv_OutInt.Dispose();
                    hv_OutInt = 0;
                    ho_Rectangle1.Dispose();
                    ho_Contour.Dispose();

                    hv_Rectangle2.Dispose();
                    hv_Row.Dispose();
                    hv_Column.Dispose();
                    hv_Phi.Dispose();
                    hv_Length1.Dispose();
                    hv_Length2.Dispose();
                    hv_P.Dispose();
                    hv_L1.Dispose();
                    hv_L2.Dispose();
                    hv_Width.Dispose();
                    hv_Height.Dispose();
                    hv_i.Dispose();
                    hv_R.Dispose();
                    hv_C.Dispose();
                    hv_MeasureHandle.Dispose();
                    hv_RowEdge.Dispose();
                    hv_ColumnEdge.Dispose();
                    hv_Amplitude.Dispose();
                    hv_Distance.Dispose();
                    hv_Length.Dispose();
                    hv_P1.Dispose();
                    hv_Length3.Dispose();
                    hv_Nr.Dispose();
                    hv_Nc.Dispose();
                    hv_Dist.Dispose();
                    hv_Exception1.Dispose();

                    return;
                }
                // catch (Exception1) 
                catch (HalconException HDevExpDefaultException1)
                {
                    HDevExpDefaultException1.ToHTuple(out hv_Exception1);
                    hv_OutInt.Dispose();
                    hv_OutInt = 1;
                    if (HDevWindowStack.IsOpen())
                    {
                        HOperatorSet.ClearWindow(HDevWindowStack.GetActive());
                    }
                    if (HDevWindowStack.IsOpen())
                    {
                        HOperatorSet.DispObj(ho_Image, HDevWindowStack.GetActive());
                    }
                    ho_Rectangle1.Dispose();
                    ho_Contour.Dispose();

                    hv_Rectangle2.Dispose();
                    hv_Row.Dispose();
                    hv_Column.Dispose();
                    hv_Phi.Dispose();
                    hv_Length1.Dispose();
                    hv_Length2.Dispose();
                    hv_P.Dispose();
                    hv_L1.Dispose();
                    hv_L2.Dispose();
                    hv_Width.Dispose();
                    hv_Height.Dispose();
                    hv_i.Dispose();
                    hv_R.Dispose();
                    hv_C.Dispose();
                    hv_MeasureHandle.Dispose();
                    hv_RowEdge.Dispose();
                    hv_ColumnEdge.Dispose();
                    hv_Amplitude.Dispose();
                    hv_Distance.Dispose();
                    hv_Length.Dispose();
                    hv_P1.Dispose();
                    hv_Length3.Dispose();
                    hv_Nr.Dispose();
                    hv_Nc.Dispose();
                    hv_Dist.Dispose();
                    hv_Exception1.Dispose();

                    return;
                }

            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_Rectangle1.Dispose();
                ho_Contour.Dispose();

                hv_Rectangle2.Dispose();
                hv_Row.Dispose();
                hv_Column.Dispose();
                hv_Phi.Dispose();
                hv_Length1.Dispose();
                hv_Length2.Dispose();
                hv_P.Dispose();
                hv_L1.Dispose();
                hv_L2.Dispose();
                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_i.Dispose();
                hv_R.Dispose();
                hv_C.Dispose();
                hv_MeasureHandle.Dispose();
                hv_RowEdge.Dispose();
                hv_ColumnEdge.Dispose();
                hv_Amplitude.Dispose();
                hv_Distance.Dispose();
                hv_Length.Dispose();
                hv_P1.Dispose();
                hv_Length3.Dispose();
                hv_Nr.Dispose();
                hv_Nc.Dispose();
                hv_Dist.Dispose();
                hv_Exception1.Dispose();

                throw HDevExpDefaultException;
            }
        }



        public void GetShapModel(HObject ho_Image, out HObject ho_InspectROI, out HObject ho_ModelContours,
            HTuple hv_ModelFiePath, HTuple hv_ParamPath, HTuple hv_IsSetModel,
            out HTuple hv_ModelID, out HTuple hv_OutInt, out HTuple hv_HomMatStandard)
        {




            // Local iconic variables 

            HObject ho_ContoursAffinTrans = null;

            // Local control variables 

            HTuple hv_ModelParam = new HTuple(), hv_OutInt2 = new HTuple();
            HTuple hv_Rect = new HTuple(), hv_NumLevels = new HTuple();
            HTuple hv_SHAngleStart = new HTuple(), hv_SHAngleExtent = new HTuple();
            HTuple hv_TimeOut = new HTuple(), hv_SHMinScore = new HTuple();
            HTuple hv_SHNumMatchs = new HTuple(), hv_SHMaxOverLap = new HTuple();
            HTuple hv_SHGreediness = new HTuple(), hv_ModelRow = new HTuple();
            HTuple hv_ModelColumn = new HTuple(), hv_ModelAngle = new HTuple();
            HTuple hv_Exception = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_InspectROI);
            HOperatorSet.GenEmptyObj(out ho_ModelContours);
            HOperatorSet.GenEmptyObj(out ho_ContoursAffinTrans);
            hv_ModelID = new HTuple();
            hv_OutInt = new HTuple();
            hv_HomMatStandard = new HTuple();
            try
            {
                try
                {
                    //读取模板文件
                    hv_ModelID.Dispose(); hv_ModelParam.Dispose(); hv_OutInt2.Dispose();
                    Read_Shape_Model(hv_ModelFiePath, out hv_ModelID, out hv_ModelParam, out hv_OutInt2);
                    hv_Rect.Dispose(); hv_OutInt.Dispose();
                    Read_Tuple1(hv_ParamPath, "Rect", out hv_Rect, out hv_OutInt);
                    ho_InspectROI.Dispose();
                    HOperatorSet.GenRectangle1(out ho_InspectROI, hv_Rect.TupleSelect(0), hv_Rect.TupleSelect(
                        1), hv_Rect.TupleSelect(2), hv_Rect.TupleSelect(3));
                    ho_ModelContours.Dispose();
                    HOperatorSet.GetShapeModelContours(out ho_ModelContours, hv_ModelID, 1);

                    if ((int)(hv_IsSetModel) != 0)
                    {
                        hv_NumLevels.Dispose();
                        hv_NumLevels = 3;
                        hv_SHAngleStart.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_SHAngleStart = (new HTuple(-30)).TupleRad()
                                ;
                        }
                        hv_SHAngleExtent.Dispose();
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_SHAngleExtent = (new HTuple(60)).TupleRad()
                                ;
                        }
                        hv_TimeOut.Dispose();
                        hv_TimeOut = 1000;
                        hv_SHMinScore.Dispose();
                        hv_SHMinScore = 0.4;
                        hv_SHNumMatchs.Dispose();
                        hv_SHNumMatchs = 1;
                        hv_SHMaxOverLap.Dispose();
                        hv_SHMaxOverLap = "";
                        hv_SHGreediness.Dispose();
                        hv_SHGreediness = 0.75;

                        ho_ContoursAffinTrans.Dispose(); hv_ModelRow.Dispose(); hv_ModelColumn.Dispose(); hv_ModelAngle.Dispose(); hv_HomMatStandard.Dispose(); hv_OutInt.Dispose();
                        Find_Shape_Model(ho_Image, ho_InspectROI, out ho_ContoursAffinTrans,
                            hv_ModelID, hv_TimeOut, hv_SHAngleStart, hv_SHAngleExtent, hv_SHMinScore,
                            hv_SHNumMatchs, hv_SHMaxOverLap, hv_SHGreediness, out hv_ModelRow,
                            out hv_ModelColumn, out hv_ModelAngle, out hv_HomMatStandard, out hv_OutInt);
                        HOperatorSet.WriteTuple(hv_HomMatStandard, hv_ParamPath + "\\" + "HomMat");
                    }
                    hv_OutInt.Dispose();
                    hv_OutInt = 0;
                    ho_ContoursAffinTrans.Dispose();

                    hv_ModelParam.Dispose();
                    hv_OutInt2.Dispose();
                    hv_Rect.Dispose();
                    hv_NumLevels.Dispose();
                    hv_SHAngleStart.Dispose();
                    hv_SHAngleExtent.Dispose();
                    hv_TimeOut.Dispose();
                    hv_SHMinScore.Dispose();
                    hv_SHNumMatchs.Dispose();
                    hv_SHMaxOverLap.Dispose();
                    hv_SHGreediness.Dispose();
                    hv_ModelRow.Dispose();
                    hv_ModelColumn.Dispose();
                    hv_ModelAngle.Dispose();
                    hv_Exception.Dispose();

                    return;
                }
                // catch (Exception) 
                catch (HalconException HDevExpDefaultException1)
                {
                    HDevExpDefaultException1.ToHTuple(out hv_Exception);
                    hv_OutInt.Dispose();
                    hv_OutInt = 1;
                    ho_ContoursAffinTrans.Dispose();

                    hv_ModelParam.Dispose();
                    hv_OutInt2.Dispose();
                    hv_Rect.Dispose();
                    hv_NumLevels.Dispose();
                    hv_SHAngleStart.Dispose();
                    hv_SHAngleExtent.Dispose();
                    hv_TimeOut.Dispose();
                    hv_SHMinScore.Dispose();
                    hv_SHNumMatchs.Dispose();
                    hv_SHMaxOverLap.Dispose();
                    hv_SHGreediness.Dispose();
                    hv_ModelRow.Dispose();
                    hv_ModelColumn.Dispose();
                    hv_ModelAngle.Dispose();
                    hv_Exception.Dispose();

                    return;
                }
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_ContoursAffinTrans.Dispose();

                hv_ModelParam.Dispose();
                hv_OutInt2.Dispose();
                hv_Rect.Dispose();
                hv_NumLevels.Dispose();
                hv_SHAngleStart.Dispose();
                hv_SHAngleExtent.Dispose();
                hv_TimeOut.Dispose();
                hv_SHMinScore.Dispose();
                hv_SHNumMatchs.Dispose();
                hv_SHMaxOverLap.Dispose();
                hv_SHGreediness.Dispose();
                hv_ModelRow.Dispose();
                hv_ModelColumn.Dispose();
                hv_ModelAngle.Dispose();
                hv_Exception.Dispose();

                throw HDevExpDefaultException;
            }
        }


        ////未用
        //public void GetRectCenterByModelAndLine(HObject ho_Image, string hv_ParamPath, string hv_ImageFilePath, bool hv_IsDrawInspectRect, bool hv_IsSetModel, bool hv_IsDrawROI, bool isShowUI, int lineNum, bool isLineClose, List<int> indexListLine, out HObject ho_ObjectsConcatOut, out double x, out double y, out double phi)
        //{
        //    x = 0;
        //    y = 0;
        //    phi = 0;
        //    HOperatorSet.GenEmptyObj(out ho_ObjectsConcatOut);
        //    GetRectCenterByModelAndLine(ho_Image, new HTuple(hv_ParamPath), new HTuple(hv_ImageFilePath), new HTuple(hv_IsDrawInspectRect), new HTuple(hv_IsSetModel), new HTuple(hv_IsDrawROI), isShowUI, new HTuple(lineNum), new HTuple(isLineClose), new HTuple(indexListLine.ToArray()), out HTuple hv_LineInterRPos, out HTuple hv_LineInterCPos, out ho_ObjectsConcatOut, out x, out y, out phi);

        //}

        ////未用
        //private void GetRectCenterByModelAndLine(HObject ho_Image, HTuple hv_ParamPath, HTuple hv_ImageFilePath, HTuple hv_IsDrawInspectRect, HTuple hv_IsSetModel, HTuple hv_IsDrawROI, bool isShowUI, HTuple hv_Num, HTuple hv_isClose, HTuple hv_indexListLine, out HTuple hv_LineInterRPos, out HTuple hv_LineInterCPos, out HObject ho_ObjectsConcatOut, out double x, out double y, out double phi)
        //{
        //    x = 0;
        //    y = 0;
        //    phi = 0;
        //    // Local iconic variables 

        //    HObject ho_InspectROI, ho_ModelContours;
        //    HObject ho_ContoursAffinTrans, ho_ObjectsConcat = null, ho_Cross = null;

        //    // Local control variables 

        //    //hv_window = new HTuple();
        //    //hv_IsDrawInspectRect = new HTuple();
        //    //hv_IsSetModel = new HTuple();
        //    //hv_IsDrawROI = new HTuple();
        //    //hv_ImageFilePath = new HTuple();
        //    //hv_ParamPath = new HTuple();
        //    HTuple hv_Width = new HTuple();
        //    HTuple hv_Height = new HTuple();
        //    HTuple hv_OutInt = new HTuple();
        //    HTuple hv_Rect = new HTuple(), hv_ModelName = new HTuple();
        //    HTuple hv_ModelFiePath = new HTuple();

        //    HTuple hv_ModelID = new HTuple(), hv_HomMatStandard = new HTuple();
        //    HTuple hv_TimeOut = new HTuple(), hv_SHAngleStart = new HTuple();
        //    HTuple hv_SHAngleExtent = new HTuple(), hv_SHMinScore = new HTuple();
        //    HTuple hv_SHNumMatchs = new HTuple(), hv_SHMaxOverLap = new HTuple();
        //    HTuple hv_SHGreediness = new HTuple(), hv_ModelRow = new HTuple();
        //    HTuple hv_ModelColumn = new HTuple(), hv_ModelAngle = new HTuple();
        //    HTuple hv_HomMat = new HTuple(), hv_LineList = new HTuple();
        //    HTuple hv_j = new HTuple(), hv_RectName = new HTuple();
        //    HTuple hv_Rect2 = new HTuple(), hv_Row = new HTuple();
        //    HTuple hv_Col = new HTuple(), hv_Phi = new HTuple(), hv_L1 = new HTuple();
        //    HTuple hv_L2 = new HTuple(), hv_DispRect2 = new HTuple();
        //    HTuple hv_DispCross = new HTuple(), hv_Sigma = new HTuple();
        //    HTuple hv_Threshold = new HTuple(), hv_Transition = new HTuple();
        //    HTuple hv_Select = new HTuple(), hv_ClipIndex = new HTuple();
        //    HTuple hv_IsFollowMode = new HTuple(), hv_RowBegin = new HTuple();
        //    HTuple hv_ColBegin = new HTuple(), hv_RowEnd = new HTuple();
        //    HTuple hv_ColEnd = new HTuple(), hv_Result = new HTuple();
        //    HTuple hv_LineList1 = new HTuple(), hv_IsShow = new HTuple();
        //    HTuple hv_MeanR = new HTuple(), hv_MeanC = new HTuple();
        //    HTuple hv_angleAverage = new HTuple();
        //    hv_LineInterRPos = new HTuple();
        //    hv_LineInterCPos = new HTuple();
        //    // Initialize local and output iconic variables 
        //    //HOperatorSet.GenEmptyObj(out ho_Image);
        //    HOperatorSet.GenEmptyObj(out ho_InspectROI);
        //    HOperatorSet.GenEmptyObj(out ho_ModelContours);
        //    HOperatorSet.GenEmptyObj(out ho_ContoursAffinTrans);
        //    HOperatorSet.GenEmptyObj(out ho_ObjectsConcat);
        //    HOperatorSet.GenEmptyObj(out ho_Cross);
        //    HOperatorSet.GenEmptyObj(out ho_ObjectsConcatOut);
        //    try
        //    {
        //        if (HDevWindowStack.IsOpen())
        //        {
        //            //HOperatorSet.CloseWindow(HDevWindowStack.Pop());
        //        }
        //        HOperatorSet.SetWindowAttr("background_color", "black");
        //        //HOperatorSet.OpenWindow(0, 0, 1000, 1000, 0, "visible", "", out hv_window);
        //        //HDevWindowStack.Push(hv_window);
        //        if (HDevWindowStack.IsOpen())
        //        {
        //            HOperatorSet.SetDraw(HDevWindowStack.GetActive(), "margin");
        //        }
        //        if (HDevWindowStack.IsOpen())
        //        {
        //            HOperatorSet.SetLineWidth(HDevWindowStack.GetActive(), 2);
        //        }
        //        if (HDevWindowStack.IsOpen())
        //        {
        //            HOperatorSet.SetColor(HDevWindowStack.GetActive(), "red");
        //        }



        //        //HOperatorSet.ReadImage(out ho_Image, hv_ImageFilePath);
        //        hv_Width.Dispose(); hv_Height.Dispose();
        //        HOperatorSet.GetImageSize(ho_Image, out hv_Width, out hv_Height);
        //        //HOperatorSet.DispImage(ho_Image, hv_window);
        //        //hv_ParamPath.Dispose();
        //        //hv_ParamPath = "Image";

        //        //读取搜索区域
        //        //hv_IsDrawInspectRect.Dispose();
        //        //hv_IsDrawInspectRect = 0;
        //        ho_InspectROI.Dispose(); hv_OutInt.Dispose(); hv_Rect.Dispose();
        //        //GetInspectRect1(out ho_InspectROI, hv_ParamPath, hv_IsDrawInspectRect,
        //        //    out hv_OutInt, out hv_Rect);

        //        hv_ModelName.Dispose();
        //        hv_ModelName = "SH";
        //        hv_ModelFiePath.Dispose();
        //        using (HDevDisposeHelper dh = new HDevDisposeHelper())
        //        {
        //            hv_ModelFiePath = (hv_ParamPath + "\\") + hv_ModelName;
        //        }

        //        //是否设置模板
        //        //hv_IsSetModel.Dispose();
        //        //hv_IsSetModel = 0;

        //        ho_InspectROI.Dispose(); ho_ModelContours.Dispose(); hv_ModelID.Dispose(); hv_OutInt.Dispose(); hv_HomMatStandard.Dispose();
        //        GetShapModel(ho_Image, out ho_InspectROI, out ho_ModelContours, hv_ModelFiePath,
        //            hv_ParamPath, hv_IsSetModel, out hv_ModelID, out hv_OutInt,
        //            out hv_HomMatStandard);


        //        hv_TimeOut.Dispose();
        //        hv_TimeOut = 1000;
        //        hv_SHAngleStart.Dispose();
        //        using (HDevDisposeHelper dh = new HDevDisposeHelper())
        //        {
        //            hv_SHAngleStart = (new HTuple(this.FindModelParam.mAngleStart.Value)).TupleRad()
        //                ;
        //        }
        //        hv_SHAngleExtent.Dispose();
        //        using (HDevDisposeHelper dh = new HDevDisposeHelper())
        //        {
        //            hv_SHAngleExtent = (new HTuple(this.FindModelParam.mAngleExtent.Value)).TupleRad()
        //                ;
        //        }
        //        hv_TimeOut.Dispose();
        //        hv_TimeOut = 1000;
        //        hv_SHMinScore.Dispose();
        //        hv_SHMinScore = 0.4;
        //        hv_SHNumMatchs.Dispose();
        //        hv_SHNumMatchs = 1;
        //        hv_SHMaxOverLap.Dispose();
        //        hv_SHMaxOverLap = "";
        //        hv_SHGreediness.Dispose();
        //        hv_SHGreediness = 0.75;
        //        ho_ContoursAffinTrans.Dispose(); hv_ModelRow.Dispose(); hv_ModelColumn.Dispose(); hv_ModelAngle.Dispose(); hv_HomMat.Dispose(); hv_OutInt.Dispose();
        //        Find_Shape_Model(ho_Image, ho_InspectROI, out ho_ContoursAffinTrans,
        //            hv_ModelID, hv_TimeOut, hv_SHAngleStart, hv_SHAngleExtent, hv_SHMinScore,
        //            hv_SHNumMatchs, hv_SHMaxOverLap, hv_SHGreediness, out hv_ModelRow, out hv_ModelColumn,
        //            out hv_ModelAngle, out hv_HomMat, out hv_OutInt);
        //        if ((int)(new HTuple(hv_OutInt.TupleNotEqual(0))) != 0)
        //        {
        //            if (HDevWindowStack.IsOpen())
        //            {
        //                HOperatorSet.ClearWindow(HDevWindowStack.GetActive());
        //            }

        //            ho_Image.Dispose();
        //            ho_InspectROI.Dispose();
        //            ho_ModelContours.Dispose();
        //            ho_ContoursAffinTrans.Dispose();
        //            ho_ObjectsConcat.Dispose();
        //            ho_Cross.Dispose();
        //            ho_ObjectsConcatOut.Dispose();

        //            //hv_window.Dispose();
        //            hv_ImageFilePath.Dispose();
        //            hv_Width.Dispose();
        //            hv_Height.Dispose();
        //            hv_ParamPath.Dispose();
        //            hv_IsDrawInspectRect.Dispose();
        //            hv_OutInt.Dispose();
        //            hv_Rect.Dispose();
        //            hv_ModelName.Dispose();
        //            hv_ModelFiePath.Dispose();
        //            hv_IsSetModel.Dispose();
        //            hv_ModelID.Dispose();
        //            hv_HomMatStandard.Dispose();
        //            hv_TimeOut.Dispose();
        //            hv_SHAngleStart.Dispose();
        //            hv_SHAngleExtent.Dispose();
        //            hv_SHMinScore.Dispose();
        //            hv_SHNumMatchs.Dispose();
        //            hv_SHMaxOverLap.Dispose();
        //            hv_SHGreediness.Dispose();
        //            hv_ModelRow.Dispose();
        //            hv_ModelColumn.Dispose();
        //            hv_ModelAngle.Dispose();
        //            hv_HomMat.Dispose();
        //            hv_LineList.Dispose();
        //            hv_Num.Dispose();
        //            hv_j.Dispose();
        //            hv_RectName.Dispose();
        //            hv_Rect2.Dispose();
        //            hv_Row.Dispose();
        //            hv_Col.Dispose();
        //            hv_Phi.Dispose();
        //            hv_L1.Dispose();
        //            hv_L2.Dispose();
        //            hv_DispRect2.Dispose();
        //            hv_DispCross.Dispose();
        //            hv_Sigma.Dispose();
        //            hv_Threshold.Dispose();
        //            hv_Transition.Dispose();
        //            hv_Select.Dispose();
        //            hv_ClipIndex.Dispose();
        //            hv_IsFollowMode.Dispose();
        //            hv_RowBegin.Dispose();
        //            hv_ColBegin.Dispose();
        //            hv_RowEnd.Dispose();
        //            hv_ColEnd.Dispose();
        //            hv_Result.Dispose();
        //            hv_LineList1.Dispose();
        //            hv_IsShow.Dispose();
        //            hv_MeanR.Dispose();
        //            hv_MeanC.Dispose();
        //            return;
        //        }
        //        //stop ()


        //        hv_LineList.Dispose();
        //        hv_LineList = new HTuple();


        //        //读取写或绘制矩形，1为绘制，0为读取
        //        //hv_IsDrawROI.Dispose();
        //        //hv_IsDrawROI = 0;


        //        HTuple end_val55 = hv_Num - 1;
        //        HTuple step_val55 = 1;
        //        for (hv_j = 0; hv_j.Continue(end_val55, step_val55); hv_j = hv_j.TupleAdd(step_val55))
        //        {
        //            hv_RectName.Dispose();
        //            using (HDevDisposeHelper dh = new HDevDisposeHelper())
        //            {
        //                hv_RectName = "RectLine" + hv_j;
        //            }
        //            hv_Rect2.Dispose(); hv_OutInt.Dispose();
        //            //GetLineInspectRect2(ho_Image, hv_IsDrawROI, hv_ParamPath, hv_RectName,
        //            //    out hv_Rect2, out hv_OutInt);

        //            hv_Row.Dispose();
        //            using (HDevDisposeHelper dh = new HDevDisposeHelper())
        //            {
        //                hv_Row = hv_Rect2.TupleSelect(
        //                    0);
        //            }
        //            hv_Col.Dispose();
        //            using (HDevDisposeHelper dh = new HDevDisposeHelper())
        //            {
        //                hv_Col = hv_Rect2.TupleSelect(
        //                    1);
        //            }
        //            hv_Phi.Dispose();
        //            using (HDevDisposeHelper dh = new HDevDisposeHelper())
        //            {
        //                hv_Phi = hv_Rect2.TupleSelect(
        //                    2);
        //            }
        //            hv_L1.Dispose();
        //            using (HDevDisposeHelper dh = new HDevDisposeHelper())
        //            {
        //                hv_L1 = hv_Rect2.TupleSelect(
        //                    3);
        //            }
        //            hv_L2.Dispose();
        //            using (HDevDisposeHelper dh = new HDevDisposeHelper())
        //            {
        //                hv_L2 = hv_Rect2.TupleSelect(
        //                    4);
        //            }
        //            if (HDevWindowStack.IsOpen())
        //            {
        //                //dev_set_color ('red')
        //            }
        //            //gen_rectangle2 (Rectangle, Row, Col, Phi, L1, L2)
        //            //disp_obj (Rectangle, window)

        //            //是否显示检测小矩形
        //            hv_DispRect2.Dispose();
        //            hv_DispRect2 = 0;
        //            hv_DispCross.Dispose();
        //            hv_DispCross = 0;
        //            hv_Sigma.Dispose();
        //            hv_Sigma = 1;
        //            hv_Threshold.Dispose();
        //            hv_Threshold = 20;
        //            //方向，positive黑到白，negative白到黑
        //            hv_Transition.Dispose();
        //            hv_Transition = "positive";
        //            hv_Select.Dispose();
        //            hv_Select = "first";
        //            hv_ClipIndex.Dispose();
        //            hv_ClipIndex = 50;


        //            //是否跟随样图匹配结果，1为跟随
        //            hv_IsFollowMode.Dispose();
        //            hv_IsFollowMode = hv_IsSetModel.I == 1 ? 0 : 1;
        //            hv_HomMatStandard.Dispose();
        //            HOperatorSet.ReadTuple(hv_ParamPath + "\\" + "HomMat", out hv_HomMatStandard);
        //            ho_ObjectsConcat.Dispose(); hv_RowBegin.Dispose(); hv_ColBegin.Dispose(); hv_RowEnd.Dispose(); hv_ColEnd.Dispose(); hv_Result.Dispose(); hv_LineList1.Dispose();
        //            FindLineByModel(ho_Image, out ho_ObjectsConcat, hv_ParamPath, hv_IsFollowMode, hv_HomMat,
        //                hv_HomMatStandard, hv_Rect2, hv_Sigma, hv_Threshold, hv_Transition, hv_Select,
        //                hv_ClipIndex, hv_DispRect2, hv_DispCross, out hv_RowBegin,
        //                out hv_ColBegin, out hv_RowEnd, out hv_ColEnd, out hv_Result, out hv_LineList1);
        //            {
        //                HTuple ExpTmpOutVar_0;
        //                HOperatorSet.TupleConcat(hv_LineList1, hv_LineList, out ExpTmpOutVar_0);
        //                hv_LineList.Dispose();
        //                hv_LineList = ExpTmpOutVar_0;
        //            }
        //        }

        //        hv_IsShow.Dispose();
        //        hv_IsShow = 1;
        //        hv_MeanR.Dispose(); hv_MeanC.Dispose();
        //        CalMultiLineCenter(hv_LineList, hv_Num, hv_Phi, hv_indexListLine,
        //   hv_isClose, out hv_LineInterRPos, out hv_LineInterCPos, out hv_MeanR, out hv_MeanC,
        //   out hv_angleAverage);
        //        x = hv_MeanC.Length > 0 ? hv_MeanC.D : 0;
        //        y = hv_MeanR.Length > 0 ? hv_MeanR.D : 0;
        //        phi = hv_angleAverage.Length > 0 ? hv_angleAverage.D : 0;
        //        if ((int)(hv_IsShow) != 0)
        //        {
        //            ho_Cross.Dispose();
        //            HOperatorSet.GenCrossContourXld(out ho_Cross, hv_MeanR, hv_MeanC, 60, hv_Phi + ((new HTuple(45)).TupleRad()
        //                ));
        //            ho_ObjectsConcatOut.Dispose();
        //            HOperatorSet.ConcatObj(ho_Cross, ho_ObjectsConcat, out ho_ObjectsConcatOut
        //                );
        //            //HOperatorSet.DispObj(ho_ObjectsConcatOut, hv_window);

        //        }
        //        //stop ()
        //    }
        //    catch (HalconException HDevExpDefaultException)
        //    {
        //        ho_Image.Dispose();
        //        ho_InspectROI.Dispose();
        //        ho_ModelContours.Dispose();
        //        ho_ContoursAffinTrans.Dispose();
        //        ho_ObjectsConcat.Dispose();
        //        ho_Cross.Dispose();
        //        ho_ObjectsConcatOut.Dispose();

        //        //hv_window.Dispose();
        //        hv_ImageFilePath.Dispose();
        //        hv_Width.Dispose();
        //        hv_Height.Dispose();
        //        hv_ParamPath.Dispose();
        //        hv_IsDrawInspectRect.Dispose();
        //        hv_OutInt.Dispose();
        //        hv_Rect.Dispose();
        //        hv_ModelName.Dispose();
        //        hv_ModelFiePath.Dispose();
        //        hv_IsSetModel.Dispose();
        //        hv_ModelID.Dispose();
        //        hv_HomMatStandard.Dispose();
        //        hv_TimeOut.Dispose();
        //        hv_SHAngleStart.Dispose();
        //        hv_SHAngleExtent.Dispose();
        //        hv_SHMinScore.Dispose();
        //        hv_SHNumMatchs.Dispose();
        //        hv_SHMaxOverLap.Dispose();
        //        hv_SHGreediness.Dispose();
        //        hv_ModelRow.Dispose();
        //        hv_ModelColumn.Dispose();
        //        hv_ModelAngle.Dispose();
        //        hv_HomMat.Dispose();
        //        hv_LineList.Dispose();
        //        hv_Num.Dispose();
        //        hv_IsDrawROI.Dispose();
        //        hv_j.Dispose();
        //        hv_RectName.Dispose();
        //        hv_Rect2.Dispose();
        //        hv_Row.Dispose();
        //        hv_Col.Dispose();
        //        hv_Phi.Dispose();
        //        hv_L1.Dispose();
        //        hv_L2.Dispose();
        //        hv_DispRect2.Dispose();
        //        hv_DispCross.Dispose();
        //        hv_Sigma.Dispose();
        //        hv_Threshold.Dispose();
        //        hv_Transition.Dispose();
        //        hv_Select.Dispose();
        //        hv_ClipIndex.Dispose();
        //        hv_IsFollowMode.Dispose();
        //        hv_RowBegin.Dispose();
        //        hv_ColBegin.Dispose();
        //        hv_RowEnd.Dispose();
        //        hv_ColEnd.Dispose();
        //        hv_Result.Dispose();
        //        hv_LineList1.Dispose();
        //        hv_IsShow.Dispose();
        //        hv_MeanR.Dispose();
        //        hv_MeanC.Dispose();
        //        hv_angleAverage.Dispose();
        //        hv_LineInterRPos.Dispose();
        //        hv_LineInterCPos.Dispose();
        //        throw HDevExpDefaultException;
        //    }
        //    ho_Image.Dispose();
        //    ho_InspectROI.Dispose();
        //    ho_ModelContours.Dispose();
        //    ho_ContoursAffinTrans.Dispose();
        //    ho_ObjectsConcat.Dispose();
        //    ho_Cross.Dispose();
        //    ho_ObjectsConcatOut.Dispose();

        //    //hv_window.Dispose();
        //    hv_ImageFilePath.Dispose();
        //    hv_Width.Dispose();
        //    hv_Height.Dispose();
        //    hv_ParamPath.Dispose();
        //    hv_IsDrawInspectRect.Dispose();
        //    hv_OutInt.Dispose();
        //    hv_Rect.Dispose();
        //    hv_ModelName.Dispose();
        //    hv_ModelFiePath.Dispose();
        //    hv_IsSetModel.Dispose();
        //    hv_ModelID.Dispose();
        //    hv_HomMatStandard.Dispose();
        //    hv_TimeOut.Dispose();
        //    hv_SHAngleStart.Dispose();
        //    hv_SHAngleExtent.Dispose();
        //    hv_SHMinScore.Dispose();
        //    hv_SHNumMatchs.Dispose();
        //    hv_SHMaxOverLap.Dispose();
        //    hv_SHGreediness.Dispose();
        //    hv_ModelRow.Dispose();
        //    hv_ModelColumn.Dispose();
        //    hv_ModelAngle.Dispose();
        //    hv_HomMat.Dispose();
        //    hv_LineList.Dispose();
        //    hv_Num.Dispose();
        //    hv_IsDrawROI.Dispose();
        //    hv_j.Dispose();
        //    hv_RectName.Dispose();
        //    hv_Rect2.Dispose();
        //    hv_Row.Dispose();
        //    hv_Col.Dispose();
        //    hv_Phi.Dispose();
        //    hv_L1.Dispose();
        //    hv_L2.Dispose();
        //    hv_DispRect2.Dispose();
        //    hv_DispCross.Dispose();
        //    hv_Sigma.Dispose();
        //    hv_Threshold.Dispose();
        //    hv_Transition.Dispose();
        //    hv_Select.Dispose();
        //    hv_ClipIndex.Dispose();
        //    hv_IsFollowMode.Dispose();
        //    hv_RowBegin.Dispose();
        //    hv_ColBegin.Dispose();
        //    hv_RowEnd.Dispose();
        //    hv_ColEnd.Dispose();
        //    hv_Result.Dispose();
        //    hv_LineList1.Dispose();
        //    hv_IsShow.Dispose();
        //    hv_MeanR.Dispose();
        //    hv_MeanC.Dispose();
        //    hv_angleAverage.Dispose();
        //    hv_LineInterRPos.Dispose();
        //    hv_LineInterCPos.Dispose();
        //}

        public void Draw_Circle(HTuple hv_FilePath, HTuple hv_FileName, HTuple hv_window,
            out HTuple hv_OutInt)
        {
            // Local iconic variables 

            HObject ho_Circle = null;

            // Local control variables 

            HTuple hv_Tuple = new HTuple(), hv_Row = new HTuple();
            HTuple hv_Column = new HTuple(), hv_Radius = new HTuple();
            HTuple hv_Tuple4 = new HTuple(), hv_Exception2 = new HTuple();
            HTuple hv_Exception1 = new HTuple(), hv_Row1 = new HTuple();
            HTuple hv_Column1 = new HTuple(), hv_Radius1 = new HTuple();
            HTuple hv_Exception = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_Circle);
            hv_OutInt = new HTuple();
            try
            {

                try
                {
                    try
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_Tuple.Dispose();
                            HOperatorSet.ReadTuple(((hv_FilePath + "/") + hv_FileName) + ".tup", out hv_Tuple);
                        }
                        HOperatorSet.SetColor(hv_window, "blue");
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            ho_Circle.Dispose();
                            HOperatorSet.GenCircle(out ho_Circle, hv_Tuple.TupleSelect(0), hv_Tuple.TupleSelect(
                                1), hv_Tuple.TupleSelect(2));
                        }
                        HOperatorSet.DispObj(ho_Circle, hv_window);
                        HOperatorSet.SetColor(hv_window, "red");
                        try
                        {
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_Row.Dispose(); hv_Column.Dispose(); hv_Radius.Dispose();
                                HOperatorSet.DrawCircleMod(hv_window, hv_Tuple.TupleSelect(0), hv_Tuple.TupleSelect(
                                    1), hv_Tuple.TupleSelect(2), out hv_Row, out hv_Column, out hv_Radius);
                            }
                            ho_Circle.Dispose();
                            HOperatorSet.GenCircle(out ho_Circle, hv_Row, hv_Column, hv_Radius);
                            HOperatorSet.SetColor(hv_window, "green");
                            HOperatorSet.DispObj(ho_Circle, hv_window);
                            //set_color (window, 'white')
                            //disp_obj (Rectangle, window)
                            hv_Tuple4.Dispose();
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_Tuple4 = new HTuple();
                                hv_Tuple4 = hv_Tuple4.TupleConcat(hv_Row, hv_Column, hv_Radius);
                            }
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                HOperatorSet.WriteTuple(hv_Tuple4, ((hv_FilePath + "/") + hv_FileName) + ".tup");
                            }
                            hv_OutInt.Dispose();
                            hv_OutInt = 0;
                            ho_Circle.Dispose();

                            hv_Tuple.Dispose();
                            hv_Row.Dispose();
                            hv_Column.Dispose();
                            hv_Radius.Dispose();
                            hv_Tuple4.Dispose();
                            hv_Exception2.Dispose();
                            hv_Exception1.Dispose();
                            hv_Row1.Dispose();
                            hv_Column1.Dispose();
                            hv_Radius1.Dispose();
                            hv_Exception.Dispose();

                            return;
                        }
                        // catch (Exception2) 
                        catch (HalconException HDevExpDefaultException3)
                        {
                            HDevExpDefaultException3.ToHTuple(out hv_Exception2);
                            hv_OutInt.Dispose();
                            hv_OutInt = 1;
                            ho_Circle.Dispose();

                            hv_Tuple.Dispose();
                            hv_Row.Dispose();
                            hv_Column.Dispose();
                            hv_Radius.Dispose();
                            hv_Tuple4.Dispose();
                            hv_Exception2.Dispose();
                            hv_Exception1.Dispose();
                            hv_Row1.Dispose();
                            hv_Column1.Dispose();
                            hv_Radius1.Dispose();
                            hv_Exception.Dispose();

                            return;
                        }
                    }
                    // catch (Exception1) 
                    catch (HalconException HDevExpDefaultException2)
                    {
                        HDevExpDefaultException2.ToHTuple(out hv_Exception1);
                        HOperatorSet.SetColor(hv_window, "red");
                        try
                        {
                            hv_Row1.Dispose(); hv_Column1.Dispose(); hv_Radius1.Dispose();
                            HOperatorSet.DrawCircle(hv_window, out hv_Row1, out hv_Column1, out hv_Radius1);
                            ho_Circle.Dispose();
                            HOperatorSet.GenCircle(out ho_Circle, hv_Row1, hv_Column1, hv_Radius1);
                            HOperatorSet.SetColor(hv_window, "blue");
                            hv_Tuple4.Dispose();
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                hv_Tuple4 = new HTuple();
                                hv_Tuple4 = hv_Tuple4.TupleConcat(hv_Row1, hv_Column1, hv_Radius1);
                            }
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                HOperatorSet.WriteTuple(hv_Tuple4, ((hv_FilePath + "/") + hv_FileName) + ".tup");
                            }
                            hv_OutInt.Dispose();
                            hv_OutInt = 0;
                            ho_Circle.Dispose();

                            hv_Tuple.Dispose();
                            hv_Row.Dispose();
                            hv_Column.Dispose();
                            hv_Radius.Dispose();
                            hv_Tuple4.Dispose();
                            hv_Exception2.Dispose();
                            hv_Exception1.Dispose();
                            hv_Row1.Dispose();
                            hv_Column1.Dispose();
                            hv_Radius1.Dispose();
                            hv_Exception.Dispose();

                            return;
                        }
                        // catch (Exception2) 
                        catch (HalconException HDevExpDefaultException3)
                        {
                            HDevExpDefaultException3.ToHTuple(out hv_Exception2);
                            hv_OutInt.Dispose();
                            hv_OutInt = 1;
                            ho_Circle.Dispose();

                            hv_Tuple.Dispose();
                            hv_Row.Dispose();
                            hv_Column.Dispose();
                            hv_Radius.Dispose();
                            hv_Tuple4.Dispose();
                            hv_Exception2.Dispose();
                            hv_Exception1.Dispose();
                            hv_Row1.Dispose();
                            hv_Column1.Dispose();
                            hv_Radius1.Dispose();
                            hv_Exception.Dispose();

                            return;
                        }

                    }

                }
                // catch (Exception) 
                catch (HalconException HDevExpDefaultException1)
                {
                    HDevExpDefaultException1.ToHTuple(out hv_Exception);
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        disp_message(hv_window, (((hv_FilePath + "/") + hv_FileName) + ".tup") + "失敗",
                            "image", 100, 0, "red", "true");
                    }
                    hv_OutInt.Dispose();
                    hv_OutInt = 1;
                    ho_Circle.Dispose();

                    hv_Tuple.Dispose();
                    hv_Row.Dispose();
                    hv_Column.Dispose();
                    hv_Radius.Dispose();
                    hv_Tuple4.Dispose();
                    hv_Exception2.Dispose();
                    hv_Exception1.Dispose();
                    hv_Row1.Dispose();
                    hv_Column1.Dispose();
                    hv_Radius1.Dispose();
                    hv_Exception.Dispose();

                    return;
                }


            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_Circle.Dispose();

                hv_Tuple.Dispose();
                hv_Row.Dispose();
                hv_Column.Dispose();
                hv_Radius.Dispose();
                hv_Tuple4.Dispose();
                hv_Exception2.Dispose();
                hv_Exception1.Dispose();
                hv_Row1.Dispose();
                hv_Column1.Dispose();
                hv_Radius1.Dispose();
                hv_Exception.Dispose();

                throw HDevExpDefaultException;
            }
        }


        public void FindCircleByModel(HObject ho_Image, out HObject ho_InspectRects, HTuple hv_ParamPath, HTuple hv_IsFollowMode,
            HTuple hv_HomMat, HTuple hv_HomMatStandard, HTuple hv_RowCenter, HTuple hv_ColCenter,
            HTuple hv_Radius, HTuple hv_ProStartAngle, HTuple hv_ProEndAngle, HTuple hv_ClipIndex,
            HTuple hv_Sigma, HTuple hv_Threshold, HTuple hv_Transition, HTuple hv_Select,
            HTuple hv_ClipL1, HTuple hv_ClipL2, HTuple hv_Width, HTuple hv_Height, HTuple hv_window,
            HTuple hv_Derection, HTuple hv_Debug, out HTuple hv_RowResult, out HTuple hv_ColResult,
            out HTuple hv_RowCircle, out HTuple hv_ColumnCircle, out HTuple hv_RadiusCircle,
            out HTuple hv_OutInt)
        {




            // Local iconic variables 

            HObject ho_Circle1 = null, ho_ContCircle = null;

            // Local control variables 

            HTuple hv_HomMat2DInvert = new HTuple(), hv_Qx = new HTuple();
            HTuple hv_Qy = new HTuple(), hv_Qx1 = new HTuple(), hv_Qy1 = new HTuple();
            HTuple hv_SSx = new HTuple(), hv_SSy = new HTuple(), hv_SPhi1 = new HTuple();
            HTuple hv_STheta = new HTuple(), hv_STx = new HTuple();
            HTuple hv_STy = new HTuple(), hv_Sx = new HTuple(), hv_Sy = new HTuple();
            HTuple hv_Phi1 = new HTuple(), hv_Theta = new HTuple();
            HTuple hv_Tx = new HTuple(), hv_Ty = new HTuple(), hv_RowOut = new HTuple();
            HTuple hv_ColOut = new HTuple(), hv_Exception = new HTuple();
            HTuple hv_HomMatStandard_COPY_INP_TMP = new HTuple(hv_HomMatStandard);

            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_InspectRects);
            HOperatorSet.GenEmptyObj(out ho_Circle1);
            HOperatorSet.GenEmptyObj(out ho_ContCircle);
            hv_RowResult = new HTuple();
            hv_ColResult = new HTuple();
            hv_RowCircle = new HTuple();
            hv_ColumnCircle = new HTuple();
            hv_RadiusCircle = new HTuple();
            hv_OutInt = new HTuple();
            try
            {
                try
                {
                    hv_RowOut = hv_RowCenter;
                    hv_ColOut = hv_ColCenter;
                    if ((int)(new HTuple(hv_IsFollowMode.TupleEqual(1))) != 0)
                    {
                        hv_HomMatStandard_COPY_INP_TMP.Dispose();
                        HOperatorSet.ReadTuple(hv_ParamPath + "\\" + "HomMat", out hv_HomMatStandard_COPY_INP_TMP);
                        hv_HomMat2DInvert.Dispose();
                        HOperatorSet.HomMat2dInvert(hv_HomMatStandard_COPY_INP_TMP, out hv_HomMat2DInvert);
                        hv_Qx.Dispose(); hv_Qy.Dispose();
                        HOperatorSet.AffineTransPoint2d(hv_HomMat2DInvert, hv_RowCenter, hv_ColCenter,
                            out hv_Qx, out hv_Qy);
                        //gen_rectangle2 (Rectangle, Qx, Qy, Rect2[2], Rect2[3], Rect2[4])
                        //disp_obj (Rectangle, window)
                        hv_Qx1.Dispose(); hv_Qy1.Dispose();
                        HOperatorSet.AffineTransPoint2d(hv_HomMat, hv_Qx, hv_Qy, out hv_Qx1, out hv_Qy1);
                        hv_SSx.Dispose(); hv_SSy.Dispose(); hv_SPhi1.Dispose(); hv_STheta.Dispose(); hv_STx.Dispose(); hv_STy.Dispose();
                        HOperatorSet.HomMat2dToAffinePar(hv_HomMatStandard_COPY_INP_TMP, out hv_SSx,
                            out hv_SSy, out hv_SPhi1, out hv_STheta, out hv_STx, out hv_STy);
                        hv_Sx.Dispose(); hv_Sy.Dispose(); hv_Phi1.Dispose(); hv_Theta.Dispose(); hv_Tx.Dispose(); hv_Ty.Dispose();
                        HOperatorSet.HomMat2dToAffinePar(hv_HomMat, out hv_Sx, out hv_Sy, out hv_Phi1,
                            out hv_Theta, out hv_Tx, out hv_Ty);
                        //RowOut := RowOut+(Tx-STx)
                        //ColOut := ColOut+(Ty-STy)
                        hv_RowOut.Dispose();
                        hv_RowOut = new HTuple(hv_Qx1);
                        hv_ColOut.Dispose();
                        hv_ColOut = new HTuple(hv_Qy1);
                    }


                    ho_Circle1.Dispose();
                    HOperatorSet.GenCircle(out ho_Circle1, hv_RowOut, hv_ColOut, hv_Radius);
                    HOperatorSet.DispObj(ho_Circle1, hv_window);
                    ho_ContCircle.Dispose(); ho_InspectRects.Dispose(); hv_RowResult.Dispose(); hv_ColResult.Dispose(); hv_RowCircle.Dispose(); hv_ColumnCircle.Dispose(); hv_RadiusCircle.Dispose(); hv_OutInt.Dispose();
                    FitCircle(ho_Image, out ho_ContCircle, out ho_InspectRects, hv_RowOut, hv_ColOut,
                        hv_Radius, hv_ProStartAngle, hv_ProEndAngle, hv_ClipIndex, hv_Sigma,
                        hv_Threshold, hv_Transition, hv_Select, hv_ClipL1, hv_ClipL2, hv_Width,
                        hv_Height, hv_window, hv_Derection, hv_Debug, out hv_RowResult, out hv_ColResult,
                        out hv_RowCircle, out hv_ColumnCircle, out hv_RadiusCircle, out hv_OutInt);
                    if ((int)(new HTuple(hv_OutInt.TupleEqual(0))) != 0)
                    {

                    }
                    else
                    {
                        disp_message(hv_window, "找圆错误！", "window", 0, 0, "red", "true");
                        hv_OutInt.Dispose();
                        hv_OutInt = 1;
                        ho_Circle1.Dispose();
                        ho_ContCircle.Dispose();

                        hv_HomMatStandard_COPY_INP_TMP.Dispose();
                        hv_HomMat2DInvert.Dispose();
                        hv_Qx.Dispose();
                        hv_Qy.Dispose();
                        hv_Qx1.Dispose();
                        hv_Qy1.Dispose();
                        hv_SSx.Dispose();
                        hv_SSy.Dispose();
                        hv_SPhi1.Dispose();
                        hv_STheta.Dispose();
                        hv_STx.Dispose();
                        hv_STy.Dispose();
                        hv_Sx.Dispose();
                        hv_Sy.Dispose();
                        hv_Phi1.Dispose();
                        hv_Theta.Dispose();
                        hv_Tx.Dispose();
                        hv_Ty.Dispose();
                        hv_RowOut.Dispose();
                        hv_ColOut.Dispose();
                        hv_Exception.Dispose();

                        return;
                    }
                    hv_OutInt.Dispose();
                    hv_OutInt = 0;
                    ho_Circle1.Dispose();
                    ho_ContCircle.Dispose();

                    hv_HomMatStandard_COPY_INP_TMP.Dispose();
                    hv_HomMat2DInvert.Dispose();
                    hv_Qx.Dispose();
                    hv_Qy.Dispose();
                    hv_Qx1.Dispose();
                    hv_Qy1.Dispose();
                    hv_SSx.Dispose();
                    hv_SSy.Dispose();
                    hv_SPhi1.Dispose();
                    hv_STheta.Dispose();
                    hv_STx.Dispose();
                    hv_STy.Dispose();
                    hv_Sx.Dispose();
                    hv_Sy.Dispose();
                    hv_Phi1.Dispose();
                    hv_Theta.Dispose();
                    hv_Tx.Dispose();
                    hv_Ty.Dispose();
                    hv_RowOut.Dispose();
                    hv_ColOut.Dispose();
                    hv_Exception.Dispose();

                    return;
                }
                // catch (Exception) 
                catch (HalconException HDevExpDefaultException1)
                {
                    HDevExpDefaultException1.ToHTuple(out hv_Exception);
                    hv_OutInt.Dispose();
                    hv_OutInt = 1;
                    ho_Circle1.Dispose();
                    ho_ContCircle.Dispose();

                    hv_HomMatStandard_COPY_INP_TMP.Dispose();
                    hv_HomMat2DInvert.Dispose();
                    hv_Qx.Dispose();
                    hv_Qy.Dispose();
                    hv_Qx1.Dispose();
                    hv_Qy1.Dispose();
                    hv_SSx.Dispose();
                    hv_SSy.Dispose();
                    hv_SPhi1.Dispose();
                    hv_STheta.Dispose();
                    hv_STx.Dispose();
                    hv_STy.Dispose();
                    hv_Sx.Dispose();
                    hv_Sy.Dispose();
                    hv_Phi1.Dispose();
                    hv_Theta.Dispose();
                    hv_Tx.Dispose();
                    hv_Ty.Dispose();
                    hv_RowOut.Dispose();
                    hv_ColOut.Dispose();
                    hv_Exception.Dispose();

                    return;
                }

            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_Circle1.Dispose();
                ho_ContCircle.Dispose();

                hv_HomMatStandard_COPY_INP_TMP.Dispose();
                hv_HomMat2DInvert.Dispose();
                hv_Qx.Dispose();
                hv_Qy.Dispose();
                hv_Qx1.Dispose();
                hv_Qy1.Dispose();
                hv_SSx.Dispose();
                hv_SSy.Dispose();
                hv_SPhi1.Dispose();
                hv_STheta.Dispose();
                hv_STx.Dispose();
                hv_STy.Dispose();
                hv_Sx.Dispose();
                hv_Sy.Dispose();
                hv_Phi1.Dispose();
                hv_Theta.Dispose();
                hv_Tx.Dispose();
                hv_Ty.Dispose();
                hv_RowOut.Dispose();
                hv_ColOut.Dispose();
                hv_Exception.Dispose();

                throw HDevExpDefaultException;
            }
        }

        public void FitCircle(HObject ho_Image, out HObject ho_ContCircle, out HObject ho_Rectangles,
            HTuple hv_RowCenter, HTuple hv_ColCenter, HTuple hv_Radius, HTuple hv_ProStartAngle,
            HTuple hv_ProEndAngle, HTuple hv_ClipIndex, HTuple hv_Sigma, HTuple hv_Threshold,
            HTuple hv_Transition, HTuple hv_Select, HTuple hv_ClipL1, HTuple hv_ClipL2,
            HTuple hv_Width, HTuple hv_Height, HTuple hv_window, HTuple hv_Direction, HTuple hv_Debug,
            out HTuple hv_RowResult, out HTuple hv_ColResult, out HTuple hv_RowCircle, out HTuple hv_ColumnCircle,
            out HTuple hv_RadiusCircle, out HTuple hv_OutInt)
        {




            // Stack for temporary objects 
            HObject[] OTemp = new HObject[20];

            // Local iconic variables 

            HObject ho_Rectangle = null, ho_Contours = null;

            // Local control variables 

            HTuple hv_AngleStep = new HTuple(), hv_index = new HTuple();
            HTuple hv_StepSin = new HTuple(), hv_Stepcos = new HTuple();
            HTuple hv_RowStep = new HTuple(), hv_ColStep = new HTuple();
            HTuple hv_MeasureHandle = new HTuple(), hv_RowEdge = new HTuple();
            HTuple hv_ColumnEdge = new HTuple(), hv_Amplitude = new HTuple();
            HTuple hv_Distance = new HTuple(), hv_Length = new HTuple();
            HTuple hv_StartPhi = new HTuple(), hv_EndPhi = new HTuple();
            HTuple hv_PointOrder = new HTuple(), hv_Exception = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_ContCircle);
            HOperatorSet.GenEmptyObj(out ho_Rectangles);
            HOperatorSet.GenEmptyObj(out ho_Rectangle);
            HOperatorSet.GenEmptyObj(out ho_Contours);
            hv_RowResult = new HTuple();
            hv_ColResult = new HTuple();
            hv_RowCircle = new HTuple();
            hv_ColumnCircle = new HTuple();
            hv_RadiusCircle = new HTuple();
            hv_OutInt = new HTuple();
            try
            {
                //ClipIndex := 60
                //ProStartAngle := rad(0)
                //ProEndAngle := rad(360)
                //Sigma := 1
                //Threshold := 30
                //Transition := 'all'
                //Transition := 'positive'
                //Select := 'first'
                //Select := 'all'
                //存取圆上所有的点
                hv_RowResult.Dispose();
                hv_RowResult = new HTuple();
                hv_ColResult.Dispose();
                hv_ColResult = new HTuple();

                //RowCenter := Row
                //ColCenter := Column
                //Radius := ClipCirleR
                ho_Rectangles.Dispose();
                HOperatorSet.GenEmptyObj(out ho_Rectangles);

                hv_AngleStep.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_AngleStep = (hv_ProEndAngle - hv_ProStartAngle) / hv_ClipIndex;
                }
                //提取轮廓上的所有点
                HTuple end_val20 = hv_ClipIndex;
                HTuple step_val20 = 1;
                for (hv_index = 0; hv_index.Continue(end_val20, step_val20); hv_index = hv_index.TupleAdd(step_val20))
                {
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_StepSin.Dispose();
                        HOperatorSet.TupleSin((hv_AngleStep * hv_index) + hv_ProStartAngle, out hv_StepSin);
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_Stepcos.Dispose();
                        HOperatorSet.TupleCos((hv_AngleStep * hv_index) + hv_ProStartAngle, out hv_Stepcos);
                    }
                    hv_RowStep.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_RowStep = hv_RowCenter - (hv_Radius * hv_StepSin);
                    }
                    hv_ColStep.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_ColStep = hv_ColCenter + (hv_Radius * hv_Stepcos);
                    }
                    if ((int)(new HTuple(hv_Debug.TupleEqual(1))) != 0)
                    {
                        if ((int)(new HTuple(hv_Direction.TupleEqual(0))) != 0)
                        {
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                ho_Rectangle.Dispose();
                                HOperatorSet.GenRectangle2(out ho_Rectangle, hv_RowStep, hv_ColStep,
                                    (hv_AngleStep * hv_index) + hv_ProStartAngle, hv_ClipL1, hv_ClipL2);
                            }
                            HOperatorSet.DispObj(ho_Rectangle, hv_window);
                            {
                                HObject ExpTmpOutVar_0;
                                HOperatorSet.ConcatObj(ho_Rectangle, ho_Rectangles, out ExpTmpOutVar_0
                                    );
                                ho_Rectangles.Dispose();
                                ho_Rectangles = ExpTmpOutVar_0;
                            }
                        }
                        else if ((int)(new HTuple(hv_Direction.TupleEqual(1))) != 0)
                        {
                            using (HDevDisposeHelper dh = new HDevDisposeHelper())
                            {
                                ho_Rectangle.Dispose();
                                HOperatorSet.GenRectangle2(out ho_Rectangle, hv_RowStep, hv_ColStep,
                                    ((hv_AngleStep * hv_index) + hv_ProStartAngle) - 3.14, hv_ClipL1, hv_ClipL2);
                            }
                            HOperatorSet.DispObj(ho_Rectangle, hv_window);
                            {
                                HObject ExpTmpOutVar_0;
                                HOperatorSet.ConcatObj(ho_Rectangle, ho_Rectangles, out ExpTmpOutVar_0
                                    );
                                ho_Rectangles.Dispose();
                                ho_Rectangles = ExpTmpOutVar_0;
                            }
                        }

                    }
                    if ((int)(new HTuple(hv_Direction.TupleEqual(0))) != 0)
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_MeasureHandle.Dispose();
                            HOperatorSet.GenMeasureRectangle2(hv_RowStep, hv_ColStep, (hv_AngleStep * hv_index) + hv_ProStartAngle,
                                hv_ClipL1, hv_ClipL2, hv_Width, hv_Height, "nearest_neighbor", out hv_MeasureHandle);
                        }
                        hv_RowEdge.Dispose(); hv_ColumnEdge.Dispose(); hv_Amplitude.Dispose(); hv_Distance.Dispose();
                        HOperatorSet.MeasurePos(ho_Image, hv_MeasureHandle, hv_Sigma, hv_Threshold,
                            hv_Transition, hv_Select, out hv_RowEdge, out hv_ColumnEdge, out hv_Amplitude,
                            out hv_Distance);
                    }
                    else if ((int)(new HTuple(hv_Direction.TupleEqual(1))) != 0)
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            hv_MeasureHandle.Dispose();
                            HOperatorSet.GenMeasureRectangle2(hv_RowStep, hv_ColStep, ((hv_AngleStep * hv_index) + hv_ProStartAngle) - 3.14,
                                hv_ClipL1, hv_ClipL2, hv_Width, hv_Height, "nearest_neighbor", out hv_MeasureHandle);
                        }
                        hv_RowEdge.Dispose(); hv_ColumnEdge.Dispose(); hv_Amplitude.Dispose(); hv_Distance.Dispose();
                        HOperatorSet.MeasurePos(ho_Image, hv_MeasureHandle, hv_Sigma, hv_Threshold,
                            hv_Transition, hv_Select, out hv_RowEdge, out hv_ColumnEdge, out hv_Amplitude,
                            out hv_Distance);
                    }
                    hv_Length.Dispose();
                    HOperatorSet.TupleLength(hv_RowEdge, out hv_Length);
                    if ((int)(new HTuple(hv_Length.TupleGreaterEqual(1))) != 0)
                    {
                        if ((int)(new HTuple(hv_Debug.TupleEqual(1))) != 0)
                        {
                            HOperatorSet.DispCross(hv_window, hv_RowEdge, hv_ColumnEdge, 50, 0);
                        }
                        {
                            HTuple ExpTmpOutVar_0;
                            HOperatorSet.TupleConcat(hv_RowResult, hv_RowEdge, out ExpTmpOutVar_0);
                            hv_RowResult.Dispose();
                            hv_RowResult = ExpTmpOutVar_0;
                        }
                        {
                            HTuple ExpTmpOutVar_0;
                            HOperatorSet.TupleConcat(hv_ColResult, hv_ColumnEdge, out ExpTmpOutVar_0);
                            hv_ColResult.Dispose();
                            hv_ColResult = ExpTmpOutVar_0;
                        }
                    }
                    HOperatorSet.CloseMeasure(hv_MeasureHandle);
                }
                try
                {
                    ho_Contours.Dispose();
                    HOperatorSet.GenContourPolygonXld(out ho_Contours, hv_RowResult, hv_ColResult);
                    //gen_contour_nurbs_xld (counters, RowResult, ColResult, 'auto', 'auto', 3, 1, 5)
                    hv_RowCircle.Dispose(); hv_ColumnCircle.Dispose(); hv_RadiusCircle.Dispose(); hv_StartPhi.Dispose(); hv_EndPhi.Dispose(); hv_PointOrder.Dispose();
                    HOperatorSet.FitCircleContourXld(ho_Contours, "geotukey", -1, 0, 0, 3, 2,
                        out hv_RowCircle, out hv_ColumnCircle, out hv_RadiusCircle, out hv_StartPhi,
                        out hv_EndPhi, out hv_PointOrder);
                }
                // catch (Exception) 
                catch (HalconException HDevExpDefaultException1)
                {
                    HDevExpDefaultException1.ToHTuple(out hv_Exception);
                    hv_OutInt.Dispose();
                    hv_OutInt = 1;
                    ho_Rectangle.Dispose();
                    ho_Contours.Dispose();

                    hv_AngleStep.Dispose();
                    hv_index.Dispose();
                    hv_StepSin.Dispose();
                    hv_Stepcos.Dispose();
                    hv_RowStep.Dispose();
                    hv_ColStep.Dispose();
                    hv_MeasureHandle.Dispose();
                    hv_RowEdge.Dispose();
                    hv_ColumnEdge.Dispose();
                    hv_Amplitude.Dispose();
                    hv_Distance.Dispose();
                    hv_Length.Dispose();
                    hv_StartPhi.Dispose();
                    hv_EndPhi.Dispose();
                    hv_PointOrder.Dispose();
                    hv_Exception.Dispose();

                    return;
                }
                ho_ContCircle.Dispose();
                HOperatorSet.GenCircle(out ho_ContCircle, hv_RowCircle, hv_ColumnCircle, hv_RadiusCircle);
                HOperatorSet.DispObj(ho_ContCircle, hv_window);
                HOperatorSet.DispCross(hv_window, hv_RowCircle, hv_ColumnCircle, 30, 0);
                hv_OutInt.Dispose();
                hv_OutInt = 0;
                ho_Rectangle.Dispose();
                ho_Contours.Dispose();

                hv_AngleStep.Dispose();
                hv_index.Dispose();
                hv_StepSin.Dispose();
                hv_Stepcos.Dispose();
                hv_RowStep.Dispose();
                hv_ColStep.Dispose();
                hv_MeasureHandle.Dispose();
                hv_RowEdge.Dispose();
                hv_ColumnEdge.Dispose();
                hv_Amplitude.Dispose();
                hv_Distance.Dispose();
                hv_Length.Dispose();
                hv_StartPhi.Dispose();
                hv_EndPhi.Dispose();
                hv_PointOrder.Dispose();
                hv_Exception.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_Rectangle.Dispose();
                ho_Contours.Dispose();

                hv_AngleStep.Dispose();
                hv_index.Dispose();
                hv_StepSin.Dispose();
                hv_Stepcos.Dispose();
                hv_RowStep.Dispose();
                hv_ColStep.Dispose();
                hv_MeasureHandle.Dispose();
                hv_RowEdge.Dispose();
                hv_ColumnEdge.Dispose();
                hv_Amplitude.Dispose();
                hv_Distance.Dispose();
                hv_Length.Dispose();
                hv_StartPhi.Dispose();
                hv_EndPhi.Dispose();
                hv_PointOrder.Dispose();
                hv_Exception.Dispose();

                throw HDevExpDefaultException;
            }
        }

        public void GetInspectCircle(HObject ho_Image, out HObject ho_Circle, HTuple hv_window,
            HTuple hv_IsDrawROI, HTuple hv_ParamPath, HTuple hv_CircleName, out HTuple hv_RowCenter,
            out HTuple hv_ColCenter, out HTuple hv_Radius)
        {




            // Local iconic variables 

            // Local control variables 

            HTuple hv_OutInt1 = new HTuple(), hv_Tuple = new HTuple();
            HTuple hv_OutInt2 = new HTuple(), hv_OutInt = new HTuple();
            HTuple hv_Exception = new HTuple();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_Circle);
            hv_RowCenter = new HTuple();
            hv_ColCenter = new HTuple();
            hv_Radius = new HTuple();
            try
            {
                try
                {
                    if ((int)(new HTuple(hv_IsDrawROI.TupleEqual(1))) != 0)
                    {
                        HOperatorSet.DispObj(ho_Image, hv_window);
                        disp_message(hv_window, "请绘制圆，左键画，右键结束", "window", 12, 12,
                            "red", "true");
                        hv_OutInt1.Dispose();
                        Draw_Circle(hv_ParamPath, hv_CircleName, hv_window, out hv_OutInt1);

                        hv_Tuple.Dispose(); hv_OutInt2.Dispose();
                        Read_Circle(hv_ParamPath, hv_CircleName, out hv_Tuple, out hv_OutInt2);
                    }
                    else if ((int)(new HTuple(hv_IsDrawROI.TupleEqual(0))) != 0)
                    {
                        hv_Tuple.Dispose(); hv_OutInt2.Dispose();
                        Read_Circle(hv_ParamPath, hv_CircleName, out hv_Tuple, out hv_OutInt2);
                        if ((int)(new HTuple(hv_OutInt2.TupleNotEqual(0))) != 0)
                        {
                            if (HDevWindowStack.IsOpen())
                            {
                                HOperatorSet.ClearWindow(HDevWindowStack.GetActive());
                            }
                            HOperatorSet.DispObj(ho_Image, hv_window);
                            disp_message(hv_window, "读取ROI失败！", "window", 12, 12, "red", "true");

                            hv_OutInt1.Dispose();
                            hv_Tuple.Dispose();
                            hv_OutInt2.Dispose();
                            hv_OutInt.Dispose();
                            hv_Exception.Dispose();

                            return;
                        }
                    }
                    hv_RowCenter.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_RowCenter = hv_Tuple.TupleSelect(
                            0);
                    }
                    hv_ColCenter.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_ColCenter = hv_Tuple.TupleSelect(
                            1);
                    }
                    hv_Radius.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_Radius = hv_Tuple.TupleSelect(
                            2);
                    }
                    ho_Circle.Dispose();
                    HOperatorSet.GenCircle(out ho_Circle, hv_RowCenter, hv_ColCenter, hv_Radius);
                    hv_OutInt.Dispose();
                    hv_OutInt = 0;

                    hv_OutInt1.Dispose();
                    hv_Tuple.Dispose();
                    hv_OutInt2.Dispose();
                    hv_OutInt.Dispose();
                    hv_Exception.Dispose();

                    return;
                }
                // catch (Exception) 
                catch (HalconException HDevExpDefaultException1)
                {
                    HDevExpDefaultException1.ToHTuple(out hv_Exception);
                    hv_OutInt.Dispose();
                    hv_OutInt = 1;

                    hv_OutInt1.Dispose();
                    hv_Tuple.Dispose();
                    hv_OutInt2.Dispose();
                    hv_OutInt.Dispose();
                    hv_Exception.Dispose();

                    return;
                }

                hv_OutInt1.Dispose();
                hv_Tuple.Dispose();
                hv_OutInt2.Dispose();
                hv_OutInt.Dispose();
                hv_Exception.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {

                hv_OutInt1.Dispose();
                hv_Tuple.Dispose();
                hv_OutInt2.Dispose();
                hv_OutInt.Dispose();
                hv_Exception.Dispose();

                throw HDevExpDefaultException;
            }
        }


        public void Read_Circle(HTuple hv_FilePath, HTuple hv_FileName, out HTuple hv_Tuple,
            out HTuple hv_OutInt)
        {



            // Local iconic variables 

            // Local control variables 

            HTuple hv_Exception = new HTuple();
            // Initialize local and output iconic variables 
            hv_Tuple = new HTuple();
            hv_OutInt = new HTuple();
            try
            {
                try
                {
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_Tuple.Dispose();
                        HOperatorSet.ReadTuple(((hv_FilePath + "/") + hv_FileName) + ".tup", out hv_Tuple);
                    }
                    hv_OutInt.Dispose();
                    hv_OutInt = 0;

                    hv_Exception.Dispose();

                    return;
                }
                // catch (Exception) 
                catch (HalconException HDevExpDefaultException1)
                {
                    HDevExpDefaultException1.ToHTuple(out hv_Exception);
                    hv_OutInt.Dispose();
                    hv_OutInt = 1;

                    hv_Exception.Dispose();

                    return;
                }
            }
            catch (HalconException HDevExpDefaultException)
            {

                hv_Exception.Dispose();

                throw HDevExpDefaultException;
            }
        }

        public static Bitmap RationBitmap(HObject hObject, double angleDeg)
        {
            HObject ho_ImageRotate;
            HOperatorSet.GenEmptyObj(out ho_ImageRotate);
            try
            {
                ho_ImageRotate.Dispose();
                HOperatorSet.RotateImage(hObject, out ho_ImageRotate, angleDeg, "constant");
                return ho_ImageRotate.HObject2Bpp8();
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                hObject.Dispose();
                ho_ImageRotate.Dispose();
            }
        }

        public bool GetRegionsGrayValue(HObject ho_Image, HTuple hv_window, bool isDrawROI, int regionNum, string hv_ParamPath, out List<int> grayValue)
        {
            bool rtn = false;
            grayValue = new List<int>();
            HObject ho_EmptyObject, ho_InspectROI = null;
            HObject ho_ImageReduced = null;

            HOperatorSet.GenEmptyObj(out ho_EmptyObject);
            HOperatorSet.GenEmptyObj(out ho_InspectROI);
            HOperatorSet.GenEmptyObj(out ho_ImageReduced);

            HTuple hv_AverageGrays = new HTuple(), hv_RectNames = new HTuple();
            HTuple hv_Index = new HTuple(), hv_RectName = new HTuple();
            HTuple hv_OutInt = new HTuple(), hv_Rect = new HTuple();
            HTuple hv_MeanGray = new HTuple(), hv_Deviation = new HTuple();
            HDevWindowStack.Push(hv_window);
            if (HDevWindowStack.IsOpen())
            {
                HOperatorSet.SetDraw(HDevWindowStack.GetActive(), "margin");
            }
            if (HDevWindowStack.IsOpen())
            {
                HOperatorSet.SetLineWidth(HDevWindowStack.GetActive(), 2);
            }
            if (HDevWindowStack.IsOpen())
            {
                HOperatorSet.SetColor(HDevWindowStack.GetActive(), "red");
            }


            HTuple end_val20 = regionNum;
            HTuple step_val20 = 1;

            try
            {
                HOperatorSet.DispObj(ho_Image, hv_window);
                for (hv_Index = 1; hv_Index.Continue(end_val20, step_val20); hv_Index = hv_Index.TupleAdd(step_val20))
                {
                    hv_RectName.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_RectName = "Rect" + hv_Index;
                    }
                    //绘制检测框
                    if (isDrawROI)
                    {
                        using (HDevDisposeHelper dh = new HDevDisposeHelper())
                        {
                            disp_message(hv_window, ("请画检测矩形" + hv_RectName) + "，左键画，右键结束",
                                "window", 0, 0, "red", "true");
                        }
                        hv_OutInt.Dispose();
                        Draw_Tuple1(hv_ParamPath, hv_RectName, hv_window, out hv_OutInt);
                        //return ()
                    }
                    hv_Rect.Dispose(); hv_OutInt.Dispose();
                    Read_Tuple1(hv_ParamPath, hv_RectName, out hv_Rect, out hv_OutInt);
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_InspectROI.Dispose();
                        HOperatorSet.GenRectangle1(out ho_InspectROI, hv_Rect.TupleSelect(0), hv_Rect.TupleSelect(
                            1), hv_Rect.TupleSelect(2), hv_Rect.TupleSelect(3));
                    }
                    ho_ImageReduced.Dispose();
                    HOperatorSet.ReduceDomain(ho_Image, ho_InspectROI, out ho_ImageReduced);
                    hv_MeanGray.Dispose(); hv_Deviation.Dispose();
                    HOperatorSet.Intensity(ho_InspectROI, ho_ImageReduced, out hv_MeanGray, out hv_Deviation);
                    if (hv_AverageGrays == null)
                        hv_AverageGrays = new HTuple();
                    if (hv_RectNames == null)
                        hv_RectNames = new HTuple();
                    hv_RectNames[hv_Index - 1] = hv_RectName;
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.ConcatObj(ho_InspectROI, ho_EmptyObject, out ExpTmpOutVar_0);
                        ho_EmptyObject = ExpTmpOutVar_0;
                    }

                    if (hv_MeanGray.Length > 0)
                    {
                        hv_AverageGrays[hv_Index - 1] = hv_MeanGray;
                        grayValue.Add((int)hv_MeanGray.D);
                    }
                }

                HOperatorSet.DispObj(ho_EmptyObject, hv_window);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    for (int i = 0; i < hv_RectNames.Length; i++)
                    {
                        disp_message(hv_window, (hv_RectNames[i] + "平均灰度值：") + hv_AverageGrays[i], "window",
                       i * 100, 0, "red", "true");
                    }

                }

                rtn = grayValue.Count == regionNum;
            }
            catch (HalconException HDevExpDefaultException)
            {
                throw HDevExpDefaultException;
            }
            finally
            {
                ho_Image.Dispose();
                ho_EmptyObject.Dispose();
                ho_InspectROI.Dispose();
                ho_ImageReduced.Dispose();
                hv_AverageGrays.Dispose();
                hv_RectNames.Dispose();
                hv_Index.Dispose();
                hv_RectName.Dispose();
                hv_OutInt.Dispose();
                hv_Rect.Dispose();
                hv_MeanGray.Dispose();
                hv_Deviation.Dispose();
            }

            return rtn;
        }

        public void scale_image_range(HObject ho_Image, out HObject ho_ImageScaled, HTuple hv_Min, HTuple hv_Max)
        {

            // Stack for temporary objects 
            HObject[] OTemp = new HObject[20];

            // Local iconic variables 

            HObject ho_SelectedChannel = null, ho_LowerRegion = null;
            HObject ho_UpperRegion = null;

            // Local copy input parameter variables 
            HObject ho_Image_COPY_INP_TMP;
            ho_Image_COPY_INP_TMP = new HObject(ho_Image);


            // Local control variables 

            HTuple hv_LowerLimit = new HTuple(), hv_UpperLimit = new HTuple();
            HTuple hv_Mult = new HTuple(), hv_Add = new HTuple(), hv_Channels = new HTuple();
            HTuple hv_Index = new HTuple(), hv_MinGray = new HTuple();
            HTuple hv_MaxGray = new HTuple(), hv_Range = new HTuple();
            HTuple hv_Max_COPY_INP_TMP = new HTuple(hv_Max);
            HTuple hv_Min_COPY_INP_TMP = new HTuple(hv_Min);

            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_ImageScaled);
            HOperatorSet.GenEmptyObj(out ho_SelectedChannel);
            HOperatorSet.GenEmptyObj(out ho_LowerRegion);
            HOperatorSet.GenEmptyObj(out ho_UpperRegion);
            try
            {
                //Convenience procedure to scale the gray values of the
                //input image Image from the interval [Min,Max]
                //to the interval [0,255] (default).
                //Gray values < 0 or > 255 (after scaling) are clipped.
                //
                //If the image shall be scaled to an interval different from [0,255],
                //this can be achieved by passing tuples with 2 values [From, To]
                //as Min and Max.
                //Example:
                //scale_image_range(Image:ImageScaled:[100,50],[200,250])
                //maps the gray values of Image from the interval [100,200] to [50,250].
                //All other gray values will be clipped.
                //
                //input parameters:
                //Image: the input image
                //Min: the minimum gray value which will be mapped to 0
                //     If a tuple with two values is given, the first value will
                //     be mapped to the second value.
                //Max: The maximum gray value which will be mapped to 255
                //     If a tuple with two values is given, the first value will
                //     be mapped to the second value.
                //
                //output parameter:
                //ImageScale: the resulting scaled image
                //
                if ((int)(new HTuple((new HTuple(hv_Min_COPY_INP_TMP.TupleLength())).TupleEqual(
                    2))) != 0)
                {
                    hv_LowerLimit.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_LowerLimit = hv_Min_COPY_INP_TMP.TupleSelect(
                            1);
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_Min = hv_Min_COPY_INP_TMP.TupleSelect(
                                0);
                            hv_Min_COPY_INP_TMP.Dispose();
                            hv_Min_COPY_INP_TMP = ExpTmpLocalVar_Min;
                        }
                    }
                }
                else
                {
                    hv_LowerLimit.Dispose();
                    hv_LowerLimit = 0.0;
                }
                if ((int)(new HTuple((new HTuple(hv_Max_COPY_INP_TMP.TupleLength())).TupleEqual(
                    2))) != 0)
                {
                    hv_UpperLimit.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_UpperLimit = hv_Max_COPY_INP_TMP.TupleSelect(
                            1);
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_Max = hv_Max_COPY_INP_TMP.TupleSelect(
                                0);
                            hv_Max_COPY_INP_TMP.Dispose();
                            hv_Max_COPY_INP_TMP = ExpTmpLocalVar_Max;
                        }
                    }
                }
                else
                {
                    hv_UpperLimit.Dispose();
                    hv_UpperLimit = 255.0;
                }
                //
                //Calculate scaling parameters
                hv_Mult.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_Mult = (((hv_UpperLimit - hv_LowerLimit)).TupleReal()
                        ) / (hv_Max_COPY_INP_TMP - hv_Min_COPY_INP_TMP);
                }
                hv_Add.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_Add = ((-hv_Mult) * hv_Min_COPY_INP_TMP) + hv_LowerLimit;
                }
                //
                //Scale image
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.ScaleImage(ho_Image_COPY_INP_TMP, out ExpTmpOutVar_0, hv_Mult,
                        hv_Add);
                    ho_Image_COPY_INP_TMP.Dispose();
                    ho_Image_COPY_INP_TMP = ExpTmpOutVar_0;
                }
                //
                //Clip gray values if necessary
                //This must be done for each channel separately
                hv_Channels.Dispose();
                HOperatorSet.CountChannels(ho_Image_COPY_INP_TMP, out hv_Channels);
                HTuple end_val48 = hv_Channels;
                HTuple step_val48 = 1;
                for (hv_Index = 1; hv_Index.Continue(end_val48, step_val48); hv_Index = hv_Index.TupleAdd(step_val48))
                {
                    ho_SelectedChannel.Dispose();
                    HOperatorSet.AccessChannel(ho_Image_COPY_INP_TMP, out ho_SelectedChannel,
                        hv_Index);
                    hv_MinGray.Dispose(); hv_MaxGray.Dispose(); hv_Range.Dispose();
                    HOperatorSet.MinMaxGray(ho_SelectedChannel, ho_SelectedChannel, 0, out hv_MinGray,
                        out hv_MaxGray, out hv_Range);
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_LowerRegion.Dispose();
                        HOperatorSet.Threshold(ho_SelectedChannel, out ho_LowerRegion, ((hv_MinGray.TupleConcat(
                            hv_LowerLimit))).TupleMin(), hv_LowerLimit);
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        ho_UpperRegion.Dispose();
                        HOperatorSet.Threshold(ho_SelectedChannel, out ho_UpperRegion, hv_UpperLimit,
                            ((hv_UpperLimit.TupleConcat(hv_MaxGray))).TupleMax());
                    }
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.PaintRegion(ho_LowerRegion, ho_SelectedChannel, out ExpTmpOutVar_0,
                            hv_LowerLimit, "fill");
                        ho_SelectedChannel.Dispose();
                        ho_SelectedChannel = ExpTmpOutVar_0;
                    }
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.PaintRegion(ho_UpperRegion, ho_SelectedChannel, out ExpTmpOutVar_0,
                            hv_UpperLimit, "fill");
                        ho_SelectedChannel.Dispose();
                        ho_SelectedChannel = ExpTmpOutVar_0;
                    }
                    if ((int)(new HTuple(hv_Index.TupleEqual(1))) != 0)
                    {
                        ho_ImageScaled.Dispose();
                        HOperatorSet.CopyObj(ho_SelectedChannel, out ho_ImageScaled, 1, 1);
                    }
                    else
                    {
                        {
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.AppendChannel(ho_ImageScaled, ho_SelectedChannel, out ExpTmpOutVar_0
                                );
                            ho_ImageScaled.Dispose();
                            ho_ImageScaled = ExpTmpOutVar_0;
                        }
                    }
                }
                ho_Image_COPY_INP_TMP.Dispose();
                ho_SelectedChannel.Dispose();
                ho_LowerRegion.Dispose();
                ho_UpperRegion.Dispose();

                hv_Max_COPY_INP_TMP.Dispose();
                hv_Min_COPY_INP_TMP.Dispose();
                hv_LowerLimit.Dispose();
                hv_UpperLimit.Dispose();
                hv_Mult.Dispose();
                hv_Add.Dispose();
                hv_Channels.Dispose();
                hv_Index.Dispose();
                hv_MinGray.Dispose();
                hv_MaxGray.Dispose();
                hv_Range.Dispose();

                return;
            }
            catch (HalconException HDevExpDefaultException)
            {
                ho_Image_COPY_INP_TMP.Dispose();
                ho_SelectedChannel.Dispose();
                ho_LowerRegion.Dispose();
                ho_UpperRegion.Dispose();

                hv_Max_COPY_INP_TMP.Dispose();
                hv_Min_COPY_INP_TMP.Dispose();
                hv_LowerLimit.Dispose();
                hv_UpperLimit.Dispose();
                hv_Mult.Dispose();
                hv_Add.Dispose();
                hv_Channels.Dispose();
                hv_Index.Dispose();
                hv_MinGray.Dispose();
                hv_MaxGray.Dispose();
                hv_Range.Dispose();

                throw HDevExpDefaultException;
            }
        }


        public bool GetPlaneness(HTuple hv_WindowHandle, HObject ho_Image, MeasurePlanenessParameter planenessParameter,
            PointCloudHead cloudHead, HObject planeRoi, HObject tragetPointCloundRoi,
            out PlanenessData planenessData, out HTuple allpointcloudHandle, out HTuple planepointcloudHandle, out HTuple planeHandle, out HTuple tragetPointCloudHandle)
        {
            double thresholdMin = planenessParameter.ZThresholdMin.Value;
            double thresholdMax = planenessParameter.ZThresholdMax.Value;
            double allSamleDistance = planenessParameter.AllSampleDistance.Value;
            double planeSampleDistance = planenessParameter.PlaneSampleDistance.Value;
            double targetSampleDistance = planenessParameter.TargetSampleDistance.Value;

            bool rtn = false;
            planenessData = new PlanenessData();

            allpointcloudHandle = new HTuple();
            planepointcloudHandle = new HTuple();
            planeHandle = new HTuple();
            tragetPointCloudHandle = new HTuple();

            HObject ho_ImageReal, ho_ImageZ;
            HObject ho_Regions, ho_ImageReducedZ, ho_Rectangle = null;
            HObject ho_ImageX, ho_ImageY, ho_ImagePlaneZ, ho_ImagePlaneX;
            HObject ho_ImagePlaneY, ho_ImageZRegion;
            HObject ho_ImageXRegion, ho_ImageYRegion;
            HTuple hv_Width = new HTuple(), hv_Height = new HTuple(), hv_resolutionX = new HTuple();
            HTuple hv_resolutionY = new HTuple(), hv_resolutionZ = new HTuple();
            HTuple hv_Min1 = new HTuple(), hv_Max1 = new HTuple();
            HTuple hv_Range = new HTuple(), hv_boxList = new HTuple();
            HTuple hv_count = new HTuple(), hv_Row1 = new HTuple();
            HTuple hv_Column1 = new HTuple(), hv_Row2 = new HTuple();
            HTuple hv_Column2 = new HTuple(), hv_PosX = new HTuple();
            HTuple hv_PosY = new HTuple(), hv_Min2 = new HTuple();
            HTuple hv_Max2 = new HTuple(), hv_PosZ = new HTuple();
            HTuple hv_lenghtX = new HTuple(), hv_lenghtY = new HTuple();
            HTuple hv_height = new HTuple(), hv_lenghtZ = new HTuple();
            HTuple hv_Pose2 = new HTuple(), hv_box1 = new HTuple();
            HTuple hv_Exception = new HTuple(), hv_ObjectModel3D1 = new HTuple();
            HTuple hv_SampledObjectModel3D = new HTuple(), hv_ObjectModel3DPlane = new HTuple();
            HTuple hv_ObjectModel3DPlaneSimple = new HTuple(), hv__3DPlane = new HTuple();
            HTuple hv_Row3 = new HTuple();
            HTuple hv_Column3 = new HTuple(), hv_Row4 = new HTuple();
            HTuple hv_Column4 = new HTuple(), hv_Target3DRegion1 = new HTuple(), hv_SimpleTarget3DRegion1 = new HTuple();
            HTuple hv_BaseX = new HTuple();
            HTuple hv_BaseY = new HTuple(), hv_BaseZ = new HTuple();
            HTuple hv_PlaneParam = new HTuple(), hv_A = new HTuple();
            HTuple hv_B = new HTuple(), hv_C = new HTuple(), hv_D = new HTuple();
            HTuple hv_Dlt1 = new HTuple(), hv_Max = new HTuple(), hv_Mean = new HTuple();
            HTuple hv_Min = new HTuple();

            HTuple pointer = new HTuple(), type = new HTuple();

            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_ImageReal);
            HOperatorSet.GenEmptyObj(out ho_ImageZ);
            HOperatorSet.GenEmptyObj(out ho_Regions);
            HOperatorSet.GenEmptyObj(out ho_ImageReducedZ);
            HOperatorSet.GenEmptyObj(out ho_Rectangle);
            HOperatorSet.GenEmptyObj(out ho_ImageX);
            HOperatorSet.GenEmptyObj(out ho_ImageY);
            HOperatorSet.GenEmptyObj(out ho_ImagePlaneZ);
            HOperatorSet.GenEmptyObj(out ho_ImagePlaneX);
            HOperatorSet.GenEmptyObj(out ho_ImagePlaneY);
            HOperatorSet.GenEmptyObj(out ho_ImageZRegion);
            HOperatorSet.GenEmptyObj(out ho_ImageXRegion);
            HOperatorSet.GenEmptyObj(out ho_ImageYRegion);
            try
            {
                bool windowIsNull = hv_WindowHandle == null;
                HOperatorSet.SetWindowAttr("background_color", "black");

                if (HDevWindowStack.IsOpen())
                {
                    //dev_get_window (WindowHandle)
                }

                HOperatorSet.GetImageSize(ho_Image, out hv_Width, out hv_Height);

                hv_resolutionX.Dispose();
                hv_resolutionX = cloudHead._resolutionX;
                hv_resolutionY.Dispose();
                hv_resolutionY = cloudHead._resolutionY;
                hv_resolutionZ.Dispose();
                hv_resolutionZ = cloudHead._resolutionZ == 0 ? 1 : cloudHead._resolutionZ;

                ho_ImageReal.Dispose();
                HOperatorSet.GetImagePointer1(ho_Image, out pointer, out type, out hv_Width, out hv_Height);
                if (type.S != "real")
                    HOperatorSet.ConvertImageType(ho_Image, out ho_ImageReal, "real");
                else
                    ho_ImageReal = ho_Image;

                ho_ImageZ.Dispose();
                HOperatorSet.ScaleImage(ho_ImageReal, out ho_ImageZ, hv_resolutionZ, 0);
                ho_Regions.Dispose();
                HOperatorSet.Threshold(ho_ImageZ, out ho_Regions, thresholdMin, thresholdMax);

                ho_ImageReducedZ.Dispose();
                HOperatorSet.ReduceDomain(ho_ImageZ, ho_Regions, out ho_ImageReducedZ);
                hv_Min1.Dispose(); hv_Max1.Dispose(); hv_Range.Dispose();
                HOperatorSet.MinMaxGray(ho_Regions, ho_ImageReducedZ, 0, out hv_Min1, out hv_Max1,
                    out hv_Range);
                if (!windowIsNull)
                {
                    //HOperatorSet.DispObj(ho_ImageReducedZ, hv_WindowHandle);
                    HOperatorSet.DispObj(planeRoi, hv_WindowHandle);
                    HOperatorSet.DispObj(tragetPointCloundRoi, hv_WindowHandle);
                }

                hv_boxList.Dispose();
                hv_boxList = new HTuple();
                hv_count.Dispose();
                hv_count = 0;

                ho_ImageX.Dispose();
                HOperatorSet.GenImageSurfaceFirstOrder(out ho_ImageX, "real", hv_resolutionX,
                    0, 0, 0, 0, hv_Width, hv_Height);
                ho_ImageY.Dispose();
                HOperatorSet.GenImageSurfaceFirstOrder(out ho_ImageY, "real", 0, hv_resolutionY,
                    0, 0, 0, hv_Width, hv_Height);

                //xyz_attrib_to_object_model_3d (ImageX, ImageY, ImageZ, ImageY, '&amp;gray', ObjectModel3D)
                hv_ObjectModel3D1.Dispose();
                HOperatorSet.XyzToObjectModel3d(ho_ImageX, ho_ImageY, ho_ImageReducedZ, out hv_ObjectModel3D1);
                hv_SampledObjectModel3D.Dispose();
                if (allSamleDistance > 0)
                {
                    HOperatorSet.SampleObjectModel3d(hv_ObjectModel3D1, "fast", allSamleDistance, new HTuple(),
                        new HTuple(), out hv_SampledObjectModel3D);
                    allpointcloudHandle = hv_SampledObjectModel3D;
                }
                else
                {
                    allpointcloudHandle = hv_ObjectModel3D1;
                }


                //裁剪数据
                ho_ImagePlaneZ.Dispose();
                HOperatorSet.ReduceDomain(ho_ImageZ, planeRoi, out ho_ImagePlaneZ);
                ho_ImagePlaneX.Dispose();
                HOperatorSet.ReduceDomain(ho_ImageX, planeRoi, out ho_ImagePlaneX);
                ho_ImagePlaneY.Dispose();
                HOperatorSet.ReduceDomain(ho_ImageY, planeRoi, out ho_ImagePlaneY);


                //拟合全局平面
                hv_ObjectModel3DPlane.Dispose();
                HOperatorSet.XyzToObjectModel3d(ho_ImagePlaneX, ho_ImagePlaneY, ho_ImagePlaneZ, out hv_ObjectModel3DPlane);
                hv_ObjectModel3DPlaneSimple.Dispose();
                if (planeSampleDistance > 0)
                {
                    HOperatorSet.SampleObjectModel3d(hv_ObjectModel3DPlane, "fast", planeSampleDistance, new HTuple(),
                    new HTuple(), out hv_ObjectModel3DPlaneSimple);
                    planepointcloudHandle = hv_ObjectModel3DPlaneSimple;
                }
                else
                    planepointcloudHandle = hv_ObjectModel3DPlane;



                hv__3DPlane.Dispose();
                HOperatorSet.FitPrimitivesObjectModel3d(planepointcloudHandle, (new HTuple("primitive_type")).TupleConcat(
                    "fitting_algorithm"), (new HTuple("plane")).TupleConcat("least_squares_tukey"),
                    out hv__3DPlane);
                planeHandle = hv__3DPlane;


                //hv_ParamValue.Dispose();
                //HOperatorSet.GetObjectModel3dParams(hv__3DPlane, "primitive_parameter", out hv_ParamValue);
                //hv_ParamValue4.Dispose();
                //HOperatorSet.GetObjectModel3dParams(hv__3DPlane, "primitive_rms", out hv_ParamValue4);

                //HOperatorSet.DispObj(ho_ImageReducedZ, hv_WindowHandle);
                //计算每个区域的平面度
                hv_Row3.Dispose(); hv_Column3.Dispose(); hv_Row4.Dispose(); hv_Column4.Dispose();

                ho_ImageZRegion.Dispose();
                HOperatorSet.ReduceDomain(ho_ImageZ, tragetPointCloundRoi, out ho_ImageZRegion);
                ho_ImageXRegion.Dispose();
                HOperatorSet.ReduceDomain(ho_ImageX, tragetPointCloundRoi, out ho_ImageXRegion);
                ho_ImageYRegion.Dispose();
                HOperatorSet.ReduceDomain(ho_ImageY, tragetPointCloundRoi, out ho_ImageYRegion);
                hv_Target3DRegion1.Dispose();
                HOperatorSet.XyzToObjectModel3d(ho_ImageXRegion, ho_ImageYRegion, ho_ImageZRegion,
                    out hv_Target3DRegion1);

                hv_SimpleTarget3DRegion1.Dispose();
                if (targetSampleDistance > 0)
                {
                    HOperatorSet.SampleObjectModel3d(hv_Target3DRegion1, "fast", targetSampleDistance, new HTuple(),
                    new HTuple(), out hv_SimpleTarget3DRegion1);
                    tragetPointCloudHandle = hv_SimpleTarget3DRegion1;
                }
                else
                    tragetPointCloudHandle = hv_Target3DRegion1;

                //获取目标点云坐标
                hv_BaseX.Dispose();
                HOperatorSet.GetObjectModel3dParams(hv_Target3DRegion1, "point_coord_x", out hv_BaseX);
                hv_BaseY.Dispose();
                HOperatorSet.GetObjectModel3dParams(hv_Target3DRegion1, "point_coord_y", out hv_BaseY);
                hv_BaseZ.Dispose();
                HOperatorSet.GetObjectModel3dParams(hv_Target3DRegion1, "point_coord_z", out hv_BaseZ);

                hv_PlaneParam.Dispose();
                HOperatorSet.GetObjectModel3dParams(hv__3DPlane, "primitive_parameter", out hv_PlaneParam);

                if (hv_PlaneParam.Length > 0)
                {
                    hv_A.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_A = hv_PlaneParam.TupleSelect(
                            0);
                    }
                    hv_B.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_B = hv_PlaneParam.TupleSelect(
                            1);
                    }
                    hv_C.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_C = hv_PlaneParam.TupleSelect(
                            2);
                    }
                    hv_D.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_D = hv_PlaneParam.TupleSelect(
                            3);
                    }
                    //if (C>0)
                    //A := PlaneParam[0]
                    //B := PlaneParam[1]
                    //C := PlaneParam[2]
                    //D := PlaneParam[3]
                    //endif
                    hv_Dlt1.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_Dlt1 = (((hv_A * hv_BaseX) + (hv_B * hv_BaseY)) + (hv_C * hv_BaseZ)) - hv_D;
                    }

                    //获取结果
                    //get_object_model_3d_params (ObjectModel3DRegion1, '&distance', Z)
                    hv_Max.Dispose();
                    HOperatorSet.TupleMax(hv_Dlt1, out hv_Max);
                    hv_Mean.Dispose();
                    HOperatorSet.TupleMean(hv_Dlt1, out hv_Mean);
                    hv_Min.Dispose();
                    HOperatorSet.TupleMin(hv_Dlt1, out hv_Min);

                    if (hv_Max.Length > 0 && hv_Mean.Length > 0 && hv_Min.Length > 0)
                    {
                        planenessData.Max = hv_Max.D;
                        planenessData.Mean = hv_Mean.D;
                        planenessData.Min = hv_Min.D;
                        planenessData.PlanenessValue = hv_Max.D - hv_Min.D;
                    }
                }
            }
            catch (HalconException HDevExpDefaultException)
            {
                hv_ObjectModel3D1.Dispose();
                hv_SampledObjectModel3D.Dispose();
                hv_ObjectModel3DPlane.Dispose();
                hv_ObjectModel3DPlaneSimple.Dispose();
                hv_Target3DRegion1.Dispose();
                hv_SimpleTarget3DRegion1.Dispose();

                throw HDevExpDefaultException;
            }
            finally
            {
                ho_Image.Dispose();
                ho_ImageReal.Dispose();
                ho_ImageZ.Dispose();
                ho_Regions.Dispose();
                ho_ImageReducedZ.Dispose();
                planeRoi.Dispose();
                ho_Rectangle.Dispose();
                ho_ImageX.Dispose();
                ho_ImageY.Dispose();
                ho_ImagePlaneZ.Dispose();
                ho_ImagePlaneX.Dispose();
                ho_ImagePlaneY.Dispose();
                tragetPointCloundRoi.Dispose();
                ho_ImageZRegion.Dispose();
                ho_ImageXRegion.Dispose();
                ho_ImageYRegion.Dispose();
                hv_WindowHandle.Dispose();
                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_resolutionX.Dispose();
                hv_resolutionY.Dispose();
                hv_resolutionZ.Dispose();
                hv_Min1.Dispose();
                hv_Max1.Dispose();
                hv_Range.Dispose();
                hv_boxList.Dispose();
                hv_count.Dispose();
                hv_Row1.Dispose();
                hv_Column1.Dispose();
                hv_Row2.Dispose();
                hv_Column2.Dispose();
                hv_PosX.Dispose();
                hv_PosY.Dispose();
                hv_Min2.Dispose();
                hv_Max2.Dispose();
                hv_PosZ.Dispose();
                hv_lenghtX.Dispose();
                hv_lenghtY.Dispose();
                hv_height.Dispose();
                hv_lenghtZ.Dispose();
                hv_Pose2.Dispose();
                hv_box1.Dispose();
                hv_Exception.Dispose();

                if (allSamleDistance > 0)
                    hv_ObjectModel3D1.Dispose();
                else
                    hv_SampledObjectModel3D.Dispose();

                if (planeSampleDistance > 0)
                    hv_ObjectModel3DPlane.Dispose();
                else
                    hv_ObjectModel3DPlaneSimple.Dispose();

                if (targetSampleDistance > 0)
                    hv_Target3DRegion1.Dispose();
                else
                    hv_SimpleTarget3DRegion1.Dispose();

                hv__3DPlane.Dispose();
                hv_Row3.Dispose();
                hv_Column3.Dispose();
                hv_Row4.Dispose();
                hv_Column4.Dispose();
                hv_BaseX.Dispose();
                hv_BaseY.Dispose();
                hv_BaseZ.Dispose();
                hv_PlaneParam.Dispose();
                hv_A.Dispose();
                hv_B.Dispose();
                hv_C.Dispose();
                hv_D.Dispose();
                hv_Dlt1.Dispose();
                hv_Max.Dispose();
                hv_Mean.Dispose();
                hv_Min.Dispose();


                pointer.Dispose();
                type.Dispose();

            }
            return rtn;

        }




        public static bool IsHObjectEmpty(HObject hObject)
        {
            // 创建一个空的HObject
            HObject emptyObject;
            HOperatorSet.GenEmptyObj(out emptyObject);

            // 判断是否已初始化
            if (!hObject.IsInitialized())
            {
                return true; // 未初始化，视为为空
            }

            // 比较目标对象与空对象是否相等
            HTuple isEqual;
            HOperatorSet.TestEqualObj(hObject, emptyObject, out isEqual);

            return isEqual == 1; // 如果相等，则为空
        }

        public static (HTuple hv_HomMat2D, HTuple hv_HomMat2DInvert) GetHomMat2D(double x, double y, double angle)
        {
            HTuple hv_HomMat2DIdentity = new HTuple();
            HTuple hv_HomMat2DTranslate = new HTuple(), hv_HomMat2DRotate = new HTuple();
            HTuple hv_HomMat2DInvert = new HTuple();
            try
            {
                // Initialize local and output iconic variables 

                hv_HomMat2DIdentity.Dispose();
                HOperatorSet.HomMat2dIdentity(out hv_HomMat2DIdentity);
                hv_HomMat2DRotate.Dispose();
                HOperatorSet.HomMat2dRotate(hv_HomMat2DIdentity, (new HTuple(angle))/*.TupleRad()*/
                        , 0, 0, out hv_HomMat2DRotate);

                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_HomMat2DTranslate.Dispose();
                    HOperatorSet.HomMat2dTranslate(hv_HomMat2DRotate, x, y, out hv_HomMat2DTranslate);

                }
                hv_HomMat2DInvert.Dispose();
                HOperatorSet.HomMat2dInvert(hv_HomMat2DTranslate, out hv_HomMat2DInvert); ;

                return (hv_HomMat2DTranslate, hv_HomMat2DInvert);
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                hv_HomMat2DIdentity.Dispose();
                hv_HomMat2DTranslate.Dispose();
                hv_HomMat2DRotate.Dispose();
                hv_HomMat2DInvert.Dispose();
            }


        }


        public static PointF TransInCoordinate(double x, double y, double angle, PointF pointF)
        {
            PointF pointResult = new PointF();
            HTuple hv_HomMat2DIdentity = new HTuple();
            HTuple hv_HomMat2DTranslate = new HTuple(), hv_HomMat2DRotate = new HTuple();
            HTuple hv_HomMat2DInvert = new HTuple();
            HTuple hv_Qx = new HTuple(), hv_Qy = new HTuple();
            try
            {
                // Initialize local and output iconic variables 

                hv_HomMat2DIdentity.Dispose();
                HOperatorSet.HomMat2dIdentity(out hv_HomMat2DIdentity);
                hv_HomMat2DTranslate.Dispose();
                HOperatorSet.HomMat2dTranslate(hv_HomMat2DIdentity, x, y, out hv_HomMat2DTranslate);
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_HomMat2DRotate.Dispose();
                    HOperatorSet.HomMat2dRotate(hv_HomMat2DTranslate, (new HTuple(angle))/*.TupleRad()*/
                        , 0, 0, out hv_HomMat2DRotate);
                }
                hv_HomMat2DInvert.Dispose();
                HOperatorSet.HomMat2dInvert(hv_HomMat2DRotate, out hv_HomMat2DInvert); ;

                hv_Qx.Dispose(); hv_Qy.Dispose();
                HOperatorSet.AffineTransPoint2d(hv_HomMat2DInvert, pointF.X, pointF.Y, out hv_Qx, out hv_Qy);
                if (hv_Qx.Length > 0 && hv_Qy.Length > 0)
                {
                    pointResult = new PointF((float)hv_Qx.D, (float)hv_Qy.D);
                }

                return pointResult;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                hv_HomMat2DIdentity.Dispose();
                hv_HomMat2DTranslate.Dispose();
                hv_HomMat2DRotate.Dispose();
                hv_HomMat2DInvert.Dispose();
                hv_Qx.Dispose();
                hv_Qy.Dispose();
            }


        }
        public void ImgRealToByte(double thresholdMin, double thresholdMax, HObject ho_ImageHeight, out HObject imageGray)
        {
            HObject region;
            HTuple min = new HTuple(), range = new HTuple(), max = new HTuple();
            HObject imageScale;
            HOperatorSet.GenEmptyObj(out region);
            HOperatorSet.GenEmptyObj(out imageScale);
            HOperatorSet.GenEmptyObj(out imageGray);
            try
            {
                HOperatorSet.Threshold(ho_ImageHeight, out region, thresholdMin, thresholdMax);
                HOperatorSet.MinMaxGray(region, ho_ImageHeight, 0, out min, out max, out range);
                this.scale_image_range(ho_ImageHeight, out imageScale, min, max);
                HOperatorSet.ConvertImageType(imageScale, out imageGray, "byte");
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                region.Dispose();
                min.Dispose();
                range.Dispose();
                max.Dispose();
                imageScale.Dispose();
            }
        }

        /// <summary>
        /// 获取两个平面角度
        /// </summary>
        /// <param name="basePlanePointList">基准平面点列表</param>
        /// <param name="targetPlanePointList">目标平面点列表</param>
        /// <param name="rx">rx角度（度）</param>
        /// <param name="ry">ry角度（度）</param>
        /// <param name="rz">rz角度（度）</param>
        /// <param name="hom_3D">两平面点群矩阵</param>
        /// <returns></returns>
        public bool GetTwoPlaneAngle(List<PointXYZ> basePlanePointList, List<PointXYZ> targetPlanePointList, out double rx, out double ry, out double rz, out HTuple hom_3D)
        {
            bool rtn = false;
            rx = 0; ry = 0; rz = 0;
            hom_3D = null;

            HTuple hv_X = new HTuple(), hv_Y = new HTuple(), hv_Z = new HTuple();
            HTuple hv_X1 = new HTuple(), hv_Y1 = new HTuple(), hv_Z1 = new HTuple();
            HTuple hv_ObjectModel3D = new HTuple();
            HTuple hv_WindowHandle = new HTuple(), hv_ObjectModel3DOut = new HTuple();
            HTuple hv_PlaneParam = new HTuple(), hv_ObjectModel3D1 = new HTuple();
            HTuple hv_ObjectModel3DOut1 = new HTuple(), hv_PlaneParam1 = new HTuple();
            HTuple hv_A1 = new HTuple(), hv_B1 = new HTuple(), hv_C1 = new HTuple();
            HTuple hv_A2 = new HTuple(), hv_B2 = new HTuple(), hv_C2 = new HTuple();
            HTuple hv_D1 = new HTuple(), hv_Norm1 = new HTuple(), hv_Norm2 = new HTuple();
            HTuple hv_nx1 = new HTuple(), hv_ny1 = new HTuple(), hv_nz1 = new HTuple();
            HTuple hv_nx2 = new HTuple(), hv_ny2 = new HTuple(), hv_nz2 = new HTuple();
            HTuple hv_Rx = new HTuple(), hv_Ry = new HTuple(), hv_HomMat3DIdentity = new HTuple();
            HTuple hv_HomMatRX = new HTuple(), hv_HomMatRot = new HTuple();
            HTuple hv_PoseRot = new HTuple(), hv_RxDeg = new HTuple();
            HTuple hv_RyDeg = new HTuple(), hv_RzDeg = new HTuple();

            try
            {
                // Initialize local and output iconic variables 
                if (basePlanePointList != null && targetPlanePointList != null &&
                    basePlanePointList.Count > 0 &&
                    basePlanePointList.Count == targetPlanePointList.Count)
                {
                    for (int i = 0; i < basePlanePointList.Count; i++)
                    {
                        PointXYZ pointXYZ = basePlanePointList[i];
                        hv_X[i] = pointXYZ.X;
                        hv_Y[i] = pointXYZ.Y;
                        hv_Z[i] = pointXYZ.Z;
                    }

                    for (int i = 0; i < targetPlanePointList.Count; i++)
                    {
                        PointXYZ pointXYZ = targetPlanePointList[i];
                        hv_X1[i] = pointXYZ.X;
                        hv_Y1[i] = pointXYZ.Y;
                        hv_Z1[i] = pointXYZ.Z;
                    }
                }
                else
                    return rtn;




                //生成3D模型
                hv_ObjectModel3D.Dispose();
                HOperatorSet.GenObjectModel3dFromPoints(hv_X, hv_Y, hv_Z, out hv_ObjectModel3D);
                HOperatorSet.SetWindowAttr("background_color", "black");
                //HOperatorSet.OpenWindow(0, 0, 512, 512, 0, "visible", "", out hv_WindowHandle);
                //HDevWindowStack.Push(hv_WindowHandle);

                //拟合平面
                hv_ObjectModel3DOut.Dispose();
                HOperatorSet.FitPrimitivesObjectModel3d(hv_ObjectModel3D, (new HTuple("primitive_type")).TupleConcat(
                    "fitting_algorithm"), (new HTuple("plane")).TupleConcat("least_squares_tukey"),
                    out hv_ObjectModel3DOut);
                //获取法向量,Normal的前三个数值就是单位法向量

                hv_PlaneParam.Dispose();
                HOperatorSet.GetObjectModel3dParams(hv_ObjectModel3DOut, "primitive_parameter",
                    out hv_PlaneParam);

                hv_ObjectModel3D1.Dispose();
                HOperatorSet.GenObjectModel3dFromPoints(hv_X1, hv_Y1, hv_Z1, out hv_ObjectModel3D1);
                hv_ObjectModel3DOut1.Dispose();
                HOperatorSet.FitPrimitivesObjectModel3d(hv_ObjectModel3D1, (new HTuple("primitive_type")).TupleConcat(
                    "fitting_algorithm"), (new HTuple("plane")).TupleConcat("least_squares_tukey"),
                    out hv_ObjectModel3DOut1);

                //获取法向量,Normal的前三个数值就是单位法向量

                hv_PlaneParam1.Dispose();
                HOperatorSet.GetObjectModel3dParams(hv_ObjectModel3DOut1, "primitive_parameter",
                    out hv_PlaneParam1);

                //========= 1. 取两个平面的法向量 =========
                //平面1（基准）
                hv_A1.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_A1 = hv_PlaneParam.TupleSelect(
                        0);
                }
                hv_B1.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_B1 = hv_PlaneParam.TupleSelect(
                        1);
                }
                hv_C1.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_C1 = hv_PlaneParam.TupleSelect(
                        2);
                }

                //平面2（要调平的）
                hv_A2.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_A2 = hv_PlaneParam1.TupleSelect(
                        0);
                }
                hv_B2.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_B2 = hv_PlaneParam1.TupleSelect(
                        1);
                }
                hv_C2.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_C2 = hv_PlaneParam1.TupleSelect(
                        2);
                }
                hv_D1.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_D1 = hv_PlaneParam1.TupleSelect(
                        3);
                }

                //========= 2. 归一化 =========
                hv_Norm1.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_Norm1 = ((((hv_A1 * hv_A1) + (hv_B1 * hv_B1)) + (hv_C1 * hv_C1))).TupleSqrt()
                        ;
                }
                hv_Norm2.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_Norm2 = ((((hv_A2 * hv_A2) + (hv_B2 * hv_B2)) + (hv_C2 * hv_C2))).TupleSqrt()
                        ;
                }

                hv_nx1.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_nx1 = hv_A1 / hv_Norm1;
                }
                hv_ny1.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_ny1 = hv_B1 / hv_Norm1;
                }
                hv_nz1.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_nz1 = hv_C1 / hv_Norm1;
                }

                hv_nx2.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_nx2 = hv_A2 / hv_Norm2;
                }
                hv_ny2.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_ny2 = hv_B2 / hv_Norm2;
                }
                hv_nz2.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_nz2 = hv_C2 / hv_Norm2;
                }

                //========= 3. 统一法向方向（非常关键） =========
                //让两个法向尽量同向
                if ((int)(new HTuple(((((hv_nx1 * hv_nx2) + (hv_ny1 * hv_ny2)) + (hv_nz1 * hv_nz2))).TupleLess(
                    0))) != 0)
                {
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_nx2 = -hv_nx2;
                            hv_nx2.Dispose();
                            hv_nx2 = ExpTmpLocalVar_nx2;
                        }
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_ny2 = -hv_ny2;
                            hv_ny2.Dispose();
                            hv_ny2 = ExpTmpLocalVar_ny2;
                        }
                    }
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        {
                            HTuple
                              ExpTmpLocalVar_nz2 = -hv_nz2;
                            hv_nz2.Dispose();
                            hv_nz2 = ExpTmpLocalVar_nz2;
                        }
                    }
                }

                //========= 4. 计算旋转轴 & 角度 =========
                //旋转轴 = cross(n2, n1)
                hv_Rx.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_Rx = hv_ny2.TupleAtan2(
                        hv_nz2);
                }
                hv_Ry.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_Ry = ((-hv_nx2)).TupleAtan2(
                        (((hv_ny2 * hv_ny2) + (hv_nz2 * hv_nz2))).TupleSqrt());
                }

                hv_HomMat3DIdentity.Dispose();
                HOperatorSet.HomMat3dIdentity(out hv_HomMat3DIdentity);
                hv_HomMatRX.Dispose();
                HOperatorSet.HomMat3dRotate(hv_HomMat3DIdentity, hv_Rx, "x", 0, 0, 0, out hv_HomMatRX);
                hv_HomMatRot.Dispose();
                HOperatorSet.HomMat3dRotate(hv_HomMatRX, hv_Ry, "y", 0, 0, 0, out hv_HomMatRot);

                //========= 6. 转成 Pose（六轴机械手用的） =========
                hv_PoseRot.Dispose();
                HOperatorSet.HomMat3dToPose(hv_HomMatRot, out hv_PoseRot);


                //转成角度（Halcon 内部是弧度）
                hv_RxDeg.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_RxDeg = hv_PoseRot.TupleSelect(
                        3);
                    HOperatorSet.TupleDeg(hv_Rx, out hv_RxDeg);
                }
                hv_RyDeg.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_RyDeg = hv_PoseRot.TupleSelect(
                        4);
                    HOperatorSet.TupleDeg(hv_Ry, out hv_RyDeg);
                }
                hv_RzDeg.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_RzDeg = hv_PoseRot.TupleSelect(
                        5);
                }

                if (hv_RxDeg.Length > 0) rx = hv_RxDeg.D;
                if (hv_RyDeg.Length > 0) ry = hv_RyDeg.D;
                if (hv_RzDeg.Length > 0) rz = hv_RzDeg.D;

                if (rx == 0 && ry == 0 && rz == 0) rtn = false;
                else rtn = true;

                HOperatorSet.VectorToHomMat3d("rigid", hv_X, hv_Y, hv_Z, hv_X1, hv_Y1, hv_Z1, out hom_3D);

            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                hv_X.Dispose();
                hv_Y.Dispose();
                hv_Z.Dispose();
                hv_ObjectModel3D.Dispose();
                hv_WindowHandle.Dispose();
                hv_ObjectModel3DOut.Dispose();
                hv_PlaneParam.Dispose();
                hv_X1.Dispose();
                hv_Y1.Dispose();
                hv_Z1.Dispose();
                hv_ObjectModel3D1.Dispose();
                hv_ObjectModel3DOut1.Dispose();
                hv_PlaneParam1.Dispose();
                hv_A1.Dispose();
                hv_B1.Dispose();
                hv_C1.Dispose();
                hv_A2.Dispose();
                hv_B2.Dispose();
                hv_C2.Dispose();
                hv_D1.Dispose();
                hv_Norm1.Dispose();
                hv_Norm2.Dispose();
                hv_nx1.Dispose();
                hv_ny1.Dispose();
                hv_nz1.Dispose();
                hv_nx2.Dispose();
                hv_ny2.Dispose();
                hv_nz2.Dispose();
                hv_Rx.Dispose();
                hv_Ry.Dispose();
                hv_HomMat3DIdentity.Dispose();
                hv_HomMatRX.Dispose();
                hv_HomMatRot.Dispose();
                hv_PoseRot.Dispose();
                hv_RxDeg.Dispose();
                hv_RyDeg.Dispose();
                hv_RzDeg.Dispose();

            }

            return rtn;
        }


        public bool Intersection_Line_Plane(List<PointXYZ> basePlanePointList, PointXYZ linePoint1, PointXYZ linePoint2, out PointXYZ intersetionPoint, out bool isParallel)
        {

            bool rtn = false;
            intersetionPoint = new PointXYZ();
            isParallel = false;
            HTuple hv_X = new HTuple(), hv_Y = new HTuple(), hv_Z = new HTuple();
            // Local control variables 

            HTuple hv_ObjectModel3D = new HTuple();
            HTuple hv_WindowHandle = new HTuple(), hv_ObjectModel3DOut = new HTuple();
            HTuple hv_PlaneParam = new HTuple();

            HTuple hv_A1 = new HTuple(), hv_B1 = new HTuple(), hv_C1 = new HTuple();
            HTuple hv_D1 = new HTuple(), hv_Norm1 = new HTuple();

            HTuple hv_Rx = new HTuple(), hv_Ry = new HTuple(), hv_HomMat3DIdentity = new HTuple();
            HTuple hv_HomMatRX = new HTuple(), hv_HomMatRot = new HTuple();
            HTuple hv_PoseRot = new HTuple(), hv_RxDeg = new HTuple();
            HTuple hv_RyDeg = new HTuple(), hv_RzDeg = new HTuple();
            HTuple hv_OM3DLeveled = new HTuple(), hv_p0x = new HTuple();
            HTuple hv_p0y = new HTuple(), hv_p0z = new HTuple(), hv_p1x = new HTuple();
            HTuple hv_p1y = new HTuple(), hv_p1z = new HTuple(), hv_dx = new HTuple();
            HTuple hv_dy = new HTuple(), hv_dz = new HTuple(), hv_ox = new HTuple();
            HTuple hv_oy = new HTuple(), hv_oz = new HTuple(), hv_denom = new HTuple();
            HTuple hv_t = new HTuple(), hv_Px = new HTuple(), hv_Py = new HTuple();
            HTuple hv_Pz = new HTuple(), hv_OnSegment = new HTuple();

            try
            {

                if (basePlanePointList != null && basePlanePointList.Count > 0)
                {
                    for (int i = 0; i < basePlanePointList.Count; i++)
                    {
                        PointXYZ pointXYZ = basePlanePointList[i];
                        hv_X[i] = pointXYZ.X;
                        hv_Y[i] = pointXYZ.Y;
                        hv_Z[i] = pointXYZ.Z;
                    }

                }


                //生成3D模型
                hv_ObjectModel3D.Dispose();
                HOperatorSet.GenObjectModel3dFromPoints(hv_X, hv_Y, hv_Z, out hv_ObjectModel3D);
                HOperatorSet.SetWindowAttr("background_color", "black");
                //HOperatorSet.OpenWindow(0, 0, 512, 512, 0, "visible", "", out hv_WindowHandle);
                //HDevWindowStack.Push(hv_WindowHandle);

                //拟合平面
                hv_ObjectModel3DOut.Dispose();
                HOperatorSet.FitPrimitivesObjectModel3d(hv_ObjectModel3D, (new HTuple("primitive_type")).TupleConcat(
                    "fitting_algorithm"), (new HTuple("plane")).TupleConcat("least_squares_tukey"),
                    out hv_ObjectModel3DOut);
                //获取法向量,Normal的前三个数值就是单位法向量

                hv_PlaneParam.Dispose();
                HOperatorSet.GetObjectModel3dParams(hv_ObjectModel3DOut, "primitive_parameter",
                    out hv_PlaneParam);
                ;

                //========= 1. 取两个平面的法向量 =========
                //平面1（基准）
                hv_A1.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_A1 = hv_PlaneParam.TupleSelect(
                        0);
                }
                hv_B1.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_B1 = hv_PlaneParam.TupleSelect(
                        1);
                }
                hv_C1.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_C1 = hv_PlaneParam.TupleSelect(
                        2);
                }

                hv_D1.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_D1 = hv_PlaneParam.TupleSelect(
                        3);
                }


                //两点 P0(p0x,p0y,p0z), P1(p1x,p1y,p1z)
                hv_p0x.Dispose();
                hv_p0x = linePoint1.X;
                hv_p0y.Dispose();
                hv_p0y = linePoint1.Y;
                hv_p0z.Dispose();
                hv_p0z = linePoint1.Z;

                hv_p1x.Dispose();
                hv_p1x = linePoint2.X;
                hv_p1y.Dispose();
                hv_p1y = linePoint2.Y;
                hv_p1z.Dispose();
                hv_p1z = linePoint2.Z;
                hv_dx.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_dx = hv_p1x - hv_p0x;
                }
                hv_dy.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_dy = hv_p1y - hv_p0y;
                }
                hv_dz.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_dz = hv_p1z - hv_p0z;
                }
                hv_ox.Dispose();
                hv_ox = new HTuple(hv_p0x);
                hv_oy.Dispose();
                hv_oy = new HTuple(hv_p0y);
                hv_oz.Dispose();
                hv_oz = new HTuple(hv_p0z);

                //后面完全同做法一
                hv_denom.Dispose();
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    hv_denom = ((hv_A1 * hv_dx) + (hv_B1 * hv_dy)) + (hv_C1 * hv_dz);
                }
                if ((int)(new HTuple(((hv_denom.TupleAbs())).TupleLess(1e-8))) != 0)
                {
                    //平行
                }
                else
                {
                    hv_t.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_t = (-((((hv_A1 * hv_ox) + (hv_B1 * hv_oy)) + (hv_C1 * hv_oz)) + hv_D1)) / hv_denom;
                    }
                    hv_Px.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_Px = hv_ox + (hv_t * hv_dx);
                    }
                    hv_Py.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_Py = hv_oy + (hv_t * hv_dy);
                    }
                    hv_Pz.Dispose();
                    using (HDevDisposeHelper dh = new HDevDisposeHelper())
                    {
                        hv_Pz = hv_oz + (hv_t * hv_dz);
                    }

                    if (hv_Px.Length > 0 && hv_Py.Length > 0 && hv_Pz.Length > 0)
                    {
                        intersetionPoint.X = hv_Px.D;
                        intersetionPoint.Y = hv_Py.D;
                        intersetionPoint.Z = hv_Pz.D;
                    }

                    //如果你要"线段"范围内才有交，再判 t∈[0,1]
                    if ((int)((new HTuple(hv_t.TupleGreaterEqual(0))).TupleAnd(new HTuple(hv_t.TupleLessEqual(
                        1)))) != 0)
                    {
                        hv_OnSegment.Dispose();
                        hv_OnSegment = 1;
                        isParallel = false;
                    }
                    else
                    {
                        hv_OnSegment.Dispose();
                        hv_OnSegment = 0;
                        isParallel = true;
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
            }


            hv_X.Dispose();
            hv_Y.Dispose();
            hv_Z.Dispose();
            hv_ObjectModel3D.Dispose();
            hv_WindowHandle.Dispose();
            hv_ObjectModel3DOut.Dispose();
            hv_PlaneParam.Dispose();

            hv_A1.Dispose();
            hv_B1.Dispose();
            hv_C1.Dispose();

            hv_D1.Dispose();
            hv_Norm1.Dispose();
            hv_Rx.Dispose();
            hv_Ry.Dispose();
            hv_HomMat3DIdentity.Dispose();
            hv_HomMatRX.Dispose();
            hv_HomMatRot.Dispose();
            hv_PoseRot.Dispose();
            hv_RxDeg.Dispose();
            hv_RyDeg.Dispose();
            hv_RzDeg.Dispose();
            hv_OM3DLeveled.Dispose();
            hv_p0x.Dispose();
            hv_p0y.Dispose();
            hv_p0z.Dispose();
            hv_p1x.Dispose();
            hv_p1y.Dispose();
            hv_p1z.Dispose();
            hv_dx.Dispose();
            hv_dy.Dispose();
            hv_dz.Dispose();
            hv_ox.Dispose();
            hv_oy.Dispose();
            hv_oz.Dispose();
            hv_denom.Dispose();
            hv_t.Dispose();
            hv_Px.Dispose();
            hv_Py.Dispose();
            hv_Pz.Dispose();
            hv_OnSegment.Dispose();




            return rtn;
        }


        public bool AffineTransPoint_3d(HTuple hom_3D, PointXYZ basePoint, out PointXYZ tragetPoint)
        {
            bool rtn = false;
            tragetPoint = new PointXYZ();

            HTuple hTupleX = new HTuple(), hTupleY = new HTuple(), hTupleZ = new HTuple();
            try
            {
                HOperatorSet.AffineTransPoint3d(hom_3D, basePoint.X, basePoint.Y, basePoint.Z, out hTupleX, out hTupleY, out hTupleZ);
                if (hTupleX.Length > 0 && hTupleY.Length > 0 && hTupleZ.Length > 0)
                {
                    tragetPoint = new PointXYZ(hTupleX.D, hTupleY.D, hTupleZ.D);
                    rtn = true;
                }
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                hTupleX.Dispose();
                hTupleY.Dispose();
                hTupleZ.Dispose();
            }

            return rtn;
        }

        /// <summary>
        /// 获取3D矩阵
        /// </summary>
        /// <param name="rx">rx角度（度）</param>
        /// <param name="ry">ry角度（度）</param>
        /// <returns>3D矩阵</returns>
        public HTuple GetHom_3D(double rx, double ry)
        {
            HTuple homMat3DIdentity = new HTuple();
            HTuple HomMatRX = new HTuple();
            HTuple HomMatRot = new HTuple();
            HTuple hv_xrad = new HTuple();
            HTuple hv_yrad = new HTuple();
            try
            {
                HOperatorSet.TupleRad(rx, out hv_xrad);
                HOperatorSet.TupleRad(ry, out hv_yrad);
                HOperatorSet.HomMat3dIdentity(out homMat3DIdentity);
                HOperatorSet.HomMat3dRotate(homMat3DIdentity, hv_xrad, "x", 0, 0, 0, out HomMatRX);
                HOperatorSet.HomMat3dRotate(HomMatRX, hv_yrad, "y", 0, 0, 0, out HomMatRot);
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                homMat3DIdentity.Dispose();
                HomMatRX.Dispose();
                HomMatRot.Dispose();
            }

            return HomMatRot;
        }
        public double GetProductAngle(PointF p1, PointF p2)
        {
            HOperatorSet.AngleLx(p1.Y, p1.X, p2.Y, p2.X, out HTuple rad);
            HOperatorSet.TupleDeg(rad, out HTuple deg);
            double angle = 90 + deg.D;
            if (angle > 180) angle -= 360;
            if (angle <= -180) angle += 360;
            return angle;
        }

    }
}