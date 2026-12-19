/************************************************************************
 * 项目名称 :  Mars.SP.Vision.Core
 * 项目描述 :     
 * 类 名 称 :  CoordConverter
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/7/1 16:06:29
 * 更新时间 :  2025/7/1 16:06:29
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using HalconDotNet;
using Mars.SP.Core;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Mars.SP.Vision.Core
{
    /// <summary>
    /// 两个坐标系的转换
    /// </summary>
    public abstract class CoordConverter : IDisposable
    {
        protected abstract  CalibCamBase _calibBase { get;set;}
        public string CalibPath { get; set; } = string.Empty;
        public string Name {  get; set; }
        public bool IsFixedCam { get; set; } // 是否为固定相机
        public abstract bool Initialize(string calibName);
        public abstract void Dispose();

        /// <summary>
        /// 视频区拖拽后偏移像素值，绘制点群时需要添加此偏移量
        /// </summary>
        public PointF SourceLocation;

        /// <summary>
        /// 数码倍率
        /// </summary>
        public float DigitalZoom = 1;

        /// <summary>
        /// 视图大小
        /// </summary>
        public Size ViewSize = new Size(768, 576);

        /// <summary>
        /// 单位转换
        /// </summary>
        public abstract float PixelsPerMM { get; protected set; }

        /// <summary>
        /// 单像素在屏幕中显示的大小
        /// </summary>
        public float PixelSize { get; set; } = 1;

        /// <summary>
        /// MCS坐标到像素坐标
        /// </summary>
        /// <param name="point"></param>
        /// <returns></returns>
        public abstract PointF TransformPoint(InsPoint point);
        public abstract PointXYR TransformPoint(PointXYR point);

        /// <summary>
        ///  像素坐标到MCS坐标
        /// </summary>
        /// <param name="invPoint"></param>
        /// <returns></returns>
        public abstract InsPoint InvTransformPoint(PointF invPoint);
        public abstract PointXYR InvTransformPoint(PointXYR invPoint);
        /// <summary>
        /// 平台坐标转屏幕坐标
        /// </summary>
        /// <param name="point">平台坐标</param>
        /// <returns>屏幕坐标</returns>
        public virtual PointF PlatToCtrlPoint(InsPoint point)
        {
            return new PointF();
        }

        /// <summary>
        /// 屏幕坐标转平台坐标
        /// </summary>
        /// <param name="insPoint">屏幕坐标</param>
        /// <returns>平台坐标</returns>
        public virtual InsPoint CrtlToPlatPoint(PointF insPoint)
        {
            return new InsPoint();
        }


        public abstract InsPoint ImgToRuler(InsPoint currentRulerPoint, PointF imgPoint);
        public abstract PointF RulerToImg(InsPoint currentRulerPoint, InsPoint transPoint);
        public abstract void SetHomMat2D(double[] HomArr);
    }

}