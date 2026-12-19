using HalconDotNet;
using Mars.SP.Core;
using Mars.SP.MControl;
using Mars.SP.Vision.Core;
using System;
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
    public class AlgorithmGetCirclesCenter : AlgorithmGetFeatureCenterByModel
    {
        public override string TypeName => "形状模板+多个圆";
        public ParamDataItemInt CircleNum { get; set; } = new ParamDataItemInt() { Label = "圆数量", Min = 1, Max = 10 };
        public FindCircleParameter FindCircleParameter { get; set; } = new FindCircleParameter();
        public override void Ini()
        {
            this.Params.Clear();
            this.Params.Add(IsDrawInspectRect);
            this.Params.Add(IsSetModel);
            this.Params.Add(IsDrawLineRoi);
            this.Params.Add(CircleNum);
            this.Params.Add(IsOnlyModel);
            this.Params.Add(IsConverter);
            this.Params.Add(IsFushionConverter);
        }

        public override void SetHalconAlgorParam()
        {
            MHalcon.FindModelParam = FindModelParam;
            MHalcon.FindCircleParam = FindCircleParameter;
        }

        public List<double> Diameters = new List<double>();

        public override void GetFeaturePoint(HTuple window, HObject image, out double centerX, out double centerY, out double phi)
        {
            centerX = 0;
            centerY = 0;
            phi = 0;
            string paramPath = AlgorParamPath; // 参数路径
            double x = 0, y = 0, phi1 = 0;
            int waitTime = this.IsManualAction ? 0 : 10000;// 等待时间
            InsPoint insPoint = new InsPoint();
            HTuple hv_LineList = new HTuple();
            this.SetHalconAlgorParam();
            MHalcon.IsOnlyUseModel = this.IsOnlyModel.Value;
           
            if (this.IsManualAction)
            {
                Task.Run(() =>
                {
                    MHalcon.GetCirclesCenterByModel(window, image, paramPath, "",
                        this.IsDrawInspectRect.Value, this.IsSetModel.Value, this.IsDrawLineRoi.Value,true,
                        (int)this.CircleNum.Value, out List<PointF> pointFs,  out hv_LineList, out Diameters, out x, out y, out phi1);
                }).Wait(waitTime);
            }
            else
            {
                MHalcon.GetCirclesCenterByModel(window, image, paramPath, "",
                        this.IsDrawInspectRect.Value, this.IsSetModel.Value, this.IsDrawLineRoi.Value, true,
                        (int)this.CircleNum.Value, out List<PointF> pointFs, out hv_LineList, out Diameters, out x, out y, out phi1);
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

            phi = phi1;
            //多个点的情况待处理

            if (this.IsOnlyModel.Value) phi = phi1;
            InsPoint currentTpPos = new InsPoint(this.CurrentTpPos.X, this.CurrentTpPos.Y);
            insPoint = SelfConverterHalcon.ImgToRuler(currentTpPos, new PointF((float)x, (float)y));
            centerX = insPoint.x;
            centerY = insPoint.y;

            HOperatorSet.TupleDeg(phi, out HTuple deg2);
            MHalcon.disp_message(window, $" X:{centerX:F3} Y:{centerY:F3} Phi:{deg2.D:F3}", "image", 12, 12, "green", "true");
            deg2.Dispose();

        }
    }
}
