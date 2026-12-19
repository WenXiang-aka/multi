/************************************************************************
 * 项目名称 :  Mars.SP.Calibration
 * 项目描述 :     
 * 类 名 称 :  CameraCalibManager
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/7/7 14:34:03
 * 更新时间 :  2025/7/7 14:34:03
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.Common;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.Calibration.Core
{
    public class CameraCalibManager
    {
        private CameraCalibManager() { }

        private static readonly Lazy<CameraCalibManager> lazy = new Lazy<CameraCalibManager>(() => new CameraCalibManager());
        public static CameraCalibManager Instance { get { return lazy.Value; } }

        //public string CalibFileName = "Camera1";

        public string CalibPath
        {
            get
            {
                return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Calib"/*, CalibFileName*/);
            }
        }
        public string CalibCameraExPath
        {
            get
            {
                return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Calib\\CalibCameraEx"/*, CalibFileName*/);
            }
        }

        public string CalibCameraFusionPath
        {
            get
            {
                return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Calib\\CalibCameraFusion"/*, CalibFileName*/);
            }
        }

        public string CalibSuckerPath
        {
            get
            {
                return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Calib\\CalibSuckerPath"/*, CalibFileName*/);
            }
        }

        public string CalibVerifyPath
        {
            get
            {
                return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Calib\\CalibVerify"/*, CalibFileName*/);
            }
        }


        public List<IMachineCalib> CalibList { get; set; } = new List<IMachineCalib>();
        public List<IMachineCalib> CalibCameraExList { get; set; } = new List<IMachineCalib>();
        public List<IMachineCalib> CalibCameraFusionList { get; set; } = new List<IMachineCalib>();
        public List<IMachineCalib> CalibSuckerList { get; set; } = new List<IMachineCalib>();
        public void AddCalib(IMachineCalib calib)
        {
            if (!CalibList.Contains(calib))
                CalibList.Add(calib);
            if (calib is CameraExCalib)
                this.CalibCameraExList.Add(calib);
            if (calib is CameraFusionCalib)
                this.CalibCameraFusionList.Add(calib);
            if (calib is SuckerCalib)
                this.CalibSuckerList.Add(calib);
        }

        public IMachineCalib GetCalibByName(string name)
        {
            return CalibList.FirstOrDefault(d => d.Name == name);
        }

        public void RemoveCalib(IMachineCalib calib)
        {
            if (CalibList.Contains(calib))
                CalibList.Remove(calib);

            if (calib is CameraExCalib && CalibCameraExList.Contains(calib))
                CalibCameraExList.Remove(calib);
            if (calib is CameraFusionCalib && CalibCameraFusionList.Contains(calib))
                CalibCameraFusionList.Remove(calib);
            if (calib is SuckerCalib && CalibSuckerList.Contains(calib))
                CalibSuckerList.Remove(calib);
        }

        public List<IMachineCalib> GetMachineCalibs<T>() where T : IMachineCalib
        {
            List<IMachineCalib> rtn = new List<IMachineCalib>();
            CalibList.ForEach(c =>
            {
                if (c is T) rtn.Add(c);
            });
            return rtn;
        }

        public List<string> GetMachineCalibNames<T>() where T : IMachineCalib
        {
            List<string> rtn = new List<string>();
            CalibList.ForEach(c =>
            {
                if (c is T || typeof(T).IsAssignableFrom(c.GetType())) rtn.Add(c.Name);
            });
            return rtn;
        }

        public void Save()
        {
            if (!Directory.Exists(this.CalibCameraExPath)) Directory.CreateDirectory(this.CalibCameraExPath);
            foreach (var item in CalibCameraExList)
            {
                if (item != null) { item.Save(); }
            }
            if (!Directory.Exists(this.CalibCameraFusionPath)) Directory.CreateDirectory(this.CalibCameraFusionPath);
            foreach (var item in CalibCameraFusionList)
            {
                if (item != null) { item.Save(); }
            }
            if (!Directory.Exists(this.CalibSuckerPath)) Directory.CreateDirectory(this.CalibSuckerPath);
            foreach (var item in CalibSuckerList)
            {
                if (item != null) { item.Save(); }
            }

            foreach (var item in CalibList)
            {
                if (item != null) { item.Save(); }
            }
        }
        public string DllPath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "cs\\Mars.SP.Calibration.Core.dll");
        public void Load()
        {
            var classlist = ReflectHelper.GetInterfaceImplementations<IMachineCalib>(DllPath).ToList();

           
            if (Directory.Exists(this.CalibPath))
            {
                this.CalibList.Clear();
                if (Directory.Exists(this.CalibCameraExPath))
                {
                    string[] strings = Directory.GetFiles(this.CalibCameraExPath);
                    ImportCalib(classlist, strings);
                }

                if (Directory.Exists(this.CalibCameraFusionPath))
                {
                    string[] strings = Directory.GetFiles(this.CalibCameraFusionPath);
                    ImportCalib(classlist, strings);
                }

                if (Directory.Exists(this.CalibSuckerPath))
                {
                    string[] strings = Directory.GetFiles(this.CalibSuckerPath);
                    ImportCalib(classlist, strings);
                }

                if (Directory.Exists(this.CalibVerifyPath))
                {
                    string[] strings = Directory.GetFiles(this.CalibVerifyPath);
                    ImportCalib(classlist, strings);
                }

                //if (Directory.Exists(this.CalibCameraFusionPath))
                //{
                //    string[] strings1 = Directory.GetFiles(this.CalibCameraFusionPath);
                //    foreach (string s in strings1)
                //    {
                //        IMachineCalib calib = new CameraFusionCalib();
                //        if (calib.Load(s, out IMachineCalib calib2))
                //        {
                //            this.AddCalib(calib2);
                //        }
                //    }
                //}


                //if (Directory.Exists(this.CalibSuckerPath))
                //{
                //    string[] strings2 = Directory.GetFiles(this.CalibSuckerPath);
                //    foreach (string s in strings2)
                //    {
                //        IMachineCalib calib = new SuckerCalib();
                //        if (calib.Load(s, out IMachineCalib calib3))
                //        {
                //            this.AddCalib(calib3);
                //        }
                //    }
                //}

                this.CalibList.ForEach(c => c.Initialize());
            }
            else
            {
                //hrj0707
            }
        }

        private void ImportCalib(List<Type> classlist, string[] strings)
        {
            foreach (string s in strings)
            {
                string typeName = SerializeHelper.GetXmlRootName(s);
                Type type = classlist.FirstOrDefault(d => d.Name == typeName);
                if (type != null)
                {
                    IMachineCalib machineCalib = (IMachineCalib)Activator.CreateInstance(type);
                    machineCalib.Load(s, out IMachineCalib machineCalib1);
                    this.AddCalib(machineCalib1);
                }
            }
        }
    }
}