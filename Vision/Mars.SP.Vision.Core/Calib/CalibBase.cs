/************************************************************************
 * 项目名称 :  Mars.SP.Vision.Core
 * 项目描述 :     
 * 类 名 称 :  CalibBase
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/7/1 16:23:44
 * 更新时间 :  2025/7/1 16:23:44
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.Common;
using Mars.SP.MControl;
using Mars.SP.Vision.Core.Calib;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mars.SP.Vision.Core
{
    public interface ICalib
    {
        string Name { get; set; }
        string CalibFilePath {  get; }

        bool SaveCalibFile(string filePath);
        void Dispose();
        bool Save();
        bool Load(string path, out ICalib calib);
        bool Load(out ICalib calib);
    }

    public class CalibBase : NotifyPropertyChanged, ICalib
    {
        public virtual string Name { get; set; } = "Calib1";
        public virtual string CalibFilePath { get; }
      
        public virtual void Dispose()
        {
            throw new NotImplementedException();
        }

        public virtual bool Load(string path, out ICalib calib)
        {
            throw new NotImplementedException();
        }
        public bool Load(out ICalib calib)
        {
            return this.Load(CalibFilePath, out calib);
        }

        public virtual bool Save()
        {
            bool rtn = true;
            SerializeHelper.Save(this, CalibFilePath);
            return rtn;
        }

        public virtual bool SaveCalibFile(string filePath)
        {
            return true;
        }
    }
    public interface ICameraCalib : ICalib
    {
        bool VectorToHomMat2d(List<PointF> pointsRule, List<PointF> pointsImg, bool isClearZero = false, PointF zeroImgPointF = default);
    }

    public class CalibCamBase : CalibBase, IDisposable, ICameraCalib
    {
        public CalibCamBase() { }
        public override string Name { get; set; } = "Camra1";
        public override string CalibFilePath
        {
            get
            {
                if (!Directory.Exists(CalibManager.Instance.CalibCameraPath)) Directory.CreateDirectory(CalibManager.Instance.CalibCameraPath);
                return Path.Combine(CalibManager.Instance.CalibCameraPath, this.Name);
            }
        }
        public float CalibError { get; set; }
        public List<PointF> PointsRule { get; set; } = new List<PointF> { };
        public List<PointF> PointsImg { get; set; } = new List<PointF> { };
        public List<PointF> PointsRulerOffset { get; set; } = new List<PointF>();
        public double MaxRulerXError { get; set; }
        public double MaxRulerYError { get; set; }
        public double MaxDisRulerError { get; set; }
        public double AverageRulerXError { get; set; } // 平均误差，单位mm
        public double AverageRulerYError { get; set; } // 平均误差，单位mm
        public double AverageDisRulerError { get; set; } // 平均误差，单位mm
        public PointXYZR CalibBasePoint { get; set; } = new PointXYZR(0, 0, 0, 0); // 基准点，单位mm
        public bool IsFixedCam { get; set; } = false; //是否为固定相机标定
        public uint ImgWidth { get; set; } = 2448;
        public uint ImgHeight { get; set; } = 2048;

        [XmlIgnore]
        public uint ImgCenterX => ImgWidth / 2;

        [XmlIgnore]
        public uint ImgCenterY => ImgHeight / 2;

        private double _sx;
        public double Sx
        {
            get { return _sx; }
            set { UpdateProperty(ref _sx, value); }
        }
        private double _sy;
        public double Sy
        {
            get { return _sy; }
            set { UpdateProperty(ref _sy, value); }
        }

        private double _phi;
        public double Phi
        {
            get { return _phi; }
            set { UpdateProperty(ref _phi, value); }
        }


        private double _tx;
        public double Tx
        {
            get { return _tx; }
            set { UpdateProperty(ref _tx, value); }
        }

        private double _ty;
        public double Ty
        {
            get { return _ty; }
            set { UpdateProperty(ref _ty, value); }
        }
        public PointF PointRuler { get; set; } = new PointF();

        public double[] HomArr { get; set; }

        public override bool Save()
        {
            return base.Save();
        }
        public override bool Load(string path, out ICalib calibBase)
        {
            bool rtn = true;
            calibBase = SerializeHelper.Load<CalibCamBase>(this.GetType(), path);
            CalibCamBase calibBase1=calibBase as CalibCamBase;
            this.Name = calibBase1.Name;
            this.CalibBasePoint = calibBase1.CalibBasePoint;
            this.PointsRule = calibBase1.PointsRule;
            this.PointsImg = calibBase1.PointsImg;
            this.PointRuler = calibBase1.PointRuler;
            this.ImgWidth = calibBase1.ImgWidth;
            this.ImgHeight = calibBase1.ImgHeight;
            this.Sx = calibBase1.Sx;
            this.Sy = calibBase1.Sy;
            this.Phi = calibBase1.Phi;

            return rtn;
        }



        public PointF GetPoint0AtCenterImage(PointF point)
        {
            float offsetX = (float)(point.X - this.ImgCenterX);
            float offsetY = (float)(point.Y - this.ImgCenterY);
            return new PointF(offsetX, offsetY);
        }

        public PointF GetPointOAtRightUpImage(PointF point)
        {
            float offsetX = (int)(point.X + this.ImgCenterX);
            float offsetY = (int)(point.Y + this.ImgCenterY);
            return new PointF(offsetX, offsetY);
        }

        public virtual bool VectorToHomMat2d(List<PointF> pointsRule, List<PointF> pointsImg, bool isClearZero = false, PointF zeroImgPointF = default)
        {
            throw new NotImplementedException();
        }

        public override bool SaveCalibFile(string filePath)
        {
            throw new NotImplementedException();
        }
        public override void Dispose()
        {
            throw new NotImplementedException();
        }
    }

    public class PointXY : NotifyPropertyChanged
    {
        public PointXY() { }
        public PointXY(double x, double y)
        {
            this.X = x;
            this.Y = y;
        }

        private string _pointName;
        public string PointName
        {
            get { return _pointName; }
            set { UpdateProperty(ref _pointName, value); }
        }

        private double _x = 0;
        public double X
        {
            get { return _x; }
            set { UpdateProperty(ref _x, value); }
        }

        private double _y = 0;
        public double Y
        {
            get { return _y; }
            set { UpdateProperty(ref _y, value); }
        }

        public override string ToString()
        {
            return $"{this.PointName} X:{X:F3},Y:{Y:F3}";
        }
    }

    public class PointXYZ : PointXY
    {
        public PointXYZ() { }
        public PointXYZ(double x, double y, double z)
        {
            this.X = x;
            this.Y = y;
            this.Z = z;
        }

        private double _z = 0;
        public double Z
        {
            get { return _z; }
            set { UpdateProperty(ref _z, value); }
        }

        public override string ToString()
        {
            return $"{this.PointName} X:{X:F3},Y:{Y:F3},Z:{Z:F3}";
        }
    }

    public class PointXYZR : PointXYZ
    {
        public PointXYZR() { }
        public PointXYZR(double x, double y, double z, double r)
        {
            this.X = x;
            this.Y = y;
            this.Z = z;
            this.R = r;
        }
       
        private double _r = 0;
        /// <summary>
        /// 角度
        /// </summary>
        public double R
        {
            get { return _r; }
            set { UpdateProperty(ref _r, value); }
        }

        public override string ToString()
        {
            return $"{this.PointName} X:{X:F3},Y:{Y:F3},Z:{Z:F3},R:{R:F3}";
        }
    }

    public class PointXYR : PointXY
    {
        public PointXYR() { }
        public PointXYR(double x, double y, double r)
        {
            this.X = x;
            this.Y = y;
            this.R = r;
        }

        public PointXYR(PointXYR other)
        {
            this.X = other.X;
            this.Y = other.Y;
            this.R = other.R;
        }

       
        private double _r = 0;
        public double R
        {
            get { return _r; }
            set { UpdateProperty(ref _r, value); }
        }

        public override string ToString()
        {
            return $"{this.PointName} X:{X:F3},Y:{Y:F3},R:{R:F3}";
        }
    }
}