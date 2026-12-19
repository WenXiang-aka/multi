/************************************************************************
 * 项目名称 :  Mars.SP.Machine
 * 项目描述 :     
 * 类 名 称 :  StackerModule
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/8/14 16:23:05
 * 更新时间 :  2025/8/14 16:23:05
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.Core;
using Mars.SP.HardWare;
using Mars.SP.HardwareView.MotionCard;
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
    public class StackerModule :HardwareModuleWithAxis 
    {
        public StackerModule() 
        {
            //this.DemoUIBase = new StackerModuleDemoView(this);
        }

        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new StackerModuleDemoView(this);
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }
        public string AxisZName { get; set; } = "上料升降轴";


        public List<IONameAndState> StackerFillInputStates { get; set; } = new List<IONameAndState>();
        protected List<(DigitalInputBase, bool)> StackerFillInputs { get; set; } = new List<(DigitalInputBase, bool)>();

        public List<IONameAndState> StackerHaveTrayInputStates { get; set; } = new List<IONameAndState>();
        protected List<(DigitalInputBase, bool)> StackerHaveTrayInputs { get; set; } = new List<(DigitalInputBase, bool)>();

        [XmlIgnore]
        public AxisBase AxisZ { get; set; }

        public AxisPosCollection UpPosz { get; set; } = new AxisPosCollection() { PosName = "升高位置", AxisNum = 1 };
        public AxisPosCollection DownPosz { get; set; } = new AxisPosCollection() { PosName = "底层位置", AxisNum = 1 };

        public override bool Create()
        {
            this.HardWaresAndParams.DevicesNameList.Add(MotionCardName);
            this.HardWaresAndParams.DeviceComponentsNameList.Add(AxisZName);
            this.HardWaresAndParams.DeviceComponentsNameList.AddRange(this.StackerFillInputStates.Select(s => s.Name));
            this.HardWaresAndParams.DeviceComponentsNameList.AddRange(this.StackerHaveTrayInputStates.Select(s => s.Name));

            UpPosz.AxisList = new ObservableCollection<AxisPos>() {
                new AxisPos() { AxisName = "Z", Pos = 0 },
            };


            DownPosz.AxisList = new ObservableCollection<AxisPos>() {
                new AxisPos() { AxisName = "Z", Pos = 0 },
            };

            this.HardWaresAndParams.AxisPosCollections.Add(UpPosz);
            this.HardWaresAndParams.AxisPosCollections.Add(DownPosz);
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

                AxisZ = (AxisBase)MotionCard.GetAxis(AxisZName);

                if (AxisZ == null)
                    throw new Exception("One or more axes are not found in the motion card.");
            }
            List<IDeviceComponent> deviceComponents = hardwareStation.HardWaresAndParams.DeviceComponents.ToList();

            foreach (var item in StackerFillInputStates)
            {
                if (deviceComponents.FirstOrDefault(m => m.Name == item.Name && m is DigitalInputBase) is DigitalInputBase input)
                {
                    this.StackerFillInputs.Add((input, item.State));
                }
                else
                {
                    return rtn;
                }
            }

            foreach (var item in StackerHaveTrayInputStates)
            {
                if (deviceComponents.FirstOrDefault(m => m.Name == item.Name && m is DigitalInputBase) is DigitalInputBase input)
                {
                    this.StackerHaveTrayInputs.Add((input, item.State));
                }
                else
                {
                    return rtn;
                }
            }

            return rtn;
        }



        public override bool Initialize()
        {
            this.InitialParams();
            this.UpPosz.AxisList[0].Axis = AxisZ;
            this.DownPosz.AxisList[0].Axis = AxisZ;
            this.HardWaresAndParams.AxisPosCollections.Add(UpPosz);
            this.HardWaresAndParams.AxisPosCollections.Add(DownPosz);

            this.HardWaresAndParams.DeviceComponents.Add(AxisZ);
            this.HardWaresAndParams.DeviceComponents.AddRange(this.StackerFillInputs.Select(s => s.Item1));
            this.HardWaresAndParams.DeviceComponents.AddRange(this.StackerHaveTrayInputs.Select(s => s.Item1));

            base.Initialize();
            return true;
        }

        public bool IsHaveTray(out bool isHaveTray)
        {
            bool rtn = true;
            //rtn &= this.MoveTo(DownPosz);
            rtn &= CheckInputStateAll(StackerHaveTrayInputs, out isHaveTray);
            this.Parent.AddInfo($"{rtn}{this.DisplayName}检测有料结果:{isHaveTray}");
            return rtn;
        }

        public bool IsFilled(out bool isFill)
        {
            bool rtn = true;
            rtn &=  CheckInputStateAll(StackerFillInputs, out isFill);
            this.Parent.AddInfo($"{rtn}{this.DisplayName}检测料仓满料结果:{isFill}");
            return rtn;
        }

        public bool MoveZToUp()
        {
           return this.MoveTo(UpPosz);
        }

        public bool MoveZDown()
        {
            return this.MoveTo(DownPosz);
        }

        public bool StackTray()
        {
            bool rtn = true;
            if (this.IsFilled(out bool isFill) && !isFill&&
                IsHaveTray(out bool isHaveTray) && isHaveTray)
            {
                if (rtn) rtn &= MoveZToUp();
                if (rtn) rtn &= MoveZDown();
            }
            else rtn = false;

            return rtn;
        }

    }
}