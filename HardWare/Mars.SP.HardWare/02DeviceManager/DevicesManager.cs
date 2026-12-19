using Mars.SP.MControl.WPFControlLibrary;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.RightsManagement;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Xml;

namespace Mars.SP.HardWare
{
    public class DevicesManager
    {
        private DevicesManager() { }

        private static readonly Lazy<DevicesManager> lazy = new Lazy<DevicesManager>(() => new DevicesManager());
        public static DevicesManager Instance { get { return lazy.Value; } }
        public List<IDevice> Devices { get; set; } = new List<IDevice>();
        public IDevice CurentDevice { get; set; }

        public Dictionary<string, Type> DeviceNameAndTypeDic = new Dictionary<string, Type>();
        public Dictionary<string, Type> DeviceComponenteNameAndTypeDic = new Dictionary<string, Type>();

        public event Action DevicesLoaded;
        public string ConfigPath
        {
            get
            {
                string fileName = $"{Path.GetFileNameWithoutExtension(Assembly.GetAssembly(this.GetType()).Location)}.config";
                return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Configurations\\HardWare\\", fileName);
            }
        }

        public StringBuilder IniErrSb { get; set; } = new StringBuilder();
        public LogEntryCollection LogEntryCollection { get; set; } = new LogEntryCollection();
        public void AddDevice(IDevice device)
        {
            if (!Devices.Contains(device))
                Devices.Add(device);
        }

        public IDevice GetDeviceByName(string name)
        {
            return Devices.FirstOrDefault(d => d.Name == name);
        }

        public List<string> GetDeviceNames<T>() where T : IDevice
        {
            List<string> strings = new List<string>();
            Devices.ForEach(d =>
           {
               if (d is T) strings.Add(d.Name);
           });
            return strings;
        }
        public IDevice GetDeviceByID(string id)
        {
            return Devices.FirstOrDefault(d => d.ID == id);
        }

        public IDeviceComponent GetDeviceComponentbyName(string name)
        {
            return GetDeviceComponentbyName<IDeviceComponent>(name);
        }

        public T GetDeviceComponentbyName<T>(string ioIDOrName) where T : IDeviceComponent
        {
            foreach (var device in Devices)
            {
                foreach (var componentList in device.DeviceComponents)
                {
                    if (!componentList.Any())
                        continue;

                    if (componentList[0] is not T)
                        continue;

                    var io = componentList
                        .OfType<T>()
                        .FirstOrDefault(c => c.Name == ioIDOrName);

                    if (io != null)
                        return io;
                }
            }

            return default;
        }



        public T GetDeviceComponentbyIDOrName<T>(string ParentID, string ioIDOrName, bool isID = true) where T : IDeviceComponent
        {
            T io = default;
            Devices.ForEach(d =>
            {
                if (d.ID == ParentID)
                {
                    for (int i = 0; i < d.DeviceComponents.Count; i++)
                    {
                        if (d.DeviceComponents[i].Count > 0)
                        {
                            if (d.DeviceComponents[i][0] is T)
                            {
                                if (isID)
                                    io = (T)d.DeviceComponents[i].FirstOrDefault(c => c.ID == ioIDOrName);
                                else
                                    io = (T)d.DeviceComponents[i].FirstOrDefault(c => c.Name == ioIDOrName);
                                if (io != null) return;
                            }
                            else
                                continue;
                        }
                    }
                }
            });
            return io;
        }

        public List<string> GetDeviceComponentNames<T>() where T : IDeviceComponent
        {
            List<string> deviceComponentNames = new List<string>();
            Devices.ForEach(d =>
            {
                d.DeviceComponents.ForEach(c =>
                {
                    foreach (var item in c)
                    {
                        if (item is T)
                        {
                            deviceComponentNames.Add(item.Name);
                        }
                    }
                });

            });

            return deviceComponentNames;
        }

        public List<string> GetDeviceComponentNames() 
        {
            List<string> deviceComponentNames = new List<string>();
            Devices.ForEach(d =>
            {
                d.DeviceComponents.ForEach(c =>
                {
                    foreach (var item in c)
                    {
                        deviceComponentNames.Add(item.Name);
                    }
                });

            });

            return deviceComponentNames;
        }

        public List<T> GetDeviceComponent<T>() where T : IDeviceComponent
        {
            List<T> deviceComponents = new List<T>();
            Devices.ForEach(d =>
            {
                d.DeviceComponents.ForEach(c =>
                {
                    foreach (var item in c)
                    {
                        if (item is T itemt)
                        {
                            deviceComponents.Add(itemt);
                        }
                    }
                });
              
            });
            return deviceComponents;
        }
        public List<IDeviceComponent> GetDeviceComponent()
        {
            List<IDeviceComponent> deviceComponents = new List<IDeviceComponent>();
            Devices.ForEach(d =>
            {
                d.DeviceComponents.ForEach(c =>
                {
                    deviceComponents.AddRange(c);
                });

            });
            return deviceComponents;
        }

        public void RemoveDevice(IDevice device)
        {
            if (Devices.Contains(device))
                Devices.Remove(device);
        }

