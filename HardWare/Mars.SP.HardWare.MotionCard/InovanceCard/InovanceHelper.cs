/************************************************************************
 * 项目名称 :  Mars.SP.HardWare.MotionCard.InovanceCard
 * 项目描述 :     
 * 类 名 称 :  InovanceHelper
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/6/18 12:58:56
 * 更新时间 :  2025/6/18 12:58:56
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.HardWare.MotionCard.InovanceCard
{
    public class InovanceHelper
    {
        public static bool GetIOValue<T>(Func<(uint ret, T value)> funcLocal, Func<(uint ret, T value)> funcEcat, EIOType ioType,string methodName, out T value)
        {
            bool rtn = false;
            try
            {
                (uint rtn, T value1) result;
                uint ret = 0;
                switch (ioType)
                {
                    case EIOType.Local:
                        result = funcLocal();
                        ret = InovanceIMC30GEError.ErrCheck(methodName, result.rtn, out string errMsg);
                        value = result.value1;
                        rtn = ret == 0;
                        break;
                    case EIOType.ECAT:
                        result = funcEcat();
                        ret = InovanceIMC30GEError.ErrCheck(methodName, result.rtn, out errMsg);
                        value = result.value1;
                        rtn = ret == 0;
                        break;
                    default:
                        value = default;
                        break;
                }
            }
            catch (Exception)
            {
                value = default;
                rtn = false;
            }
            return rtn;
        }

        public static bool SetIOValue<T>(Func<uint> funcLocal, Func<uint> funcEcat, EIOType ioType, string methodName, T value)
        {
            bool rtn = false;
            try
            {
                uint result;
                uint ret = 0;
                switch (ioType)
                {
                    case EIOType.Local:
                        result = funcLocal();
                        ret = InovanceIMC30GEError.ErrCheck(methodName, result, out string errMsg);
                        rtn = ret == 0;
                        break;
                    case EIOType.ECAT:
                        result = funcEcat();
                        ret = InovanceIMC30GEError.ErrCheck(methodName, result, out errMsg);
                        rtn = ret == 0;
                        break;
                    default:
                        break;
                }
            }
            catch (Exception)
            {
                rtn = false;
            }

            return rtn;
        }

    }
}