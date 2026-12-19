/************************************************************************
 * 项目名称 :  Mars.SP.Vision.Core
 * 项目描述 :     
 * 类 名 称 :  CoordConverterHalcon
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/7/1 16:11:57
 * 更新时间 :  2025/7/1 16:11:57
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using HalconDotNet;
using Mars.SP.Core;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mars.SP.Vision.Core
{
    public class CoordConverterHalcon : CoordConverter
    {
        public PointXYZR BasePoint => this._calibBase.CalibBasePoint;
        public CoordConverterHalcon()
        {
            HOperatorSet.HomMat2dIdentity(out hv_HomMat2D);
            this.SetHomMat2D(hv_HomMat2D.DArr);
        }
        private float _pixelsPerMM = 1.0f;
        public override float PixelsPerMM
        {
            get { return _pixelsPerMM; }
            protected set { this._pixelsPerMM = value; }
        }

        protected HTuple hv_HomMat2D = new HTuple();
        protected HTuple hv_HomMat2DInvert = new HTuple();
        protected HTuple hv_Sx = new HTuple(), hv_Sy = new HTuple();
        protected HTuple hv_Phi = new HTuple(), hv_Theta = new HTuple();
        protected HTuple hv_Tx = new HTuple(), hv_Ty = new HTuple();
        protected HTuple hv_Sx1 = new HTuple(), hv_Sy1 = new HTuple();
        protected HTuple hv_Phi1 = new HTuple(), hv_Theta1 = new HTuple();
        protected HTuple hv_Tx1 = new HTuple(), hv_Ty1 = new HTuple();

        private CalibCamExHalcon _camExHalcon = new CalibCamExHalcon();

        [XmlIgnore]
        protected override CalibCamBase _calibBase
        {
            get { return _camExHalcon; }
            set { this._camExHalcon = (CalibCamExHalcon)value; }
        }

        public override bool Initialize(string calibName)
        {
            bool rtn = false;

            //if (string.IsNullOrEmpty(calibPath))
            //{
            //    throw new ArgumentException("Calibration path cannot be null or empty.", nameof(calibPath));
            //}

            _calibBase.Name = calibName;
            if (!_calibBase.Load(out ICalib calibBase))
            {
                throw new Exception("Failed to load calibration data.");
            }
            //HOperatorSet.ReadTuple(calibPath, out hv_HomMat2D);
            this._calibBase = calibBase as CalibCamExHalcon;

            this.IsFixedCam = this._calibBase.IsFixedCam;
            hv_HomMat2D = this._camExHalcon.HomArr;
            if (hv_HomMat2D.Length > 0)
            {
                //HOperatorSet.HomMat2dIdentity(out hv_HomMat2D);//hrj0717
                HOperatorSet.HomMat2dInvert(hv_HomMat2D, out hv_HomMat2DInvert);
                HOperatorSet.HomMat2dToAffinePar(hv_HomMat2D, out hv_Sx, out hv_Sy, out hv_Phi,
                   out hv_Theta, out hv_Tx, out hv_Ty);
                PixelsPerMM = (float)hv_Sx.D;
            }


            rtn = true;

            return rtn;
        }

        public override void Dispose()
        {
            hv_HomMat2D.Dispose();
            hv_HomMat2DInvert.Dispose();
            hv_Sx.Dispose();
            hv_Phi.Dispose();
            hv_Tx.Dispose();
            hv_Sy.Dispose();
            hv_Theta.Dispose();
            hv_Ty.Dispose();
        }

        public override void SetHomMat2D(double[] HomArr)
        {
            this.hv_HomMat2D = new HTuple(HomArr);
            HOperatorSet.HomMat2dInvert(hv_HomMat2D, out hv_HomMat2DInvert);
        }

        /// <summary>
        /// A到B
        /// </summary>
        /// <param name="point"></param>
        /// <returns></returns>
        public override PointF TransformPoint(InsPoint point)
        {
            PointF pointT = new PointF();
            HTuple px = new HTuple(point.x);
            HTuple py = new HTuple(point.y);
            HTuple hv_Qx = new HTuple();
            HTuple hv_Qy = new HTuple();

            try
            {
                HOperatorSet.AffineTransPoint2d(hv_HomMat2D, px, py, out hv_Qx, out hv_Qy);
                pointT.X = (float)(hv_Qx.D);
                pointT.Y = (float)(hv_Qy.D);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                px.Dispose();
                py.Dispose();
                hv_Qx.Dispose();
                hv_Qy.Dispose();
            }

            return pointT;
        }

        public override PointXYR TransformPoint(PointXYR point)
        {
            PointXYR pointT = new PointXYR();
            HTuple px = new HTuple(point.X);
            HTuple py = new HTuple(point.Y);
            HTuple hv_Qx = new HTuple();
            HTuple hv_Qy = new HTuple();

            try
            {
                HOperatorSet.AffineTransPoint2d(hv_HomMat2D, px, py, out hv_Qx, out hv_Qy);
                HOperatorSet.HomMat2dToAffinePar(hv_HomMat2D, out hv_Sx1, out hv_Sy1, out hv_Phi1,
              out hv_Theta1, out hv_Tx1, out hv_Ty1);
                pointT.X = hv_Qx.D;
                pointT.Y = hv_Qy.D;
                pointT.R = point.R + hv_Phi1;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                px.Dispose();
                py.Dispose();
                hv_Qx.Dispose();
                hv_Qy.Dispose();
            }

            return pointT;
        }

        /// <summary>
        ///  B到A
        /// </summary>
        /// <param name="invPoint"></param>
        /// <returns></returns>
        public override InsPoint InvTransformPoint(PointF invPoint)
        {
            InsPoint point = new InsPoint();
            HTuple px = new HTuple(invPoint.X);
            HTuple py = new HTuple(invPoint.Y);
            HTuple hv_Qx = new HTuple();
            HTuple hv_Qy = new HTuple();

            try
            {
                HOperatorSet.AffineTransPoint2d(hv_HomMat2DInvert, px, py, out hv_Qx, out hv_Qy);
                HOperatorSet.HomMat2dToAffinePar(hv_HomMat2D, out hv_Sx1, out hv_Sy1, out hv_Phi1, out hv_Theta1, out hv_Tx1, out hv_Ty1);
                point.x = (float)(hv_Qx.D);
                point.y = (float)(hv_Qy.D);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                px.Dispose();
                py.Dispose();
                hv_Qx.Dispose();
                hv_Qy.Dispose();
            }

            return point;
        }

        public override PointXYR InvTransformPoint(PointXYR invPoint)
        {
            PointXYR point = new PointXYR();
            HTuple px = new HTuple(invPoint.X);
            HTuple py = new HTuple(invPoint.Y);
            HTuple hv_Qx = new HTuple();
            HTuple hv_Qy = new HTuple();

            try
            {
                HOperatorSet.AffineTransPoint2d(hv_HomMat2DInvert, px, py, out hv_Qx, out hv_Qy);
                HOperatorSet.HomMat2dToAffinePar(hv_HomMat2DInvert, out hv_Sx1, out hv_Sy1, out hv_Phi1,
             out hv_Theta1, out hv_Tx1, out hv_Ty1);
                point.X = hv_Qx.D;
                point.Y = hv_Qy.D;
                point.R = invPoint.R + hv_Phi1;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                px.Dispose();
                py.Dispose();
                hv_Qx.Dispose();
                hv_Qy.Dispose();
            }

            return point;
        }
        public override PointF RulerToImg(InsPoint currentRulerPoint, InsPoint transPoint)
        {
            float x = transPoint.x - currentRulerPoint.x;
            float y = transPoint.y - currentRulerPoint.y;
            PointF pointF = this.TransformPoint(new InsPoint(x, y));
            return pointF;
        }

        public override InsPoint ImgToRuler(InsPoint currentRulerPoint, PointF imgPoint)
        {
            if (this.IsFixedCam) //return ImgToRulerAtCalibPos(imgPoint);
            {
                //hrj260703
                currentRulerPoint = new InsPoint(this._calibBase.CalibBasePoint.X, this._calibBase.CalibBasePoint.Y);
            }
            PointF point = _calibBase.GetPoint0AtCenterImage(imgPoint);
            InsPoint insPoint = this.InvTransformPoint(point);
            InsPoint insPoint1 = new InsPoint(0, 0);
            //if (this.IsFixedCam)
            //{
            //    insPoint1.x = currentRulerPoint.x + insPoint.x;
            //    insPoint1.y = currentRulerPoint.y + insPoint.y;
            //    return insPoint1;
            //}
            //else
            //{
            //    insPoint1.x = currentRulerPoint.x - insPoint.x;
            //    insPoint1.y = currentRulerPoint.y - insPoint.y;
            //    return insPoint1;
            //}
            //insPoint.x = currentRulerPoint.x - insPoint.x;
            //insPoint.y = currentRulerPoint.y - insPoint.y;
            HOperatorSet.HomMat2dToAffinePar(hv_HomMat2DInvert, out hv_Sx1, out hv_Sy1, out hv_Phi1,
                out hv_Theta1, out hv_Tx1, out hv_Ty1);
            HOperatorSet.HomMat2dIdentity(out HTuple homMat2DIdentity);
            HOperatorSet.HomMat2dRotate(homMat2DIdentity, this.hv_Phi1, 0, 0, out HTuple homMat2DRotate);
            HOperatorSet.AffineTransPoint2d(homMat2DRotate, insPoint.x, insPoint.y, out HTuple qx, out HTuple qy);

            insPoint1.x = currentRulerPoint.x + (float)qx.D;
            insPoint1.y = currentRulerPoint.y + (float)qy.D;
            //hrj260725
            return insPoint1;
        }

        public InsPoint ImgToRulerAtCalibPos(PointF imgPoint)
        {
            PointF point = _calibBase.GetPoint0AtCenterImage(imgPoint);
            InsPoint insPoint = this.InvTransformPoint(point);
            //insPoint.x = currentRulerPoint.x - insPoint.x;
            //insPoint.y = currentRulerPoint.y - insPoint.y;
            HOperatorSet.HomMat2dToAffinePar(hv_HomMat2DInvert, out hv_Sx1, out hv_Sy1, out hv_Phi1,
                out hv_Theta1, out hv_Tx1, out hv_Ty1);
            HOperatorSet.HomMat2dIdentity(out HTuple homMat2DIdentity);
            HOperatorSet.HomMat2dRotate(homMat2DIdentity, this.hv_Phi1, 0, 0, out HTuple homMat2DRotate);
            HOperatorSet.AffineTransPoint2d(homMat2DRotate, insPoint.x, insPoint.y, out HTuple qx, out HTuple qy);

            InsPoint insPoint1 = new InsPoint(0, 0);
            insPoint1.x = (float)qx.D + (float)this._calibBase.CalibBasePoint.X;
            insPoint1.y = (float)qy.D + (float)this._calibBase.CalibBasePoint.Y;
            return insPoint1;
        }
    }
}