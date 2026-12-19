/************************************************************************
 * 项目名称 :  Mars.SP.MControl
 * 项目描述 :     
 * 类 名 称 :  AxisNameConverter
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/7/4 14:44:27
 * 更新时间 :  2025/7/4 14:44:27
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace Mars.SP.MControl
{
    public class AxisNameConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string axisName = (string)value;
            string rtn = string.Empty;
            if (axisName != null)
            {
                if (axisName.Contains("X")) rtn = "X";
                if (axisName.Contains("Y")) rtn = "Y";
                if (axisName.Contains("Z")) rtn = "Z";
                if (axisName.Contains("R")) rtn = "R";
                // add
                if (axisName.Contains("Rx")) rtn = "Rx";
                if (axisName.Contains("Ry")) rtn = "Ry";
                if (axisName.Contains("Rz")) rtn = "Rz";
            }
            return rtn;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}