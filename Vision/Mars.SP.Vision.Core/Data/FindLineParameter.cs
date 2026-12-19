/************************************************************************
 * 项目名称 :  Mars.SP.Vision.Core
 * 项目描述 :     
 * 类 名 称 :  FindLineParameter
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/10/27 9:01:21
 * 更新时间 :  2025/10/27 9:01:21
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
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
    public class FindLineParameter : NotifyPropertyChanged
    {
        public ParamDataItemInt Threshold { get; set; } = new ParamDataItemInt() { Label = "最小边缘幅度", Value = 20, Min = 0, Max = 255 };
        public ParamDataItemInt ClipCount { get; set; } = new ParamDataItemInt() { Label = "卡尺数量", Value = 50, Min = 3, Max = 200 };
        public ParamDataItenNum Sigma { get; set; } = new ParamDataItenNum() { Label = "高斯平滑系数", Value = 1.0, Min = 0.4, Max = 10.0, DecimalPlaces = 1 };

        private ParamDataItemEnum<ETransitionType> _transitionType = new ParamDataItemEnum<ETransitionType>() { Label = "边缘方向", Value = ETransitionType.positive };
        public ParamDataItemEnum<ETransitionType> TransitionType
        {
            get => _transitionType;
            set => UpdateProperty(ref _transitionType, value);
        }

        [XmlIgnore]
        public virtual ObservableCollection<ParamDataItem> Params => new ObservableCollection<ParamDataItem>()
        {
            Threshold,
            ClipCount,
            Sigma,
            TransitionType
        };
    }


    //方向，positive黑到白，negative白到黑
    public enum ETransitionType
    {
        [Description("白到黑")]
        negative,// light_to_dark,
        [Description("黑到白")]
        positive,//   dark_to_light,
        [Description("全部")]
        all
    }
}