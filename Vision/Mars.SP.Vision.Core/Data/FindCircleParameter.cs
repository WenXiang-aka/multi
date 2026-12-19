using Mars.SP.MControl;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mars.SP.Vision.Core
{
    public class FindCircleParameter : FindLineParameter
    {
        public ParamDataItemInt ProStartAngle { get; set; } = new ParamDataItemInt() { Label = "圆开始角度", Value = 0, Min = 0, Max = 360 };
        public ParamDataItemInt ProEndAngle { get; set; } = new ParamDataItemInt() { Label = "圆结束角度", Value = 360, Min = 0, Max = 360 };
        public ParamDataItemInt ClipL1 { get; set; } = new ParamDataItemInt() { Label = "卡尺长度", Value = 20, Min = 0, Max = 10000 };
        public ParamDataItemInt ClipL2 { get; set; } = new ParamDataItemInt() { Label = "卡尺宽度", Value = 20, Min = 0, Max = 10000 };

        private ParamDataItemEnum<EDirectionType> _directionType = new ParamDataItemEnum<EDirectionType>() { Label = "边缘方向", Value =  EDirectionType.in_to_out };
        public ParamDataItemEnum<EDirectionType> DirectionType
        {
            get => _directionType;
            set => UpdateProperty(ref _directionType, value);
        }
        [XmlIgnore]
        public override ObservableCollection<ParamDataItem> Params => new ObservableCollection<ParamDataItem>()
        {
            Threshold,
            ClipCount,
            Sigma,
            TransitionType,
            ProStartAngle,
            ProEndAngle,
            ClipL1,
            ClipL2
        };

    }

    public enum EDirectionType
    {
        [Description("从内向外")]
        in_to_out,
        [Description("从外向内")]
        out_to_in,
    }
}
