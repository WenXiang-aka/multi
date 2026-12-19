/************************************************************************
 * 项目名称 :  Mars.SP.HardWare._01Device
 * 项目描述 :     
 * 类 名 称 :  DeviceErrorHelper
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/6/25 10:23:00
 * 更新时间 :  2025/6/25 10:23:00
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.HardWare
{
    public abstract class DeviceErrorHelper
    {
        public static string ErrInfo(string message, string cause, int code = -1)
        {
            return $"错误代码:{code},{message}";
        }
        public string Message;
        public string Cause;

        public  abstract string CheckErr(int code);
       

        public int ErrCheck(string funcName, int errCode, out string errString)
        {
            int rtn = errCode;
            errString = CheckErr(errCode);
            if (!string.IsNullOrEmpty(errString))
            {
                errString = string.Concat(funcName);
                Debug.WriteLine(errString);
            }
            return rtn;
        }
    }
}