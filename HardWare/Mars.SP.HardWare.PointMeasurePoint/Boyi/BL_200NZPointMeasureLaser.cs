using Mars.SP.HardwareView;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.HardWare.PointMeasureLaser
{
    internal class BL_200NZPointMeasureLaser : PointMeasureLaserBase
    {
        public BL_200NZPointMeasureLaser()
        {
            this.Name = "BL_200NZPointMeasureLaser";
            this.DisplayName = "博亿测距仪BL_200NZ";
            this.LaserParam = new PointMeasureLaserParam(this);
            this.DeviceParam = this.LaserParam;
        }

       
        public BL_200NZPointMeasureLaser(DevicesManager devicesManager) : this()
        {
         
        }

   

        private ConfigUIBase _configUI = null;
        public override ConfigUIBase ParmConfigControl
        {
            get
            {
                if (this._configUI == null)
                    this._configUI = new DeviceWithCommunicationCommonConfigView(this);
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


        public override bool Create()
        {
            if (this.EDeviceCommunicationModuleType == EDeviceCommunicationModuleType.Com)
            {
                this.CommonCommunicationDevice = new SerialPortDevice.SerialPortDevice();
            }
            else
            {
                this.CommonCommunicationDevice = new TCPPortDevice.TCPPortDevice();
            }

            return true;
        }

        public override Bitmap Icon { get; }

        public override bool ClearData(int chanel)
        {
            return true;
        }

        public override bool GetMultiData(List<int> chanels, out List<double> values)
        {
            bool rtn = true;
            values = new List<double>();
            foreach (int chanel in chanels)
            {
                rtn &= GetSingleData(chanel, out double value);
                if (rtn) values.Add(value);
            }

            return rtn ;
        }

        public override bool GetProgramNo(ref int programNo)
        {
            throw new NotImplementedException();
        }

        public override bool GetSingleData(int chanel, out double value)
        {
            bool rtn = false;
            value = DeviceParamBase.ErrResult;
            if (chanel == 1)
            {
                byte[] chanel1bytes = { 0x01, 0x04, 0x00, 0x00, 0x00, 0x02, 0x71, 0xCB };
                this.CommonCommunicationDevice.SendMsg(chanel1bytes);
            }
            else if (chanel == 2)
            {
                byte[] chanel2bytes = { 0x02, 0x04, 0x00, 0x00, 0x00, 0x02, 0x71, 0xF8 };
                this.CommonCommunicationDevice.SendMsg(chanel2bytes);
            }
            else if (chanel == 3)
            {
                byte[] chanel3bytes = { 0x03, 0x04, 0x00, 0x00, 0x00, 0x02, 0x70, 0x29 };
                this.CommonCommunicationDevice.SendMsg(chanel3bytes);
            }

            if (this.CommonCommunicationDevice.ReceiveMsg(out byte[] msg))
            {
                if (msg.Length >= 7)
                {
                    double dbValue = (msg[3] * 256 + msg[4]) * 65536 + msg[5] * 256 + msg[6];
                    value = dbValue / 1000;
                    rtn = true;
                }
            }

            return rtn;
        }

        public override bool Initialize()
        {
            bool rtn = false;
            rtn = this.CommonCommunicationDevice.Initialize();
            if (rtn) { this.DeviceState = EDeviceState.Initialized; }
            return rtn;
        }
        public override bool Close()
        {
            bool rtn = false;
            base.Close();
            if (this.CommonCommunicationDevice != null)
            {
                rtn = this.CommonCommunicationDevice.Close();
            }
            return rtn;
        }

        public override bool SetMeasureMode(int chanel, ELaserSnapType snapType)
        {
            return true;
        }

        public override bool SetProgramNo(int programNo)
        {
            throw new NotImplementedException();
        }

        public override bool SetTrggerSource(int chanel, ETriggerSource triggerSource)
        {
            throw new NotImplementedException();
        }

        public override bool StartMeasure()
        {
            throw new NotImplementedException();
        }

        public override bool StopMeasure()
        {
            throw new NotImplementedException();
        }
    }
}
