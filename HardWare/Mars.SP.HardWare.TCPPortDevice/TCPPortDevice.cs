using Mars.SP.Common;
using Mars.SP.HardwareView;
using Mars.SP.HardwareView.Camera;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Mars.SP.HardWare.TCPPortDevice
{
    public class TCPPortDevice : CommonCommunicationDeviceBase
    {
        public TCPPortDevice()
        {
            this.Name = "TCPPortDevice";
            DisplayName = "TCP通信设备";
            this.tcpPortParam = new TCPPortParam(this);
        }
        public TCPPortDevice(DevicesManager devicesManager) : this()
        {
            //this.tcpPortParam = new TCPPortParam(this);
            //this._configUIBase = new CommonCommunicationConfigControl(this);
            //this._demoUIBase = new CommonCommunicationDemoControl(this);
        }

        public delegate void StatusChangedEventHandler();
        public event StatusChangedEventHandler ClientMsgEvent;

        private Socket _socketPort;

        public Dictionary<string, Socket> D_Socket = new Dictionary<string, Socket>();
        private int port = 8000;
        IPAddress ip = IPAddress.Parse("127.0.0.1");
        IPEndPoint ipe;
        private string strRec;
        private string ip_port;
        private string ip_portclient;
        Socket clientSocket;


        public override Type TypeofDevice => this.GetType();

        public TCPPortParam tcpPortParam;
        public override EDeviceType DeviceType => EDeviceType.TCPPortDevice;
        public override IDeviceParam DeviceParam { get => this.tcpPortParam; set => this.tcpPortParam = (TCPPortParam)value; }
        public override EDeviceState DeviceState { get; set; }



        private ConfigUIBase _configUI = null;
        private DemoUIBase _demoUIBase;

        public override ConfigUIBase ParmConfigControl
        {
            get
            {
                if (this._configUI == null)
                    this._configUI = new HardwareCommonConfigView(this);
                return this._configUI;
            }
        }


        public override event Func<object, EventArgs, string> ReceiveMsgEvent;

        private DemoUIBase _demoControl;
        public override DemoUIBase DemoControl
        {
            get
            {
                if (this._demoControl == null)
                    this._demoControl = new TCPPortDemoView(this);
                return this._demoControl;
            }
        }

        public override System.Drawing.Bitmap Icon { get; }

        public override bool Close()
        {
            try
            {
                if (this._socketPort != null)
                {
                    this._socketPort.Close();
                    this._socketPort.Dispose();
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
                if (this.tcpPortParam.IP != null && this.tcpPortParam.Port != null)
                {
                    ip = IPAddress.Parse(this.tcpPortParam.IP);
                    port = Convert.ToInt32(this.tcpPortParam.Port);

                    ProtocolType protocolType = this.tcpPortParam.ProtocolType == EProtocolType.Tcp ? ProtocolType.Tcp : ProtocolType.Udp;
                    this._socketPort = new Socket(AddressFamily.InterNetwork, SocketType.Stream, protocolType);
                    this._socketPort.ReceiveTimeout = 1000;
                    this._socketPort.SendTimeout = 1000;
                    ipe = new IPEndPoint(ip, port);
                    if (tcpPortParam.IsClient)
                    {
                        this._socketPort.Connect(ipe);
                        //Thread thReceive = new Thread(TCReceive);
                        //this.ClientMsgEvent += TCPPortDevice_ClientMsgEvent;
                        //thReceive.IsBackground = true;
                        //thReceive.Start();
                    }
                    else
                    {
                        this._socketPort.Bind(ipe);
                        this._socketPort.Listen(10);
                        clientSocket = _socketPort.Accept();
                        //this.ClientMsgEvent += TCPPortDevice_ClientMsgEvent;
                        Thread clientThread = new Thread(ListenClientConnect);
                        clientThread.IsBackground = true;
                        clientThread.Start();
                    }
                }
                DeviceState = EDeviceState.Initialized;
            }

            catch (Exception ex)
            {
                rtn = false;
            }
            return rtn;
        }

        private void TCPPortDevice_ClientMsgEvent()
        {
            if (ReceiveMsgEvent != null)
                ReceiveMsgEvent?.Invoke(strRec, EventArgs.Empty);
        }


        public override bool ReceiveMsg(EMsgMode msgMode, out string msg, int overTime)
        {
            bool rtn = true;
            byte[] buffer = new byte[1024];
            if (_socketPort != null && (tcpPortParam.IsClient || D_Socket.Count > 0))
            {
                try
                {
                    if (tcpPortParam.IsClient)
                    {
                        int r = _socketPort.Receive(buffer);
                        strRec = Encoding.Default.GetString(buffer, 0, r);
                    }
                    else
                    {
                        byte[] result = new byte[1024];
                        //通过clientSocket接收数据
                        int receiveNumber = clientSocket.Receive(result);
                        if (receiveNumber == 0)
                        {
                            D_Socket.Remove(clientSocket.LocalEndPoint.ToString());
                            clientSocket.Shutdown(SocketShutdown.Both);
                            clientSocket.Close();
                        }
                        byte[] result2 = result.Skip(0).Take(receiveNumber).ToArray();
                        strRec = Encoding.UTF8.GetString(result2, 0, result2.Length);
                    }

                    if (msgMode == EMsgMode.Hex)
                        msg = TcpHelper.asciitohex(strRec);
                    else
                        msg = strRec;
                    rtn = true;
                }

                catch (Exception)
                {
                    msg = "";
                    rtn = false;
                }

            }
            else
                msg = "";
            return rtn;
        }



        public override bool SendMsg(string msg, EMsgMode msgMode)
        {
            bool rtn = true;

            if (msgMode == EMsgMode.Hex)
                msg = TcpHelper.hextoascii(msg);
            try
            {
                if (tcpPortParam.IsClient)
                {
                    byte[] buffer = Encoding.Default.GetBytes(msg);
                    _socketPort.SendTo(buffer, ipe);
                }
                else
                {
                    try
                    {
                        if (D_Socket.ContainsKey(ip_portclient))
                        {
                            D_Socket[ip_portclient].Send(Encoding.ASCII.GetBytes(msg));
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                    catch (Exception ex)
                    {
                        D_Socket.Remove(ip_port);
                        return false;
                    }
                }
            }
            catch
            { rtn = false; }
            return rtn;
        }

        public override bool SendMsg(byte[] bytes)
        {
            bool rtn = true;
            try
            {
                if (tcpPortParam.IsClient)
                {
                    _socketPort.SendTo(bytes, ipe);
                }
                else
                {
                    try
                    {
                        if (D_Socket.ContainsKey(ip_portclient))
                        {
                            D_Socket[ip_portclient].Send(bytes);
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                    catch (Exception ex)
                    {
                        D_Socket.Remove(ip_port);
                        return false;
                    }
                }
            }
            catch
            { rtn = false; }
            return rtn;
        }

        public override bool ReceiveMsg(out byte[] bytes, int overTime = 200)
        {
            bytes = new byte[] { };
            bool rtn = true;
            byte[] buffer = new byte[1024];
            if (_socketPort != null && (tcpPortParam.IsClient || D_Socket.Count > 0))
            {
                try
                {
                    if (tcpPortParam.IsClient)
                    {
                        _socketPort.Receive(bytes);
                    }
                    else
                    {
                        byte[] result = new byte[1024];
                        //通过clientSocket接收数据
                        int receiveNumber = clientSocket.Receive(result);
                        if (receiveNumber == 0)
                        {
                            D_Socket.Remove(clientSocket.LocalEndPoint.ToString());
                            clientSocket.Shutdown(SocketShutdown.Both);
                            clientSocket.Close();
                        }

                        buffer = result.Skip(0).Take(receiveNumber).ToArray();
                    }

                    rtn = true;
                }

                catch (Exception)
                {
                    rtn = false;
                }

            }
            else
                bytes = new byte[] { };
            return rtn;
        }


        //private void TCReceive()
        //{
        //    byte[] buffer = new byte[1024];
        //    while (true)
        //    {
        //        try
        //        {
        //            int r = _socketPort.Receive(buffer);
        //            if (r == 0)
        //            {
        //                break;
        //            }
        //            strRec = Encoding.Default.GetString(buffer, 0, r);
        //            if (ClientMsgEvent != null)
        //                ClientMsgEvent();

        //        }
        //        catch (Exception ex)
        //        { }
        //    }
        //}

        public void ListenClientConnect()
        {
            try
            {
                while (true)
                {

                    ip_port = clientSocket.LocalEndPoint.ToString();
                    ip_portclient = clientSocket.RemoteEndPoint.ToString();
                    if (D_Socket.Keys.Contains(clientSocket.RemoteEndPoint.ToString()))
                    {
                        D_Socket[clientSocket.LocalEndPoint.ToString()].Shutdown(SocketShutdown.Both);
                        D_Socket[clientSocket.LocalEndPoint.ToString()].Close();
                        D_Socket.Remove(ip_port);
                    }
                    D_Socket.Add(clientSocket.RemoteEndPoint.ToString(), clientSocket);
                    //Thread receiveThread = new Thread(new ParameterizedThreadStart(ReceiveMessage));
                    //receiveThread.Start(clientSocket);
                    if (this.DeviceState == EDeviceState.Stop) break;
                }
            }
            catch (Exception ex)
            {
            }
        }

        public void ReceiveMessage(object clientSocket)
        {
            Socket myClientSocket = (Socket)clientSocket;
            while (true)
            {
                try
                {
                    byte[] result = new byte[1024];
                    //通过clientSocket接收数据
                    int receiveNumber = myClientSocket.Receive(result);
                    if (receiveNumber == 0)
                    {
                        D_Socket.Remove(myClientSocket.LocalEndPoint.ToString());
                        myClientSocket.Shutdown(SocketShutdown.Both);
                        myClientSocket.Close();
                        return;
                    }
                    byte[] result2 = result.Skip(0).Take(receiveNumber).ToArray();

                    strRec = Encoding.UTF8.GetString(result2, 0, result2.Length);
                    string ip = myClientSocket.RemoteEndPoint.ToString();
                    if (ClientMsgEvent != null)
                        ClientMsgEvent();
                }
                catch (Exception ex)
                {

                    try
                    {
                        D_Socket.Remove(myClientSocket.LocalEndPoint.ToString());
                        myClientSocket.Shutdown(SocketShutdown.Both);
                        myClientSocket.Close();
                    }
                    catch (Exception exw)
                    {

                    }

                    return;
                }
            }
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
