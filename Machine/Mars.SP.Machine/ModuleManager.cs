/************************************************************************
 * 项目名称 :  Mars.SP.Machine
 * 项目描述 :     
 * 类 名 称 :  ModuleManager
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/7/15 16:14:24
 * 更新时间 :  2025/7/15 16:14:24
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.Common;
using Mars.SP.HardWare;
using Mars.SP.Vision.Core;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.Machine
{
    public class ModuleManager
    {
        private ModuleManager() { }

        private static readonly Lazy<ModuleManager> lazy = new Lazy<ModuleManager>(() => new ModuleManager());
        public static ModuleManager Instance { get { return lazy.Value; } }

        public string ModuleFilePath;

        public string ConfigModuleFilePath
        {
            get
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Configurations\\Module\\");
                if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                return path;
            }
        }

        public string DllPath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "cs\\ModulesAndStations"); 


        public List<IModule> ModuleList { get; set; } = new List<IModule>();
      
        public void Add(IModule module)
        {
            if (!ModuleList.Contains(module))
                ModuleList.Add(module);
        }

        public IModule GetModuleByName(string name)
        {
            return ModuleList.FirstOrDefault(d => d.Name == name);
        }

        public List<string> GetModuleNames<T>() where T : IModule
        {
            List<string> moduleNames = new List<string>();
            this.ModuleList.ForEach(m =>
            {
                if (m is T && !m.GetType().IsAbstract)
                {
                    moduleNames.Add(m.Name);
                }
            });

            return moduleNames;
        }


        public void Remove(IModule module)
        {
            if (ModuleList.Contains(module))
                ModuleList.Remove(module);
        }

        public void Save()
        {
            if (!Directory.Exists(this.ModuleFilePath)) Directory.CreateDirectory(this.ModuleFilePath);
            foreach (var item in ModuleList)
            {
                if (item != null) { item.Save(); }
            } 
        }


        List<Type> classlist = null;
        public void Load()
        {
            if (Directory.Exists(this.ModuleFilePath))
            {
                this.ModuleList.Clear();
                classlist = ReflectHelper.GetInterfaceImplementationsByFolder<IModule>(DllPath).ToList();
                string[] strings = Directory.GetFiles(this.ModuleFilePath);
                foreach (string s in strings)
                {
                    ImportModule(s);
                }
            }
            else
            {
                throw new Exception($"模块路径不存在{ModuleFilePath}！");
            }
        }

        public void ImportModule(string path)
        {
            if (classlist == null || classlist.Count == 0)
            {
                classlist = ReflectHelper.GetInterfaceImplementationsByFolder<IModule>(DllPath).ToList();
            }

            string typeName = SerializeHelper.GetXmlRootName(path);
            Type type = classlist.FirstOrDefault(d => d.Name == typeName);
            if (type != null)
            {
                IModule module = (IModule)Activator.CreateInstance(type);
                module.Load(path, out IModule module1);
                this.Add(module1);
            }
        }

        public void Dispose()
        {
            foreach (var item in ModuleList)
            {
                item?.Dispose();
            }
        }

        public MachineParamModule MachineParam => GetModuleByName("MachineParamModule") as MachineParamModule;
        public MachineInitializationModule MachineInitialization => GetModuleByName("MachineInitializationMachineForSLT") as MachineInitializationModule;
        public TricolourLightModule TricolourLightModule => GetModuleByName("TricolourLightModule") as TricolourLightModule;

    }
}