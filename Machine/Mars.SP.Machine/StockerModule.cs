/************************************************************************
 * 项目名称 :  Mars.SP.Machine
 * 项目描述 :     
 * 类 名 称 :  StockerModule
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
    public class StockerModule : HardwareModuleBase
    {
        public string AxisZName { get; set; } = "上料升降轴";
        public string MotionCardName { get; set; } = "MotionCard0";

        public List<IONameAndState> StockerFillInputStates { get; set; } = new List<IONameAndState>();
        protected List<(DigitalInputBase, bool)> StockerFillInputs { get; set; } = new List<(DigitalInputBase, bool)>();

        public List<IONameAndState> StockerHaveTrayInputStates { get; set; } = new List<IONameAndState>();
        protected List<(DigitalInputBase, bool)> StockerHaveTrayInputs { get; set; } = new List<(DigitalInputBase, bool)>();

        [XmlIgnore]
        public AxisBase AxisZ { get; set; }
        [XmlIgnore]
        public MotionCardBase MotionCard;
        public AxisPosCollection UpPosz { get; set; } = new AxisPosCollection() { PosName = "升高位置", AxisNum = 1 };
        public AxisPosCollection DownPosz { get; set; } = new AxisPosCollection() { PosName = "底层位置", AxisNum = 1 };

        public ParamDataItenNum VelParam { get; set; } = new ParamDataItenNum { Label = "速度", Value = 10, DecimalPlaces = 1 };
        private double _vel => VelParam.Value;
        public ParamDataItenNum AccTimeParam { get; set; } = new ParamDataItenNum { Label = "加速时间", Value = 0.1, DecimalPlaces = 3 };
        private double accTime => AccTimeParam.Value;
        private double _acc => this._vel / accTime;

        public override bool Create()
        {
            this.HardWaresAndParams.DevicesNameList.Add(MotionCardName);
            this.HardWaresAndParams.DeviceComponentsNameList.Add(AxisZName);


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

            foreach (var item in StockerFillInputStates)
            {
                if (deviceComponents.FirstOrDefault(m => m.Name == item.Name && m is DigitalInputBase) is DigitalInputBase input)
                {
                    this.StockerFillInputs.Add((input, item.State));
                }
                else
                {
                    return rtn;
                }
            }

            foreach (var item in StockerHaveTrayInputStates)
            {
                if (deviceComponents.FirstOrDefault(m => m.Name == item.Name && m is DigitalInputBase) is DigitalInputBase input)
                {
                    this.StockerHaveTrayInputs.Add((input, item.State));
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
            this.UpPosz.AxisList[0].Axis = AxisZ;
            this.DownPosz.AxisList[0].Axis = AxisZ;
            this.HardWaresAndParams.AxisPosCollections.Add(UpPosz);
            this.HardWaresAndParams.AxisPosCollections.Add(DownPosz);

            this.HardWaresAndParams.DeviceComponents.Add(AxisZ);
            this.HardWaresAndParams.DeviceComponents.AddRange(this.StockerFillInputs.Select(s => s.Item1));
            this.HardWaresAndParams.DeviceComponents.AddRange(this.StockerHaveTrayInputs.Select(s => s.Item1));
            return true;
        }

        public bool IsHaveTray(out bool isHaveTray)
        {
            return CheckInputState(StockerHaveTrayInputs, out isHaveTray);
        }

        public bool MoveTo(AxisPosCollection axisPosCollection)
        {
            var axes = axisPosCollection.AxisList.Select(a => (AxisBase)a.Axis).ToList();
            var poslist = axisPosCollection.AxisList.Select(a => a.Pos).ToList();
            return MotionCard.Move(axes, poslist, _vel, _vel / accTime, EMoveMode.Abs);
        }

        public bool MoveZToUp()
        {
           return this.MoveTo(UpPosz);
        }

        public bool MoveZDown()
        {
            return this.MoveTo(DownPosz);
        }

        public bool StockTray()
        {
            bool rtn = true;
            if (IsHaveTray(out bool isHaveTray) && isHaveTray)
            {
                if (rtn) rtn &= MoveZToUp();
                if (rtn) rtn &= MoveZDown();
            }
            else rtn = false;

            return rtn;
        } 

    }
}