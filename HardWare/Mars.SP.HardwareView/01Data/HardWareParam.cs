/************************************************************************
 * 项目名称 :  Mars.SP.HardwareView
 * 项目描述 :     
 * 类 名 称 :  HardWareParam
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/10/24 11:05:54
 * 更新时间 :  2025/10/24 11:05:54
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.HardWare;
using Mars.SP.MControl;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mars.SP.HardwareView
{
    public class HardWareParam
    {
    }

    public class CameraCommmonParam
    {
        [XmlIgnore]
        public ObservableCollection<ParamDataItem> ParamDataItems => new ObservableCollection<ParamDataItem>()
        {
            EnbleShortExposeMode,
            ExposeTime
        };

        public ParamDataItemBool EnbleShortExposeMode { get; set; } = new ParamDataItemBool() { Label = "启用短曝光模式", Value = false };
        public ParamDataItemInt ExposeTime { get; set; } = new ParamDataItemInt() { Label = "曝光时间(us)", Min = 1, Max = 1000000, Value = 1000 };

        public bool SetCommonParamToCamera(CameraBase Camera)
        {
            bool rtn = true;
            if (Camera != null)
            {

                if (this.EnbleShortExposeMode.Value)
                {
                    rtn &= Camera.SetExposureTimeMode(ECameraExposureTimeMode.UltraShort);
                }
                else
                {
                    rtn &= Camera.SetExposureTimeMode(ECameraExposureTimeMode.Standard);
                }

                rtn &= Camera.CameraParaSet(ECameraParaType.ExposureTime, this.ExposeTime.Value);
            }

            return rtn;
        }
    }

    public class LaserParam
    {
        public ParamDataItemInt ProgramNumber { get; set; } = new ParamDataItemInt() { Label = "程序号", Min = 0, Max = 9999, Value = 1 };

        public ObservableCollection<ParamDataItem> ParamDataItems => new ObservableCollection<ParamDataItem>()
        {
            ProgramNumber
        };
    }
}
