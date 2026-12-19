/************************************************************************
 * 项目名称 :  Mars.SP.HardWare.MotionCard.InovanceCard
 * 项目描述 :     
 * 类 名 称 :  InovanceCardIO
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/6/17 13:51:09
 * 更新时间 :  2025/6/17 13:51:09
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.NetworkInformation;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;

namespace Mars.SP.HardWare.MotionCard.InovanceCard
{
    public class InovanceDigitalInput : DigitalInputBase
    {
        public InovanceDigitalInput(MotionCardBase motionCard)
        {
            this.Parent = motionCard;
            cardHandle = ((InovanceCardParam)(((InovanceCard)motionCard).DeviceParam)).CardHandle;
        }

        public ulong cardHandle = 0;


        public override bool GetInput(out bool value)
        {
            bool rtn = false;
            return InovanceHelper.GetIOValue<bool>(
                () =>
                {
                    short val = 0;
                   uint result= ImcApi.IMC_GetLocalDiBit(this.cardHandle, (short)this.Index, ref val);
                   // this.Value = val == 1;
                    return (result, val == 1);
                },
                () =>
                {
                    short val = 0;
                    uint result = ImcApi.IMC_GetEcatDiBit(this.cardHandle, (short)this.Index, ref val);
                    //this.Value = val == 1;
                    return (result, val == 1);
                }, this.IOType, MethodBase.GetCurrentMethod().Name, out value);

            #region 常用写法
            //bool rtn = false;
            //short val = 0;
            //try
            //{
            //    switch (IOType)
            //    {
            //        case EIOType.Local:
            //            uint ret = InovanceIMC30GEError.ErrCheck(MethodBase.GetCurrentMethod().Name,
            //                ImcApi.(this.cardHandle, (short)this.Index, ref val), out string errMsg);

            //            rtn = true;
            //            break;
            //        case EIOType.ECAT:
            //            ret = InovanceIMC30GEError.ErrCheck(MethodBase.GetCurrentMethod().Name,
            //               ImcApi.IMC_GetEcatDiBit(this.cardHandle, (short)this.Index, ref val), out errMsg);
            //            rtn = true;
            //            break;
            //        default:
            //            break;
            //    }
            //}
            //catch (Exception)
            //{
            //    value = false;
            //    rtn = false;
            //}

            //value = val == 1;
            //return rtn;
            #endregion
        }
    }

    /// <summary>
    /// Inovance Output IO
    /// </summary>
    public class InovanceDigitalOutput : DigitalOutputBase
    {
        public InovanceDigitalOutput(MotionCardBase motionCard)
        {
            this.Parent = motionCard;
           // cardHandle = ((InovanceCardParam)(((InovanceCard)motionCard).DeviceParam)).CardHandle;
        }

        public ulong cardHandle = 0;

        public override bool GetOutput(out bool value)
        {
            return InovanceHelper.GetIOValue<bool>(
                () =>
                {
                    short val = 0;
                    uint result = ImcApi.IMC_GetLocalDoBit(this.cardHandle, (short)this.Index, ref val);
                    this.Value = val == 1;
                    return (result, val == 1);
                },
                () =>
                {
                    short val = 0;
                    uint result = ImcApi.IMC_GetEcatDoBit(this.cardHandle, (short)this.Index, ref val);
                    this.Value = val == 1;
                    return (result, val == 1);
                }, this.IOType, MethodBase.GetCurrentMethod().Name, out value);
        }

     
        public override bool SetOutput(bool value)
        {  
            short val = (short)(value ? 1 : 0);
            #region 常用写法
            //bool rtn = false;
            //try
            //{
            //    switch (IOType)
            //    {
            //        case EIOType.Local:
            //            uint ret = InovanceIMC30GEError.ErrCheck(MethodBase.GetCurrentMethod().Name,
            //                ImcApi.IMC_SetLocalDoBit(this.cardHandle, (short)this.Index, val), out string errMsg);
            //            rtn = true;
            //            break;
            //        case EIOType.ECAT:
            //            ret = InovanceIMC30GEError.ErrCheck(MethodBase.GetCurrentMethod().Name,
            //               ImcApi.IMC_SetEcatDoBit(this.cardHandle, (short)this.Index,  val), out errMsg);
            //            rtn = true;
            //            break;
            //        default:
            //            break;
            //    }
            //}
            //catch (Exception)
            //{
            //    value = false;
            //    rtn = false;
            //}

            //value = val == 1;
            #endregion

            return InovanceHelper.SetIOValue<bool>(
               () => { return ImcApi.IMC_SetLocalDoBit(this.cardHandle, (short)this.Index, val); },
               () => { return ImcApi.IMC_SetEcatDoBit(this.cardHandle, (short)this.Index, val); }
               , this.IOType, MethodBase.GetCurrentMethod().Name,  value);
        }
    }

    public class InovanceAnalogInput : AnalogInputBase
    {
        public InovanceAnalogInput(MotionCardBase motionCard)
        {
            this.Parent = motionCard;
            cardHandle = ((InovanceCardParam)(((InovanceCard)motionCard).DeviceParam)).CardHandle;
        }

        public ulong cardHandle = 0;

        public override bool GetCardInput(out double value)
        {
            bool rtn = false;
            short val = 0;
            value = 0;
            try
            {
                //int dateTime = DateTime.Now.Millisecond;
                uint ret = InovanceIMC30GEError.ErrCheck(MethodBase.GetCurrentMethod().Name,ImcApi.IMC_GetEcatAdVal(this.cardHandle, (short)this.Index,ref val), out string errMsg);
                value = val;
                // Debug.WriteLine($"读取模拟量输入通道{index}，耗时：{dateTime}ms");

                rtn = ret == 0;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
            return rtn;
        }
    }
    public class InovanceAnalogOutput : AnalogOutputBase
    {
        public InovanceAnalogOutput(MotionCardBase motionCard)
        {
            this.Parent = motionCard;
            cardHandle = ((InovanceCardParam)(((InovanceCard)motionCard).DeviceParam)).CardHandle;
        }

        public ulong cardHandle = 0;
        public override bool GetCardOutput(out double value)
        {
            bool rtn = false;
            short val = 0;
            value = 0;
            try
            {
                //int dateTime = DateTime.Now.Millisecond;
                uint ret = InovanceIMC30GEError.ErrCheck(MethodBase.GetCurrentMethod().Name,
                                ImcApi.IMC_GetEcatDaVal(this.cardHandle, (short)this.Index, ref val), out string errMsg);
                value = val;
                // Debug.WriteLine($"读取模拟量输入通道{index}，耗时：{dateTime}ms");

                rtn = ret == 0;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }
            return rtn;
        }

        public override bool SetCardOutput(double value)
        {
            bool rtn = false;
            short val = 0;
            try
            {
                //int dateTime = DateTime.Now.Millisecond;
                uint ret = InovanceIMC30GEError.ErrCheck(MethodBase.GetCurrentMethod().Name,
                                ImcApi.IMC_SetEcatDaVal(this.cardHandle, (short)this.Index, (Int16)value), out string errMsg);
                value = val;
                // Debug.WriteLine($"读取模拟量输入通道{index}，耗时：{dateTime}ms");

                rtn = ret == 0;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
            }

            return rtn;
        }
    }
}