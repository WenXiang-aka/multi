using Mars.SP.MControl;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mars.SP.Vision.Core
{
    public class MeasurePlanenessParameter : NotifyPropertyChanged
    {
        public ParamDataItenNum ZThresholdMin { get; set; } = new ParamDataItenNum() { Label = "Z高度阈最小值", Value = -2 };
        public ParamDataItenNum ZThresholdMax { get; set; } = new ParamDataItenNum() { Label = "Z高度阈最大值", Value = 2 };
        public ParamDataItenNum AllSampleDistance { get; set; } = new ParamDataItenNum() { Label = "点云降采样距离", Value = 0, Min = 0 };
        public ParamDataItenNum PlaneSampleDistance { get; set; } = new ParamDataItenNum() { Label = "平面点云降采样距离", Value = 0, Min = 0 };
        public ParamDataItenNum TargetSampleDistance { get; set; } = new ParamDataItenNum() { Label = "目标点云降采样距离", Value = 0, Min = 0 };

        [XmlIgnore]
        public virtual ObservableCollection<ParamDataItem> Params => new ObservableCollection<ParamDataItem>()
        {
            ZThresholdMin,ZThresholdMax,AllSampleDistance,PlaneSampleDistance,TargetSampleDistance
        };
    }
}
