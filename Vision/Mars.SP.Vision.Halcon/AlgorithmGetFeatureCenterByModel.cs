using Mars.SP.MControl;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mars.SP.Vision.Halcon
{
    public class AlgorithmGetFeatureCenterByModel : AlgorithmGetShapeModelCenter
    {
        private ParamDataItemBool _isSetModel = new ParamDataItemBool() { Label = "注册模型" };
        public ParamDataItemBool IsSetModel
        {
            get { return _isSetModel; }
            set
            {
                UpdateProperty(ref _isSetModel, value);
            }
        }

        private ParamDataItemBool _isDrawLineRoi = new ParamDataItemBool() { Label = "绘制ROI" };
        public ParamDataItemBool IsDrawLineRoi
        {
            get { return _isDrawLineRoi; }
            set
            {
                UpdateProperty(ref _isDrawLineRoi, value);
            }
        }

        private ParamDataItemBool _isOnlyModel = new ParamDataItemBool() { Label = "只用模版" };
        public ParamDataItemBool IsOnlyModel
        {
            get { return _isOnlyModel; }
            set
            {
                UpdateProperty(ref _isOnlyModel, value);
            }
        }


        [XmlIgnore]
        public override bool IsManualAction => IsDrawInspectRect.Value || IsSetModel.Value || IsDrawLineRoi.Value;
    }
}