        public List<IDevice> GetDevicesByDll()
        {
            List<IDevice> devices = new List<IDevice>();
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "cs\\Devices");
            if (Directory.Exists(path))
            {
                try
                {
                    string[] fileNames = Directory.GetFiles(path, "*.dll");
                    foreach (var item in fileNames)
                    {
                        Assembly assembly = Assembly.LoadFile(item);
                        foreach (var type in assembly.GetTypes())
                        {
                            if (type.IsAbstract) continue;
                            if (type.GetInterface("IDevice") != null)
                            {
                                if (!this.DeviceNameAndTypeDic.ContainsKey(type.FullName)) this.DeviceNameAndTypeDic.Add(type.FullName, type);
                                DeviceBase deviceBase = Activator.CreateInstance(type) as DeviceBase;
                                devices.Add(deviceBase);
                            }

                            if (type.GetInterface("IDeviceComponent") != null)
                            {
                                if (!this.DeviceComponenteNameAndTypeDic.ContainsKey(type.FullName)) 
                                    this.DeviceComponenteNameAndTypeDic.Add(type.FullName, type);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine(ex.Message);
                }
            }

            return devices;
        }

        public void DeviceStop()
        {
            Devices.ForEach(d => d.Stop());
        }

        public void DeviceReset()
        {
            Devices.ForEach(d => d.Reset());
        }

        public bool DevicePause()
        {
            bool rtn = true;
            Devices.ForEach(d => rtn &= d.Pause());
            return rtn;
        }
        public bool DeviceResume()
        {
            bool rtn = true;
            Devices.ForEach(d => rtn &= d.Resume());
            return rtn;
        }

        public void DeviceClose()
        {
            Devices.ForEach(d => d.Close());
        }

        public bool Initialize()
        {
            bool rtn = true;
            List<bool> bools = new List<bool>();

            int deviceCount = this.Devices.Count;
            Devices.ForEach(d =>
            {
                this.LogEntryCollection.AddInfo($"{d.DisplayName}硬件初始化...");
                rtn = d.Initialize();
                if (rtn)
                {
                    bools.Add(true);
                    this.LogEntryCollection.AddInfo($"{d.DisplayName}硬件初始化成功！");
                    this.LogEntryCollection.AddInfo($"硬件加载进度{bools.Count}/{deviceCount}");
                }
                else
                {
                    this.LogEntryCollection.AddError($"{d.DisplayName}硬件初始化失败！");
                    this.IniErrSb.AppendLine($"[{d.Name}]初始化失败！");
                }
            });

            rtn = bools.Count == this.Devices.Count;
            this.DevicesLoaded?.Invoke();
            return rtn;
        }

  

        public void Load()
        {
            try
            {
                if (File.Exists(this.ConfigPath))
                {
                    Devices.Clear();
                    XmlDocument document = new XmlDocument();
                    document.Load(this.ConfigPath);
                    if (document != null)
                    {
                        XmlNode xmlNode = document.SelectSingleNode("Devices");
                        XmlNodeList nodeList = xmlNode.SelectNodes("Device");
                        if (nodeList != null)
                        {
                            for (int i = 0; i < nodeList.Count; i++)
                            {
                                XmlNode node = nodeList[i].Attributes["Type"];
                                if (node != null)
                                {
                                    if (DeviceNameAndTypeDic.ContainsKey(node.Value))
                                    {
                                        IDevice device = (IDevice)Activator.CreateInstance(DeviceNameAndTypeDic[node.Value], new object[] { this });
                                        device.Load(nodeList[i]);
                                        Devices.Add(device);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }

        }

        public void Save()
        {

            string filePath = this.ConfigPath.Remove(this.ConfigPath.LastIndexOf("\\"));
            if (!Directory.Exists(filePath)) Directory.CreateDirectory(filePath);
            using (XmlTextWriter writer = new XmlTextWriter(this.ConfigPath, Encoding.UTF8))
            {
                writer.Formatting = Formatting.Indented;
                writer.WriteStartDocument();
                writer.WriteStartElement("Devices");
                Devices.ForEach(d =>
                {
                    writer.WriteStartElement("Device");
                    writer.WriteAttributeString("Type", d.GetType().ToString() /*string.Format("{0},{1}", d.GetType().ToString(), Assembly.GetExecutingAssembly().FullName)*/);

                    d.Save(writer);
                    writer.WriteEndElement();
                });
                writer.WriteEndElement();
                writer.WriteEndDocument();
            }
        }

        /// <summary>
        /// XML序列化某一类型到指定的文件
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="obj"></param>
        /// <param name="type"></param>
        public void SerializeToXml<T>(string filePath, T obj)
        {
            try
            {
                using (System.IO.StreamWriter writer = new System.IO.StreamWriter(filePath))
                {
                    System.Xml.Serialization.XmlSerializer xs = new System.Xml.Serialization.XmlSerializer(typeof(T));
                    xs.Serialize(writer, obj);
                }
            }
            catch (Exception ex)
            {
            }
        }
        /// <summary>
        /// 从某一XML文件反序列化到某一类型
        /// </summary>
        /// <param name="filePath">待反序列化的XML文件名称</param>
        /// <param name="type">反序列化出的</param>
        /// <returns></returns>
        public T DeserializeFromXml<T>(string filePath)
        {
            try
            {
                if (!System.IO.File.Exists(filePath))
                    throw new ArgumentNullException(filePath + " not Exists");

                using (System.IO.StreamReader reader = new System.IO.StreamReader(filePath))
                {
                    System.Xml.Serialization.XmlSerializer xs = new System.Xml.Serialization.XmlSerializer(typeof(T));
                    T ret = (T)xs.Deserialize(reader);
                    return ret;
                }
            }
            catch (Exception ex)
            {
                return default(T);
            }
        }
    }
}
