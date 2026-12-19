/************************************************************************
 * 项目名称 :  Mars.SP.Common
 * 项目描述 :     
 * 类 名 称 :  TcpClientHelper
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/8/12 19:23:07
 * 更新时间 :  2025/8/12 19:23:07
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mars.SP.Common
{ /// <summary>
  /// Socket Tcp 客户端帮助类
  /// </summary>
    public class TcpClientHelper
    {
        private TcpClient client;
        private byte[] buffer;

        private static readonly object objLock = new object();

        /// <summary>
        /// 收到数据回调
        /// </summary>
        public event Action<string> OnDataReceived;

        /// <summary>
        /// 是否连接
        /// </summary>
        public bool IsConnected => client != null && client.Connected;

        /// <summary>
        /// 连接服务端
        /// </summary>
        /// <param name="ipAddress">IP</param>
        /// <param name="port">端口号</param>
        public bool Connect(string ipAddress, int port)
        {
            buffer = new byte[1024];
            bool rtn = false;
            try
            {
                Console.WriteLine($"Socket tcp Client connection to {ipAddress}:{port}");

                client = new TcpClient();

                client.ReceiveTimeout = 5000;
                // 连接到服务端
                rtn= client.ConnectAsync(ipAddress, port).Wait(5000);
                // 开始接收数据
                // client.GetStream().BeginRead(buffer, 0, buffer.Length, ReceiveCallback, null);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return rtn;
        }


        public bool IsSocketConnected(TcpClient client)
        {
            if (client == null || client.Client == null)
            {
                return false;
            }

            // 检查连接状态
            if (!client.Client.Connected || client.Client.RemoteEndPoint == null)
            {
                return false;
            }

            // 尝试发送一个字节的数据
            bool blockingState = client.Client.Blocking;
            try
            {
                byte[] tmp = new byte[1];
                client.Client.Blocking = false;
                client.Client.Send(tmp, 1, SocketFlags.None);
                return true;
            }
            catch (SocketException e)
            {
                // 错误代码10035表示阻塞，但仍然连接
                if (e.NativeErrorCode.Equals(10035))
                    return true;
                else
                    return false;
                throw e;
            }
            finally
            {
                client.Client.Blocking = blockingState; // 恢复状态
            }
        }


        public bool IsSocketConnected()
        {

            if (client == null || client.Client == null)
            {
                return false;
            }

            // 检查连接状态
            if (!client.Client.Connected || client.Client.RemoteEndPoint == null)
            {
                return false;
            }

            // 尝试发送一个字节的数据
            bool blockingState = client.Client.Blocking;
            try
            {
                byte[] tmp = new byte[1];
                client.Client.Blocking = false;
                client.Client.Send(tmp, 1, SocketFlags.None);
                return true;
            }
            catch (SocketException e)
            {
                // 错误代码10035表示阻塞，但仍然连接
                if (e.NativeErrorCode.Equals(10035))
                    return true;
                else
                    return false;
                throw e;
            }
            finally
            {
                client.Client.Blocking = blockingState; // 恢复状态
            }
        }

        

        /// <summary>
        /// 断开连接释放资源
        /// </summary>
        public void Disconnect()
        {
            try
            {
                client?.Close();
                client = null;
            }
            catch (Exception e)
            {
                throw e;
            }
           
        }

        /// <summary>
        /// 接收数据回调
        /// </summary>
        /// <param name="ar"></param>
        private void ReceiveCallback(IAsyncResult ar)
        {
            if (!IsConnected)
            {
                Console.WriteLine($"Client is not connected to a server.");
                return;
            }

            try
            {
                int bytesRead = client.GetStream().EndRead(ar);

                if (bytesRead > 0)
                {
                    string receivedData = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    OnDataReceived?.Invoke(receivedData);
                }

                // 继续接收数据
                client.GetStream().BeginRead(buffer, 0, buffer.Length, ReceiveCallback, null);
            }
            catch (Exception ex)
            {
               throw ex;
            }
        }

        /// <summary>
        /// 发送消息
        /// </summary>
        /// <param name="data">消息</param>
        public bool SendData(string data)
        {
            if (!IsConnected)
            {
                Console.WriteLine($"Client is not connected to a server.");
                return false;
            }

            byte[] buffer = Encoding.UTF8.GetBytes(data);
            client.GetStream().Write(buffer, 0, buffer.Length);
            return true;
        }

        public bool ReadData(out string data)
        {
            byte[] buffer = new byte[1024];
            int bytesRead = client.GetStream().Read(buffer, 0, buffer.Length); // 阻塞直到数据到达
            data = Encoding.UTF8.GetString(buffer, 0, bytesRead);

            return true;
        }

        public bool WriteAndReadData(string commond, out string data)
        {
            bool rtn = true;
            lock (objLock)
            {
                rtn &= SendData(commond);
                rtn &= ReadData(out data);
            }
            return rtn;
        }
    }
}