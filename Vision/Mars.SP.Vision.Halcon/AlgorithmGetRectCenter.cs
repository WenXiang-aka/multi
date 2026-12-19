/************************************************************************
 * 项目名称 :  Mars.SP.Machine
 * 项目描述 :     
 * 类 名 称 :  AlgorithmGetRectCenter
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/8/1 13:57:12
 * 更新时间 :  2025/8/1 13:57:12
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using HalconDotNet;
using Mars.SP.Core;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using Mars.SP.Vision.Core;
using Mars.SP.Vision.Halcon;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mars.SP.Vision.Halcon
{
    public class AlgorithmGetRectCenter : AlgorithmGetRectCenterParam
    {
        public override string TypeName => "形状模板+多条线段";
        public AlgorithmGetRectCenter() { }
        public FindLineParameter FindLineParam { get; set; } = new FindLineParameter();


        public List<bool> LineForwardDirectionAngleList = new List<bool> { false, true };
        public List<int> IndexLineList = new List<int>() { 0, 2 };
        public void Initialize()
        {
            Params.Clear();
            base.Ini();
        }

        public override void SetHalconAlgorParam()
        {
            MHalcon.FindModelParam = FindModelParam;
            MHalcon.FindLineParam = FindLineParam;
        }

        public override void GetFeaturePoint(HTuple window, HObject image, out double centerX, out double centerY, out double phi)
        {
            centerX = 0;
            centerY = 0;
            phi = 0;
            string paramPath = AlgorParamPath; // 参数路径
            double x = 0, y = 0, phi1 = 0;
            double geometryImgCenterR = 0;
            int waitTime = this.IsManualAction ? 0 : 10000;// 等待时间
            InsPoint insPoint = new InsPoint();
            HTuple hv_LineList = new HTuple();
            this.SetHalconAlgorParam();
            MHalcon.IsOnlyUseModel = this.IsOnlyModel.Value;
            if (this.IsManualAction)
            {
                Task.Run(() =>
                {
                    MHalcon.GetRectCenterByModelAndLine(window, image, paramPath, "",
                   this.IsDrawInspectRect.Value, this.IsSetModel.Value, this.IsDrawLineRoi.Value,
                   true, (int)this.LineNum.Value, this.IsLineClose.Value, this.IndexLineList, LineForwardDirectionAngleList,
                    out List<PointF> pointFs, out hv_LineList, out x, out y, out phi1);
                }).Wait(waitTime);
            }
            else
            {
                //Task.Run(() =>
                //{
                    MHalcon.GetRectCenterByModelAndLine(window, image, paramPath, "",
                  this.IsDrawInspectRect.Value, this.IsSetModel.Value, this.IsDrawLineRoi.Value,
                  true, (int)this.LineNum.Value, this.IsLineClose.Value, this.IndexLineList, LineForwardDirectionAngleList,
                   out List<PointF> pointFs, out hv_LineList, out x, out y, out phi1);
                //}).Wait(waitTime);
            }

            if (x == 0 && y == 0 && phi1 == 0)
            {
                return;
            }

            if (!this.IsConverter.Value)
            {
                phi = phi1;
                centerX = x;
                centerY = y;

                HOperatorSet.TupleDeg(phi, out HTuple deg3);
                MHalcon.disp_message(window, $" X:{centerX:F3} Y:{centerY:F3} Phi:{deg3.D:F3}", "window", 12, 12, "green", "true");
                deg3.Dispose();
                return;
            } 
           
            List<InsPoint> insPoints = new List<InsPoint>();
            List<PointF> filmLinePoints = new List<PointF>();
            for (int i = 0; i < (hv_LineList.Length / 4); i++)
            {
                filmLinePoints.Add(new PointF((float)hv_LineList[i * 4 + 1].D, (float)hv_LineList[i * 4].D));
                filmLinePoints.Add(new PointF((float)hv_LineList[i * 4 + 3].D, (float)hv_LineList[i * 4 + 2].D));
            }
            hv_LineList.Dispose();
            if (IsFushionConverter.Value)
            {
                insPoint = CoordConverterHelper.CoordConverterAImg2BImg2BRuler(CoordConverterCamFusionHalcon, TragetConverterHalcon,
                   new PointF((float)x, (float)y));


                for (int j = 0; j < filmLinePoints.Count; j++)
                {
                    var pointXY = CoordConverterHelper.CoordConverterAImg2BImg2BRuler(CoordConverterCamFusionHalcon, TragetConverterHalcon,
                      filmLinePoints[j]);
                    insPoints.Add(new InsPoint(pointXY.x, pointXY.y));
                }
            }
            else
            {
                InsPoint currentTpPos = new InsPoint(this.CurrentTpPos.X, this.CurrentTpPos.Y);
                insPoint = SelfConverterHalcon.ImgToRuler(currentTpPos, new PointF((float)x, (float)y));

                for (int j = 0; j < filmLinePoints.Count; j++)
                {
                    var pointXY = SelfConverterHalcon.ImgToRuler(currentTpPos, filmLinePoints[j]);
                    insPoints.Add(new InsPoint(pointXY.x, pointXY.y));
                }
               
            }

            HTuple angle1 = new HTuple();
            HTuple angle2 = new HTuple();
            if (insPoints.Count >= 6 && LineForwardDirectionAngleList.Count == 2)
            {

                if (LineForwardDirectionAngleList[0])
                    HOperatorSet.AngleLx(insPoints[0].y, insPoints[0].x,
                    insPoints[1].y, insPoints[1].x, out angle1);
                else
                {
                    HOperatorSet.AngleLx(insPoints[1].y, insPoints[1].x,
                    insPoints[0].y, insPoints[0].x, out angle1);
                }

                if (LineForwardDirectionAngleList[1])
                {
                    HOperatorSet.AngleLx(insPoints[4].y, insPoints[4].x,
                  insPoints[5].y, insPoints[5].x, out angle2);
                }
                else
                {
                    HOperatorSet.AngleLx(insPoints[5].y, insPoints[5].x,
                  insPoints[4].y, insPoints[4].x, out angle2);
                }


            }
            else if (insPoints.Count >= 2 && LineForwardDirectionAngleList.Count == 1)
            {
                if(LineForwardDirectionAngleList[0])
                    HOperatorSet.AngleLx(insPoints[0].y, insPoints[0].x,
                    insPoints[1].y, insPoints[1].x, out angle1);
                else
                {
                    HOperatorSet.AngleLx(insPoints[1].y, insPoints[1].x,
                    insPoints[0].y, insPoints[0].x, out angle1);
                }
            }

            if (angle2.Length > 0 && angle1.Length > 0)
                geometryImgCenterR = (angle2.D + angle1.D) / 2;
            else if (angle1.Length > 0)
                geometryImgCenterR = angle1.D;

            HTuple deg, deg1;
            HOperatorSet.TupleDeg(geometryImgCenterR, out deg1);
            HOperatorSet.TupleDeg(phi1, out deg);
            deg.Dispose();
            deg1.Dispose();
            angle1.Dispose();
            angle2.Dispose();

            phi = geometryImgCenterR;
            if (this.IsOnlyModel.Value) phi = phi1;
            centerX = insPoint.x;
            centerY = insPoint.y;
            HOperatorSet.TupleDeg(phi, out HTuple deg2);
            MHalcon.disp_message(window, $" X:{centerX:F3} Y:{centerY:F3} Phi:{deg2.D:F3}", "image", 12, 12, "green", "true");
            deg2.Dispose();
        }
    }
}