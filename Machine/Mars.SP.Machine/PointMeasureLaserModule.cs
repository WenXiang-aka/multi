/************************************************************************
 * 项目名称 :  Mars.SP.Machine
 * 项目描述 :     
 * 类 名 称 :  PointMeasureLaserModule
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/7/22 10:55:37
 * 更新时间 :  2025/7/22 10:55:37
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.HardWare;
using Mars.SP.MControl.WPFControlLibrary;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.Machine
{
    public class PointMeasureLaserModule : HardwareModuleBase
    {
        public AxesMoveModule MoveModule { get; set; }

        private PointMeasureLaserBase _laser;

        public string LaserName { get; set; }

        public ParamDataItenNum Chanel { get; set; } = new ParamDataItenNum() { Label = "通道", DecimalPlaces = 0, Value = 0 };

        public override bool Create()
        {
            bool rtn = false;
            base.Create();
            
            return rtn;
        }

        public override bool IniHardware()
        {
            bool rtn = false;
            HardwareStationBase hardwareStation = this.Parent as HardwareStationBase;
            if (hardwareStation != null)
            {
                List<DeviceBase> devices = hardwareStation.HardWaresAndParams.Devices.ToList();
                IDevice device = devices.FirstOrDefault(d => d.Name ==  this.LaserName );
                _laser = device as PointMeasureLaserBase;
                if (_laser == null)
                    throw new ArgumentNullException(nameof(_laser), "PointMeasureLaserBase cannot be null.");
            }

            this.MoveModule.IniHardware();

            return rtn;
        }

        public override bool Initialize()
        {
            this.MoveModule.Initialize();
            this.HardWaresAndParams.Params.Clear();
            this.HardWaresAndParams.Params.Add(Chanel);
            this.HardWaresAndParams.Params.AddRange(this.MoveModule.HardWaresAndParams.Params);

            this.HardWaresAndParams.Devices.Clear();
            this.HardWaresAndParams.Devices.Add(_laser);
            this.HardWaresAndParams.Devices.AddRange(this.MoveModule.HardWaresAndParams.Devices);

            this.HardWaresAndParams.DeviceComponents.Clear();
            this.HardWaresAndParams.DeviceComponents.AddRange(this.MoveModule.HardWaresAndParams.DeviceComponents);

            this.HardWaresAndParams.AxisPosCollections.Clear();
            this.HardWaresAndParams.AxisPosCollections.AddRange(this.MoveModule.HardWaresAndParams.AxisPosCollections);

            return true;
        }


        public bool GetLaserMeaserData(out double value)
        {
            MoveModule.MoveTo();
            if (_laser == null)
                throw new InvalidOperationException("Laser is not initialized.");
            return _laser.GetSingleData((int)this.Chanel.Value, out value);
        }
    }
}