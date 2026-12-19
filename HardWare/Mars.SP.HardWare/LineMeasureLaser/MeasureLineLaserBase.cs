/************************************************************************
 * 项目名称 :  Mars.SP.HardWare
 * 项目描述 :     
 * 类 名 称 :  MeasureLineLaserBase
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/7/21 19:40:32
 * 更新时间 :  2025/7/21 19:40:32
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.Common;
using Mars.SP.Vision.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.HardWare
{
    public abstract class LineMeasureLaserBase : DeviceBase, ILineMeasureLaser
    {
        public LineMeasureLaserBase()
        {
            this.LaserParam = new LineMeasureLaserParam(this);
        }

        public LineMeasureLaserParam LaserParam { get; set; }

        public override IDeviceParam DeviceParam
        {
            get { return LaserParam; }
            set { LaserParam = (LineMeasureLaserParam)value; }
        }
        public override EDeviceType DeviceType { get; } = EDeviceType.LineLaser;

        public virtual event Action<object, float[], PointCloudHead> LineLaserDataCallBackEvent;

        public abstract bool ClearData(int chanel);
        public abstract bool GetMultiData(int scanNum, List<double[]> values);
        public abstract bool GetSingleData(out double[] value);
        public abstract bool SetMeasureMode(ELineLaserSnapType snapType);
        public abstract bool SetTrggerSource(ELineLaserTriggerSource triggerSource);
        public abstract bool StartMeasure();
        public abstract bool StopMeasure();
        public abstract bool SetProgramNo(int programNo);
        public abstract bool GetProgramNo(ref int programNo);

        public override void AddInfo(string info)
        {
            AddInfo(info, LogType.LineLaser);
        }

        public override string AddWarning(string warning)
        {
            return AddWarning(warning, LogType.LineLaser);
        }

        public override string AddError(string error, LogType logType = LogType.Error)
        {
            return AddError(error, LogType.LineLaser, logType);
        }

    }
}