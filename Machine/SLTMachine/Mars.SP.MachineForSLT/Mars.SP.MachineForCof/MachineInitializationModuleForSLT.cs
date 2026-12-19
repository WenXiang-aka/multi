/************************************************************************
 * 项目名称 :  Mars.SP.Machine
 * 项目描述 :     
 * 类 名 称 :  MachineInitializationModule
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/8/13 18:47:21
 * 更新时间 :  2025/8/13 18:47:21
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using HandyControl.Controls;
using Mars.SP.Common;
using Mars.SP.Core;
using Mars.SP.HardWare;
using Mars.SP.HardwareView.IOCardView.Views;
using Mars.SP.HardwareView.MotionCard;
using Mars.SP.Machine;
using Mars.SP.MachineForCof;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using Mars.SP.MControl.WPFUserControlLibrary;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Input;
using System.Xml.Serialization;
using static MaterialDesignThemes.Wpf.Theme.ToolBar;

namespace Mars.SP.MachineForSLT
{
    public class MachineInitializationModuleForSLT : MachineInitializationModule
    {
        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new MachineInitializationMachineForSLTDemoView(this);
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }
        public MachineInitializationModuleForSLT()
        {
            this.Name = "MachineInitializationMachineForSLT";
            this.DisplayName = "初始化模块SLT";

            //this.DemoUIBase = new MachineInitializationModuleDemoView(this);
        }


        public Tape Tape { get; set; } = new Tape();

        public override bool Create()
        {
            this.HomeAxisNameList = new List<string>() { /*"贴膜1U轴", "贴膜2U轴", "入口调宽步进", "出口调宽步进", "上滚压Y轴", "下滚压Y轴"*/ };
            this._sunLightNameList = new List<string>() { /*"日光灯"*/ };
            this.OutPutsNameAndState = new List<IONameAndState>() 
            { 
                new IONameAndState() { Name = "气泵通电控制", State = true },
                new IONameAndState() { Name = "柔性定位松", State = false },
                new IONameAndState() { Name = "柔性定位紧", State = true }, 
            };

            SafePosAxisNameList = new List<string>() { "夹爪1", "夹爪2", "夹爪3", "夹爪4", "夹爪5", "电缸1","电缸2" ,"电缸3"};

            #region 安全位置

            this.SafeAxisCollection.Clear();


            foreach (var item in SafePosAxisNameList)
            {
                AxisPosCollection axisPosCollection = new AxisPosCollection() { PosName = item + "安全位置", AxisList = new ObservableCollection<AxisPos>() { new AxisPos() { AxisName = "Z", Pos = 0 } } };
                SafeAxisCollection.Add(axisPosCollection);
            }


            #endregion

            this.SafeDoorInputNameAndStates = new List<IONameAndState>()
            {
                //new IONameAndState(){ Name="后安全门1",State=true},
                //new IONameAndState(){ Name="后安全门2",State=true},
                //new IONameAndState(){ Name="后安全门3",State=true},
                //new IONameAndState(){ Name="后安全门4",State=true},
            };

            StartBtnInputName = new IONameAndState();
            StopBtnInputName = new IONameAndState() { Name = "急停反馈", State = false };
            EmgStopBtnInputName = new IONameAndState() { Name = "急停反馈", State = false }; ;
            PasueBtnInputName = new IONameAndState();
            ResumeBtnInputName = new IONameAndState();
            ResetBtnInputName = new IONameAndState();


            return true;
        }

        
        public override bool IniHardware()
        {
            IDevice device = DevicesManager.Instance.Devices.FirstOrDefault(d => d.Name == MotionCardName);
            _motionCard = device as MotionCardBase;

            digitalOutputBases = _motionCard.deviceParam.DigitOutputs;
            digitInputtBases = _motionCard.deviceParam.DigitInputs;
            base.SvonAxes();


            #region 日光灯/风扇

            //this._fanOutputList.Clear();
            //foreach (var f in _fanOutNameList)
            //{
            //    var fan = digitalOutputBases.FirstOrDefault(d => d.Name.Equals(f));
            //    if (fan != null)
            //        this._fanOutputList.Add((DigitalOutputBase)fan);
            //}


            #region 安全轴系初始化
            List<AxisBase> axisList = DevicesManager.Instance.GetDeviceComponent<AxisBase>();


            this._safePosAxisList.Clear();
            foreach (var item in SafePosAxisNameList)
            {
                IAxis axisBase = axisList.FirstOrDefault(a=>a.Name== item);
                if (axisBase != null)
                {
                    _safePosAxisList.Add(axisBase);
                }
            }

            if (SafeAxisCollection.Count == _safePosAxisList.Count)
            {
                for (int i = 0; i < SafeAxisCollection.Count; i++)
                {
                    SafeAxisCollection[i].AxisList[0].Axis = _safePosAxisList[i];
                }
            }

            #endregion

            #endregion

            this.SunLightOutIni();

            this._startBtnDI = ((DigitalInputBase)digitInputtBases.FirstOrDefault(m => m.Name == StartBtnInputName.Name), StartBtnInputName.State);
            this._stopBtnDI = ((DigitalInputBase)digitInputtBases.FirstOrDefault(m => m.Name == StopBtnInputName.Name), StopBtnInputName.State);
            this._emgBtnBtnDI = ((DigitalInputBase)digitInputtBases.FirstOrDefault(m => m.Name == EmgStopBtnInputName.Name), EmgStopBtnInputName.State);
            this._pasueBtnDI = ((DigitalInputBase)digitInputtBases.FirstOrDefault(m => m.Name == PasueBtnInputName.Name), PasueBtnInputName.State);
            this._resetBtnDI = ((DigitalInputBase)digitInputtBases.FirstOrDefault(m => m.Name == ResetBtnInputName.Name), ResetBtnInputName.State);
            this._resumeBtnDI = ((DigitalInputBase)digitInputtBases.FirstOrDefault(m => m.Name == ResumeBtnInputName.Name), ResumeBtnInputName.State);

            this.IniOutput();
            this.SetIniOutput();

            return true;
        }

        public override bool Initialize()
        {
            base.Initialize();
            //this.HardWaresAndParams.AxisPosCollections.AddRange(SafePosDataForCofAttach1.SafeAxisCollection);
            //this.HardWaresAndParams.AxisPosCollections.AddRange(SafePosDataForCofAttach2.SafeAxisCollection);


            //hrj 0805 检查夹爪是否有料，无料状态下初始化夹爪

            return true;
        }

        public override bool MoveAxesToSafePos()
        {
            bool rtn = true;

            Thread.Sleep(1000);
            foreach (var item in SafeAxisCollection)
            {
                Thread.Sleep(100);
                //如果夹爪安全位置大于当前位置则移动到当前位置
                if (item.GetPos(0) > item.AxisList[0].GetAxisPos())
                    rtn &= item.AxisList[0].Axis.Move(item.GetPos(0), 10, 10, EMoveMode.Abs);
            }

            return rtn;
        }
     

    }

  
    public enum SafeZOrientation
    {
        Up, Down,Middle
    }

    public enum SafeRegionType
    {
        None = 0,
        FeedRegion = 1,
        MiddleRegion = 2,
        TapeRegion = 3,
    }
}