/************************************************************************
 * 项目名称 :  Mars.SP.MTask
 * 项目描述 :     
 * 类 名 称 :  IModule
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/7/15 9:04:13
 * 更新时间 :  2025/7/15 9:04:13
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.Common;
using Mars.SP.Core;
using Mars.SP.HardWare;
using Mars.SP.HardwareView.MotionCard;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mars.SP.Machine
{
    public interface IModule
    {
        string Name { get; set; }
        string DisplayName { get; set; }
        string Description { get; set; }
        string TypeName { get; }
        StateType StateType { get; set; }
        ModuleParam ModuleParam { get; set; }
        StationBase Parent { get; set; }
        ConfigUIBase ConfigControl { get; set; }
        DemoUIBase DemoUIBase { get; set; }
        ManualResetEvent ManualResetEvent { get; set; }
        ObservableCollection<IModule> Modules { get; set; }
        bool Create();
        bool Initialize();
        void SetRuningState();
        void SetStopState();
        void SetNormalState();
        void SetPauseState();
        void DoAction();
        void Stop();
        void Reset();

        void Pause();
        void Resume();
        void Save();
        bool Load(string path, out IModule module);
        bool Dispose();
        EnumUser EnumUser { get; set; }
    }

    public interface IHardwareModule : IModule
    {
        bool IniHardware();
        HardWaresAndParams HardWaresAndParams {  get; set; }
    }

    public class HardWaresAndParams
    {
        [Browsable(true)]
        [DisplayName("硬件名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardWaresAndParams), SourceMethod = "GetDeviceNames",
        WindowTitle = "请选择")]
        public ObservableCollection<string> DevicesNameList { get; set; } = new ObservableCollection<string>();
        [Browsable(true)]
        [DisplayName("硬件组件名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardWaresAndParams), SourceMethod = "GetDeviceComponentNames",
        WindowTitle = "请选择")]
        public ObservableCollection<string> DeviceComponentsNameList { get; set; } = new ObservableCollection<string>();
        public ObservableCollection<string> CombinationsNameList = new ObservableCollection<string>();
        public ObservableCollection<string> AxisPosCollectionsNameList = new ObservableCollection<string>();
        public ObservableCollection<string> ParamsNameList = new ObservableCollection<string>();
        [XmlIgnore]
        public ObservableCollection<DeviceBase> Devices { get; set; } = new ObservableCollection<DeviceBase>();
        [XmlIgnore]
        public ObservableCollection<IDeviceComponent> DeviceComponents { get; set; } = new ObservableCollection<IDeviceComponent>();
        [XmlIgnore]
        public ObservableCollection<CombinationDeviceBase> Combinations { get; set; } = new ObservableCollection<CombinationDeviceBase>();
        [XmlIgnore]
        public ObservableCollection<AxisPosCollection> AxisPosCollections { get; set; }= new ObservableCollection<AxisPosCollection>();
        [XmlIgnore]
        public ObservableCollection<ParamDataItem> Params { get; set; } = new ObservableCollection<ParamDataItem>();

        [XmlIgnore]
        public ObservableCollection<ParamDataItemCollection> ParamGroups { get; set; } = new ObservableCollection<ParamDataItemCollection>();

        [XmlIgnore]
        public ObservableCollection<ParamDataAndCommandItemCollection>  ParamDataAndCommands { get; set; } = new ObservableCollection<ParamDataAndCommandItemCollection>();

        public static List<string> GetDeviceNames()
        {
            return DevicesManager.Instance.GetDeviceNames<IDevice>();
        }
        public static List<string> GetDeviceComponentNames()
        {
            return DevicesManager.Instance.GetDeviceComponentNames<IDeviceComponent>();
        }
    }

    public class ModuleParam : ICloneable
    {
        public ModuleParam() { }
        public ModuleParam(IModule module)
        {

        }

        public object Clone()
        {
            throw new NotImplementedException();
        }
    }

  
}