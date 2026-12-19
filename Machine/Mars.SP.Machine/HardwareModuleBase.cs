/************************************************************************
 * 项目名称 :  Mars.SP.Machine
 * 项目描述 :     
 * 类 名 称 :  HardwareModuleBase
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/7/15 10:23:12
 * 更新时间 :  2025/7/15 10:23:12
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using HalconDotNet;
using Mars.SP.Common;
using Mars.SP.Core;
using Mars.SP.HardWare;
using Mars.SP.HardWare.COM;
using Mars.SP.HardwareView.MotionCard;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using Mars.SP.Vision.Core;
using Mars.SP.Vision.Halcon;
using Mars.SP.Vision.TwoDView;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Xml.Serialization;

namespace Mars.SP.Machine
{
    public abstract class HardwareModuleBase : NotifyPropertyChanged, IHardwareModule
    {
        protected const string CategoryCommon = nameof(CategoryCommon);
        [Persistence]
        [DisplayName("名称（英文）")]
        [Browsable(true)]
        [Order(-1)]
        public string Name { get; set; }
        [Browsable(true)]
        [DisplayName("显示名称")]
        [Order(-2)]
        public string DisplayName { get; set; }
        [Persistence]
        public string Description { get; set; }
        [Persistence]
        public ModuleParam ModuleParam { get; set; }

        [XmlIgnore]
        public StationBase Parent { get; set; }

        [DisplayName("基元屏蔽")]
        [Category("基本设置")]
        [Persistence]
        public bool IsPrimShield { get; set; } = false;
        [Persistence]
        public string ErrorInfo { get; set; }
        [Persistence]
        public double OvereTime { get; set; } = 3.0; // 超时时间，单位秒
        [Persistence]
        public StateType StateType { get; set; } = StateType.Normal;
        [XmlIgnore]
        public ConfigUIBase ConfigControl { get; set; }
        [XmlIgnore]
        public abstract DemoUIBase DemoUIBase { get; set; }
        [XmlIgnore]
        public HardWaresAndParams HardWaresAndParams { get; set; } = new HardWaresAndParams();
        protected string _moduleFilePath => ModuleManager.Instance.ModuleFilePath + this.Name;

        private string _saveImgPath => ModuleManager.Instance.MachineParam?.SaveImgFilePath;

        [XmlIgnore]
        public ManualResetEvent ManualResetEvent { get; set; }

        [XmlIgnore]
        public List<HardwareModuleBase> HardwareModuleBaseList { get; set; } = new List<HardwareModuleBase>();
        public EnumUser EnumUser { get; set; } = EnumUser.Engineer;

        public string TypeName { get; }
        [XmlIgnore]
        public ObservableCollection<IModule> Modules { get; set; } = new ObservableCollection<IModule>();
        [XmlIgnore]
        public ParamDataAndCommandItemCollection CommonParamDataAndCommandItem { get; set; }
        public HardwareModuleBase()
        {
            if (string.IsNullOrEmpty(TypeName))
                TypeName = this.GetType().Name;
        }

        public virtual void DoAction()
        {
            //throw new NotImplementedException();
        }

        public virtual bool Create()
        {
            return true;
        }

        protected ObservableCollection<MethodCommandInfo> _commands;
        protected ObservableCollection<ParamDataItem> _paramItems;
        public virtual bool Initialize()
        {
            this._commands = MethodButtonService.GetMethodCommands(this);
            this._paramItems = ShowParamService.GetShowParamDataItems(this);
            return true;
        }
        public abstract bool IniHardware();
        protected void InitialParams()
        {
            this.HardWaresAndParams.Params.Clear();
            this.HardWaresAndParams.DeviceComponents.Clear();
            this.HardWaresAndParams.Devices.Clear();
            this.HardWaresAndParams.AxisPosCollections.Clear();
        }
        public virtual bool Load(string path, out IModule module)
        {
            bool rtn = false;
            module = SerializeHelper.Load(this, path);
            HardwareModuleBase hardwareModuleBase = module as HardwareModuleBase;
            //CloneHelper.MapProperties(module, this, typeof(PersistenceAttribute));
            //hardwareModuleBase.IniHardware();
            //hardwareModuleBase.Initialize();
            module = hardwareModuleBase;
            return rtn;
        }

        public virtual void Save()
        {
            string path = Path.GetDirectoryName(this._moduleFilePath);
            if (!Directory.Exists(path)) Directory.CreateDirectory(path);
            SerializeHelper.Save(this, this._moduleFilePath);
        }

        public void SetRuningState()
        {
            this.StateType = StateType.Running;
            this.HardwareModuleBaseList.ForEach(m => m.StateType = StateType.Running);
        }

        public virtual void Stop()
        {
            SetStopState();
            foreach (var item in HardWaresAndParams.DeviceComponents)
            {
                if (item is AxisBase axis)
                {
                    //if (axis.DeviceState != EDeviceState.Stop)
                        axis.Stop();
                }
            }
        }

        public void SetStopState()
        {
            this.StateType = StateType.Stoped;
            this.HardwareModuleBaseList.ForEach(m => m.StateType = StateType.Stoped);
        }

        public virtual void Reset()
        {
            SetNormalState();
            foreach (var item in HardWaresAndParams.DeviceComponents)
            {
                if (item is AxisBase axis)
                {
                    if (axis.DeviceState != EDeviceState.Initialized)
                        axis.Reset();
                }
            }

            //hrj2602725
            HardwareStationBase hardwareStation = this.Parent as HardwareStationBase;
            if (hardwareStation != null)
            {
                List<DeviceBase> devices = hardwareStation.HardWaresAndParams.Devices.ToList();
                devices.ForEach(d => d.Reset());
            }
        }

        public void SetNormalState()
        {
            this.StateType = StateType.Normal;
            this.HardwareModuleBaseList.ForEach(m => m.StateType = StateType.Normal);
        }

        public virtual void Pause()
        {
            SetPauseState();
            this.ManualResetEvent.Reset();
            foreach (var item in HardWaresAndParams.DeviceComponents)
            {
                if (item is AxisBase axis)
                {
                    if (axis.DeviceState != EDeviceState.Pause)
                        axis.Pause();
                }
            }
        }

        public void SetPauseState()
        {
            this.StateType = StateType.Paused;
            this.HardwareModuleBaseList.ForEach(m => m.StateType = StateType.Paused);
        }

        public void Resume()
        {
            this.SetNormalState();
            this.ManualResetEvent.Set();
            foreach (var item in HardWaresAndParams.DeviceComponents)
            {
                if (item is AxisBase axis)
                {
                    if (axis.DeviceState != EDeviceState.Initialized)
                        axis.Resume();
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="func"></param>
        /// <param name="timeout">秒</param>
        /// <returns>true为超时</returns>
        public bool IsOverTime(Func<bool> func, double timeout, int interval = 50)
        {
            Stopwatch sw = Stopwatch.StartNew();
            while (sw.Elapsed.TotalSeconds < timeout)
            {
                if (this.StateType == StateType.Stoped) { break; }
                Thread.Sleep(interval);
                bool rtn = func.Invoke();
                if (rtn)
                {
                    return false;
                }

                if (this.IsBlocked())
                {
                    Debug.WriteLine("IsOverTime,线程堵塞！");
                    sw.Stop();
                }

                this.WaitOne();
                if (this.StateType == StateType.Stoped) return false;
                if (!sw.IsRunning)
                {
                    sw.Start();
                    Debug.WriteLine("IsOverTime,计时重新开始！");
                }

            }
            return true;
        }

        public bool SetOutPutsWaitInputs(List<(DigitalOutputBase, bool)> outputs, List<(DigitalInputBase, bool)> inputs,
            bool isWait, double overTime, bool value = true)
        {
            bool rtn = false;
            if (outputs.Count == 0)
            {
                return rtn;
            }

            foreach (var item in outputs)
            {
                if (value)
                    item.Item1.SetOutput(item.Item2);
                else
                    item.Item1.SetOutput(!item.Item2);
            }

            if (isWait && inputs.Count != 0)
            {
                bool isoverTime = IsOverTime(() =>
                {
                    List<bool> bools = new List<bool>();
                    foreach (var item in inputs)
                    {
                        item.Item1.GetInput(out bool state);
                        //if (value)
                        //{
                            if (state == item.Item2)
                                bools.Add(true);
                        //}
                        //else if (state == !item.Item2)
                        //    bools.Add(true);
                    }
                    if (bools.Count == inputs.Count) return true;
                    return false;
                }, overTime);

                if (isoverTime)
                {
                    rtn = false;
                    this.StateType = StateType.Timeout;
                    return rtn;
                }
                else
                {
                    this.StateType = StateType.Completed;
                }
            }

            rtn = true;
            return rtn;
        }

        [XmlIgnore]
        public string SaveImgFolderName = string.Empty;

        private string GetImageSavePath()
        {
            string path = string.IsNullOrEmpty(SaveImgFolderName) ? this._saveImgPath + Name + ".bmp" :
                        this._saveImgPath + SaveImgFolderName + "//";
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            return path;
        }



        protected void SaveImgAsyn(MImage mImage, string Name)
        {
            if (mImage != null && mImage.Bitmap != null)
            {
                if (!Directory.Exists(this._saveImgPath))
                {
                    Directory.CreateDirectory(this._saveImgPath);
                }
                Action<Bitmap> action = (Bitmap bitmap) =>
                {
                    try
                    {
                        string path = GetImageSavePath();
                        ((Bitmap)bitmap.Clone()).Save(path + Name + ".bmp", ImageFormat.Bmp);
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"Error saving image: {ex.Message}");
                    }
                };

                action.BeginInvoke(mImage.Bitmap, null, null);
            }
        }

        protected void SaveImg(MImage mImage, string Name)
        {
            if (mImage != null && mImage.Bitmap != null)
            {
                if (string.IsNullOrEmpty(this._saveImgPath)) return;
                if (!Directory.Exists(this._saveImgPath))
                {
                    Directory.CreateDirectory(this._saveImgPath);
                }
                string path = GetImageSavePath();
                mImage.Bitmap.Save(path + Name + ".bmp", ImageFormat.Bmp);
            }
        }



        public bool CheckInputStateAll(List<(DigitalInputBase, bool)> inputsAndState, out bool isOK)
        {
            bool rtn = true;
            isOK = false;
            List<bool> bools = new List<bool>();
            foreach (var item in inputsAndState)
            {
                if (item.Item1.GetInput(out bool value))
                {
                    if (value == item.Item2)
                        bools.Add(true);
                }
                else
                    rtn = false;
            }

            isOK = (bools.Count == inputsAndState.Count);

            return rtn;
        }

        public bool CheckInputStateAny(List<(DigitalInputBase, bool)> inputsAndState, out bool isOK)
        {
            bool rtn = true;
            isOK = false;
            List<bool> bools = new List<bool>();
            foreach (var item in inputsAndState)
            {
                if (item.Item1.GetInput(out bool value))
                {
                    if (value == item.Item2)
                        bools.Add(true);
                }
                else
                    rtn = false;
            }

            isOK = (bools.Count > 0);

            return rtn;
        }
        public bool CheckOutputStateAll(List<(DigitalOutputBase, bool)> outputsAndState, out bool isOK)
        {
            bool rtn = true;
            isOK = false;
            List<bool> bools = new List<bool>();
            foreach (var item in outputsAndState)
            {
                if (item.Item1.GetOutput(out bool value))
                {
                    if (value == item.Item2)
                        bools.Add(true);
                }
                else
                    rtn = false;
            }

            isOK = (bools.Count == outputsAndState.Count);

            return rtn;
        }

        public bool CheckInputStateAny(List<(DigitalOutputBase, bool)> outputsAndState, out bool isOK)
        {
            bool rtn = true;
            isOK = false;
            List<bool> bools = new List<bool>();
            foreach (var item in outputsAndState)
            {
                if (item.Item1.GetOutput(out bool value))
                {
                    if (value == item.Item2)
                        bools.Add(true);
                }
                else
                    rtn = false;
            }

            isOK = (bools.Count > 0);

            return rtn;
        }


        protected void AddCommandAndParam(ObservableCollection<MethodCommandInfo> commands, ObservableCollection<ParamDataItem> paramItems, string title, string category)
        {
            this.HardWaresAndParams.ParamDataAndCommands.Add(new ParamDataAndCommandItemCollection()
            {
                HeaderStr = title,
                ParamDataItems = this.GetParamDataItems(paramItems, category),
                MethodCommandInfos = this.GetCommandInfos(commands, category)

            });
        }

        protected ParamDataAndCommandItemCollection GetParamDataAndCommandItem(ObservableCollection<MethodCommandInfo> commands, ObservableCollection<ParamDataItem> paramItems, string title, string category)
        {
            return new ParamDataAndCommandItemCollection()
            {
                HeaderStr = title,
                ParamDataItems = this.GetParamDataItems(paramItems, category),
                MethodCommandInfos = this.GetCommandInfos(commands, category)
            };
        }

        private ObservableCollection<MethodCommandInfo> GetCommandInfos(ObservableCollection<MethodCommandInfo> methods, string Category)
        {
            return new ObservableCollection<MethodCommandInfo>(methods.ToList().FindAll(c => c.Category == Category));
        }

        private ObservableCollection<ParamDataItem> GetParamDataItems(ObservableCollection<ParamDataItem> paramDataItems, string Category)
        {
            return new ObservableCollection<ParamDataItem>(paramDataItems.ToList().FindAll(p => p.Category == Category));
        }

        public void WaitOne()
        {
            //if (this.StateType == StateType.Paused)
            if (this.IsBlocked()) this.Parent.AddInfo("暂停中...");
            this.ManualResetEvent.WaitOne();
        }

        public bool IsBlocked()
        {
            //bool isSignaled = manualEvent.WaitOne(0); // true: 终止状态（无阻塞）；false: 非终止状态（可能有线程阻塞）
            return !(bool)(this.ManualResetEvent?.WaitOne(0)==true);
        }
        public virtual bool Dispose()
        {
            return true;
        }

        public void AddInfo( string info)
        {
            this.Parent.AddInfo($"[{this.DisplayName}]{info}");
        }
        public void AddInfo(bool rtn, string info)
        {
            this.Parent.AddInfo($"[{rtn}][{this.DisplayName}]{info}");
            if (!rtn)
            {
                AddError(info);
            }
        }

        public string AddWarning(string warning)
        {
           return this.Parent.AddWarning($"[{this.DisplayName}]{warning}");
        }

        public string AddError(string error)
        {
            return this.Parent.AddError($"[{false}][{this.DisplayName}]{error}");
        }

        public static List<string> GetAxisNames() => DevicesManager.Instance.GetDeviceComponentNames<IAxis>();
        public static List<string> GetMotionCardNames() => DevicesManager.Instance.GetDeviceNames<MotionCardBase>();
        public static List<string> GetGripperCardNames() => DevicesManager.Instance.GetDeviceNames<ServoGripperCardBase>();
        public static List<string> GetCameraNames() => DevicesManager.Instance.GetDeviceNames<CameraBase>();
        public static List<string> GetPointMeasureLaserNames() => DevicesManager.Instance.GetDeviceNames<PointMeasureLaserBase>();
        public static List<string> GetNModbusBaseNames() => DevicesManager.Instance.GetDeviceNames<NModbusBase>();
        public static List<string> GetCommonCommunicationDeviceBaseNames() => DevicesManager.Instance.GetDeviceNames<CommonCommunicationDeviceBase>();
        public static List<string> GetMeasureLineLaser() => DevicesManager.Instance.GetDeviceNames<LineMeasureLaserBase>();
        public static List<string> GetDigitalIONameList() => DevicesManager.Instance.GetDeviceComponentNames<IOBase>();
        public static List<string> GetDigitalInputsNameList() => DevicesManager.Instance.GetDeviceComponentNames<IDigitInput>();
        public static List<string> GetDigitalOutputsNameList() => DevicesManager.Instance.GetDeviceComponentNames<IDigitOutput>();
        public static List<string> GetAnalogInputNames() => DevicesManager.Instance.GetDeviceComponentNames<IAnalogInput>();

        public static List<string> GetGripperNames() => DevicesManager.Instance.GetDeviceComponentNames<IServoGripper>();
        public static List<IONameAndState> GetDigitalOutputsNameAndStateList()
        {
            List<IONameAndState> iONameAndStates = new List<IONameAndState>();
            var names = DevicesManager.Instance.GetDeviceComponentNames<IDigitOutput>();
            foreach (var name in names)
            {
                iONameAndStates.Add(new IONameAndState() { Name = name, State = false });
            }

            return iONameAndStates;
        }

        public static List<IONameAndState> GetDigitalInputsNameAndStateList()
        {
            List<IONameAndState> iONameAndStates = new List<IONameAndState>();
            var names = DevicesManager.Instance.GetDeviceComponentNames<IDigitInput>();
            foreach (var name in names)
            {
                iONameAndStates.Add(new IONameAndState() { Name = name, State = false });
            }

            return iONameAndStates;
        }


    }


    public interface IModuleWithIO
    {
        MotionCardBase MotionCard { get; set; }
    }
    public interface IModuleWithAxis
    {
        double PosAccuracy { get; set; }
        ParamDataItenNum VelParam { get; set; }

        ParamDataItenNum AccTimeParam { get; set; }

        ParamDataItemInt InPosWaitTime {  get; set; }

    }

    public interface IModuleWithMulitAxisAndZ : IModuleWithAxis
    {
        ParamDataItenNum ZVelRate { get; set; }
    }

    public abstract class HardwareModuleWithIO : HardwareModuleBase, IModuleWithIO
    {
        [Browsable(true)]
        [DisplayName("轴卡名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetMotionCardNames",
            WindowTitle = "选择运动控制卡")]
        public string MotionCardName { get; set; } = "MotionCard0";

        [XmlIgnore]
        public MotionCardBase MotionCard { get; set; }


        [Browsable(true)]
        [DisplayName("辅助IO名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetDigitalOutputsNameList",
        WindowTitle = "选择IO")]
        public List<string> DigitalIONameList { get; set; } = new List<string>();

        [XmlIgnore]
        public ObservableCollection<IDeviceComponent> DeviceComponents { get; set; } = new ObservableCollection<IDeviceComponent>();
        public override bool IniHardware()
        {
            this.HardWaresAndParams.DeviceComponents.Clear();
            HardwareStationBase hardwareStation = this.Parent as HardwareStationBase;
            if (hardwareStation != null)
            {
                List<DeviceBase> devices = hardwareStation.HardWaresAndParams.Devices.ToList();
                IDevice device = devices.FirstOrDefault(d => d.Name == MotionCardName);
                MotionCard = device as MotionCardBase;
                if (MotionCard == null)
                    throw new ArgumentNullException(nameof(MotionCard), "MotionCard cannot be null.");

                foreach (var item in DigitalIONameList)
                {
                    IOBase iOBase = DevicesManager.Instance.GetDeviceComponentbyName<IOBase>(item);
                    this.HardWaresAndParams.DeviceComponents.Add(iOBase);
                }
            }

            return true;
        }
    }
    public abstract class HardwareModuleWithAxis : HardwareModuleWithIO, IModuleWithAxis
    {

        public double PosAccuracy { get; set; } = 0.005; // 位置精度
        [ShowParameter(Category = CategoryCommon)]
        public ParamDataItenNum VelParam { get; set; } = new ParamDataItenNum { Label = "速度", Value = 10, DecimalPlaces = 1 };
        protected double _vel => VelParam.Value;
        [ShowParameter(Category = CategoryCommon)]
        public ParamDataItenNum AccTimeParam { get; set; } = new ParamDataItenNum { Label = "加速时间", Value = 0.1, DecimalPlaces = 3 };
        [ShowParameter(Category = CategoryCommon)]
        public virtual ParamDataItemInt InPosWaitTime { get; set; } = new ParamDataItemInt { Label = "到位等待时间（ms）"};
        protected double _accTime => AccTimeParam.Value;
        protected double _acc => this._vel / _accTime;

        [Browsable(true)]
        [DisplayName("辅助轴名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetAxisNames", WindowTitle = "选择轴")]
        public List<string> AuxiAxisNameList { get; set; } = new List<string>();

       
        public override bool Initialize()
        {
            base.Initialize();
            this.HardWaresAndParams.Params.Add(VelParam);
            this.HardWaresAndParams.Params.Add(AccTimeParam);
            this.HardWaresAndParams.Params.Add(InPosWaitTime);
            return true;
        }

        public override bool IniHardware()
        {
            this.HardWaresAndParams.DeviceComponents.Clear();
            HardwareStationBase hardwareStation = this.Parent as HardwareStationBase;
            if (hardwareStation != null)
            {
                List<DeviceBase> devices = hardwareStation.HardWaresAndParams.Devices.ToList();
                IDevice device = devices.FirstOrDefault(d => d.Name == MotionCardName);
                MotionCard = device as MotionCardBase;
                if (MotionCard == null)
                    throw new ArgumentNullException(nameof(MotionCard), "MotionCard cannot be null.");

                if (DigitalIONameList != null)
                    foreach (var item in DigitalIONameList)
                    {
                        IOBase iOBase = DevicesManager.Instance.GetDeviceComponentbyName<IOBase>(item);
                        this.HardWaresAndParams.DeviceComponents.Add(iOBase);
                    }

                if (AuxiAxisNameList != null)
                    foreach (var item in AuxiAxisNameList)
                    {
                        AxisBase axis = DevicesManager.Instance.GetDeviceComponentbyName<AxisBase>(item);
                        this.HardWaresAndParams.DeviceComponents.Add(axis);
                    }
            }

            return true;
        }
        public virtual bool MoveTo(AxisPosCollection axisPosCollection)
        {
            bool rtn = false;
            this.WaitOne();
            if (this.StateType == StateType.Stoped) return false;

            //var axes = axisPosCollection.AxisList.Select(a => (AxisBase)a.Axis).ToList();
            //var poslist = axisPosCollection.AxisList.Select(a => a.Pos).ToList();
            //if (axes?.Count == 1 && axes[0].AxisParam.AxisCongigForUser.AxisDir == EAxisDir.Z && poslist?.Count == 1)
            //    return MoveTo(axes[0], poslist[0]);
            this.Parent.AddInfo($"{this.DisplayName}{axisPosCollection.PosName}移动开始...");
            rtn = axisPosCollection.MoveToContainSingleZAxis(_vel, _vel / _accTime, 1);
            this.Parent.AddInfo($"{rtn}{this.DisplayName}{axisPosCollection.PosName}移动完成。");
            return rtn;
        }

        public virtual bool MoveTo(AxisBase axis, double pos, bool isWait = true)
        {
            bool rtn = false;
            this.WaitOne();
            if (this.StateType == StateType.Stoped) return false;
            this.Parent.AddInfo($"{this.DisplayName}{axis.Name}移动开始...");
            rtn = MotionCard.Move(new List<AxisBase>() { axis }, new List<double> { pos }, _vel, _acc, EMoveMode.Abs, isWait);
            this.Parent.AddInfo($"{rtn}{this.DisplayName}{axis.Name}移动完成。");
            return rtn;
        }
    }

    public abstract class HardwareModuleWithMulitAxisAndZ : HardwareModuleWithAxis, IModuleWithMulitAxisAndZ
    {

        [ShowParameter(Category = CategoryCommon)]
        public ParamDataItenNum ZVelRate { get; set; } = new ParamDataItenNum { Label = "Z轴速率", DecimalPlaces = 2, Value = 0.5 };
        [ShowParameter(Category = CategoryCommon)]
        public ParamDataItenNum ZSafePos { get; set; } = new ParamDataItenNum { Label = "Z安全位置", DecimalPlaces = 2, Value = 0.5 };

     
        public override bool Initialize()
        {
            base.Initialize();
            this.HardWaresAndParams.Params.Add(ZVelRate);
            this.HardWaresAndParams.Params.Add(ZSafePos);
            return true;
        }
        public override bool MoveTo(AxisPosCollection axisPosCollection)
        {
            bool rtn = false;
            this.WaitOne();
            if (this.StateType == StateType.Stoped) return false;

            //var axes = axisPosCollection.AxisList.Select(a => (AxisBase)a.Axis).ToList();
            //var poslist = axisPosCollection.AxisList.Select(a => a.Pos).ToList();
            //if (axes?.Count == 1 && axes[0].AxisParam.AxisCongigForUser.AxisDir == EAxisDir.Z && poslist?.Count == 1)
            //    return MoveTo(axes[0], poslist[0]);
            this.Parent.AddInfo($"{this.DisplayName}{axisPosCollection.PosName}移动开始...");
            rtn = axisPosCollection.MoveToContainSingleZAxis(_vel, _vel / _accTime, this.ZVelRate.Value);
            this.Parent.AddInfo($"{rtn}{this.DisplayName}{axisPosCollection.PosName}移动完成。");
            return rtn;
        }
    }

    public interface IModuleWithMulitAxisAndCam 
    {
        ObservableCollection<CameraBase> CameraBaseList { get; set; }
        CameraBase CurrentCam { get; set; }
        Dictionary<CameraBase, CoordConverterHalcon> CameraAndConverterDic { get; set; }
        CoordConverterHalcon CurrentCoordConverterHalcon { get; }
        string AlgorParamPath { get; }
        HImage CurrentImage {  get; set; }
    }

    public abstract class HardwareModuleWithCam : HardwareModuleBase, IModuleWithMulitAxisAndCam
    {
        protected int _errExTimes = 3;

        [XmlIgnore]
        public ObservableCollection<CameraBase> CameraBaseList { get; set; } = new ObservableCollection<CameraBase>();

        private CameraBase _currentCam;
        [XmlIgnore]
        public CameraBase CurrentCam
        {
            get { return _currentCam; }
            set
            {
                if (_currentCam != null) _currentCam.CameraStopGrab();
                UpdateProperty(ref _currentCam, value);
            }
        }
        public string AlgorParamPath
        {
            get
            {
                string path = Path.Combine(_moduleFilePath + "AlgorParam");
                if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                return path;
            }
        }


        private HImage _currentImage;
        public HImage CurrentImage
        {
            get => this._currentImage;
            set => UpdateProperty(ref this._currentImage, value);
        }
        [XmlIgnore]
        public Dictionary<CameraBase, CoordConverterHalcon> CameraAndConverterDic { get; set; } = new Dictionary<CameraBase, CoordConverterHalcon>();
        [XmlIgnore]
        public CoordConverterHalcon CurrentCoordConverterHalcon
        {
            get
            {
                CoordConverterHalcon coordConverterHalcon = null;
                if (this.CurrentCam != null)
                    CameraAndConverterDic.TryGetValue(this.CurrentCam, out coordConverterHalcon);
                return coordConverterHalcon;
            }
        }

        protected MImage GetImage(int i, string camName, CameraBase cam)
        {
            this.Parent.AddInfo("采图开始...");
            MImage downFilmImage = cam.GetOneImage();

            if (downFilmImage != null)
            {
                this.Parent.AddInfo($"{camName}采图OK");
            }
            else
            {
                this.Parent.AddInfo($"{camName}采图NG");
                if ((i + 1) >= this._errExTimes)
                {
                    throw new Exception($"{camName}取图异常！");
                }
            }

            return downFilmImage;
        }

    }

    public abstract class HardwareModuleAxisAndCam : HardwareModuleWithMulitAxisAndZ, IModuleWithMulitAxisAndCam
    {

        protected int _errExTimes = 3;

        [XmlIgnore]
        public ObservableCollection<CameraBase> CameraBaseList { get; set; } = new ObservableCollection<CameraBase>();

        private CameraBase _currentCam;
        [XmlIgnore]
        public CameraBase CurrentCam
        {
            get { return _currentCam; }
            set
            {
                if (_currentCam != null) _currentCam.CameraStopGrab();
                UpdateProperty(ref _currentCam, value);
            }
        }

        public event Action ShowCamWindowEvent;
        public void ShowCamWindow() => ShowCamWindowEvent?.Invoke();
        public string AlgorParamPath
        {
            get
            {
                string path = Path.Combine(_moduleFilePath + "AlgorParam");
                if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                return path;
            }
        }


        private HImage _currentImage;
        [XmlIgnore]
        public HImage CurrentImage
        {
            get => this._currentImage;
            set => UpdateProperty(ref this._currentImage, value);
        }
        [XmlIgnore]
        public Dictionary<CameraBase, CoordConverterHalcon> CameraAndConverterDic { get; set; } = new Dictionary<CameraBase, CoordConverterHalcon>();
        [XmlIgnore]
        public CoordConverterHalcon CurrentCoordConverterHalcon
        {
            get
            {
                CoordConverterHalcon coordConverterHalcon = null;
                if (this.CurrentCam != null)
                    CameraAndConverterDic.TryGetValue(this.CurrentCam, out coordConverterHalcon);
                return coordConverterHalcon;
            }
        }
        protected MImage GetImage(int i, string camName, CameraBase cam)
        {
            this.Parent.AddInfo("采图开始...");
            MImage downFilmImage = cam.GetOneImage();

            if (downFilmImage != null)
            {
                this.Parent.AddInfo($"{camName}采图OK");
            }
            else
            {
                this.Parent.AddInfo($"{camName}采图NG");
                if ((i + 1) >= this._errExTimes)
                {
                    throw new Exception($"{camName}取图异常！");
                }
            }

            return downFilmImage;
        }


    }
    public abstract class HardwareModuleWithMulitAxisAndCam : HardwareModuleAxisAndCam, IModuleWithMulitAxisAndCam
    {

        [Browsable(true)]
        [DisplayName("X轴名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetAxisNames",
                 WindowTitle = "选择轴")]
        public string AxisXName { get; set; }

        [Browsable(true)]
        [DisplayName("Y轴名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetAxisNames",
           WindowTitle = "选择轴")]
        public string AxisYName { get; set; }

        [Browsable(true)]
        [DisplayName("Z轴名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetAxisNames",
          WindowTitle = "选择轴")]
        public string AxisZName { get; set; }

        [Browsable(true)]
        [DisplayName("R轴名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetAxisNames",
          WindowTitle = "选择轴")]
        public string AxisRName { get; set; }

        [XmlIgnore]
        public AxisBase AxisX { get; set; }
        [XmlIgnore]
        public AxisBase AxisY { get; set; }
        [XmlIgnore]
        public AxisBase AxisZ { get; set; }
        [XmlIgnore]
        public AxisBase AxisR { get; set; }

        public override bool IniHardware()
        {
            bool rtn = base.IniHardware();
            HardwareStationBase hardwareStation = this.Parent as HardwareStationBase;
            if (hardwareStation != null && this.MotionCard != null)
            {
                CameraBaseList.Clear();
                List<DeviceBase> devices = hardwareStation.HardWaresAndParams.Devices.ToList();
                IDevice device = devices.FirstOrDefault(d => d.Name == MotionCardName);

                AxisX = (AxisBase)MotionCard.GetAxis(AxisXName);
                AxisY = (AxisBase)MotionCard.GetAxis(AxisYName);
                AxisZ = (AxisBase)MotionCard.GetAxis(AxisZName);
                AxisR = (AxisBase)MotionCard.GetAxis(AxisRName);

                if (AxisX == null || AxisY == null || AxisZ == null || AxisR == null)
                    throw new Exception("One or more axes are not found in the motion card.");

                this.HardWaresAndParams.DeviceComponents.Add(AxisX);
                this.HardWaresAndParams.DeviceComponents.Add(AxisY);
                this.HardWaresAndParams.DeviceComponents.Add(AxisZ);
                this.HardWaresAndParams.DeviceComponents.Add(AxisR);
            }

            return rtn;
        }

        public PointF GetCurrentPosXY()
        {
            if (MotionCard != null)
            {
                MotionCard.GetCurrentRulerPos(new List<AxisBase> { AxisX, AxisY }, out List<double> posOut);
                if (posOut.Count == 2)
                {
                    return new PointF((float)posOut[0], (float)posOut[1]);
                }
            }

            return new PointF();
        }

        public PointXYZ GetCurrentPosXYZ()
        {
            if (MotionCard != null)
            {
                MotionCard.GetCurrentRulerPos(new List<AxisBase> { AxisX, AxisY, AxisZ }, out List<double> posOut);
                if (posOut.Count == 3)
                {
                    return new PointXYZ((float)posOut[0], (float)posOut[1], (float)posOut[2]);
                }
            }

            return new PointXYZ();
        }

        public PointXYR GetCurrentPosXYR()
        {
            if (MotionCard != null)
            {
                MotionCard.GetCurrentRulerPos(new List<AxisBase> { AxisX, AxisY, AxisR }, out List<double> posOut);
                if (posOut.Count == 3)
                {
                    return new PointXYR(posOut[0], posOut[1], posOut[2]);
                }
            }

            return new PointXYR();
        }

        public bool MoveToTragetXYR(double x, double y, double r)
        {
            WaitOne();
            if (this.StateType == StateType.Stoped) return false;

            if (MotionCard != null)
            {
                List<AxisBase> axes = new List<AxisBase> { AxisX, AxisY, AxisR };
                List<double> pos = new List<double> { x, y, r };
                return MotionCard.Move(axes, pos, _vel, _vel / _accTime, EMoveMode.Abs);
            }

            return false;
        }

        public bool MoveToTragetXY(double x, double y)
        {
            WaitOne();
            if (this.StateType == StateType.Stoped) return false;

            if (MotionCard != null)
            {
                List<AxisBase> axes = new List<AxisBase> { AxisX, AxisY };
                List<double> pos = new List<double> { x, y };
                return MotionCard.Move(axes, pos, _vel, _vel / _accTime, EMoveMode.Abs);
            }

            return false;
        }

        public bool MoveToRelXY(double x, double y)
        {
            WaitOne();
            if (this.StateType == StateType.Stoped) return false;

            if (MotionCard != null)
            {
                List<AxisBase> axes = new List<AxisBase> { AxisX, AxisY };
                List<double> pos = new List<double> { x, y };
                return MotionCard.Move(axes, pos, _vel, _vel / _accTime, EMoveMode.Rel);
            }

            return false;
        }

        [Buttonable("移动到安全Z", Category = CategoryCommon)]
        public void MoveToSafeZForBtn()
        {
            this.Reset();
            this.MoveToSafeZ();
        }

        public bool MoveToSafeZ()
        {
            if (MotionCard != null)
            {
                return MoveTo(AxisZ, ZSafePos.Value);
            }
            else return false;
        }

        public bool MoveToZ(double zPos)
        {
            if (MotionCard != null)
            {
                return MoveTo(AxisZ, zPos);
            }
            else return false;
        }

        public HImage GetCurrentImage()
        {
            try
            {
                if (this.CurrentCam != null)
                {
                    this.CurrentImage = new HImage(this.CurrentCam.GetOneImage().Bitmap.Bitmap2HObjectBpp8());
                }
            }
            catch (Exception ex)
            {
                MessageBoxHelper.ShowError(ex.Message);
            }

            return this.CurrentImage;
        }

        public void ShowMeasureGeometryWindow()
        {
            var currentImg = this.GetCurrentImage();
            var currentConvert = this.CurrentCoordConverterHalcon;

            if (currentImg != null && currentConvert != null)
            {
                MWindow mWindow = new MWindow() { Width = 1200, Height = 800 };
                DrawingSimpleMeasureGeometry drawingSimpleMeasureGeometry = new DrawingSimpleMeasureGeometry() { };
                drawingSimpleMeasureGeometry.CurrentImage = currentImg;
                drawingSimpleMeasureGeometry.CamConverter = currentConvert;
                PointF pointF = this.GetCurrentPosXY();
                drawingSimpleMeasureGeometry.CurrentPos = new Core.InsPoint(pointF.X, pointF.Y);
                mWindow.Content = drawingSimpleMeasureGeometry;
                mWindow.Show();
            }
            else
            {
                MessageBoxHelper.ShowError("请选择对应相机！");
            }
        }
    }

    public abstract class HardwareModuleWithOutputTwinkle : HardwareModuleBase
    {
        [XmlIgnore]
        public SynchronizedCollection<DigitalOutputBase> OutputTwinkleList = new SynchronizedCollection<DigitalOutputBase>();
        private bool _isStartOutputTwinkle = false;
        private readonly object _lock = new object();

        public void StartOutputTwinkle()
        {
            int intervalTime = 1000;
            lock (_lock)
            {
                if (_isStartOutputTwinkle) return;
                _isStartOutputTwinkle = true;
                _isOutputTwinkle = true;
            }

            try
            {
                while (true)
                {
                    if (!_isOutputTwinkle) break;
                    if (this.StateType == Core.StateType.Stoped) return;
                    for (int i = 0; i < OutputTwinkleList.Count; i++)
                    {
                        var digitalOutputBase = OutputTwinkleList[i];
                        if (digitalOutputBase != null)
                        {
                            if (digitalOutputBase.GetOutput(out bool value))
                            {
                                digitalOutputBase.SetOutput(!value);
                            }
                        }
                    }

                    Thread.Sleep(intervalTime);
                }
            }
            catch (Exception ex)
            {
                LogHelper.LogError(ex.Message + ex.StackTrace);
            }
        }

        bool _isOutputTwinkle = false;
        public void StopOutputTwinkle()
        {
            lock (_lock)
            {
                _isOutputTwinkle = false;
                ClearOutputTwinkle();
                _isStartOutputTwinkle = false;
            }
        }

        protected void ClearOutputTwinkle()
        {
            //lock (_lock)
            {
                var outlist = new List<DigitalOutputBase>();
                OutputTwinkleList.ToList().ForEach(p => outlist.Add(p));
                OutputTwinkleList.Clear();
                Thread.Sleep(200);
                outlist.ForEach(p => p?.SetOutput(false));
            }
        }

        protected void OutTwinkleControl(bool isEnble, DigitalOutputBase digitalOutputBase)
        {
            //lock (_lock)
            {
                if (isEnble)
                {
                    if (!OutputTwinkleList.Contains(digitalOutputBase))
                        OutputTwinkleList.Add(digitalOutputBase);
                }
                else
                {
                    OutputTwinkleList.Remove(digitalOutputBase);
                    while (OutputTwinkleList.Contains(digitalOutputBase))
                    {
                        if (this.StateType == Core.StateType.Stoped) return;
                        Thread.Sleep(100);
                    }

                    digitalOutputBase?.SetOutput(false);
                }
            }
        }
    }
}