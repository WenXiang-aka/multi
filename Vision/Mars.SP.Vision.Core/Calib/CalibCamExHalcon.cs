/************************************************************************
 * 项目名称 :  Mars.SP.Vision.Core
 * 项目描述 :     
 * 类 名 称 :  CalibHalcon
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/7/1 17:04:30
 * 更新时间 :  2025/7/1 17:04:30
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using HalconDotNet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mars.SP.Vision.Core
{
    public class CalibCamExHalcon : CalibCamBase
    {
        public CalibCamExHalcon() 
        { 
        }
        protected HTuple hv_px = new HTuple(), hv_py = new HTuple();
        protected HTuple hv_qx = new HTuple(), hv_qy = new HTuple();
    
        protected HTuple hv_Sx = new HTuple(), hv_Sy = new HTuple();
        protected HTuple hv_Phi = new HTuple(), hv_Theta = new HTuple();
        protected HTuple hv_Tx = new HTuple(), hv_Ty = new HTuple();

        [XmlIgnore]
        public HTuple hv_HomMat2D = new HTuple();

        [XmlIgnore]
        public HTuple hv_HomMat2DInvert = new HTuple();
        public override void Dispose()
        {
            hv_px.Dispose();
            hv_py.Dispose();
            hv_qx.Dispose();
            hv_qy.Dispose();
            hv_HomMat2D.Dispose();
            hv_HomMat2DInvert.Dispose();
        }

        public override bool Load(string filePath,out ICalib calibBase)
        {

            bool rtn = base.Load(filePath,out calibBase);
            CalibCamExHalcon calibHalcon = calibBase as CalibCamExHalcon;
            return rtn;
        }

        public override bool Save()
        {
            //HOperatorSet.HomMat2dIdentity(out hv_HomMat2D);
            HomArr = hv_HomMat2D.ToDArr();
            this.hv_HomMat2D = new HTuple(HomArr);
            return base.Save();
        }

        public override bool SaveCalibFile(string filePath)
        {
            bool rtn = false;
            try
            {
                HOperatorSet.WriteTuple(hv_HomMat2D, filePath);
                rtn = true;
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return rtn;
        }

        public override bool VectorToHomMat2d( List<PointF> pointsRule, List<PointF> pointsImg, bool isClearZero = false, PointF zeroImgPointF = default)
        {
            bool rtn = false;
            HTuple deg = new HTuple();
            try
            {
                if (pointsRule.Count > 3 && pointsRule.Count == pointsImg.Count)
                {
                    this.PointsRule = pointsRule;
                    this.PointsImg = pointsImg;
                    hv_px.Dispose();
                    hv_py.Dispose();
                    hv_qx.Dispose();
                    hv_qy.Dispose();
                    hv_px = new HTuple();
                    hv_py = new HTuple();
                    hv_qx = new HTuple();
                    hv_qy = new HTuple(); 
                    deg.Dispose();
                    for (int i = 0; i < pointsRule.Count; i++)
                    {
                        hv_px.Append(pointsRule[i].X);
                        hv_py.Append(pointsRule[i].Y);
                      
                    }
                    for (int i = 0; i < pointsImg.Count; i++)
                    {
                        PointF point = this.GetPoint0AtCenterImage(pointsImg[i]);
                        hv_qx.Append(point.X);
                        hv_qy.Append(point.Y);
                    }

                    HOperatorSet.VectorToHomMat2d(hv_px, hv_py, hv_qx, hv_qy, out hv_HomMat2D);
                    HTuple qx;
                    HTuple qy;
                    HOperatorSet.HomMat2dInvert(hv_HomMat2D, out hv_HomMat2DInvert);
                    HOperatorSet.HomMat2dToAffinePar(hv_HomMat2DInvert, out hv_Sx, out hv_Sy, out hv_Phi,
                           out hv_Theta, out hv_Tx, out hv_Ty);
                    //PointF zeroImgPoint = this.GetPoint0AtCenterImage(zeroImgPointF);
                    HOperatorSet.AffineTransPoint2d(hv_HomMat2DInvert, new HTuple(zeroImgPointF.X), new HTuple(zeroImgPointF.Y), out qx, out qy);
                    this.CalibBasePoint.X= (float)qx.D;
                    this.CalibBasePoint.Y= (float)qy.D;


                    if (isClearZero)
                    {
                        hv_px.Dispose();
                        hv_py.Dispose();
                        hv_px = new HTuple();
                        hv_py = new HTuple();
                        for (int i = 0; i < pointsRule.Count; i++)
                        {
                            hv_px.Append(pointsRule[i].X - qx.D);
                            hv_py.Append(pointsRule[i].Y - qy.D);

                        }

                        HOperatorSet.VectorToHomMat2d(hv_px, hv_py, hv_qx, hv_qy, out hv_HomMat2D);
                        HOperatorSet.HomMat2dInvert(hv_HomMat2D, out hv_HomMat2DInvert);
                        HOperatorSet.HomMat2dToAffinePar(hv_HomMat2DInvert, out hv_Sx, out hv_Sy, out hv_Phi,
                           out hv_Theta, out hv_Tx, out hv_Ty);

                    }

                    this.PointsRulerOffset.Clear();
                    for (int i = 0; i < hv_qx.Length; i++)
                    {
                        HTuple qx1 = new HTuple();
                        HTuple qy1 = new HTuple();
                        HOperatorSet.AffineTransPoint2d(hv_HomMat2DInvert, hv_qx[i], hv_qy[i], out qx1, out qy1);
                        this.PointsRulerOffset.Add(new PointF((float)(hv_px[i].D - qx1.D), (float)(hv_py[i].D - qy1.D)));
                        qx1.Dispose();
                        qy1.Dispose();  
                    }

                    List<PointF> pointFs = new List<PointF>();
                    List<double> offsetList = new List<double>();
                    PointsRulerOffset.ForEach(p =>
                    {
                        float x = Math.Abs(p.X);
                        float y = Math.Abs(p.Y);
                        pointFs.Add(new PointF(x, y));
                        offsetList.Add(Math.Sqrt(x * x + y * y));
                    });

                    float maxX = PointsRulerOffset.Max(p => p.X) - PointsRulerOffset.Min(p => p.X);
                    float maxY = PointsRulerOffset.Max(p => p.Y) - PointsRulerOffset.Min(p => p.Y);
                    this.MaxRulerXError = maxX;
                    this.MaxRulerYError = maxY;
                    this.MaxDisRulerError = pointFs.Max(p => Math.Sqrt(p.X * p.X + p.Y * p.Y));
                    this.AverageRulerXError = pointFs.Average(p => p.X);
                    this.AverageRulerYError = pointFs.Average(p => p.Y);
                    this.AverageDisRulerError = offsetList.Average();

                    if (hv_Sx.Length > 0) this.Sx = hv_Sx.D;
                    if (hv_Sy.Length > 0) this.Sy = hv_Sy.D;
                    if (hv_Phi.Length > 0) HOperatorSet.TupleDeg(hv_Phi.D, out deg);
                    if (deg.Length > 0) this.Phi = deg.D;
                    if (hv_Tx.Length > 0) this.Tx = hv_Tx.D;
                    if (hv_Ty.Length > 0) this.Ty = hv_Ty.D;
                    deg.Dispose();

                    HomArr = hv_HomMat2D.ToDArr();
                    rtn = true;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                hv_px.Dispose();
                hv_py.Dispose();
                hv_qx.Dispose();
                hv_qy.Dispose();
                deg.Dispose();
            }

            return rtn;
        }
    }
}