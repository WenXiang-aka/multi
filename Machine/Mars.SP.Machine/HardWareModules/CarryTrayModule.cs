/************************************************************************
 * 项目名称 :  Mars.SP.Machine
 * 项目描述 :     
 * 类 名 称 :  CarryTrayModule
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/8/12 19:14:09
 * 更新时间 :  2025/8/12 19:14:09
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.Core;
using Mars.SP.HardWare;
using Mars.SP.HardwareView.MotionCard;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mars.SP.Machine
{
    public class CarryTrayModule : HardwareModuleWithMulitAxisAndZ
    {
        public CarryTrayModule()
        {
            //this.DemoUIBase = new CarryTrayModuleDemoView(this);
        }
        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new CarryTrayModuleDemoView(this);
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }
        public CylinderModule CylinderModule { get; set; }= new CylinderModule();
        public AxisPosCollection TakePosy { get; set; } = new AxisPosCollection() { PosName = "取料盘位置", AxisNum = 1 };
        public AxisPosCollection PutPosxy { get; set; } = new AxisPosCollection() { PosName = "放料盘位置", AxisNum = 2 };

        [XmlIgnore]
        public AxisBase AxisX { get; set; }
        [XmlIgnore]
        public AxisBase AxisY { get; set; }
        [XmlIgnore]
        public AxisBase AxisZ { get; set; }

        [Persistence]
        public string AxisXName { get; set; } = "";
        [Persistence]
        public string AxisYName { get; set; } = "";
        [Persistence]
        public string AxisZName { get; set; } = "";

        [Persistence]
        public List<IONameAndState> CarryHaveTrayStates { get; set; } = new List<IONameAndState>();

        [XmlIgnore]
        protected List<(DigitalInputBase, bool)> CarryHaveTrayInputs { get; set; } = new List<(DigitalInputBase, bool)>();

        public List<IONameAndState> TrayPutOKStates { get; set; } = new List<IONameAndState>();

        [XmlIgnore]
        protected List<(DigitalInputBase, bool)> TrayPutOKInputs { get; set; } = new List<(DigitalInputBase, bool)>();

        public ParamDataItenNum ZSafePos { get; set; } = new ParamDataItenNum { Label = "Z安全高度", DecimalPlaces = 3 };
        public ParamDataItenNum ZTakeDownPos { get; set; } = new ParamDataItenNum { Label = "Z取料下降高度", DecimalPlaces = 3 };
        public ParamDataItenNum ZPutDownPos { get; set; } = new ParamDataItenNum { Label = "Z放料下降高度", DecimalPlaces = 3 };
        public ParamDataItemBool IsCheckInput { get; set; } = new ParamDataItemBool() { Label = "检测输出信号" };

        private void IniAxisPosCollectionList()
        {
            this.HardWaresAndParams.AxisPosCollections.Clear();
            this.HardWaresAndParams.AxisPosCollections.Add(TakePosy);
            this.HardWaresAndParams.AxisPosCollections.Add(PutPosxy);
        }

        public override bool Create()
        {
            this.HardWaresAndParams.DevicesNameList.Add(this.MotionCardName);
            this.HardWaresAndParams.DeviceComponentsNameList.Add(AxisXName);
            this.HardWaresAndParams.DeviceComponentsNameList.Add(AxisYName);
            this.HardWaresAndParams.DeviceComponentsNameList.Add(AxisZName);
            this.HardWaresAndParams.DeviceComponentsNameList.AddRange(CarryHaveTrayStates.Select(p => p.Name));
            this.HardWaresAndParams.DeviceComponentsNameList.AddRange(TrayPutOKStates.Select(p => p.Name));

            this.CylinderModule.Create();
            this.HardWaresAndParams.DeviceComponentsNameList.AddRange(this.CylinderModule.HardWaresAndParams.DeviceComponentsNameList);

      

            //TakePosy.AxisList = new ObservableCollection<AxisPos>() {
            //    new AxisPos() { AxisName = "Y", Pos = 0 },
            //    //new AxisPos() { AxisName = "Z", Pos = 0 },
            //};
            //PutPosxy.AxisList = new ObservableCollection<AxisPos>() {
            //    new AxisPos() { AxisName = "X", Pos = 0 },
            //    new AxisPos() { AxisName = "Y", Pos = 0 },
            //    //new AxisPos() { AxisName = "Z", Pos = 0 },
            //};
            //UppCamTPPosxy.AxisList = new ObservableCollection<AxisPos>() {
            //    new AxisPos() { AxisName = "X", Pos = 0 },
            //    new AxisPos() { AxisName = "Y", Pos = 0 },
            //    //new AxisPos() { AxisName = "Z", Pos = 0 },
            //};


            this.HardWaresAndParams.AxisPosCollections.Add(TakePosy);
            this.HardWaresAndParams.AxisPosCollections.Add(PutPosxy);
            
            return true;
        }

        public override bool IniHardware()
        {
            bool rtn = false;
            HardwareStationBase hardwareStation = this.Parent as HardwareStationBase;
            if (hardwareStation != null)
            {
                List<DeviceBase> devices = hardwareStation.HardWaresAndParams.Devices.ToList();
                IDevice device = devices.FirstOrDefault(d => d.Name == MotionCardName);
                MotionCard = device as MotionCardBase;
                if (MotionCard == null)
                    throw new ArgumentNullException(nameof(MotionCard), "MotionCard cannot be null.");

                AxisX = (AxisBase)MotionCard.GetAxis(AxisXName);
                AxisY = (AxisBase)MotionCard.GetAxis(AxisYName);
                AxisZ = (AxisBase)MotionCard.GetAxis(AxisZName);

                if (AxisX == null || AxisY == null || AxisZ == null)
                    throw new Exception("One or more axes are not found in the motion card.");
                List<IDeviceComponent> deviceComponents = hardwareStation.HardWaresAndParams.DeviceComponents.ToList();


                foreach (var item in CarryHaveTrayStates)
                {
                    if (deviceComponents.FirstOrDefault(m => m.Name == item.Name && m is DigitalInputBase) is DigitalInputBase input)
                    {
                        this.CarryHaveTrayInputs.Add((input, item.State));
                    }
                    else
                    {
                        return rtn;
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
                        return rtn;
                    }
                }

            }

            this.CylinderModule.Parent = this.Parent;
            this.CylinderModule.ManualResetEvent = this.Parent.ManualResetEvent;
            this.CylinderModule.IniHardware();

            return rtn;
        }


        public override bool Initialize()
        {
            this.InitialParams();
            List<AxisPosCollection> axisPosCollections = new List<AxisPosCollection>();
            axisPosCollections.Add(TakePosy);
            axisPosCollections.Add(PutPosxy);
            foreach (var axisPos in axisPosCollections)
            {
                if (axisPos.AxisList.Count == 1)
                {
                    axisPos.AxisList[0].Axis = AxisY;
                }
                if (axisPos.AxisList.Count == 2)
                {
                    axisPos.AxisList[0].Axis = AxisX;
                    axisPos.AxisList[1].Axis = AxisY;
                }    
            }

            this.HardWaresAndParams.AxisPosCollections.Add(TakePosy);
            this.HardWaresAndParams.AxisPosCollections.Add(PutPosxy);

            this.HardWaresAndParams.DeviceComponents.Add(AxisX);
            this.HardWaresAndParams.DeviceComponents.Add(AxisY);
            this.HardWaresAndParams.DeviceComponents.Add(AxisZ);
            this.HardWaresAndParams.Params.Add(ZSafePos);
            this.HardWaresAndParams.Params.Add(ZTakeDownPos);
            this.HardWaresAndParams.Params.Add(ZPutDownPos);
            this.HardWaresAndParams.Params.Add(IsCheckInput);
            base.Initialize();

            List<IDeviceComponent> deviceComponents = new List<IDeviceComponent>();
            deviceComponents.AddRange(CarryHaveTrayInputs.Select(s => s.Item1));
            deviceComponents.AddRange(TrayPutOKInputs.Select(s => s.Item1));

            this.CylinderModule.Initialize();
            this.HardwareModuleBaseList.Add(this.CylinderModule);
            deviceComponents.AddRange(CylinderModule.HardWaresAndParams.DeviceComponents);

            var distinctDeviceComponents = deviceComponents.Distinct();
            HardWaresAndParams.DeviceComponents.AddRange(distinctDeviceComponents);

            
            return true;
        }

        public bool CarryExtend()
        {
            return this.CylinderModule.Stretch();
        }

        public bool CarryShrink()
        {
           return this.CylinderModule.Retract(); 
        }


        public bool MoveToSafeZ()
        {
            return MoveTo(AxisZ, ZSafePos.Value);
        }

        public bool MoveToTakeDownZ()
        {
            return MoveTo(AxisZ, ZTakeDownPos.Value);
        }

        public bool MoveToPutDownZ()
        {
            return MoveTo(AxisZ, ZPutDownPos.Value);
        }

        public bool IsHaveTray(out bool isHaveTray)
        {
            bool rtn= this.CheckInputStateAll(CarryHaveTrayInputs, out isHaveTray);
            this.Parent.AddInfo($"{rtn}{this.DisplayName}检测有料结果:{isHaveTray}");
            return rtn;
        }

        public bool IsTrayPutOK(out bool isTrayPutOK)
        {
            return this.CheckInputStateAll(TrayPutOKInputs, out isTrayPutOK);
        }

        public bool GetTray()
        {
            bool rtn = true;
            bool haveTray = false;
            this.Parent.AddInfo($"{rtn}{this.DisplayName}取料开始...");
            if (rtn) rtn &= this.IsHaveTray(out haveTray);
            if (rtn)
            {
                if (!haveTray)
                {
                    if (rtn) rtn &= MoveToSafeZ();
                    if (rtn) rtn &= CylinderModule.Stretch();
                    if (rtn) rtn &= MoveTo(this.TakePosy);
                    if (rtn) rtn &= MoveToTakeDownZ();
                    if (rtn) rtn &= CylinderModule.Retract();
                    if (rtn) rtn &= MoveToSafeZ();
                }
                else
                    rtn = true;
                
            }
            else rtn = false;
            this.Parent.AddInfo($"{rtn}{this.DisplayName}取料结束。");
            return rtn;
        }

        public bool PutTray()
        {
            bool rtn = true;
            bool haveTray = false;
            this.Parent.AddInfo($"{rtn}{this.DisplayName}放料开始...");
            if (rtn) rtn &= this.IsHaveTray(out haveTray);
            if (haveTray)
            {
                if (rtn) rtn &= MoveToSafeZ();
                if (rtn) rtn &= MoveTo(this.PutPosxy);
                if (rtn) rtn &= MoveToPutDownZ();
                if (rtn) rtn &= CylinderModule.Stretch();
                if (rtn) rtn &= MoveToSafeZ();
            }
            else rtn = true;
            this.Parent.AddInfo($"{rtn}{this.DisplayName}放料结束。");
            return rtn;
        }

    }
}