/************************************************************************
 * 项目名称 :  Mars.SP.Machine
 * 项目描述 :     
 * 类 名 称 :  TransferTrayModule
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/8/14 14:00:05
 * 更新时间 :  2025/8/14 14:00:05
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.Core;
using Mars.SP.HardWare;
using Mars.SP.HardwareView.MotionCard;
using Mars.SP.MControl.WPFControlLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Xml.Serialization;

namespace Mars.SP.Machine
{
    public class TransferTrayModule : HardwareModuleWithMulitAxisAndZ
    {
        public TransferTrayModule() 
        {
            //DemoUIBase = new TransferTrayModuleDemoView(this);
        }

        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new TransferTrayModuleDemoView(this);
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }


        public List<IONameAndState> HaveTrayStates = new List<IONameAndState>();
        private List<(DigitalInputBase, bool)> HaveTrayInputs { get; set; } = new List<(DigitalInputBase, bool)>();

        public string AxisXName { get; set; } = "";
        public string AxisZName { get; set; } = "";

        [XmlIgnore]
        public AxisBase AxisX { get; set; }
        [XmlIgnore]
        public AxisBase AxisZ { get; set; }


        public AxisPosCollection UpPosZ { get; set; } = new AxisPosCollection() { PosName = "Z轴顶料位", AxisNum = 1 };
        public AxisPosCollection DownPosZ { get; set; } = new AxisPosCollection() { PosName = "Z轴放料位", AxisNum = 1 };
        public AxisPosCollection SafePosZ { get; set; } = new AxisPosCollection() { PosName = "Z轴安全位", AxisNum = 1 };

        public AxisPosCollection GetOrPutCarrayPosX { get; set; } = new AxisPosCollection() { PosName = "X轴取放料位置", AxisNum = 1 };
        public AxisPosCollection WaittCarrayPosX { get; set; } = new AxisPosCollection() { PosName = "X轴等待位置", AxisNum = 1 };

        public override bool Create()
        {

            this.HardWaresAndParams.DeviceComponentsNameList.Clear();
            this.HardWaresAndParams.DevicesNameList.Add(MotionCardName);

            this.HardWaresAndParams.DeviceComponentsNameList.Add(AxisXName);
            this.HardWaresAndParams.DeviceComponentsNameList.Add(AxisZName);

            foreach (var item in HaveTrayStates)
            {
                this.HardWaresAndParams.DeviceComponentsNameList.Add(item.Name);
            }

            UpPosZ.AxisList= new System.Collections.ObjectModel.ObservableCollection<AxisPos>
            {
                new AxisPos() { AxisName = "Z", Pos = 0 }
            };

            DownPosZ.AxisList = new System.Collections.ObjectModel.ObservableCollection<AxisPos>
            {
                new AxisPos() { AxisName = "Z", Pos = 0 }
            };

            SafePosZ.AxisList = new System.Collections.ObjectModel.ObservableCollection<AxisPos>
            {
                new AxisPos() { AxisName = "Z", Pos = 0 }
            };

            GetOrPutCarrayPosX.AxisList = new System.Collections.ObjectModel.ObservableCollection<AxisPos>
            {
                new AxisPos() { AxisName = "X", Pos = 0 }
            };

            WaittCarrayPosX.AxisList = new System.Collections.ObjectModel.ObservableCollection<AxisPos>
            {
                new AxisPos() { AxisName = "X", Pos = 0 }
            };

            this.HardWaresAndParams.AxisPosCollections.Add(UpPosZ);
            this.HardWaresAndParams.AxisPosCollections.Add(DownPosZ);
            this.HardWaresAndParams.AxisPosCollections.Add(SafePosZ);
            this.HardWaresAndParams.AxisPosCollections.Add(GetOrPutCarrayPosX);
            this.HardWaresAndParams.AxisPosCollections.Add(WaittCarrayPosX);
            return true;
        }

        public override bool IniHardware()
        {
            HardwareStationBase hardwareStation = this.Parent as HardwareStationBase;
            bool result = false;

            List<DeviceBase> devices = hardwareStation.HardWaresAndParams.Devices.ToList();
            IDevice device = devices.FirstOrDefault(d => d.Name == MotionCardName);
            MotionCard = device as MotionCardBase;
            if (MotionCard == null)
                throw new ArgumentNullException(nameof(MotionCard), "MotionCard cannot be null.");

            AxisX = (AxisBase)MotionCard.GetAxis(AxisXName);
            AxisZ = (AxisBase)MotionCard.GetAxis(AxisZName);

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
            }
            result = true;
            return result;
        }

        public override bool Initialize()
        {
            this.InitialParams();

            UpPosZ.AxisList[0].Axis = this.AxisZ;
            DownPosZ.AxisList[0].Axis = this.AxisZ;
            SafePosZ.AxisList[0].Axis = this.AxisZ;
            GetOrPutCarrayPosX.AxisList[0].Axis = this.AxisX;
            WaittCarrayPosX.AxisList[0].Axis = this.AxisX;

            this.HardWaresAndParams.AxisPosCollections.Add(UpPosZ);
            this.HardWaresAndParams.AxisPosCollections.Add(DownPosZ);
            this.HardWaresAndParams.AxisPosCollections.Add(SafePosZ);
            this.HardWaresAndParams.AxisPosCollections.Add(GetOrPutCarrayPosX);
            this.HardWaresAndParams.AxisPosCollections.Add(WaittCarrayPosX);

            this.HardWaresAndParams.DeviceComponents.Add(AxisX);
            this.HardWaresAndParams.DeviceComponents.Add(AxisZ);
            foreach (var item in HaveTrayInputs)
            {
                this.HardWaresAndParams.DeviceComponents.Add(item.Item1);
            }

            base.Initialize();
            return true;
        }



        public bool IsHaveTray(out bool isHaveTray)
        {
            bool rtn = false;
            //if (rtn) rtn &= this.MoveTo(this.UpPosz);
            rtn = CheckInputStateAll(HaveTrayInputs, out isHaveTray); ;
            this.Parent.AddInfo($"{rtn}{this.DisplayName}检测有料结果:{isHaveTray}");
            return rtn;
        }

        public bool MoveSafePosZ()
        {
            this.Parent.AddInfo($"Z轴开始移动：{SafePosZ.PosName}");
            return MoveTo(SafePosZ);
        }

        public bool MoveUpPosZ()
        {
            this.Parent.AddInfo($"Z轴开始移动：{UpPosZ.PosName}");
            return MoveTo(UpPosZ);
        }
        public bool MoveDownPosZ()
        {
            this.Parent.AddInfo($"Z轴开始移动：{DownPosZ.PosName}");
            return MoveTo(DownPosZ);
        }

        public bool MoveGetOrPutCarrayPosX()
        {
            return MoveTo(GetOrPutCarrayPosX);
        }

        public bool MoveWaittCarrayPosX()
        {
            return MoveTo(WaittCarrayPosX);
        }

        double offset = 0.05;
        public bool IsTrayUPosZ()
        {
            bool rtn = AxisZ.GetEncRule(out double pos);
            this.Parent.AddInfo($"Z轴当前位置：{pos:F3},目标->{UpPosZ.PosName}，位置：{UpPosZ.AxisList[0].Pos}");
            return rtn && Math.Abs(pos - UpPosZ.AxisList[0].Pos) < offset;
        }

        public bool IsTrayDownPosZ()
        {
            bool rtn = AxisZ.GetEncRule(out double pos);
            this.Parent.AddInfo($"Z轴当前位置：{pos:F3},目标->{DownPosZ.PosName}，位置：{DownPosZ.AxisList[0].Pos}");
            return rtn && Math.Abs(pos - DownPosZ.AxisList[0].Pos) < offset;
        }

        public bool IsTraySafePosZ()
        {
            bool rtn = AxisZ.GetEncRule(out double pos);
            this.Parent.AddInfo($"Z轴当前位置：{pos:F3},目标->{SafePosZ.PosName}，位置：{SafePosZ.AxisList[0].Pos}");
            return rtn && Math.Abs(pos - SafePosZ.AxisList[0].Pos) < offset;
        }

        public bool PutTray()
        {
            bool rtn = true;
            this.Parent.AddInfo($"{rtn}{this.DisplayName}放料开始...");
            if (IsHaveTray(out bool ishaveTray)&& !ishaveTray)
            {
                if (!IsTraySafePosZ())
                    rtn &= MoveSafePosZ();

                if (rtn) rtn &= MoveGetOrPutCarrayPosX();
                if (rtn) rtn &= MoveDownPosZ();
                if (rtn) rtn &= MoveUpPosZ();
                if (rtn) rtn &=MoveWaittCarrayPosX();
            }
            else
                rtn = true;
            this.Parent.AddInfo($"{rtn}{this.DisplayName}放料结束。");
            return rtn;
        }

        public bool GetTray()
        {
            bool rtn = true;
            this.Parent.AddInfo($"{rtn}{this.DisplayName}取料开始...");
            if (IsHaveTray(out bool ishaveTray) && ishaveTray)
            {
                if (!IsTrayUPosZ())
                    rtn &= MoveUpPosZ();

                if (rtn) rtn &= MoveGetOrPutCarrayPosX();
                if (rtn) rtn &= MoveDownPosZ();
                if (rtn) rtn &= MoveSafePosZ();
                //if (rtn) rtn &= MoveWaittCarrayPosX();
            }
            else
            {
                this.Parent.AddError($"{rtn}{this.DisplayName}移载无料！");
                rtn = false;
            }
               

            this.Parent.AddInfo($"{rtn}{this.DisplayName}取料结束。");
            return rtn;
        }

    }
}