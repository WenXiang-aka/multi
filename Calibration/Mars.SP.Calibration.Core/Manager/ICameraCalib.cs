/************************************************************************
 * 项目名称 :  Mars.SP.Calibration
 * 项目描述 :     
 * 类 名 称 :  ICameraCalib
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/7/7 14:07:57
 * 更新时间 :  2025/7/7 14:07:57
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/

using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.Calibration.Core
{
    public interface IMachineCalib
    {
        event Action RefershDataEvent;
        void RefershData();
        string Name { get; set; }
        string TypeDisplayName {  get; set; }

        //创建时子类细分创建
        string TypeDisplay2Name { get; set; }
        string Description { get; set; }
        string CalibFilePath { get; }
        
        //使用TemplateSelector实现
        //MUserControl MControl { get; set; }
        void Save();
        bool Load(string path, out IMachineCalib calib);
        void Initialize();
        void Start();   
        void Stop();
        void Create();
    }
}