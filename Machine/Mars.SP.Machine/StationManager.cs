/************************************************************************
 * 项目名称 :  Mars.SP.Machine
 * 项目描述 :     
 * 类 名 称 :  StationManager
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/7/18 15:31:02
 * 更新时间 :  2025/7/18 15:31:02
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.Common;
using Mars.SP.Core;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Mars.SP.Machine
{
    public class StationManager
    {
        private StationManager() { }

        private static readonly Lazy<StationManager> lazy = new Lazy<StationManager>(() => new StationManager());
        public static StationManager Instance { get { return lazy.Value; } }

        public ManualResetEvent ManualResetEvent { get; set; } = new ManualResetEvent(true);//初始状态不堵塞设置为True

        public event Action LoadedEvent;
        public event Action MachineInitializedEvent;

        public string StationFilePath;

        public string ConfigStationFilePath
        {
            get
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Configurations\\Station\\");
                if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                return path;
            }
        }
        
        public string DllPath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "cs\\ModulesAndStations");

        public List<IStation> StationList { get; set; } = new List<IStation>();

        private StateType _machineSate = StateType.Normal;
        public StateType MachineSate
        {
            get { return _machineSate; } 
            set 
            { 
                _machineSate = value;
                this.MachineInitializedEvent?.Invoke();
            }
        }

        public void Add(IStation module)
        {
            if (!StationList.Contains(module))
                StationList.Add(module);
        }

        public IStation GetStationByName(string name)
        {
            return StationList.FirstOrDefault(d => d.Name == name);
        }

        public List<string> GetStationNames()
        {
            List<string> strings= new List<string>();
            foreach (var item in StationList)
            {
                strings.Add(item.Name);
            }

            return strings;
        }

        public void Remove(IStation module)
        {
            if (StationList.Contains(module))
                StationList.Remove(module);
        }

        public void Reset()
        {
            foreach (var item in StationList)
            {
                if (item != null) { item.Resume(); }
            }
        }

        public bool IsAnyStationState(StateType stateType)
        {
            int count = 0;
            StationList.ForEach(s =>
            {
                if (s.StateType == stateType)
                {
                    count++;
                }
            });

            return count > 0;
        }

        public bool IsAllStationState(StateType stateType)
        {
            int count = 0;
            StationList.ForEach(s =>
            {
                if (s.StateType == stateType)
                {
                    count++;
                }
            });

            return count == StationList.Count;
        }

        public bool IsAllRuning()
        {
            int count = 0;
            StationList.ForEach(s =>
            {
                if (s.IsRunning(true))
                {
                    count++;
                }
            });
            return count == StationList.Count;
        }

        public int CountStationState(StateType stateType)
        {
            int count = 0;
            StationList.ForEach(s =>
            {
                if (s.StateType == stateType)
                {
                    count++;
                }
            });

            return count;
        }


        public void Save()
        {
            if (!Directory.Exists(this.StationFilePath)) Directory.CreateDirectory(this.StationFilePath);
            foreach (var item in StationList)
            {
                if (item != null) { item.Save(); }
            }
        }


        List<Type> classlist;
        public void Load()
        {
            ModuleManager.Instance.Load();

            if (Directory.Exists(this.StationFilePath))
            {
                this.StationList.Clear();
                this.classlist = ReflectHelper.GetInterfaceImplementationsByFolder<IStation>(DllPath).ToList();

                if (Directory.Exists(this.StationFilePath))
                {
                    string[] strings = Directory.GetFiles(this.StationFilePath);
                    foreach (string s in strings)
                    {
                        ImportStation(s);
                    }

                    if (strings.Length == this.StationList.Count)
                    {
                        this.LoadedEvent?.Invoke();
                    }
                }
            }
            else
            {
                throw new Exception($"站路径不存在{StationFilePath}！");
            }
        }

     
        public void ImportStationByName(string name)
        {
            string path = Path.Combine(this.StationFilePath, name);
            ImportStation(path);
        }
        public void ImportStation(string path)
        {
            string typeName = SerializeHelper.GetXmlRootName(path);
            if (classlist != null || classlist.Count == 0) this.classlist = ReflectHelper.GetInterfaceImplementationsByFolder<IStation>(DllPath).ToList();
            Type type = classlist.FirstOrDefault(d => d.Name == typeName);
            if (type != null)
            {
                IStation station = (IStation)Activator.CreateInstance(type);
                station.Load(path, out IStation station1);
                ManualResetEvent manualResetEvent = new ManualResetEvent(true);//初始状态不堵塞设置为True
                station1.ManualResetEvent = manualResetEvent;
                foreach (var item in station1.ModulesName)
                {
                    var module = ModuleManager.Instance.GetModuleByName(item);
                    if (module != null)
                    {
                        module.Parent = (StationBase)station1;
                        module.ManualResetEvent = manualResetEvent;
                        station1.Modules.Add(module);
                    }
                }

                HardwareStationBase hardwareModuleBase = station1 as HardwareStationBase;
                if (hardwareModuleBase != null)
                {
                    try
                    {
                        hardwareModuleBase.IniHardware();
                        hardwareModuleBase.Initialize();
                    }
                    catch (Exception ex)
                    {
                        MessageBoxHelper.ShowError(hardwareModuleBase.DisplayName + ex.Message);
                    }
                }

                this.Add(station1);
            }
        }

        public bool IniHardware()
        {
            bool rtn = true;
            foreach (var item in StationList)
            {
                if (item != null)
                {
                    HardwareStationBase hardwareStationBase = item as HardwareStationBase;
                    rtn &= hardwareStationBase.IniHardware();
                }
            }

            return rtn;
        }

        public void Dispose()
        {
            ModuleManager.Instance.Dispose();
            foreach (var item in StationList)
            {
                item.Dispose();
            }
        }
    }
}