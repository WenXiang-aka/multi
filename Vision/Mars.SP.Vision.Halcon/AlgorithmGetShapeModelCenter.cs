using HalconDotNet;
using Mars.SP.Core;
using Mars.SP.MControl;
using Mars.SP.Vision.Core;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mars.SP.Vision.Halcon
{
    [XmlInclude(typeof(AlgorithmGetCirclesCenter))]
    [XmlInclude(typeof(AlgorithmGetFeatureCenterByModel))]
    [XmlInclude(typeof(AlgorithmGetRectCenter))]
    public class AlgorithmGetShapeModelCenter : AlgorithmGetFeatureCenter
    {
        public override string TypeName => "形状模板";
        public FindModelParameter FindModelParam { get; set; } = new FindModelParameter();

        [XmlIgnore]
        public MHalcon MHalcon = new MHalcon();


        public ParamDataItemBool IsDrawInspectRect { get; set; } = new ParamDataItemBool() { Label = "绘制检测区域" };
        public ParamDataItemBool IsFushionConverter { get; set; } = new ParamDataItemBool() { Label = "融合转换" };
        public ParamDataItemBool IsConverter { get; set; } = new ParamDataItemBool() { Label = "是否转换坐标", Value = false };
        public PointF CurrentTpPos = new PointF();

        public string AlgorParamPath = "AlgorParam";
        [XmlIgnore]
        public CoordConverterHalcon SelfConverterHalcon = new CoordConverterHalcon();
        [XmlIgnore]
        public CoordConverterHalcon TragetConverterHalcon = new CoordConverterHalcon();
        [XmlIgnore]

        public CoordConverterCamFusionHalcon CoordConverterCamFusionHalcon = new CoordConverterCamFusionHalcon();
        public override void Ini()
        {
            this.Params.Clear();
            this.Params.Add(IsDrawInspectRect);
        }

        public override void GetFeaturePoint(HTuple window, HObject image, out double centerX, out double centerY, out double phi)
        {
            this.SetHalconAlgorParam();
            HTuple hv_HomMat = new HTuple();
            HObject ho_ObjectsConcatOut;
            HOperatorSet.GenEmptyObj(out ho_ObjectsConcatOut);
            try
            {
                centerX = 0;
                centerY = 0;
                phi = 0;
                string paramPath = AlgorParamPath; // 参数路径
                double x = 0, y = 0, phi1 = 0;
                int waitTime = this.IsManualAction ? 0 : 10000;// 等待时间
                if (this.IsManualAction)
                {
                    Task.Run(() =>
                    {
                        MHalcon.GetModelCenter(window, image, paramPath, "", this.IsDrawInspectRect.Value, true,
                      out x, out y, out phi1, out  hv_HomMat, out  ho_ObjectsConcatOut);
                    }).Wait(waitTime);
                }
                else
                {
                    MHalcon.GetModelCenter(window, image, paramPath, "", this.IsDrawInspectRect.Value, true,
                     out x, out y, out phi1, out  hv_HomMat, out  ho_ObjectsConcatOut);
                }

                if (x == 0 && y == 0 && phi1 == 0)
                {
                    return;
                }

                phi = phi1;
                centerX = x;
                centerY = y;
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                 hv_HomMat?.Dispose();
                 ho_ObjectsConcatOut?.Dispose();
            }
            
        }

        [XmlIgnore]
        public override bool IsManualAction => IsDrawInspectRect.Value ;
        public override void SetHalconAlgorParam()
        {
            MHalcon.FindModelParam = this.FindModelParam;
        }
    }
}
