/************************************************************************
 * 项目名称 :  Mars.SP.Vision.Core
 * 项目描述 :     
 * 类 名 称 :  CoordConverterHelper
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/7/9 15:19:22
 * 更新时间 :  2025/7/9 15:19:22
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.Core;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.Vision.Core
{
    public static class CoordConverterHelper
    {
        //public static PointXYR CoordConverterAImg2BImg2BRuler(CoordConverterCamFusionHalcon convertAImg2BImg2, CoordConverterHalcon calibB2Ruler, PointXYR pointImgA)
        //{
        //    PointXYR point = new PointXYR();
        //    PointXYR pointF = convertAImg2BImg2.TransformPoint(pointImgA);
        //    PointXYR basePoint = new PointXYR(convertAImg2BImg2.BasePoint.X, convertAImg2BImg2.BasePoint.Y, convertAImg2BImg2.BasePoint.R);
        //    point = calibB2Ruler.ImgToRuler(basePoint, pointF);
        //    return point;
        //}

        public static InsPoint CoordConverterAImg2BImg2BRuler(CoordConverterCamFusionHalcon convertAImg2BImg2, CoordConverterHalcon calibB2Ruler, PointF pointImgA)
        {
            InsPoint point = new InsPoint();
            PointF pointF = convertAImg2BImg2.TransformPoint(new InsPoint(pointImgA.X, pointImgA.Y));
            InsPoint basePoint = new InsPoint(convertAImg2BImg2.BasePoint.X, convertAImg2BImg2.BasePoint.Y);
            point = calibB2Ruler.ImgToRuler(basePoint, pointF);
            return point;
        }
    }
}