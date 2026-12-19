/************************************************************************
 * 项目名称 :  Mars.SP.Machine
 * 项目描述 :     
 * 类 名 称 :  FeederModule
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/7/17 8:40:50
 * 更新时间 :  2025/7/17 8:40:50
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.HardWare;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Navigation;
using System.Xml.Serialization;

namespace Mars.SP.Machine
{
    public class FeederModule : HardwareModuleBase
    {
        public FeederModule()
        {
            //this.DemoUIBase = new FeederModuleDemoView(this);
        }

        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new FeederModuleDemoView(this);
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }

        public TrayMoveModule TrayMoveModule { get; set; } = new TrayMoveModule();
        public SetOutPutGetInputModule SetOutPutGetInputModule { get; set; } = new SetOutPutGetInputModule();
        public ParamDataItenNum FeederOverTime { get; set; } = new ParamDataItenNum() { Label = "出料延时（s）", Value = 1, DecimalPlaces = 2 };

        public override bool Create()
        {
           
            this.TrayMoveModule.TrayPointType = TrayPointType.XY;
            this.TrayMoveModule.Create();
            this.SetOutPutGetInputModule.Create();

            this.HardWaresAndParams.DevicesNameList.Add(TrayMoveModule.MotionCardName);
            this.HardWaresAndParams.DeviceComponentsNameList.Add(TrayMoveModule.AxisXName);
            this.HardWaresAndParams.DeviceComponentsNameList.Add(TrayMoveModule.AxisYName);
            this.HardWaresAndParams.DeviceComponentsNameList.AddRange(SetOutPutGetInputModule.InputStates.Select(p => p.Name));
            this.HardWaresAndParams.DeviceComponentsNameList.AddRange(SetOutPutGetInputModule.OutputStates.Select(p => p.Name));
            return true;
        }

        public override bool Initialize()
        {
            this.InitialParams();
            this.TrayMoveModule.Initialize();
            this.SetOutPutGetInputModule.Initialize();
            this.HardwareModuleBaseList.Add(this.TrayMoveModule);
            this.HardwareModuleBaseList.Add(this.SetOutPutGetInputModule);
            this.HardWaresAndParams.Params.AddRange(TrayMoveModule.HardWaresAndParams.Params);
            this.HardWaresAndParams.Params.AddRange(SetOutPutGetInputModule.HardWaresAndParams.Params);
            this.HardWaresAndParams.DeviceComponents.AddRange(TrayMoveModule.HardWaresAndParams.DeviceComponents);
            this.HardWaresAndParams.DeviceComponents.AddRange(SetOutPutGetInputModule.HardWaresAndParams.DeviceComponents);
            this.HardWaresAndParams.AxisPosCollections.AddRange(this.TrayMoveModule.HardWaresAndParams.AxisPosCollections);

            this.HardWaresAndParams.Params.Add(this.FeederOverTime);
            return true;
        }

        public override bool IniHardware()
        {
            this.TrayMoveModule.Parent = this.Parent;
            this.TrayMoveModule.ManualResetEvent = this.Parent.ManualResetEvent;
            this.SetOutPutGetInputModule.Parent = this.Parent;
            this.SetOutPutGetInputModule.ManualResetEvent = this.Parent.ManualResetEvent;
            bool rtn = this.TrayMoveModule.IniHardware();
            rtn &= this.SetOutPutGetInputModule.IniHardware();
            this.StateType = Core.StateType.Success;
            return rtn;
        }

        public bool Feed()
        {
            this.StateType = Core.StateType.Normal;
            this.WaitOne();
            if (this.StateType == Core.StateType.Stoped) return false;
            this.Parent.AddInfo($"{this.DisplayName}出膜开始...");
            this.SetOutPutGetInputModule.IsCheckInput.Value = true;
            bool rtn = this.SetOutPutGetInputModule.SetOutputs(true);           
            this.SetOutPutGetInputModule.IsCheckInput.Value = false;
            rtn &= this.SetOutPutGetInputModule.SetOutputs(false);
            Thread.Sleep((int)this.FeederOverTime.Value * 1000);
            this.Parent.AddInfo($"{rtn}{this.DisplayName}出膜完成...");
            this.StateType = Core.StateType.Success;
            return rtn;
        }

        public bool IsHaveFilm(out bool isHave)
        {
            bool rtn = false;
            rtn = this.CheckInputStateAny(SetOutPutGetInputModule.Inputs, out isHave);
            this.Parent.AddInfo($"{rtn}{this.DisplayName}检测有料结果:{isHave}");
            return rtn;
        }

        public bool CheckFeeded()
        {
            Thread.Sleep((int)this.FeederOverTime.Value * 1000);
            bool isOverTime = IsOverTime(() => this.StateType == Core.StateType.Success, 2);
            this.ErrorInfo += "等待供料器反馈信号超时！";
            return !isOverTime;
        }


        public bool IsHaveProduct(out bool isHaveProduct)
        {
            return this.CheckInputStateAll(this.SetOutPutGetInputModule.Inputs, out isHaveProduct);
        }


        public List<double> GetPos(int xNumb, int yNumb)
        {
            return this.TrayMoveModule.GetPos(xNumb, yNumb);
        }

        public bool MoveToByRowAndCol(int xNumb, int yNumb)
        {
            return this.TrayMoveModule.MoveToByRowAndCol(xNumb, yNumb);
        }

    }
}