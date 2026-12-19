/************************************************************************
 * 项目名称 :  Mars.SP.HardwareView
 * 项目描述 :     
 * 类 名 称 :  IOViewTypeTemplateSelectorcs
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/7/17 13:15:11
 * 更新时间 :  2025/7/17 13:15:11
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows;
using Mars.SP.HardWare;

namespace Mars.SP.HardwareView
{
    public class DeviceComponentViewTypeTemplateSelector : DataTemplateSelector
    {
        public DataTemplate DigitInputTemplate { get; set; }
        public DataTemplate DigitOutputTemplate { get; set; }
        public DataTemplate AnalogInputTemplate { get; set; }
        public DataTemplate AnalogOutputTemplate { get; set; }
        public DataTemplate AxisTemplate { get; set; }
        public DataTemplate GripperTemplate { get; set; }

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            if (item is IDeviceComponent data)
            {
                // Replace the C# 8.0 switch expression with a traditional switch statement for compatibility with C# 7.3
                if (data is IDigitInput)
                    return DigitInputTemplate;
                if (data is IDigitOutput)
                    return DigitOutputTemplate;
                if (data is IAnalogInput)
                    return AnalogInputTemplate;
                if (data is IAnalogOutput)
                    return AnalogOutputTemplate;
                if (data is IServoGripper)
                    return GripperTemplate;
                if (data is IAxis)
                    return AxisTemplate;
            }
            return null;
        }
    }
}