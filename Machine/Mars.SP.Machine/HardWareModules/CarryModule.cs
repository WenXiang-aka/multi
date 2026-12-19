/************************************************************************
 * 项目名称 :  Mars.SP.Machine
 * 项目描述 :     
 * 类 名 称 :  CarryModule
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/8/14 13:36:37
 * 更新时间 :  2025/8/14 13:36:37
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.HardWare;
using Prism.Mvvm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Windows.Media.Imaging;
using System.Xml.Serialization;

namespace Mars.SP.Machine
{
    public class CarryModule : HardwareModuleBase
    {
        public CarryModule()
        {
            //this.DemoUIBase = new CarryModuleDemoView(this);
        }

        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new CarryModuleDemoView(this);
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }

        public List<IONameAndState> HaveTrayStates = new List<IONameAndState>();
        public List<IONameAndState> TrayPutOKStates { get; set; } = new List<IONameAndState>();
        private List<(DigitalInputBase, bool)> HaveTrayInputs { get; set; } = new List<(DigitalInputBase, bool)>();
        private List<(DigitalInputBase, bool)> TrayPutOKInputs { get; set; } = new List<(DigitalInputBase, bool)>();
      
        private bool _isHaveTray = false;
        public bool IsHaveTray
        {
            get => _isHaveTray;
            set => UpdateProperty(ref _isHaveTray, value);
        }

        private bool _isPutOK = false;
        public bool IsPutOK
        {
            get => _isPutOK;
            set => UpdateProperty(ref _isPutOK, value);
        }
        public override bool IniHardware()
        {
            HardwareStationBase hardwareStation = this.Parent as HardwareStationBase;
            bool result = false;
            if (hardwareStation != null)
            {
                List<IDeviceComponent> deviceComponents = hardwareStation.HardWaresAndParams.DeviceComponents.ToList();

                foreach (var item in HaveTrayStates)
                {
                    if (deviceComponents.FirstOrDefault(m => m.Name == item.Name && m is DigitalInputBase) is DigitalInputBase input)
                    {
                        this.HaveTrayInputs.Add((input, item.State));
                    }
                    else
                    {
                        return result;
                    }
                }


                foreach (var item in TrayPutOKStates)
                {
                    if (deviceComponents.FirstOrDefault(m => m.Name == item.Name && m is DigitalInputBase) is DigitalInputBase input)
                    {
                        this.TrayPutOKInputs.Add((input, item.State));
                    }
                    else
                    {
                        return result;
                    }
                }


            }
            result = true;
            return result;
        }

        public override bool Initialize()
        {

            this.InitialParams();

            foreach (var item in HaveTrayInputs)
            {
                this.HardWaresAndParams.DeviceComponents.Add(item.Item1);
            }

            foreach (var item in TrayPutOKInputs)
            {
                this.HardWaresAndParams.DeviceComponents.Add(item.Item1);
            }

            return true;
        }

        public override bool Create()
        {

            this.HardWaresAndParams.DeviceComponentsNameList.Clear();
            foreach (var item in HaveTrayStates)
            {
                this.HardWaresAndParams.DeviceComponentsNameList.Add(item.Name);
            }

            foreach (var item in TrayPutOKStates)
            {
                this.HardWaresAndParams.DeviceComponentsNameList.Add(item.Name);
            }

           
            return true;
        }

        public bool HaveTray(out bool isHaveTray, bool isWriteLog = true)
        {
            bool rtn = false;
            rtn = this.CheckInputStateAll(HaveTrayInputs, out isHaveTray);
            this.IsHaveTray = isHaveTray;
            if (isWriteLog) this.Parent.AddInfo($"{rtn}{this.DisplayName}检测有料结果:{isHaveTray}");
            return rtn;
        }

        public bool IsTrayPutOK(out bool isOK)
        {
            bool rtn = false;
            isOK = false;
            if (HaveTray(out bool isHaveTray) && isHaveTray)
            {
                rtn = this.CheckInputStateAll(TrayPutOKInputs, out isOK);
                this.IsPutOK = isOK;
                this.Parent.AddInfo($"{rtn}{this.DisplayName}检测料盘是否放好结果:{isHaveTray}");
            }

            return rtn;
        }
    }
}