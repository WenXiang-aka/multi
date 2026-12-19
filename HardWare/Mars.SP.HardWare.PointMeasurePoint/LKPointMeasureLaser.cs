/************************************************************************
 * 项目名称 :  Mars.SP.HardWare.PointMeasureLaser
 * 项目描述 :     
 * 类 名 称 :  LKPointMeasureLaser
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/7/22 8:45:09
 * 更新时间 :  2025/7/22 8:45:09
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Channels;
using System.Text;
using System.Threading.Tasks;
using static Mars.SP.HardWare.PointMeasureLaser.LKIF2;

namespace Mars.SP.HardWare.PointMeasureLaser
{
    public class LKPointMeasureLaser : PointMeasureLaserBase
    {
        [DllImport("wsock32.dll", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]
        extern public static int inet_addr([MarshalAs(UnmanagedType.VBByRefStr)] ref string cp);
        public override List<List<IDeviceComponent>> DeviceComponents { get; set; }

        public override Bitmap Icon { get; }

        public override ConfigUIBase ParmConfigControl { get; }

        public override DemoUIBase DemoControl { get; }

        private string _ip => this.LaserParam.Ip;
        public override bool Close()
        {
           return LKIF2.RC.RC_OK == LKIF2.LKIF2_CloseDevice();
        }

    

        public override bool Initialize()
        {
            LKIF2.LKIF_OPENPARAM_ETHERNET openParam = new LKIF2.LKIF_OPENPARAM_ETHERNET();
            string ipAddres = _ip;
            openParam.IPAddress.S_addr = inet_addr(ref ipAddres);
            return LKIF2.RC.RC_OK == LKIF2.LKIF2_OpenDeviceETHER(ref openParam);
        }

      

        public override bool SetMeasureMode(ELaserSnapType snapType)
        {
            LKIF_CALCMODE CalcMode = LKIF_CALCMODE.LKIF_CALCMODE_NORMAL;
            if (snapType == ELaserSnapType.Continuous)//普通
            {
                CalcMode = LKIF_CALCMODE.LKIF_CALCMODE_NORMAL;
            }
            else if (snapType == ELaserSnapType.Single)//平均值
            {
                CalcMode = LKIF_CALCMODE.LKIF_CALCMODE_AVERAGEHOLD;
            }

            return LKIF2.RC.RC_OK == LKIF2.LKIF2_SetCalcMode(0, CalcMode);
        }


        public override bool GetMultiData(List<int> chanels, out List<double> values)
        {
            throw new NotImplementedException();
        }

        public override bool GetSingleData(int chanel, out double value)
        {
            LKIF2.LKIF_FLOATVALUE_OUT calcData = new LKIF2.LKIF_FLOATVALUE_OUT();
            LKIF2.RC result = LKIF2.LKIF2_GetCalcDataSingle(0, ref calcData);
            value = calcData.value;
            return result == RC.RC_OK;
        }

        public override bool SetParam(IDeviceParam parm)
        {
            throw new NotImplementedException();
        }

        public override bool SetDefultParam(IDeviceParam defultParm)
        {
            throw new NotImplementedException();
        }

        public override bool SetParam(string parm)
        {
            throw new NotImplementedException();
        }

        public override bool SetTrggerSource(int chanel, ETriggerSource triggerSource)
        {
            LKIF_TRIGGERMODE mode = LKIF_TRIGGERMODE.LKIF_TRIGGERMODE_EXT1;
            var rtn = LKIF2.RC.RC_OK;
            if (triggerSource == ETriggerSource.Line1)
            {
                mode = LKIF_TRIGGERMODE.LKIF_TRIGGERMODE_EXT1;
                rtn = LKIF2_SetTriggerMode(chanel, mode);
            }
            else if (triggerSource == ETriggerSource.Line2)
            {
                mode = LKIF_TRIGGERMODE.LKIF_TRIGGERMODE_EXT2;
                rtn = LKIF2_SetTriggerMode(chanel, mode);
            }
            else 
            {
                rtn = RC.RC_ERR_SEND;
            }
            return rtn == LKIF2.RC.RC_OK;
        }

        public override bool StartMeaser()
        {
            return LKIF2.RC.RC_OK == LKIF2.LKIF2_StartMeasure();
        }

        public override bool StopMeaser()
        {
            return LKIF2.RC.RC_OK == LKIF2.LKIF2_StopMeasure();
        }

        public override bool ClearData(int chanel)
        {
            return LKIF2.RC.RC_OK == LKIF2.LKIF2_SetResetSingle(chanel);
        }

    }
}