using Mars.SP.Common;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Mars.SP.HardWare.SerialPortDevice
{
    public class SerialPortDevice : CommonCommunicationDeviceBase
    {
        public SerialPortDevice()
        {
            this.Name = "SerialPortDevice";
            this.DisplayName = "串口设备";
            this.serialPortParam = new SerialPortParam(this);
        }

        public SerialPortDevice(DevicesManager devicesManager) : this()
        {
            this.serialPortParam = new SerialPortParam(this);
            //this._parmConfigControl = new CommonCommunicationConfigControl(this);
            //this._demoControl = new CommonCommunicationDemoControl(this);
        }

        private SerialPort _serialPort;
        public override Type TypeofDevice => this.GetType();

        public override EDeviceType DeviceType => EDeviceType.SerialPortDevice;

        public SerialPortParam serialPortParam;
        public override IDeviceParam DeviceParam { get => serialPortParam; set => serialPortParam = (SerialPortParam)value; }
        public override EDeviceState DeviceState { get; set; }

        private ConfigUIBase _parmConfigControl;
        public override ConfigUIBase ParmConfigControl => this._parmConfigControl;

        private DemoUIBase _demoControl;
        public override event Func<object, EventArgs, string> ReceiveMsgEvent;
        public override DemoUIBase DemoControl => this._demoControl;

        public override System.Drawing.Bitmap Icon => throw new NotImplementedException();

        //public override System.Drawing.Bitmap Icon => SeiralPortDevice.Properties.Resources.COM;

        private static object obj = new object();
        public override bool Close()
        {
            try
            {
                if (this._serialPort != null)
                {
                    this._serialPort.Close();
                    this._serialPort.Dispose();
                }
                DeviceState = EDeviceState.Closed;
                return true;
            }
            catch (Exception)
            {

                throw;
            }

        }

        public override bool Initialize()
        {
            bool rtn = true;
            try
            {
                if (this.serialPortParam.Port != "")
                {
                    if (this._serialPort != null && this._serialPort.IsOpen)
                    {
                        DeviceState = EDeviceState.Initialized;
                        return rtn;
                    }

                    this._serialPort = new SerialPort(this.serialPortParam.Port, this.serialPortParam.BaudRate,
                                                     this.serialPortParam.Parity, this.serialPortParam.DataBits, this.serialPortParam.StopBits);
                    this._serialPort.Open();
                    this._serialPort.ReadTimeout = 1000;
                    this._serialPort.WriteTimeout = 1000;
                    this._serialPort.DataReceived += SerialPort_DataReceived;
                    DeviceState = EDeviceState.Initialized;
                }
            }
            catch (Exception ex)
            {
                rtn = false;
            }
            return rtn;
        }

        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            this.ReceiveMsgEvent?.Invoke(sender, e);
        }


        public override bool ReceiveMsg(EMsgMode msgMode, out string msg, int overTime = 200)
        {
            bool rtn = true;
            if (this._serialPort.IsOpen)
            {
                Thread.Sleep(overTime);
                byte[] buffer = new byte[_serialPort.BytesToRead];
                _serialPort.Read(buffer, 0, buffer.Length);
                if (msgMode == EMsgMode.Hex)
                    msg = ComHelper.bytetohex(buffer, buffer.Length).Trim();
                else
                    msg = Encoding.Default.GetString(buffer);
            }
            else
            {
                rtn = false;
                msg = string.Empty;
            }

            return rtn;
        }


        public override bool SendMsg(string msg, EMsgMode msgMode)
        {
            bool rtn = true;
            byte[] sendData = null;
            if (!this._serialPort.IsOpen) return false;
            try
            {
                if (msgMode == EMsgMode.Hex)
                {
                    if (!ComHelper.IsHexadecimal(msg))
                    {
                        //MessageBox.Show("输入非16进制数据");
                        rtn = false;
                        return rtn;
                    }

                    sendData = ComHelper.ConvertHexStringToBytes(msg);
                }
                else
                {
                    ComHelper.asciitohex(msg, out msg);
                    sendData = ComHelper.ConvertHexStringToBytes(msg);

                }

                lock (obj)
                {
                    this._serialPort.Write(sendData, 0, sendData.Length);
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString());
                throw ex;
                rtn = false;
            }

            return rtn;
        }

        public override bool SendMsg(byte[] bytes)
        {
            bool rtn = true;
            if (!this._serialPort.IsOpen) return false;
            try
            {
                lock (obj)
                {
                    this._serialPort.Write(bytes, 0, bytes.Length);
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString());
                throw ex;
                rtn = false;
            }

            return rtn;
        }

        public override bool ReceiveMsg(out byte[] bytes, int overTime = 200)
        {
            bytes = new byte[] { };
            bool rtn = true;
            if (this._serialPort.IsOpen)
            {
                Thread.Sleep(overTime);
                bytes = new byte[_serialPort.BytesToRead];
                _serialPort.Read(bytes, 0, bytes.Length);
            }
            else
            {
                rtn = false;
            }

            return rtn;
        }

        public override bool SetDefultParam(IDeviceParam defultParm)
        {
            bool rtn = true;
            return rtn;
        }

        public override bool SetParam(IDeviceParam parm)
        {
            bool rtn = true;
            return rtn;
        }

        public override bool SetParam(string parm)
        {
            bool rtn = true;
            return rtn;
        }


        public override void AddInfo(string info)
        {
            AddInfo(info, LogType.Communication);
        }

        public override string AddWarning(string warning)
        {
            return AddWarning(warning, LogType.Communication);
        }

        public override string AddError(string error, LogType logType = LogType.Error)
        {
            return AddError(error, LogType.Communication, logType);
        }

    }
}
