/************************************************************************
 * 项目名称 :  Mars.SP.Vision.Core.CoordConverter
 * 项目描述 :     
 * 类 名 称 :  RotationCenterPosConverter
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/7/11 11:08:22
 * 更新时间 :  2025/7/11 11:08:22
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using HalconDotNet;
using Mars.SP.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.Vision.Core
{
    public class CenterPosConverter : IDisposable
    {
        public void Dispose()
        {
            throw new NotImplementedException();
        }

        private CalibCenter CalibBase = new CalibCenter();

        public bool Initialize(string calibName)
        {
            bool rtn = false;

            CalibBase.Name = calibName;
            if (!CalibBase.Load(out ICalib calibBase))
            {
                throw new Exception("Failed to load calibration data.");
            }
            CalibBase = calibBase as CalibCenter;
            rtn = true;
            return rtn;
        }

        /// <summary>
        /// 获取吸头旋转中心
        /// </summary>
        /// <param name="currentPoint">当前相机中心点ruler坐标（当前坐标）</param>
        /// <returns></returns>
        public InsPoint GetRotationCenter(InsPoint currentPoint)
        {
            float x = currentPoint.x + this.CalibBase.Camera2RotationCenterOffset.X;
            float y = currentPoint.y + this.CalibBase.Camera2RotationCenterOffset.Y;
            return new InsPoint(x, y); 
        }

        public InsPoint GetSuckMoveToCurrentPos(InsPoint currentPoint)
        {
            float x = currentPoint.x - this.CalibBase.Camera2RotationCenterOffset.X;
            float y = currentPoint.y - this.CalibBase.Camera2RotationCenterOffset.Y;
            return new InsPoint(x, y);
        }

        /// <summary>
        /// 获取吸嘴几何中心
        /// </summary>
        /// <param name="currentRotationPoint">当前吸嘴旋转中心位置</param>
        /// <param name="angle">旋转角度</param>
        /// <returns>旋转后的吸头几何中心位置和几何角度）</returns>
        public PointXYR GetGeometryCenterByRotationCenter(PointXYR currentRotationPoint, double angle, bool isDependSucker = false)
        {
            double aixsRBaseAngle = this.CalibBase.GeometryCalibBasePoint.R; //标定时基准角度转弧度
            double baseAngle = this.CalibBase.GeometryCalibAngle;
            double offsetX = this.CalibBase.Geometry2RotationCenterOffset.X;
            double offsetY = this.CalibBase.Geometry2RotationCenterOffset.Y;
            double geometryX = currentRotationPoint.X + offsetX;
            double geometryY = currentRotationPoint.Y + offsetY;
            double offsetr = this.CalibBase.Geometry2RotationCenterOffset.R;//默认为0
            HTuple hv_HomMat2DIdentity = new HTuple();
            HTuple hv_HomMat2DRotate = new HTuple();
            HTuple x = new HTuple(), y = new HTuple();
            PointXYR point = new PointXYR();
            try
            {
                double currentSuckerAngle = angle - this.CalibBase.GeometryCalibAngle;
                //double currentSuckerAngle = angle < 0 ?
                //    angle + this.CalibBase.GeometryCalibAngle :
                //    angle - this.CalibBase.GeometryCalibAngle; //当前吸嘴角度
                HOperatorSet.TupleDeg(angle, out HTuple deg1);
                HOperatorSet.TupleDeg(this.CalibBase.GeometryCalibAngle, out HTuple deg2);
                HOperatorSet.TupleDeg(currentSuckerAngle, out HTuple deg3);
                angle = isDependSucker ? currentSuckerAngle : angle;

                //旋转,绕一个点选择后的坐标
                HOperatorSet.HomMat2dIdentity(out hv_HomMat2DIdentity);
                //angle = isDependSucker?angle - new HTuple(baseAngle).TupleRad().D: angle;
         
                HOperatorSet.HomMat2dRotate(hv_HomMat2DIdentity, new HTuple(-angle), currentRotationPoint.X, currentRotationPoint.Y,
                    out hv_HomMat2DRotate);
                HOperatorSet.AffineTransPoint2d(hv_HomMat2DRotate,
                    new HTuple(geometryX), new HTuple(geometryY), out x, out y);
                point = new PointXYR(x - currentRotationPoint.X, y - currentRotationPoint.Y, angle);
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

            return point;
        }

        /// <summary>
        /// 获取当前吸嘴几何中心（相机坐标系下）
        /// </summary>
        /// <param name="currentPoint">当前轴xyr坐标</param>
        /// <param name="angle">目标角度</param>
        /// <param name="isDependSucker"></param>
        /// <returns>当前吸嘴XY坐标（相机坐标系下）</returns>
        public PointXYR GetGeometryCenterByCurrentPos(PointXYR currentPoint, double angle, bool isDependSucker = false)
        {
            InsPoint insPoint = GetRotationCenter(new InsPoint(currentPoint.X, currentPoint.Y));
            return GetGeometryCenterByRotationCenter(new PointXYR(insPoint.x, insPoint.y, 0), 
                angle, isDependSucker);
        }

        public double GeometryCalibAngleRad => this.CalibBase.GeometryCalibAngle;
    }
}
