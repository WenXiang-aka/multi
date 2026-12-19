/************************************************************************
 * 项目名称 :  Mars.SP.Vision.Core.Calib
 * 项目描述 :     
 * 类 名 称 :  CalibManager
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/7/7 9:36:03
 * 更新时间 :  2025/7/7 9:36:03
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.Common;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.Vision.Core.Calib
{
    public class CalibManager
    {
        private CalibManager() { }

        private static readonly Lazy<CalibManager> lazy = new Lazy<CalibManager>(() => new CalibManager());
        public static CalibManager Instance { get { return lazy.Value; } }

        //public string CalibFileName = "Camera1";
        public string CalibCameraPath
        {
            get
            {
                return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Configurations\\Calib\\Camera"/*, CalibFileName*/);
            }
        }

        public string CalibRotationCenterPath;
        public string CalibRotationCenterPartPath = "\\Calib\\RotationCenter";
        public string CalibRotationCenterConfigPath
        {
            get
            {
                return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Configurations\\Calib\\RotationCenter"/*, CalibFileName*/);
            }
        }

        public List<ICalib> CalibList { get; set; } = new List<ICalib>();

        public void AddCalib(ICalib calib)
        {
            if (!CalibList.Contains(calib))
                CalibList.Add(calib);
        }

        public ICalib GetCalibByName(string name)
        {
            return CalibList.FirstOrDefault(d => d.Name == name);
        }

        public void RemoveCalib(ICalib calib)
        {
            if (!CalibList.Contains(calib))
                CalibList.Remove(calib);
        }

        public void Save()
        {
            if(!Directory.Exists(this.CalibCameraPath)) Directory.CreateDirectory(this.CalibCameraPath);
            foreach (var item in CalibList)
            {
               if (item != null) {item.Save(); }
            }
        }

        public void Load()
        {
            if (Directory.Exists(this.CalibCameraPath))
            {
                string[] strings = Directory.GetFiles(this.CalibCameraPath);
                foreach(string s in strings)
                {
                   ICalib calib = new CalibCamBase();
                    if (calib.Load(s,out calib))
                    {
                        this.AddCalib( calib);
                    }
                }
            }
            else
            {
                //hrj0707
            }
        }
    }
}