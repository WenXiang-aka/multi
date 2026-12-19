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
            this.DisplayName = "初始化模块";

            //this.DemoUIBase = new MachineInitializationModuleDemoView(this);
        }

        public SafePosDataForCof SafePosDataForCofAttach1 { get; set; }
        public SafePosDataForCof SafePosDataForCofAttach2 { get; set; }

        public Tape Tape { get; set; } = new Tape();

        public override bool Create()
        {
            this.HomeAxisNameList = new List<string>() { "贴膜1U轴", "贴膜2U轴"/*, "入口调宽步进", "出口调宽步进", "上滚压Y轴", "下滚压Y轴"*/ };
            this._sunLightNameList = new List<string>() { "日光灯" };
            this.OutPutsNameAndState = new List<IONameAndState>() { new IONameAndState() { Name = "模组吸尘", State = true }, };

            #region 安全位置
            SafePosDataForCofAttach1 = new SafePosDataForCof("贴膜1X轴", "贴膜1Y轴", "贴膜1Z轴", "贴膜1A轴");
            SafePosDataForCofAttach2 = new SafePosDataForCof("贴膜2X轴", "贴膜2Y轴", "贴膜2Z轴", "贴膜2A轴");

            SafePosDataForCofAttach1.Create();
            SafePosDataForCofAttach2.Create();

            this.SafeAxisCollection.Clear();


            //foreach (var item in SafePosAxisNameList)
            //{
            //    AxisPosCollection axisPosCollection = new AxisPosCollection() { PosName = item + "安全位置", AxisList = new ObservableCollection<AxisPos>() { new AxisPos() { AxisName = "Z", Pos = 0 } } };
            //    SafeAxisCollection.Add(axisPosCollection);
            //}


            #endregion

            this.SafeDoorInputNameAndStates = new List<IONameAndState>()
            {
                new IONameAndState(){ Name="后安全门1",State=true},
                new IONameAndState(){ Name="后安全门2",State=true},
                new IONameAndState(){ Name="后安全门3",State=true},
                new IONameAndState(){ Name="后安全门4",State=true},
            };

            return true;
        }

        public override bool IniHardware()
        {
            IDevice device = DevicesManager.Instance.Devices.FirstOrDefault(d => d.Name == MotionCardName);
            _motionCard = device as MotionCardBase;

            digitalOutputBases = _motionCard.deviceParam.DigitOutputs;
            digitInputtBases = _motionCard.deviceParam.DigitInputs;
            base.SvonAxes();

            this.SafePosDataForCofAttach1.SetAxis(_motionCard.deviceParam.Axes);
            this.SafePosDataForCofAttach2.SetAxis(_motionCard.deviceParam.Axes);

            #region 日光灯/风扇

            this._fanOutputList.Clear();
            foreach (var f in _fanOutNameList)
            {
                var fan = digitalOutputBases.FirstOrDefault(d => d.Name.Equals(f));
                if (fan != null)
                    this._fanOutputList.Add((DigitalOutputBase)fan);
            }

            #endregion

            this.SunLightOutIni();

            this._startBtnDI = ((DigitalInputBase)digitInputtBases.FirstOrDefault(m => m.Name == StartBtnInputName.Name), StartBtnInputName.State);
            this._stopBtnDI = ((DigitalInputBase)digitInputtBases.FirstOrDefault(m => m.Name == StopBtnInputName.Name), StopBtnInputName.State);
            this._emgBtnBtnDI = ((DigitalInputBase)digitInputtBases.FirstOrDefault(m => m.Name == EmgStopBtnInputName.Name), EmgStopBtnInputName.State);
            this._pasueBtnDI = ((DigitalInputBase)digitInputtBases.FirstOrDefault(m => m.Name == PasueBtnInputName.Name), PasueBtnInputName.State);
            this._resetBtnDI = ((DigitalInputBase)digitInputtBases.FirstOrDefault(m => m.Name == ResetBtnInputName.Name), ResetBtnInputName.State);
            this._resumeBtnDI = ((DigitalInputBase)digitInputtBases.FirstOrDefault(m => m.Name == ResumeBtnInputName.Name), ResumeBtnInputName.State);

            //this.IniOutput();
            this.SetIniOutput();

            return true;
        }

        public override bool Initialize()
        {
            base.Initialize();
            //this.HardWaresAndParams.AxisPosCollections.AddRange(SafePosDataForCofAttach1.SafeAxisCollection);
            //this.HardWaresAndParams.AxisPosCollections.AddRange(SafePosDataForCofAttach2.SafeAxisCollection);

            List<IDeviceComponent> deviceComponents = new List<IDeviceComponent>();
            deviceComponents.AddRange(SafePosDataForCofAttach1.Axes);
            deviceComponents.AddRange(SafePosDataForCofAttach2.Axes);
            foreach (var item in this.HomeAxisNameList)
            {
                deviceComponents.Add(this._motionCard.GetAxis(item));
            }

            this.HardWaresAndParams.DeviceComponents.AddRange(deviceComponents.Distinct());
            return true;
        }

        public override bool MoveAxesToSafePos()
        {
            bool rtn = true;
            var task1 = Task.Run(() => this.SafePosDataForCofAttach1.SafePosHandle());
            var task2 = Task.Run(() => this.SafePosDataForCofAttach2.SafePosHandle());

            Task.WaitAll(task1, task2);
            // return MoveAxesToSafePosAsync().Result;
            rtn = task1.Result && task2.Result;
            return rtn;
        }

        public async Task<bool> MoveAxesToSafePosAsync()
        {
            bool rtn = false;
            await Task.Run(() =>
              {
                  this.SafePosDataForCofAttach1.SafePosHandle();
                  this.SafePosDataForCofAttach2.SafePosHandle();
              });

            return rtn;
        }

        public bool CheckSafeUpPos(LogType logType)
        {
            bool rtn = false;
            if (logType == LogType.Attach1)
            {
                rtn = this.SafePosDataForCofAttach1.CheckSafeUpPos();
            }
            else if (logType == LogType.Attach2)
            {
                rtn = this.SafePosDataForCofAttach2.CheckSafeUpPos();
            }

            return rtn;
        }

        public bool CheckSafeDownPos(LogType logType)
        {
            bool rtn = false;
            if (logType == LogType.Attach1)
            {
                rtn = this.SafePosDataForCofAttach1.CheckSafeDownPos();
            }
            else if (logType == LogType.Attach2)
            {
                rtn = this.SafePosDataForCofAttach2.CheckSafeDownPos();
            }

            return rtn;
        }

        public bool CheckIsInMiddleRegion(LogType logType)
        {
            bool rtn = false;
            if (logType == LogType.Attach1)
            {
                rtn = this.SafePosDataForCofAttach1.CheckIsInMiddleRegion();
            }
            else if (logType == LogType.Attach2)
            {
                rtn = this.SafePosDataForCofAttach2.CheckIsInMiddleRegion();
            }

            return rtn;
        }

        public bool SafePosHandle(LogType logType)
        {
            bool rtn = false;
            if (logType == LogType.Attach1)
            {
                rtn = this.SafePosDataForCofAttach1.SafePosHandle();
            }
            else if (logType == LogType.Attach2)
            {
                rtn = this.SafePosDataForCofAttach2.SafePosHandle();
            }

            return rtn;
        }
    }

    public class SafePosDataForCof
    {
        public string AxisXName;
        public string AxisYName;
        public string AxisZName;
        public string AxisAName;

        private IAxis axisX;
        private IAxis axisY;
        private IAxis axisZ;
        private IAxis axisA;

        public SafePosDataForCof() { }
        public SafePosDataForCof(string xAxisName, string yAxisName, string zAxisName, string aAxisName)
        {
            AxisXName = xAxisName;
            AxisYName = yAxisName;
            AxisZName = zAxisName;
            AxisAName = aAxisName;
        }

        public AxisPosCollection AttachZSafeUpCommonHeight { get; set; } = new AxisPosCollection() { PosName = "贴膜Z上通用安全高度" };
        public AxisPosCollection AttachZSafeUpPos { get; set; } = new AxisPosCollection() { PosName = "贴膜Z上安全位置" };
        public AxisPosCollection AttachZMiddlePos { get; set; } = new AxisPosCollection() { PosName = "贴膜Z中间位置" };
        public AxisPosCollection AttachZSafeDownCommonHeight { get; set; } = new AxisPosCollection() { PosName = "贴膜Z下通用安全高度" };
        public AxisPosCollection AttachZSafeDownPos { get; set; } = new AxisPosCollection() { PosName = "贴膜Z下安全位置" };

        public AxisPosCollection AttachASafePos1 { get; set; } = new AxisPosCollection() { PosName = "A轴安全位置1" };
        public AxisPosCollection AttachASafePos2 { get; set; } = new AxisPosCollection() { PosName = "A轴安全位置2" };

        public AxisPosCollection AttachXYSafePos { get; set; } = new AxisPosCollection() { PosName = "贴膜XY安全位置" };

        public RectAxis2DRegion FeederSafeRegion { get; set; } = new RectAxis2DRegion() { RectListName = "供料器安全区域" };

        public RectAxis2DRegion MiddleSafeRegion { get; set; } = new RectAxis2DRegion() { RectListName = "中间安全区域" };

        public RectAxis2DRegion TapeSafeRegion { get; set; } = new RectAxis2DRegion() { RectListName = "Tape安全区域" };

        [XmlIgnore]
        public ObservableCollection<AxisPosCollection> SafeAxisCollection => new ObservableCollection<AxisPosCollection>() { AttachZSafeUpCommonHeight ,
            AttachZSafeUpPos,AttachZMiddlePos,AttachZSafeDownCommonHeight,AttachZSafeDownPos,AttachASafePos1,AttachASafePos2,AttachXYSafePos };

        public void Create()
        {
            AttachZSafeUpCommonHeight.AxisList = new ObservableCollection<AxisPos>()
            {
                 new AxisPos() { AxisName = "Z", Pos = 0 },
            };

            AttachZSafeUpPos.AxisList = new ObservableCollection<AxisPos>()
            {
                 new AxisPos() { AxisName = "Z", Pos = 0 },
            };

            AttachZMiddlePos.AxisList = new ObservableCollection<AxisPos>()
            {
                 new AxisPos() { AxisName = "Z", Pos = 0 },
            };

            AttachZSafeDownCommonHeight.AxisList = new ObservableCollection<AxisPos>()
            {
                 new AxisPos() { AxisName = "Z", Pos = 0 },
            };

            AttachZSafeDownPos.AxisList = new ObservableCollection<AxisPos>()
            {
                 new AxisPos() { AxisName = "Z", Pos = 0 },
            };

            AttachASafePos1.AxisList = new ObservableCollection<AxisPos>()
            {
                 new AxisPos() { AxisName = "A", Pos = 0 },
            };

            AttachASafePos2.AxisList = new ObservableCollection<AxisPos>()
            {
                 new AxisPos() { AxisName = "A", Pos = 180 },
            };

            AttachXYSafePos.AxisList = new ObservableCollection<AxisPos>()
            {
                new AxisPos() { AxisName = "X", Pos = 0 },
                new AxisPos() { AxisName = "Y", Pos = 0 },
            };
        }

        [XmlIgnore]
        public List<IAxis> Axes = new List<IAxis>();

        public void SetAxis(List<IAxis> axes)
        {
            this.axisX = axes.FirstOrDefault(a => a.Name == AxisXName);
            this.axisY = axes.FirstOrDefault(a => a.Name == AxisYName);
            this.axisZ = axes.FirstOrDefault(a => a.Name == AxisZName);
            this.axisA = axes.FirstOrDefault(a => a.Name == AxisAName);
            Axes.AddRange(new[] { this.axisX, this.axisY , this.axisZ ,this.axisA });
            AttachZSafeUpCommonHeight.AxisList[0].Axis = axisZ;
            AttachZSafeUpPos.AxisList[0].Axis = axisZ;
            AttachZMiddlePos.AxisList[0].Axis= axisZ;
            AttachZSafeDownCommonHeight.AxisList[0].Axis = axisZ;
            AttachZSafeDownPos.AxisList[0].Axis = axisZ;

            AttachXYSafePos.AxisList[0].Axis = axisX;
            AttachXYSafePos.AxisList[1].Axis = axisY;

            AttachASafePos1.AxisList[0].Axis = axisA;
            AttachASafePos2.AxisList[0].Axis = axisA;

            FeederSafeRegion.SetXYAxis(axisX, axisY);
            MiddleSafeRegion.SetXYAxis(axisX, axisY);
            TapeSafeRegion.SetXYAxis(axisX, axisY);
        }

        public bool IsAAxisInSafePos()
        {
            bool rtn = false;
            float precision = 1f;
            rtn = AttachASafePos1.CheckAxisPosCollectionInPos(precision) || AttachASafePos2.CheckAxisPosCollectionInPos(precision);
            return rtn;
        }

        public SafeZOrientation ZAxisInCommonSafeHeightOrientation()
        {
            SafeZOrientation safeZOrientation = SafeZOrientation.Middle;
            this.axisZ.GetEncRule(out double zAxisPos);
            if (zAxisPos >= this.AttachZSafeUpCommonHeight.GetPos(0))
                safeZOrientation = SafeZOrientation.Up;
            if (zAxisPos <= this.AttachZSafeDownCommonHeight.GetPos(0))
                safeZOrientation = SafeZOrientation.Down;

            return safeZOrientation;
        }

        public SafeZOrientation ZAxisInMiddleOrientation()
        {
            SafeZOrientation safeZOrientation = SafeZOrientation.Middle;
            this.axisZ.GetEncRule(out double zAxisPos);
            if (zAxisPos >= this.AttachZMiddlePos.GetPos(0))
                safeZOrientation = SafeZOrientation.Up;
            else
                safeZOrientation = SafeZOrientation.Down;

            return safeZOrientation;
        }

        public SafeRegionType GetCurrentSafeRegion()
        {
            SafeRegionType safeRegionType = SafeRegionType.None;
            if (this.FeederSafeRegion.IsInRect()) safeRegionType = SafeRegionType.FeedRegion;
            else if (this.MiddleSafeRegion.IsInRect()) safeRegionType = SafeRegionType.MiddleRegion;
            else if (this.TapeSafeRegion.IsInRect()) safeRegionType = SafeRegionType.TapeRegion;
            return safeRegionType;
        }

        public bool CheckIsInMiddleRegion()
        {
            return this.GetCurrentSafeRegion() == SafeRegionType.MiddleRegion;
        }

        public bool CheckSafeUpPos()
        {
            bool rtn = false;
            if (IsAAxisInSafePos())
            {
                var ori = ZAxisInCommonSafeHeightOrientation();
                if (ori == SafeZOrientation.Up)
                {
                    rtn = true;
                }
                else
                {
                    SafeRegionType safeRegionType = this.GetCurrentSafeRegion();
                    if (safeRegionType == SafeRegionType.FeedRegion)
                    {
                        if (ori == SafeZOrientation.Up)
                        {
                            rtn = true;
                        }
                    }
                    else if (safeRegionType == SafeRegionType.MiddleRegion)
                    {
                        rtn = true;
                    }
                    else if (safeRegionType == SafeRegionType.TapeRegion)
                    {
                        var oriMid = ZAxisInMiddleOrientation();
                        if (oriMid == SafeZOrientation.Up)
                        {
                            rtn = true;
                        }
                    }
                }
            }

            return rtn;
        }


        public bool CheckSafeDownPos()
        {
            bool rtn = false;

            if (IsAAxisInSafePos())
            {
                var ori = ZAxisInCommonSafeHeightOrientation();
                if (ori == SafeZOrientation.Down)
                {
                    rtn = true;
                }
                else
                {
                    SafeRegionType safeRegionType = this.GetCurrentSafeRegion();
                    if (safeRegionType == SafeRegionType.MiddleRegion)
                    {
                        rtn = true;
                    }
                    else if (safeRegionType == SafeRegionType.TapeRegion)
                    {
                        var oriMid = ZAxisInMiddleOrientation();
                        if (oriMid == SafeZOrientation.Down)
                        {
                            rtn = true;
                        }
                    }
                }
            }

            return rtn;
        }


        public bool SafePosHandle()
        {
            bool rtn = true;
            try
            {
                if (IsAAxisInSafePos())
                {
                    var ori = ZAxisInCommonSafeHeightOrientation();
                    if (ori == SafeZOrientation.Up)
                    {
                        if (rtn) rtn &= this.AttachZSafeUpPos.MoveToContainSingleZAxis();
                    }
                    else if (ori == SafeZOrientation.Down)
                    {
                        if (rtn) rtn &= this.AttachZSafeDownPos.MoveToContainSingleZAxis();
                    }
                    else
                    {
                        SafeRegionType safeRegionType = this.GetCurrentSafeRegion();
                        if (safeRegionType == SafeRegionType.FeedRegion)
                        {
                            if (ori == SafeZOrientation.Up)
                            {
                                if (rtn) rtn &= this.AttachZSafeUpPos.MoveToContainSingleZAxis();
                            }
                            else
                            {
                                throw new Exception("供料器区域设置异常或Z轴坐标异常！");
                            }
                        }
                        else if (safeRegionType == SafeRegionType.MiddleRegion)
                        {
                            if (rtn) rtn &= this.AttachZSafeUpPos.MoveToContainSingleZAxis();
                        }
                        else if (safeRegionType == SafeRegionType.TapeRegion)
                        {
                            var oriMid = ZAxisInMiddleOrientation();
                            if (oriMid == SafeZOrientation.Up)
                            {
                                if (rtn) rtn &= this.AttachZSafeUpPos.MoveToContainSingleZAxis();
                            }
                            else if (oriMid == SafeZOrientation.Down)
                            {
                                if (rtn) rtn &= this.AttachZSafeDownPos.MoveToContainSingleZAxis();
                            }
                            else
                            {
                                rtn = false;
                            }
                        }
                        //else if (safeRegionType == SafeRegionType.None)
                        //{
                        //   rtn = false;
                        //}
                        else
                        {
                            MessageBoxHelper.ShowMessage("请将轴系移动至安全位置！");
                            ShowAxisDemoView();
                            this.SafePosHandle();
                        }
                    }

                    if (rtn) rtn &= this.AttachXYSafePos.MoveToContainSingleZAxis();
                    if (rtn) rtn &= this.AttachZSafeUpPos.MoveToContainSingleZAxis();
                    if (rtn) rtn &= this.AttachASafePos1.MoveToContainSingleZAxis();
                }
                else
                {
                    if (MessageBoxHelper.ShowYesNo("A轴未在安全位置！请确认是否回零？"))
                    {
                        ShowAxisDemoView();
                        this.SafePosHandle();
                    }
                    else
                        rtn = false;
                }
            }
            catch (Exception ex)
            {
                rtn = false;
                MessageBoxHelper.ShowMessage($"{ex.Message}");
            }

            return rtn;
        }

        public bool ShowAxisDemoView()
        {
            bool rtn = false;
            Application.Current.Dispatcher.Invoke(() =>
            {
                MWindow mWindow = new MWindow();
                mWindow.Title = "轴手动移动界面";
                mWindow.Height = 500;
                mWindow.Width = 420;
                DeviceComponentListView deviceComponentListView = new DeviceComponentListView();
                deviceComponentListView.IOBasesCollection = new ObservableCollection<IDeviceComponent>() { axisX, axisY, axisZ, axisA };
                mWindow.Content = deviceComponentListView;
                mWindow.ShowDialog();
            });
            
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