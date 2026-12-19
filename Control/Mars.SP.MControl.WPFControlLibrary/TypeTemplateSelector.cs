/************************************************************************
 * 项目名称 :  Mars.SP.MControl.WPFControlLibrary
 * 项目描述 :     
 * 类 名 称 :  TypeTemplateSelector
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/7/5 8:48:00
 * 更新时间 :  2025/7/5 8:48:00
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using System.Windows;
using System.Windows.Controls;
namespace Mars.SP.MControl.WPFControlLibrary
{
    public class TypeTemplateSelector : DataTemplateSelector
    {
        public DataTemplate BoolTemplate { get; set; }
        public DataTemplate DoubleTemplate { get; set; }
        public DataTemplate StringTemplate { get; set; }
        public DataTemplate EnumTemplate { get; set; }
        public DataTemplate ColorTemplate { get; set; }

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            if (item is ParamDataItem data)
            {
                // Replace the C# 8.0 switch expression with a traditional switch statement for compatibility with C# 7.3
                switch (data.Type)
                {
                    case DataType.Bool:
                        return BoolTemplate;
                    case DataType.Num:
                        return DoubleTemplate;
                    case DataType.String:
                        return StringTemplate;
                    case DataType.Enum:
                        return EnumTemplate;
                    case DataType.Color:
                        return ColorTemplate;
                    default:
                        return StringTemplate; // 默认字符串类型
                }
            }
            return null;
        }
    }
}
