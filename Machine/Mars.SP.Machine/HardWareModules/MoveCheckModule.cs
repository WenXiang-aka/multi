/************************************************************************
 * 项目名称 :  Mars.SP.Machine
 * 项目描述 :     
 * 类 名 称 :  MoveCheckModule
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/8/12 19:18:54
 * 更新时间 :  2025/8/12 19:18:54
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.Core;
using Mars.SP.HardWare;
using Mars.SP.HardwareView.MotionCard;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mars.SP.Machine
{
    public class MoveCheckModule : HardwareModuleBase
    {
        public MoveCheckModule()
        {
            //this.DemoUIBase = new MoveCheckModuleDemoView(this);
        }

        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new MoveCheckModuleDemoView(this);
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }
        public TrayMoveModule TrayMoveModule { get; set; } = new TrayMoveModule();
        [Persistence]
        public List<IONameAndState> MoveOutputStates { get; set; } = new List<IONameAndState>();
        [XmlIgnore]
        protected List<(DigitalOutputBase, bool)> MoveOutputs { get; set; } = new List<(DigitalOutputBase, bool)>();

        public override bool Create()
        {

            this.TrayMoveModule.TrayPointType = TrayPointType.XY;
            this.TrayMoveModule.Create();
            this.HardWaresAndParams.DevicesNameList.Add(TrayMoveModule.MotionCardName);
            this.HardWaresAndParams.DeviceComponentsNameList.Add(TrayMoveModule.AxisXName);
            this.HardWaresAndParams.DeviceComponentsNameList.Add(TrayMoveModule.AxisYName);
            this.HardWaresAndParams.DeviceComponentsNameList.AddRange(MoveOutputStates.Select(p => p.Name));
            return true;
        }

        public override bool Initialize()
        {
            this.InitialParams();
            this.TrayMoveModule.Initialize();
            this.HardwareModuleBaseList.Add(TrayMoveModule);
            this.HardWaresAndParams.Params.AddRange(TrayMoveModule.HardWaresAndParams.Params);
            this.HardWaresAndParams.DeviceComponents.AddRange(TrayMoveModule.HardWaresAndParams.DeviceComponents);
            this.HardWaresAndParams.AxisPosCollections.AddRange(this.TrayMoveModule.HardWaresAndParams.AxisPosCollections);
            List<IDeviceComponent> deviceComponents = new List<IDeviceComponent>();
            deviceComponents.AddRange(MoveOutputs.Select(s => s.Item1));
            var distinctDeviceComponents = deviceComponents.Distinct();
            HardWaresAndParams.DeviceComponents.AddRange(distinctDeviceComponents);
            return true;
        }

        public override bool IniHardware()
        {
            this.TrayMoveModule.Parent = this.Parent;
            this.TrayMoveModule.ManualResetEvent = this.Parent.ManualResetEvent;
            bool rtn = this.TrayMoveModule.IniHardware();
            HardwareStationBase hardwareStation = this.Parent as HardwareStationBase;
            if (hardwareStation != null)
            {
                List<IDeviceComponent> deviceComponents = hardwareStation.HardWaresAndParams.DeviceComponents.ToList();
                foreach (var item in MoveOutputStates)
                {
                    if (deviceComponents.FirstOrDefault(m => m.Name == item.Name && m is DigitalOutputBase) is DigitalOutputBase output)
                    {
                        this.MoveOutputs.Add((output, item.State));
                    }
                    else
                    {
                        return rtn;
                    }
                }
            }

            return rtn;
        }
    }
}
