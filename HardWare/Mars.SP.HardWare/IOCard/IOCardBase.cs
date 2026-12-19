/************************************************************************
 * 项目名称 :  Mars.SP.HardWare
 * 项目描述 :     
 * 类 名 称 :  IOCardBase
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/6/16 9:55:34
 * 更新时间 :  2025/6/16 9:55:34
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.HardWare
{
    public abstract class IOCardBase : DeviceBase, IIOCard
    {
        public IOCardBase()
        {
            this.Parent = DevicesManager.Instance;
            this._deviceParam = new IOCardParam(this);
        }

        private IDeviceParam _deviceParam;
        public override IDeviceParam DeviceParam { get => _deviceParam; set => _deviceParam = value; }
        public override EDeviceType DeviceType => EDeviceType.IOCard;

        public abstract bool GetInput(int startIndex, int lenght, out double[] values);
        public abstract bool GetInput(int startIndex, int lenght, out bool[] values);
        public abstract bool GetOutput(int startIndex, int lenght, out double[] values);
        public abstract bool GetOutput(int startIndex, int lenght, out bool[] values);
        public abstract bool SetOutput(int startIndex, int lenght, double[] values);
        public abstract bool SetOutput(int startIndex, int lenght, bool[] values);
    }
}
