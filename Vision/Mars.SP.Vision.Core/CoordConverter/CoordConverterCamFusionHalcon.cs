/************************************************************************
 * 项目名称 :  Mars.SP.Vision.Core
 * 项目描述 :     
 * 类 名 称 :  CoordConverterCamFusionHalcon
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/7/9 15:07:48
 * 更新时间 :  2025/7/9 15:07:48
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using HalconDotNet;
using Mars.SP.Core;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mars.SP.Vision.Core
{
    public class CoordConverterCamFusionHalcon: CoordConverterHalcon
    {

        private CalibCamFusionHalcon _camExHalcon = new CalibCamFusionHalcon();

        [XmlIgnore]
        protected override CalibCamBase _calibBase
        {
            get { return _camExHalcon; }
            set { this._camExHalcon = (CalibCamFusionHalcon)value; }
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
            this._calibBase = calibBase as CalibCamFusionHalcon;
            hv_HomMat2D = this._camExHalcon.hv_HomMat2D;
            if (hv_HomMat2D.Length > 0)
            {
                //HOperatorSet.HomMat2dIdentity(out hv_HomMat2D);//hrj0717
                HOperatorSet.HomMat2dInvert(hv_HomMat2D, out hv_HomMat2DInvert);
                HOperatorSet.HomMat2dToAffinePar(hv_HomMat2D, out hv_Sx, out hv_Sy, out hv_Phi,
                   out hv_Theta, out hv_Tx, out hv_Ty);
                PixelsPerMM = (float)hv_Sx.D;
            }
            return rtn;
        }
       

        public CoordConverterHalcon CoordConverter;


    }
}