/************************************************************************
 * 项目名称 :  Mars.SP.Vision.Core
 * 项目描述 :     
 * 类 名 称 :  CalibRotationCenter
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/7/11 10:45:12
 * 更新时间 :  2025/7/11 10:45:12
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.Common;
using Mars.SP.Vision.Core.Calib;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.Vision.Core
{
    public class CalibCenter : CalibBase
    {
        public CalibCenter() { }
        public override string Name { get; set; } = "CalibRotationCenter";

        /// <summary>
        /// 吸嘴旋转中心到吸嘴几何中心距离 (几何中心-旋转中心)
        /// </summary>
        public PointXYR Geometry2RotationCenterOffset {  get; set; }

        /// <summary>
        /// 相机中心到吸头旋转中心的距离,吸头中心-相机中心
        /// </summary>
        public PointF Camera2RotationCenterOffset { get; set; }

        public PointF RotationCenter {  get; set; }
        public PointF GeometryCenter {  get; set; }

        /// <summary>
        /// 吸头旋转中心到标定时基准点的偏移量（旋转中心-当前坐标）
        /// </summary>
        public PointF CalibBasePos2RotationCenterOffset { get; set; }

        /// <summary>
        /// 吸头标定时几何基准角度(弧度)
        /// </summary>
        public double GeometryCalibAngle { get; set; }
        
        /// <summary>
        /// 标定起始点轴位置
        /// </summary>
        public PointXYZR GeometryCalibBasePoint { get; set; }
        public override string CalibFilePath
        {
            get
            {
                string s = CalibManager.Instance.CalibRotationCenterPath;
                if (!Directory.Exists(s)) Directory.CreateDirectory(s);
                return Path.Combine(s, this.Name);
            }
        }

        public override bool Load(string path, out ICalib calib)
        {
            // return base.Load(path, out calib);
            if (!File.Exists(path))
                path = Path.Combine(CalibManager.Instance.CalibRotationCenterConfigPath, this.Name);
            if (File.Exists(path))
            {
                calib = SerializeHelper.Load<CalibCenter>(this.GetType(), path);
                CalibCenter calibBase1 = calib as CalibCenter;
                this.Name = calibBase1.Name;
                this.Camera2RotationCenterOffset = calibBase1.Camera2RotationCenterOffset;
                this.GeometryCalibAngle = calibBase1.GeometryCalibAngle;
                return true;
            }
            else
            {
                calib = null;
                return false;

            }
        }
    }
}