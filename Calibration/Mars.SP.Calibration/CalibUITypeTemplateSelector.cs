/************************************************************************
 * 项目名称 :  Mars.SP.Calibration
 * 项目描述 :     
 * 类 名 称 :  CalibUITypeTemplateSelector
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/7/10 11:20:13
 * 更新时间 :  2025/7/10 11:20:13
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.Calibration.Core;
using Mars.SP.MControl.WPFControlLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Mars.SP.Calibration
{
    public class CalibUITypeTemplateSelector : DataTemplateSelector
    {
        public DataTemplate CameraExNoAxisCalibTemplate { get; set; }
        public DataTemplate CameraExCalibTemplate { get; set; }
        public DataTemplate CameraFusionCalibTemplate { get; set; }
        public DataTemplate SuckerCalibTemplate { get; set; }
        public DataTemplate HardWareDemoTemplate { get; set; }
        public DataTemplate CalibVerifyTemplate { get; set; }

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            if (item is IMachineCalib data)
            {
                // Replace the C# 8.0 switch expression with a traditional switch statement for compatibility with C# 7.3
                if (data is CameraExCalibNoAxis && !data.GetType().IsSubclassOf(typeof(CameraExCalibNoAxis)))
                    return CameraExNoAxisCalibTemplate;
                if (data is CameraExCalib)
                    return CameraExCalibTemplate;
                if (data is CameraFusionCalib)
                    return CameraFusionCalibTemplate;
                if (data is SuckerCalib)
                    return SuckerCalibTemplate;
                if (data is HardWareDemoMachineCalib)
                    return HardWareDemoTemplate;
                if (data is CalibVerify)
                    return CalibVerifyTemplate;
            }
            return null;
        }
    }
}