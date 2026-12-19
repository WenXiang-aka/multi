/************************************************************************
 * 项目名称 :  Mars.SP.HardWare
 * 项目描述 :     
 * 类 名 称 :  DeviceUI
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/6/23 15:28:18
 * 更新时间 :  2025/6/23 15:28:18
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.MControl.WPFControlLibrary;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Mars.SP.HardWare
{
    public class DeviceUIBase : MUserControl, INotifyPropertyChanged
    {
        public DeviceUIBase():base()
        { }
        public bool IsLoad { get; protected set; }
       
    }
}