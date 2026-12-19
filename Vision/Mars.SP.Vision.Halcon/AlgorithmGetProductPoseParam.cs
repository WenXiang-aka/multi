using Mars.SP.MControl;
using System.Xml.Serialization;

namespace Mars.SP.Vision.Halcon
{
    public class AlgorithmGetProductPoseParam : AlgorithmGetFeatureCenterByModel
    {
        public AlgorithmGetProductPoseParam()
        {
        }

        public override void Ini()
        {
            this.Params.Clear();
            this.IsDrawInspectRect.Label = "绘制搜索区域";
            this.IsOnlyModel.Label = "只用模板";
            this.IsDrawLineRoi.Label = "绘制找线ROI";
            this.Params.Add(IsDrawInspectRect);
            this.Params.Add(IsOnlyModel);
            this.Params.Add(IsDrawLineRoi);
            this.Params.Add(ProductNum);
            this.Params.Add(DrawProductIndex);
            this.Params.Add(DrawCornerIndex);
            this.Params.Add(CornerAngleTolerance);
            this.Params.Add(IsConverter);
            this.Params.Add(IsFushionConverter);
        }

        private ParamDataItemInt _productNum = new ParamDataItemInt() { Label = "产品数量", Value = 6, Min = 1, Max = 20 };
        public ParamDataItemInt ProductNum { get => _productNum; set => UpdateProperty(ref _productNum, value); }

        private ParamDataItemInt _drawProductIndex = new ParamDataItemInt() { Label = "绘制产品序号", Value = 1, Min = 1, Max = 20 };
        public ParamDataItemInt DrawProductIndex { get => _drawProductIndex; set => UpdateProperty(ref _drawProductIndex, value); }

        private ParamDataItemInt _drawCornerIndex = new ParamDataItemInt() { Label = "角点序号(1点1 2点2)", Value = 1, Min = 1, Max = 2 };
        public ParamDataItemInt DrawCornerIndex { get => _drawCornerIndex; set => UpdateProperty(ref _drawCornerIndex, value); }

        private ParamDataItenNum _cornerAngleTolerance = new ParamDataItenNum() { Label = "直角允许偏差(°)", Value = 20, Min = 0, Max = 45, DecimalPlaces = 1 };
        public ParamDataItenNum CornerAngleTolerance { get => _cornerAngleTolerance; set => UpdateProperty(ref _cornerAngleTolerance, value); }

        [XmlIgnore]
        public override bool IsManualAction => IsDrawInspectRect.Value || IsDrawLineRoi.Value;
    }
}