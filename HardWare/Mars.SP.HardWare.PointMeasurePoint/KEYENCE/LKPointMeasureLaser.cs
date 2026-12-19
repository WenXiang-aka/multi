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
using Mars.SP.HardwareView;
using Mars.SP.HardwareView.MotionCard;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Channels;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;
using static Mars.SP.HardWare.PointMeasureLaser.LKIF2;

namespace Mars.SP.HardWare.PointMeasureLaser
{
    public class LKPointMeasureLaser : PointMeasureLaserBase
    {
        [DllImport("wsock32.dll", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]
        extern public static int inet_addr([MarshalAs(UnmanagedType.VBByRefStr)] ref string cp);
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool SetDllDirectory(string lpPathName);

        static LKPointMeasureLaser()
        {
            //设置dll的相对路径（不知道为什么，直接使用ConfigApiDllName = "HardWare\\PointMeasureLaser\\KEYENCE\\LKIF2.dll"有问题）
            string baseDir = AppDomain.CurrentDomain.BaseDirectory + "HardWare\\PointMeasureLaser\\KEYENCE\\"; // exe 所在目录
            SetDllDirectory(baseDir);
        }
        public LKPointMeasureLaser() 
        {
            this.Name= "LKPointMeasureLaser";
            this.DisplayName = "KEYENCE点测量激光测距仪";
            DeviceParam = new PointMeasureLaserParam(this);
            //this.ParmConfigControl = new PointMeasureLaserConfigView(this);
            //this.DemoControl = new PointMeasureLaserDemoView(this);
        }
        public LKPointMeasureLaser(DevicesManager motionCardManager) : this()
        {
        }
        public PointMeasureLaserParam PointMeasureParam { get;set; } 
        public override IDeviceParam DeviceParam
        {
            get => this.LaserParam;
            set => this.LaserParam = (PointMeasureLaserParam)value;
        }

        private ConfigUIBase _configUI = null;
        public override ConfigUIBase ParmConfigControl
        {
            get
            {
                if (this._configUI == null)
                    this._configUI = new PointMeasureLaserConfigView(this);
                return this._configUI;
            }
        }

        private DemoUIBase _demoUIBase;
        public override DemoUIBase DemoControl
        {
            get
            {
                if (this._demoUIBase == null)
                    this._demoUIBase = new PointMeasureLaserDemoView(this);
                return this._demoUIBase;
            }
        }


        public override Bitmap Icon { get; }

        private string _ip => this.LaserParam.Ip;
        public override bool Close()
        {
           return LKIF2.RC.RC_OK == LKIF2.LKIF2_CloseDevice();
        }

        public override bool Initialize()
        {
            try
            {
                bool rtn = false;
                LKIF2.LKIF_OPENPARAM_ETHERNET openParam = new LKIF2.LKIF_OPENPARAM_ETHERNET();
                string ipAddres = _ip;
                openParam.IPAddress.S_addr = inet_addr(ref ipAddres);
                rtn = (LKIF2.RC.RC_OK == LKIF2.LKIF2_OpenDeviceETHER(ref openParam));
                if (rtn) this.DeviceState = EDeviceState.Initialized;
                return rtn;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public override bool SetMeasureMode(int chanel, ELaserSnapType snapType)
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

            return LKIF2.RC.RC_OK == LKIF2.LKIF2_SetCalcMode(chanel, CalcMode);
        }


        public override bool GetMultiData(List<int> chanels, out List<double> values)
        {
            throw new NotImplementedException();
        }

        public override bool GetSingleData(int chanel, out double value)
        {
            LKIF2.LKIF_FLOATVALUE_OUT calcData = new LKIF2.LKIF_FLOATVALUE_OUT();
            LKIF2.RC result = LKIF2.LKIF2_GetCalcDataSingle(chanel, ref calcData);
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

        public override bool StartMeasure()
        {
            return LKIF2.RC.RC_OK == LKIF2.LKIF2_StartMeasure();
        }

        public override bool StopMeasure()
        {
            return LKIF2.RC.RC_OK == LKIF2.LKIF2_StopMeasure();
        }

        public override bool ClearData(int chanel)
        {
            return LKIF2.RC.RC_OK == LKIF2.LKIF2_SetResetSingle(chanel);
        }

        public override bool SetProgramNo(int programNo)
        {
            return LKIF2.RC.RC_OK == LKIF2.LKIF2_SetProgramNo(programNo);
        }

        public override bool GetProgramNo(ref int programNo)
        {
            return LKIF2.RC.RC_OK == LKIF2.LKIF2_GetProgramNo(ref programNo);
        }
    }
}