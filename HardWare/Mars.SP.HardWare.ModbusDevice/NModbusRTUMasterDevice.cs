using NModbus;
using NModbus.IO;
using NModbus.Serial;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mars.SP.HardWare.ModbusDevice
{
    [XmlInclude(typeof(CommonCommunicationDeviceBase))]
    public class NModbusRTUMasterDevice : NModbusMasterDeviceBase
    {
        public NModbusRTUMasterDevice()
        {
            DeviceParam = new SerialPortParam(this);
            this.Name = "ModbusRTUMaster";
            this.DisplayName = "ModbusRTU主站设备";
        }

        public NModbusRTUMasterDevice(DevicesManager devicesManager) : this()
        {
        }

        private SerialPort _serialPort;
        public SerialPortParam serialPortParam;

        public override event Func<object, EventArgs, string> ReceiveMsgEvent;
        [XmlIgnore]
        public override IDeviceParam DeviceParam { get => serialPortParam; set => serialPortParam = (SerialPortParam)value; }
        [XmlIgnore]
        public override Bitmap Icon => throw new NotImplementedException();

        public override bool Initialize()
        {
            bool rtn = true;
            try
            {
                if (this.serialPortParam.Port != "")
                {
                    this._serialPort = new SerialPort(this.serialPortParam.Port, this.serialPortParam.BaudRate,
                                                     this.serialPortParam.Parity, this.serialPortParam.DataBits, this.serialPortParam.StopBits);
                    _serialPort.Open();
                    IModbusRtuTransport transport = modbusFactory.CreateRtuTransport(_serialPort);
                    ModbusSerialTransport modbusSerialTransport = transport as ModbusSerialTransport;
                    _modbusMaster = modbusFactory.CreateMaster(transport);
                    _modbusMaster.Transport.ReadTimeout = 1000;
                    _modbusMaster.Transport.WriteTimeout = 1000;
                    _modbusMaster.Transport.Retries = 1;
                    DeviceState = EDeviceState.Initialized;
                    rtn = true;
                }
                else
                {
                    rtn = false;
                    DeviceState = EDeviceState.Error;
                }
            }
            catch (Exception ex)
            {
                this.ErrInfo = ex.Message;
                //throw ex;
                rtn = false;
            }

            return rtn;
        }

        public override bool Close()
        {
            try
            {
                bool rtn = false;

                _serialPort?.Close();
                rtn = base.Close();
                return rtn;
            }
            catch (Exception)
            {

                throw;
            }
        }

        public override bool ReceiveMsg(EMsgMode msgMode, out string msg, int overTime = 200)
        {
            throw new NotImplementedException();
        }

        public override bool SendMsg(string msg, EMsgMode msgMode)
        {
            throw new NotImplementedException();
        }

        public override bool SendMsg(byte[] bytes)
        {
            throw new NotImplementedException();
        }

        public override bool ReceiveMsg(out byte[] bytes, int overTime = 200)
        {
            throw new NotImplementedException();
        }


    }
}
