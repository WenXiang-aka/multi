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
using Mars.SP.HardWare;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.MTask
{
    public interface IModule
    {
        string Name { get; set; }
        string Description { get; set; }
        
        ModuleParam ModuleParam { get; set; }
        ConfigUIBase ConfigControl { get; set; }
        DemoUIBase DemoUIBase { get; set; }

        ObservableCollection<IPrim> Prims { get; set; }
        void AddPrim(IPrim prim);
        void RemovePrim(IPrim prim);

        bool Initialize();
        void DoAction();
        void Stop();
        void Save();
        bool Load(string name);
    }

    public interface HardwareModule : IModule
    {
        ObservableCollection<DeviceBase> Devices { get; set; }
        ObservableCollection<IDeviceComponent> DeviceComponents { get; set; }
        ObservableCollection<CombinationDeviceBase> Combinations { get; set; }
        bool LoadHardware();
    }

    public class ModuleParam : ICloneable
    {
        public ModuleParam(IModule module)
        {

        }

        public object Clone()
        {
            throw new NotImplementedException();
        }
    }

 
}