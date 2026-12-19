/************************************************************************
 * 项目名称 :  Mars.SP.Machine
 * 项目描述 :     
 * 类 名 称 :  FeedModule
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/8/12 19:15:49
 * 更新时间 :  2025/8/12 19:15:49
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
using System.Windows.Documents;
using System.Xml.Serialization;

namespace Mars.SP.Machine
{
    public class FeedModule : HardwareModuleWithAxis
    {
        public FeedModule()
        {
            //this.DemoUIBase = new FeedModuleDemoView(this);
        }

        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new FeedModuleDemoView(this);
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }
        public CylinderModule CylinderModule { get; set; } = new CylinderModule();
        public AxisPosCollection UpPosz { get; set; } = new AxisPosCollection() { PosName = "升高位置", AxisNum = 1 };
       // public AxisPosCollection CentrePosz { get; set; } = new AxisPosCollection() { PosName = "中间位置", AxisNum = 1 };
        public AxisPosCollection DownPosz { get; set; } = new AxisPosCollection() { PosName = "底层位置", AxisNum = 1 };
        [XmlIgnore]
        public AxisBase AxisZ { get; set; }
       
        [Persistence]
        public string AxisZName { get; set; } = "上料升降轴";

        [Persistence]
        public List<IONameAndState> FeedOutputStates { get; set; } = new List<IONameAndState>();
        public List<IONameAndState> FeedEmptyInputStates { get; set; } = new List<IONameAndState>();

        public List<IONameAndState> HaveTrayInputStates { get; set; } = new List<IONameAndState>();

        [XmlIgnore]
        protected List<(DigitalOutputBase, bool)> FeedOutputs { get; set; } = new List<(DigitalOutputBase, bool)>();
        [XmlIgnore]
        protected List<(DigitalInputBase, bool)> FeedEmptyInputs { get; set; } = new List<(DigitalInputBase, bool)>();
        [XmlIgnore]
        protected List<(DigitalInputBase, bool)> HaveTrayInputs { get; set; } = new List<(DigitalInputBase, bool)>();

        public ParamDataItemBool IsCheckInput { get; set; } = new ParamDataItemBool() { Label = "检测输出信号" };

        public ParamDataItenNum ProductHeight { get; set; } = new ParamDataItenNum() { Label = "产品厚度", DecimalPlaces = 2 };

        private void IniAxisPosCollectionList()
        {
            this.HardWaresAndParams.AxisPosCollections.Clear();
            this.HardWaresAndParams.AxisPosCollections.Add(UpPosz);
            //this.HardWaresAndParams.AxisPosCollections.Add(CentrePosz);
            this.HardWaresAndParams.AxisPosCollections.Add(DownPosz);
        }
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

            this.CylinderModule.Create();
            this.HardWaresAndParams.DeviceComponentsNameList.AddRange(this.CylinderModule.HardWaresAndParams.DeviceComponentsNameList);
            this.HardWaresAndParams.DeviceComponentsNameList.AddRange(FeedOutputStates.Select(s => s.Name));
            this.HardWaresAndParams.DeviceComponentsNameList.AddRange(FeedEmptyInputStates.Select(s => s.Name));
            this.HardWaresAndParams.DeviceComponentsNameList.AddRange(HaveTrayInputStates.Select(s => s.Name));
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
                List<IDeviceComponent> deviceComponents = hardwareStation.HardWaresAndParams.DeviceComponents.ToList();
                foreach (var item in FeedOutputStates)
                {
                    if (deviceComponents.FirstOrDefault(m => m.Name == item.Name && m is DigitalOutputBase) is DigitalOutputBase output)
                    {
                        this.FeedOutputs.Add((output, item.State));
                    }
                    else
                    {
                        return rtn;
                    }
                }

                foreach (var item in FeedEmptyInputStates)
                {
                    if (deviceComponents.FirstOrDefault(m => m.Name == item.Name && m is DigitalInputBase) is DigitalInputBase input)
                    {
                        this.FeedEmptyInputs.Add((input, item.State));
                    }
                    else
                    {
                        return rtn;
                    }
                }

                foreach (var item in HaveTrayInputStates)
                {
                    if (deviceComponents.FirstOrDefault(m => m.Name == item.Name && m is DigitalInputBase) is DigitalInputBase input)
                    {
                        this.HaveTrayInputs.Add((input, item.State));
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

        public bool CheckExtendInput()
        {
            bool rtn = false;
            foreach (var item in FeedEmptyInputs)
            {
                item.Item1.GetInput(out rtn);
            }
            return rtn;
        }

        public override bool Initialize()
        {
            this.InitialParams();
            UpPosz.AxisList[0].Axis = AxisZ;
            //CentrePosz.AxisList[0].Axis = AxisZ;
            DownPosz.AxisList[0].Axis = AxisZ;
            this.HardWaresAndParams.AxisPosCollections.Add(UpPosz);
            //this.HardWaresAndParams.AxisPosCollections.Add(CentrePosz);
            this.HardWaresAndParams.AxisPosCollections.Add(DownPosz);
            this.HardWaresAndParams.DeviceComponents.Add(AxisZ);
            //this.HardWaresAndParams.DeviceComponents.AddRange(SetOutPutGetInputModule.HardWaresAndParams.DeviceComponents);
            //this.HardWaresAndParams.AxisPosCollections.AddRange(this.TrayMoveModule.HardWaresAndParams.AxisPosCollections);
            List<IDeviceComponent> deviceComponents = new List<IDeviceComponent>();
            deviceComponents.AddRange(FeedOutputs.Select(s => s.Item1));
            deviceComponents.AddRange(FeedEmptyInputs.Select(s => s.Item1));
            deviceComponents.AddRange(HaveTrayInputs.Select(s => s.Item1));

            this.CylinderModule.Initialize();
            this.HardwareModuleBaseList.Add(this.CylinderModule);
            deviceComponents.AddRange(CylinderModule.HardWaresAndParams.DeviceComponents);

            var distinctDeviceComponents = deviceComponents.Distinct();
            HardWaresAndParams.DeviceComponents.AddRange(distinctDeviceComponents);


            base.Initialize();
            this.HardWaresAndParams.Params.Add(IsCheckInput);
            this.HardWaresAndParams.Params.Add(ProductHeight);

            return true;
        }

        public bool IsEmpty(out bool isEmpty)
        {
           return this.CheckInputStateAll(this.FeedEmptyInputs, out isEmpty);
        }

        public bool IsHaveTray(out bool isConveyHaveTray)
        {
            isConveyHaveTray = false;
            bool rtn = true;
            //if (rtn) rtn &= this.MoveTo(this.UpPosz);
            if (rtn) rtn &= this.CheckInputStateAll(this.HaveTrayInputs, out isConveyHaveTray);
            this.Parent.AddInfo($"{rtn}{this.DisplayName}检测有料结果:{isConveyHaveTray}");
            return rtn;
        }

        bool isWarningStarve = false;

        [XmlIgnore]
        public bool IsManualStopFeed = false;

        public bool Action()
        {
            bool rtn = true;
            string feedEmptyAdvanceAlertStr = "上料仓物料即将用完，请人工上料！";
            string feedEmptyStr = "上料仓为空，请人工上料！点击“是”将继续运行!,点击“否”将退出运行！";

            bool isEmpty;
            this.StateType = StateType.Running;

            if ((rtn = CylinderModule.IsStretch(out bool isStretch)) && !isStretch)
            {
                if (rtn) rtn &= CylinderModule.Stretch();
            }

            if ((rtn &= IsEmpty(out isEmpty)))
            {
                if (isEmpty && !isWarningStarve)
                {
                    this.Parent.ShowWarnMessageBox(feedEmptyAdvanceAlertStr);
                    isWarningStarve = true;
                }

                if (rtn) rtn &= this.MoveTo(this.DownPosz);
                bool isHaveTray = false;
                if (rtn) rtn &= IsHaveTray(out isHaveTray);
                if (rtn && !isHaveTray)
                {

                    if (rtn) rtn &= this.MoveTo(this.UpPosz);
                    if (rtn) rtn &= this.CylinderModule.Retract();
                    if (rtn) rtn &= this.MoveTo(this.AxisZ, this.UpPosz.GetX() - this.ProductHeight.Value);
                    if (rtn) rtn &= this.CylinderModule.Stretch();
                    if (rtn) rtn &= this.MoveTo(this.DownPosz);

                    this.IsHaveTray(out isHaveTray);
                    if (!isHaveTray)
                    {
                        this.Parent.ShowWarnMessageBox(feedEmptyStr);

                        if (rtn && this.Parent.ShowYesNoMessageBox(feedEmptyStr, () => (IsEmpty(out isEmpty) && !isEmpty)))
                        {
                        }
                        else
                        {
                            this.Parent.AddError(feedEmptyStr);

                            this.Parent.ShowWarnMessageBox("将不继续上料！,如果重新上料，请先点击“停止”按钮，在点击“自动运行”按钮！");
                            IsManualStopFeed = true;
                            rtn = false;
                        }

                        isWarningStarve = false;
                    } 
                }
            }

            this.StateType = StateType.Completed;
            return rtn;
        }

  
    }
}