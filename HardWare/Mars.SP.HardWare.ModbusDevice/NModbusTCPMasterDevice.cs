using NModbus;
using NModbus.IO;
using NModbus.Serial;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Xml.Serialization;

namespace Mars.SP.HardWare.ModbusDevice
{
    [XmlInclude(typeof(CommonCommunicationDeviceBase))]
    public class NModbusTCPMasterDevice : NModbusMasterDeviceBase
    {
        public NModbusTCPMasterDevice() 
        {
            DeviceParam = new TCPPortParam(this);
            this.Name = "ModbusTcpMaster";
            this.DisplayName = "ModbusTCP主站设备";
        }

        public NModbusTCPMasterDevice(DevicesManager devicesManager):this()
        { 
        }

        public TCPPortParam tcpPortParam;
        [XmlIgnore]
        public override IDeviceParam DeviceParam { get => this.tcpPortParam; set => this.tcpPortParam = (TCPPortParam)value; }
        [XmlIgnore]
        public override Bitmap Icon { get; }
        private TcpClient _tcpClient;

        public override event Func<object, EventArgs, string> ReceiveMsgEvent;
        [XmlIgnore]
        public bool IsConnected { get; private set; }
        public override bool Initialize()
        {
            bool rtn = false;
            try
            {
                if (this.tcpPortParam.Port != "")
                {
                    if (!IPAddress.TryParse(this.tcpPortParam.IP, out IPAddress ip))
                        throw new ArgumentException("IP格式错误");
                    if (!int.TryParse(this.tcpPortParam.Port, out int port))
                        throw new ArgumentException("端口号格式错误");
                    this._tcpClient = new TcpClient();
                    this._tcpClient.Connect(ip, port);
                    Thread.Sleep(500);
                    this._tcpClient.Client.SetSocketOption(SocketOptionLevel.Socket,SocketOptionName.KeepAlive,true);
                    this._modbusMaster = modbusFactory.CreateMaster(_tcpClient);
                    IsConnected = true;
                    this.StartHeartbeat();
                    _modbusMaster.Transport.ReadTimeout = 1000;
                    _modbusMaster.Transport.WriteTimeout = 1000;
                    _modbusMaster.Transport.Retries = 1;

                    rtn = true;
                }
                else
                {
                    rtn = false;
                }
            }
            catch (SocketException ex)
            {
                this.ErrInfo = ex.Message;
                //this.Close();
                rtn = false;
            }
            catch (Exception ex)
            {
                this.ErrInfo = ex.Message;
                //throw ex;
                rtn = false;
            }
            finally 
            {
                this.DeviceState = rtn ? DeviceState = EDeviceState.Initialized : EDeviceState.Error;
            }

            return rtn;
        }


        public override bool Close()
        {
            bool rtn = false;
            try
            {
                _cts?.Cancel();
                _task?.Wait(4000);

                _tcpClient?.Close();
                _tcpClient?.Dispose();
                _tcpClient = null;
                rtn = base.Close();

            }
            catch (Exception)
            {
            }

            return rtn;
        }

        private CancellationTokenSource _cts;
        private Task _task;
        private void StartHeartbeat()
        {
            _cts = new CancellationTokenSource();
            _task = Task.Run(async () =>
            {
                int failCount = 0;
                while (!_cts.IsCancellationRequested)
                {
                    await Task.Delay(3000); // 心跳间隔 3s
                    if (!IsConnected)
                    {
                        Initialize();
                        continue;
                    }
                    try
                    {
                        // 读一个稳定的寄存器作为心跳（如 HR@0 读 1 个）
                        this._modbusMaster.ReadHoldingRegisters(1, 0, 1);
                        failCount = 0;
                    }
                    catch (Exception ex)
                    {
                        if (_cts.IsCancellationRequested)
                        {
                            return;
                        }

                        failCount++;
                        // 连续 3 次失败判定断线
                        if (failCount >= 3)
                        {
                            IsConnected = false;
                            Console.WriteLine($"心跳失败，触发重连: {ex.Message}");
                        }
                    }
                }
            }, _cts.Token);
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
