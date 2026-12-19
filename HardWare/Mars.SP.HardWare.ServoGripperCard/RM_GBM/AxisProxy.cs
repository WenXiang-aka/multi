using System;
using System.ComponentModel.Design;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq.Expressions;
using System.Net;
using System.Net.Mail;
using System.Net.Sockets;
using System.Reflection;
using System.Reflection.Emit;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Threading.Tasks;
using NModbus;
using NModbus.Extensions.Enron;
using NModbus.Utility;
using NModbus.Serial;
using Mars.SP.HardWare.COM;
namespace Rmaxis
{
    public enum CommandType
    {
        CommandNone = 0,
        CommandSetHome = 1,
        CommandDelay = 2,
        CommandMoveAbsolute = 3,
        CommandPush = 4,
        CommandMoveRelative = 5,
        CommandPrecisePush = 6,
        CommandResetForce = 7,
        CommandStop = 8,
        CommandStartMonitor = 9,
        CommandGoHomeZ = 10,
        CommandPreciseTouch = 11
    }

    public class Command
    {
        public CommandType Type_C { get; set; }
        public int Next_C { get; set; }
    }

    public class SetHomeCommand : Command
    {
        public CommandType Type { get; set; }
        public int Next { get; set; }
        public float OriginOffset { get; set; }
    }

    public class DelayCommand : Command
    {
        public CommandType Type { get; set; }
        public int Next { get; set; }
        public int Ms { get; set; }
    }

    public class MoveAbsoluteCommand : Command
    {
        public CommandType Type { get; set; }
        public int Next { get; set; }
        public float Position { get; set; }
        public float Velocity { get; set; }
        public float Acceleration { get; set; }
        public float Decceleration { get; set; }
        public float Band { get; set; }
    }

    public class PushCommand : Command
    {
        public CommandType Type { get; set; }
        public int Next { get; set; }
        public float Distance { get; set; }
        public float Velocity { get; set; }
        public float Acceleration { get; set; }
        public float ForceLimit { get; set; }
        public float PosBandMm { get; set; }
        public float TimeBandMs { get; set; }
    }
    public class MoveRelativeCommand : Command
    {
        public CommandType Type { get; set; }
        public int Next { get; set; }
        public float Distance { get; set; }
        public float Velocity { get; set; }
        public float Acceleration { get; set; }
        public float Decceleration { get; set; }
        public float Band { get; set; }
    }

    public class PrecisePushCommand : Command
    {
        public CommandType Type { get; set; }
        public int Next { get; set; }
        public float Distance { get; set; }
        public float Force { get; set; }
        public float VelocityFactor { get; set; }
        public float ImpactFactor { get; set; }
        public float BandN { get; set; }
        public float BandMs { get; set; }
    }
    public class GoHomeZCommand : Command
    {
        public CommandType Type { get; set; }
        public int Next { get; set; }
        public float Distance { get; set; }
        public float Velocity { get; set; }
        public float Acceleration { get; set; }
        public float ForceLimit { get; set; }
        public float BandMm { get; set; }
    }

    public class PreciseTouchCommand : Command
    {
        public CommandType Type { get; set; }
        public int Next { get; set; }
        public float Distance { get; set; }
        public float Velocity { get; set; }
        public float Acceleration { get; set; }
        public float ForceThreshold { get; set; }
        public float BandMm { get; set; }
    }

    public class StartMonitorCommand : Command
    {
        public CommandType Type { get; set; }
        public int Next { get; set; }
        public int FreqHz { get; set; }
        public int Length { get; set; }
        public int Count { get; set; }
        public int Var0 { get; set; }
        public int Var1 { get; set; }
        public int Var2 { get; set; }
    }
    public class AxisProxy
    {
        private int maxAttempts = 10;
        private readonly static object lockObject = new object();
        private string address;
        private int port;
        private byte slaveId = 0;
        TcpClient client;
        private bool isConnected = false;
        private bool is_modbus_rtu;
        SerialPort serialPort;
        IModbusMaster master;
        ModbusFactory factory;
        NModbusBase NModbusBase;

        public static List<int> connectCountList = new List<int>();
        public static List<string> connectAddressList = new List<string>();
        public static List<IModbusMaster> connectMasterList = new List<IModbusMaster>();
        public enum ConnectionType
        {
            TCP,
            RTU
        }

        public byte SlaveId
        {
            get { return slaveId; }
            set { slaveId = value; }
        }

        //public AxisProxy(IModbusMaster modbusMaster)
        //{
        //    this.master = modbusMaster;
        //}
        public AxisProxy(NModbusBase nModbusBase)
        {
            this.NModbusBase = nModbusBase;
        }
        public AxisProxy(string address_, int port_, int slaveId_, ConnectionType connectionType)
        {
            this.address = address_;
            this.port = port_;
            this.slaveId = (byte)slaveId_;
            //lockObject = new object(); // 创建用于锁定的对象
            this.isConnected = false;

            factory = new ModbusFactory();
            if (connectionType == ConnectionType.TCP)
            {
                this.is_modbus_rtu = false;
                ConnectToTcp();
            }
            else if (connectionType == ConnectionType.RTU)
            {
                this.is_modbus_rtu = true;
                ConnectToRtu();
            }
        }

        private void ConnectToTcp()
        {
            try
            {
                client = new TcpClient(address, port);
                Thread.Sleep(500);

                master = factory.CreateMaster(client);
                isConnected = true;
            }
            catch (Exception ex)
            {
                isConnected = false;
                client?.Close();
                client = null;
                throw new Exception($"Failed to connect to Axis Tcp: {ex.Message}");
            }
        }

        private void OpenRtuCOM()
        {
            serialPort = new SerialPort(address);
            serialPort.BaudRate = port;
            serialPort.DataBits = 8;
            serialPort.Parity = Parity.None;
            serialPort.StopBits = StopBits.One;
            serialPort.ReadTimeout = 200;
            serialPort.WriteTimeout = 800;
            serialPort.Open();
            IModbusRtuTransport transport = factory.CreateRtuTransport(serialPort);
            master = factory.CreateMaster(transport);

            connectAddressList.Add(address);
            connectCountList.Add(1);
            connectMasterList.Add(master);
        }
        private void ConnectToRtu()
        {
            try
            {
                if (connectAddressList.Count != 0)
                {
                    int index = connectAddressList.IndexOf(address);
                    if (index == -1)
                    {
                        OpenRtuCOM();
                    }
                    else
                    {
                        connectCountList[index] += 1;
                        master = connectMasterList[index];
                    }
                }
                else
                {
                    OpenRtuCOM();
                }

                isConnected = true;
            }
            catch (Exception ex)
            {
                master.Dispose();
                master = null;
                isConnected = false;
                throw new Exception($"Failed to connect to Axis Rtu: {ex.Message}");
            }
        }
        public void Disconnect()
        {
            if (is_modbus_rtu)
            {
                if (master != null)
                {
                    int index = connectAddressList.IndexOf(address);
                    if (connectCountList[index] == 1)
                    {


                        connectMasterList.RemoveAt(index);
                        connectAddressList.RemoveAt(index);
                        connectCountList.RemoveAt(index);
                    }
                    else
                    {
                        connectCountList[index]--;
                    }
                    master.Dispose();
                    master = null;
                    isConnected = false;
                }
            }
            else
            {
                if (client != null)
                {
                    client.Close();
                    client = null;
                }
            }
        }

        private bool Reconnect()
        {
            //Monitor.Enter(lockObject);
            //try
            //{
            //    Disconnect();

            //    for (int attempt = 0; attempt < maxAttempts; attempt++)
            //    {
            //        try
            //        {
            //            if (is_modbus_rtu)
            //            {
            //                ConnectToRtu();
            //            }
            //            else
            //                ConnectToTcp();
            //            return true;
            //        }
            //        catch
            //        {
            //            Thread.Sleep(500);
            //        }
            //    }
            //    return false;
            //}
            //finally
            //{
            //     //Monitor.Exit(lockObject);
            //}

            return true;
        }

        //将一个由两个 short 类型元素组成的数组转换为单精度浮点数（float）。该方法实现了 Modbus 协议中的 IEEE 754 标准浮点数表示与 16 位整数数组之间的转换。
        public static float ModbusInt16ArrayToFloat(short[] int16Array)
        {
            if (int16Array[0] == 0 && int16Array[1] == 0)
            {
                return 0.0f;
            }
            int intValue1 = int16Array[0];
            int intValue2 = int16Array[1];

            int sign = (intValue2 & 0x8000) != 0 ? -1 : 1;
            int exponent = ((intValue2 >> 7) & 0xFF) - 127;
            int mantissa = ((intValue2 & 0x7F) << 16) | (intValue1 & 0xFFFF);

            // Convert to float
            float result = sign * (1 + mantissa / 8388608f) * (float)Math.Pow(2, exponent);

            return result;
        }

        //private bool WriteIntToRegisters(ushort startAddress, Int32 value)
        //{
        //    for (int i = 0; i < 2; i++)
        //    {
        //        master.WriteMultipleRegisters(slaveId, startAddress, new ushort[] { ushortArray[0], ushortArray[1] });
        //        return true;
        //    }
        //}
        //WriteFloatToRegisters 向远程 Modbus 设备的寄存器（Register）写入多个 16 位无符号整数（ushort）值
        private bool WriteFloatToRegisters(ushort startAddress, float value)
        {

            for (int i = 0; i < 2; i++)
            {
                try
                {
                    byte[] bytes = BitConverter.GetBytes(value);
                    ushort[] ushortArray = new ushort[bytes.Length / 2];

                    // Convert bytes to ushort array
                    for (int j = 0; j < bytes.Length; j += 2)
                    {
                        ushortArray[j / 2] = (ushort)((bytes[j + 1] << 8) | bytes[j]);
                    }
                    if (value < 0)
                    {
      
                        NModbusBase.WriteMultipleRegisters(slaveId, startAddress, new ushort[] { 65535, 65535 });
                    }
                    NModbusBase.WriteMultipleRegisters(slaveId, startAddress, new ushort[] { ushortArray[0], ushortArray[1] });
                    return true;
                }
                catch
                {
                    Reconnect();
                    // 忽略异常，继续下一次循环
                }
            }
            throw new Exception("Failed to WriteMultipleRegisters after maximum attempts.");
            //return false;
        }

        //从 Modbus 通讯中的输入寄存器（Input Register）读取一个 16 位有符号整数（Int16）
        private int ReadInputRegInt(ushort startAddress, ushort numRegisters)
        {
            for (int i = 0; i < 2; i++)
            {
                try
                {
                    Int16[] commandData;
                    ushort[] ushortArray = NModbusBase.ReadInputRegisters(slaveId, startAddress, numRegisters);
                    commandData = new Int16[ushortArray.Length];
                    for (int j = 0; j < ushortArray.Length; j++)
                    {
                        commandData[j] = (Int16)ushortArray[j];
                    }
                    return (int)commandData[0];
                }
                catch
                {
                    Reconnect();
                    // 忽略异常，继续下一次循环
                }
            }
            throw new Exception("Failed to ReadInputRegInt after maximum attempts.");
        }

        //用于从 Modbus 通讯中的输入寄存器（Input Register）读取一个浮点数值
        private float ReadInputRegFloat(ushort startAddress, ushort numRegisters)
        {
            for (int i = 0; i < 2; i++)
            {
                try
                {

                    Int16[] commandData;
                    ushort[] ushortArray = NModbusBase.ReadInputRegisters(slaveId, startAddress, numRegisters);

                    commandData = new Int16[ushortArray.Length];
                    for (int j = 0; j < ushortArray.Length; j++)
                    {
                        commandData[j] = (Int16)ushortArray[j];
                    }

                    return ModbusInt16ArrayToFloat(new Int16[] { commandData[0], commandData[1] });
                }
                catch
                {
                    Reconnect();
                    // 忽略异常，继续下一次循环
                }
            }
            throw new Exception("Failed to ReadInputRegFloat after maximum attempts.");

        }

        //用于向 Modbus 通讯中的保持寄存器（Holding Register）写入一个 32 位有符号整数（int）。该方法将 32 位整数值拆分为两个 16 位的无符号整数（ushort），并将这两个值分别写入两个连续的寄存器
        private bool WriteHoldingInt32WithRetry(ushort startAddress, int value)
        {
            for (int i = 0; i < 2; i++)
            {
                try
                {

                    //ushort highWord =(ushort)value;
                    //ushort lowWord = 0;
                    ushort highWord = (ushort)value;
                    ushort lowWord = (ushort)(value >> 16);
                    // 将高位和低位分别写入两个连续的寄存器
                    NModbusBase.WriteMultipleRegisters(slaveId, startAddress, new ushort[] { highWord, lowWord });

                    return true;
                }
                catch
                {
                    Reconnect();
                    // 忽略异常，继续下一次循环
                }
            }
            throw new Exception("Failed to WriteMultipleRegisters after maximum attempts.");
            //return false;
        }

        //用于从 Modbus 通讯中的保持寄存器（Holding Register）读取一个 32 位有符号整数（int）
        private int ReadHoldingInt32WithRetry(ushort startAddress, ushort numRegisters)
        {
            for (int i = 0; i < 2; i++)
            {
                try
                {

                    return (int)NModbusBase.ReadHoldingRegisters32(slaveId, startAddress, numRegisters)[0];

                }
                catch
                {
                    Reconnect();
                    // 忽略异常，继续下一次循环
                }
            }
            throw new Exception("Failed to ReadHoldingRegisters32 after maximum attempts.");
            //return 0;
        }

        //用于向 Modbus 通讯中的线圈（Coil）写入一个布尔值（bool）
        private bool WriteCoilWithRetry(ushort coilAddress, bool value)
        {
            for (int i = 0; i < 2; i++)
            {
                try
                {
                    NModbusBase.WriteSingleCoil(slaveId, coilAddress, value);
                    return true;
                }
                catch
                {
                    Reconnect();
                    // 忽略异常，继续下一次循环
                }
            }
            throw new Exception("Failed to WriteSingleCoil after maximum attempts.");
            //return false;
        }

        //用于从 Modbus 通讯中的线圈（Coil）读取一个布尔值（bool）
        public bool ReadCoil(ushort coilAddress)
        {
            for (int i = 0; i < 2; i++)
            {
                try
                {
                    bool[] coilsStatus = NModbusBase.ReadCoils(slaveId, coilAddress, 1);
                    return coilsStatus[0];
                }
                catch (Exception ex)
                {
                    Reconnect();
                }
            }
            throw new Exception("Failed to ReadCoils after maximum attempts.");

        }

        //，用于从 Modbus 通讯中的输入（Input）读取一个布尔值（bool）
        public bool ReadInput(ushort inputAddress)
        {
            //Monitor.Enter(lockObject);
            try
            {

                for (int i = 0; i < 2; i++)
                {
                    try
                    {
                        bool[] inputsStatus = NModbusBase.ReadInputs(slaveId, inputAddress, 1);
                        return inputsStatus[0]; // 返回输入状态的状态（true为开，false为关）
                    }
                    catch (Exception ex)
                    {
                        Reconnect();
                    }
                }
                throw new Exception("Failed to ReadInputs after maximum attempts.");
            }
            catch (Exception ex)
            {
                // throw new Exception("Failed to reconnect to Axis after maximum attempts.");
                return false;
            }
            finally
            {
                 //Monitor.Exit(lockObject);
            }
        }

//用于从 Modbus 通讯中的保持寄存器（Holding Register）读取一个或多个 16 位无符号整数（ushort）值。
private ushort[] ReadHoldingRegistersWithRetry(ushort startAddress, ushort numRegisters)
        {
            for (int i = 0; i < 2; i++)
            {
                try
                {

                    return NModbusBase.ReadHoldingRegisters(slaveId, startAddress, numRegisters);
                }
                catch
                {
                    Reconnect();
                    // 忽略异常，继续下一次循环
                }
            }
            throw new Exception("Failed to ReadHoldingRegisters after maximum attempts.");
        }

        //用于向 Modbus 通讯中的寄存器写入一个 16 位有符号整数（short）。该方法将 16 位整数值强制类型转换为无符号整数（ushort），然后将该值写入指定地址的单个寄存器


        private bool WriteFoloatToRegisters(ushort startAddress, short value)
        {
            for (int i = 0; i < 2; i++)
            {
                try
                {
                    //ushort highWord =(ushort)value;
                    //ushort lowWord = 0;
                    ushort highWord = (ushort)value;
                    ushort lowWord = (ushort)(value >> 16);
                    // 将高位和低位分别写入两个连续的寄存器
                    NModbusBase.WriteMultipleRegisters(slaveId, startAddress, new ushort[] { highWord, lowWord });

                    return true;
                }
                catch
                {
                    Reconnect();
                    // 忽略异常，继续下一次循环
                }
            }
            throw new Exception("Failed to WriteFoloatToRegisters after maximum attempts.");
            //return false;
        }
        //该方法通过调用 WriteCoilWithRetry 方法向 Modbus 通讯中的线圈（Coil）写入布尔值
        public bool SetInputSignal(ushort signal, bool level)
        {
            //Monitor.Enter(lockObject);
            try
            {
                ushort coilAddress = signal; // 保持线圈地址
                bool value = level; // 要写入的 bool 值
                if (WriteCoilWithRetry(coilAddress, !level))
                {
                    System.Threading.Thread.Sleep(10);
                    if (WriteCoilWithRetry(coilAddress, value))
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                // throw new Exception("Failed to reconnect to Axis after maximum attempts.");
                return false;
            }
            finally
            {
                 //Monitor.Exit(lockObject);
            }
        }

        //该方法通过调用 NModbusBase.ReadCoils 方法从 Modbus 通讯中的线圈（Coil）读取布尔值
        public bool GetOutputSignal(ushort signal)
        {
            ushort coilAddress = signal; // 保持线圈地址
            bool[] result;
            //Monitor.Enter(lockObject);
            try
            {
                result = NModbusBase.ReadCoils(1, coilAddress, 1); // 从 Modbus 从设备读取保持线圈状态\
                if (result.Length == 1)
                {
                    return result[0]; // 返回读取到的保持线圈状态
                }
            }
            catch (Exception ex)
            {
                // 处理异常，可以根据需要进行日志记录或其他操作
                return false;
            }
            finally
            {
                 //Monitor.Exit(lockObject);
            }


            return false; // 如果无法正确读取或读取的数量不正确，则返回默认值 false
        }

        //用于设置 Modbus 主站（Master）的重试和超时参数。该方法用于配置 Modbus 主站在通讯中的重试次数和读取操作的超时时间
        public void SetRtyTiming(int timeout_ms, int max_retry)
        {
            master.Transport.Retries = (int)max_retry;
            master.Transport.ReadTimeout = (int)timeout_ms;
        }

        //用于配置运动控制相关的参数。该方法通过向 Modbus 通讯中的寄存器写入浮点数（float）值来设置运动控制的速度和加速度
        public void ConfigMotion(float velocity, float acceleration)
        {
            //Monitor.Enter(lockObject);
            try
            {

                ushort direct_motion_velocity = 2286;//"direct_motion.velocity"
                ushort direct_motion_acceleration = 2288;//"direct_motion.acceleration"
                if (WriteFloatToRegisters(direct_motion_velocity, velocity))
                {
                    System.Threading.Thread.Sleep(10);
                    if (WriteFloatToRegisters(direct_motion_acceleration, acceleration))
                    {

                    }
                }
                else
                {

                }
            }
            catch (Exception ex)
            {
                // throw new Exception("Failed to reconnect to Axis after maximum attempts.");

            }
            finally
            {
                 //Monitor.Exit(lockObject);
            }

        }

        //用于控制运动到指定位置。该方法通过向 Modbus 通讯中的寄存器写入浮点数（float）值来控制运动的目标位置
        public void MoveTo(float position)
        {

            //Monitor.Enter(lockObject);
            try
            {
                ushort direct_motion_position = 2284;//"direct_motion.position"

                if (WriteFloatToRegisters(direct_motion_position, position))
                {

                }
                else
                {

                }
            }
            catch (Exception ex)
            {
                // throw new Exception("Failed to reconnect to Axis after maximum attempts.");

            }
            finally
            {
                 //Monitor.Exit(lockObject);
            }
        }

        //用于使运动系统回到初始位置（Home）
        public void GoHome()
        {

            //Monitor.Enter(lockObject);
            try
            {

                Command command = new Command();
                command.Type_C = CommandType.CommandNone;
                command.Next_C = -1;
                SetCommand(15, command);
                Thread.Sleep(10);
                //SaveCommand();
                Thread.Sleep(10);
                ushort coilAddress = 17; // 保持线圈地址//"virtual_io.go_home"
                bool value = true;
                if (WriteCoilWithRetry(coilAddress, false))
                {
                    System.Threading.Thread.Sleep(10);
                    if (WriteCoilWithRetry(coilAddress, value))
                    {

                    }
                }
                else
                {

                }
            }
            catch (Exception ex)
            {
                // throw new Exception("Failed to reconnect to Axis after maximum attempts.");

            }
            finally
            {
                System.Threading.Thread.Sleep(20);
                 //Monitor.Exit(lockObject);
            }


        }

        //用于执行绝对位置移动操作
        public void MoveAbsolute(float position, float velocity, float acceleration, float decceleration, float band)
        {
            Command command = new Command();
            command.Type_C = CommandType.CommandMoveAbsolute;
            command.Next_C = 15;

            //MoveAbsoluteCommand moveAbsoluteCommand = (MoveAbsoluteCommand)command;
            MoveAbsoluteCommand moveAbsoluteCommand = new MoveAbsoluteCommand();
            moveAbsoluteCommand.Position = position;
            moveAbsoluteCommand.Velocity = velocity;
            moveAbsoluteCommand.Acceleration = acceleration;
            moveAbsoluteCommand.Decceleration = decceleration;
            moveAbsoluteCommand.Band = band;
            moveAbsoluteCommand.Type_C = CommandType.CommandMoveAbsolute;
            moveAbsoluteCommand.Next_C = 15;
            command = moveAbsoluteCommand;
            ExecuteCommand(command);
        }

        //用于执行相对位置移动操作
        public void MoveRelative(float distance, float velocity, float acceleration, float decceleration, float band)
        {
            Command command = new Command();
            command.Type_C = CommandType.CommandMoveRelative;
            command.Next_C = 15;

            MoveRelativeCommand moveRelativeCommand = new MoveRelativeCommand();

            moveRelativeCommand.Distance = distance;
            moveRelativeCommand.Velocity = velocity;
            moveRelativeCommand.Acceleration = acceleration;
            moveRelativeCommand.Decceleration = decceleration;
            moveRelativeCommand.Band = band;
            moveRelativeCommand.Type_C = CommandType.CommandMoveRelative;
            moveRelativeCommand.Next_C = 15;
            command = moveRelativeCommand;
            ExecuteCommand(command);
        }

        //用于执行推力（Push）操作
        public void Push(float distance, float velocity, float acceleration, float force_limit, float pos_band_mm, float time_band_ms)
        {

            Command command = new Command();
            command.Type_C = CommandType.CommandPush;
            command.Next_C = 15;

            PushCommand pushCommand = new PushCommand();

            pushCommand.Distance = distance;
            pushCommand.Velocity = velocity;
            pushCommand.Acceleration = acceleration;
            pushCommand.ForceLimit = force_limit / 100;
            pushCommand.PosBandMm = pos_band_mm;
            pushCommand.TimeBandMs = time_band_ms;
            pushCommand.Type_C = CommandType.CommandPush;
            pushCommand.Next_C = 15;
            command = pushCommand;
            ExecuteCommand(command);
        }


        //用于执行精密推压（PrecisePush）操作
        public void PprecisePush(float distance, float force, float velocity_factor, float impact_factor, float band_n, float band_ms)
        {
            Command command = new Command();
            command.Type_C = CommandType.CommandPrecisePush;
            command.Next_C = 15;

            PrecisePushCommand precisePushCommand = new PrecisePushCommand();

            precisePushCommand.Distance = distance;
            precisePushCommand.Force = force;
            precisePushCommand.VelocityFactor = velocity_factor;
            precisePushCommand.ImpactFactor = impact_factor;
            precisePushCommand.BandN = band_n;
            precisePushCommand.BandMs = band_ms;
            precisePushCommand.Type_C = CommandType.CommandPrecisePush;
            precisePushCommand.Next_C = 15;
            command = precisePushCommand;
            ExecuteCommand(command);
        }
        public void GoHomeZ(float distance, float velocity, float acceleration, float force_limit, float band_mm)
        {

            Command command = new Command();
            command.Type_C = CommandType.CommandGoHomeZ;
            command.Next_C = 15;

            GoHomeZCommand goHomeZCommand = new GoHomeZCommand();

            goHomeZCommand.Distance = distance;
            goHomeZCommand.Velocity = velocity;
            goHomeZCommand.Acceleration = acceleration;
            goHomeZCommand.ForceLimit = force_limit;
            goHomeZCommand.BandMm = band_mm;
            goHomeZCommand.Type_C = CommandType.CommandGoHomeZ;
            goHomeZCommand.Next_C = 15;
            command = goHomeZCommand;
            ExecuteCommand(command);
        }

        //用于执行精密触碰（PreciseTouch）操作
        public void PreciseTouch(float distance, float velocity, float acceleration, float force_threshold, float band_mm)
        {
            //Monitor.Enter(lockObject);
            try
            {

                Command command = new Command();
                command.Type_C = CommandType.CommandPreciseTouch;
                command.Next_C = 15;

                PreciseTouchCommand preciseTouchCommand = new PreciseTouchCommand();

                preciseTouchCommand.Distance = distance;
                preciseTouchCommand.Velocity = velocity;
                preciseTouchCommand.Acceleration = acceleration;
                preciseTouchCommand.ForceThreshold = force_threshold;
                preciseTouchCommand.BandMm = band_mm;
                preciseTouchCommand.Type_C = CommandType.CommandPreciseTouch;
                preciseTouchCommand.Next_C = 15;
                command = preciseTouchCommand;
                ExecuteCommand(command);
            }
            catch (Exception ex)
            {
                // throw new Exception("Failed to reconnect to Axis after maximum attempts.");
                return;
            }
            finally
            {
                 //Monitor.Exit(lockObject);
            }
        }

        public void StartMonitor(int next, int freq_hz, int length, int count, int var_0, int var_1, int var_2)
        {
            //Monitor.Enter(lockObject);
            try
            {

                StartMonitorCommand command = new StartMonitorCommand();

                command.Type_C = CommandType.CommandStartMonitor;
                command.FreqHz = freq_hz;
                command.Length = length;
                command.Count = count;
                command.Var0 = var_0;
                command.Var1 = var_1;
                command.Var2 = var_2;
                command.Next_C = next;
                ExecuteCommand(command);

                Thread.Sleep((int)(1000.0f * (float)count / (float)freq_hz + 50.0f));      //增加50ms
            }
            catch (Exception ex)
            {
                // throw new Exception("Failed to reconnect to Axis after maximum attempts.");
                return;
            }
            finally
            {
                 //Monitor.Exit(lockObject);
            }
        }

        //用于检查运动系统是否正在运动。该方法通过读取输出信号和当前速度来判断运动状态，如果运动系统处于运动状态则返回 true，否则返回 false。
        public bool IsMoving()////只能用于判断指令15是否完成,且速度达标 判断是否在moving
        {
            if (ReadInput(1015))//"virtual_io.command_finished_15"
            {
                return false;
            }
            if (Velocity() > 2 || Velocity() < -2)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        //用于判断是否进行了夹持（推压运动）。该方法通过读取输出信号和检查位置是否到位来判断夹持状态，如果夹持了物体，则返回 true，否则返回 false
        public bool IsCaptured()//判断夹持（推压运动）
        {
            if (ReadInput(1015)) //"virtual_io.command_finished_15"
            {
                return false;
            }
            if (IsInPosition())//位置到位，说明没夹持到
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        //该方法用于判断是否到达目标位置或目标状态。根据当前执行的命令类型以及与目标位置或状态的差值来进行判断。如果到达了目标位置或状态，则返回true，否则返回false
        public bool IsReached()//只能判断 绝对运动，精密推压,相對運動//增加推压运动
        {
            //Monitor.Enter(lockObject);
            try
            {

                Command command = GetCommand(32);
                if (ReadInput(1015))
                {
                    if (command.Type_C == CommandType.CommandMoveRelative)//判断是否和设置位置匹配
                    {
                        MoveRelativeCommand moveRelativeCommand = (MoveRelativeCommand)command;
                        float now_pos = Position();
                        ushort[] ushortArray = ReadHoldingRegistersWithRetry(4218, 2);
                        Int16[] commandData = new Int16[ushortArray.Length];

                        for (int i = 0; i < ushortArray.Length; i++)
                        {
                            commandData[i] = (Int16)ushortArray[i];
                        }
                        float read_pos = ModbusInt16ArrayToFloat(new Int16[] { commandData[0], commandData[1] });
                        float temp = moveRelativeCommand.Distance - Math.Abs(now_pos - read_pos);
                        if (temp <= moveRelativeCommand.Band)
                        {
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                    if (command.Type_C == CommandType.CommandMoveAbsolute)//判断是否和设置位置匹配
                    {
                        MoveAbsoluteCommand moveAbsoluteCommand = (MoveAbsoluteCommand)command;
                        float temp = Position() - moveAbsoluteCommand.Position;
                        if (temp < 0)
                        {
                            temp = -temp;
                        }
                        if (temp <= moveAbsoluteCommand.Band)
                            return true;
                        else
                            return false;
                    }
                    else if (command.Type_C == CommandType.CommandPrecisePush)//判断力是否达到指定大小
                    {
                        PrecisePushCommand precisePushCommand = (PrecisePushCommand)command;
                        float temp = Position() - precisePushCommand.Distance;
                        if (temp < 0)
                        {
                            temp = -temp;
                        }
                        if (temp > 0)//没有到达指定的位置就停下了 
                        {

                            return true;
                        }
                        else//到达 
                        {
                            temp = ForceSensor() - precisePushCommand.Force;
                            if (temp < 0)
                            {
                                temp = -temp;
                            }
                            if (temp <= precisePushCommand.BandN)//夹到
                                return true;
                            else
                                return false;
                        }

                    }
                    else if (command.Type_C == CommandType.CommandPush)
                    {
                        return this.IsInPosition();
                    }
                    else
                    {
                        return true;
                    }
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                // throw new Exception("Failed to reconnect to Axis after maximum attempts.");
                return false;
            }
            finally
            {
                 //Monitor.Exit(lockObject);
            }
        }

        public int GetCommandStatus()//获取当前点位的退出状态 推压运动，闭环推压运动可用
        {
            //Monitor.Enter(lockObject);
            try
            {

                //状态0 pending, 1完成   2停止   3位置到达   4力到达
                return ReadInputRegInt(18, 2);//"cmd_manager.current_command_status"
            }
            catch (Exception ex)
            {
                // throw new Exception("Failed to reconnect to Axis after maximum attempts.");
                return 0;
            }
            finally
            {
                 //Monitor.Exit(lockObject);
            }
        }

        //用于检查是否存在空推状态。该方法通过调用另一个方法 GetCommandStatus() 来获取命令的状态，
        //并判断是否处于位置到位状态，
        //如果是则返回 true，表示存在空推状态，否则返回 false，表示不是空推状态
        public bool IsPushEmpty()
        {
            if (GetCommandStatus() == 3)//位置到位
            {
                return true;//空推
            }
            else
            {
                return false;
            }
        }


        //用于获取当前点位的退出状态
        public void SetCommand(int index, Command command)
        {
            //Monitor.Enter(lockObject);

            ushort command_table_address = 5000;
            ushort command_entry_size = 32 / 2;

            try
            {
                ushort Addr = (ushort)(command_table_address + command_entry_size * index);

                switch (command.Type_C)
                {
                    case CommandType.CommandNone:
                        WriteFoloatToRegisters(Addr, (short)command.Type_C);
                        WriteFoloatToRegisters((ushort)(Addr + 2), (short)command.Next_C);
                        WriteFoloatToRegisters((ushort)(Addr + 3), -1);


                        break;
                    case CommandType.CommandSetHome:
                        SetHomeCommand setHomeCommand = (SetHomeCommand)command;
                        WriteFloatToRegisters((ushort)(Addr + 4), setHomeCommand.OriginOffset);
                        WriteFoloatToRegisters(Addr, (short)command.Type_C);
                        if (command.Next_C == -1)
                        {
                            NModbusBase.WriteMultipleRegisters(slaveId, (ushort)(Addr + 2), new ushort[] { 65535, 65535 });
                        }
                        else
                        {
                            WriteFoloatToRegisters((ushort)(Addr + 2), (short)command.Next_C);
                            WriteFoloatToRegisters((ushort)(Addr + 3), 0);
                        }
                        break;
                    case CommandType.CommandDelay:
                        DelayCommand delayCommand = (DelayCommand)command;
                        WriteFoloatToRegisters((ushort)(Addr + 4), (short)delayCommand.Ms);
                        WriteFoloatToRegisters(Addr, (short)command.Type_C);
                        if (command.Next_C == -1)
                        {
                            NModbusBase.WriteMultipleRegisters(slaveId, (ushort)(Addr + 2), new ushort[] { 65535, 65535 });
                        }
                        else
                        {
                            WriteFoloatToRegisters((ushort)(Addr + 2), (short)command.Next_C);
                            WriteFoloatToRegisters((ushort)(Addr + 3), 0);
                        }
                        break;
                    case CommandType.CommandMoveAbsolute:
                        MoveAbsoluteCommand moveAbsoluteCommand = (MoveAbsoluteCommand)command;
                        WriteFloatToRegisters((ushort)(Addr + 4), moveAbsoluteCommand.Position);
                        WriteFloatToRegisters((ushort)(Addr + 6), moveAbsoluteCommand.Velocity);
                        WriteFloatToRegisters((ushort)(Addr + 8), moveAbsoluteCommand.Acceleration);
                        WriteFloatToRegisters((ushort)(Addr + 10), moveAbsoluteCommand.Decceleration);
                        WriteFloatToRegisters((ushort)(Addr + 12), moveAbsoluteCommand.Band);
                        WriteFoloatToRegisters(Addr, (short)command.Type_C);
                        if (command.Next_C == -1)
                        {
                            NModbusBase.WriteMultipleRegisters(slaveId, (ushort)(Addr + 2), new ushort[] { 65535, 65535 });
                        }
                        else
                        {
                            WriteFoloatToRegisters((ushort)(Addr + 2), (short)command.Next_C);
                            WriteFoloatToRegisters((ushort)(Addr + 3), 0);
                        }
                        break;
                    case CommandType.CommandPush:
                        PushCommand pushCommand = (PushCommand)command;
                        WriteFloatToRegisters((ushort)(Addr + 4), pushCommand.Distance);
                        WriteFloatToRegisters((ushort)(Addr + 6), pushCommand.Velocity);
                        WriteFloatToRegisters((ushort)(Addr + 8), pushCommand.Acceleration);
                        WriteFloatToRegisters((ushort)(Addr + 10), pushCommand.ForceLimit);
                        WriteFloatToRegisters((ushort)(Addr + 12), pushCommand.PosBandMm);
                        WriteFloatToRegisters((ushort)(Addr + 14), pushCommand.TimeBandMs);
                        WriteFoloatToRegisters(Addr, (short)command.Type_C);
                        if (command.Next_C == -1)
                        {
                            NModbusBase.WriteMultipleRegisters(slaveId, (ushort)(Addr + 2), new ushort[] { 65535, 65535 });
                        }
                        else
                        {
                            WriteFoloatToRegisters((ushort)(Addr + 2), (short)command.Next_C);
                            WriteFoloatToRegisters((ushort)(Addr + 3), 0);
                        }
                        // Write other properties if needed
                        break;
                    case CommandType.CommandMoveRelative:
                        MoveRelativeCommand moveRelativeCommand = (MoveRelativeCommand)command;
                        WriteFloatToRegisters((ushort)(Addr + 4), moveRelativeCommand.Distance);
                        WriteFloatToRegisters((ushort)(Addr + 6), moveRelativeCommand.Velocity);
                        WriteFloatToRegisters((ushort)(Addr + 8), moveRelativeCommand.Acceleration);
                        WriteFloatToRegisters((ushort)(Addr + 10), moveRelativeCommand.Decceleration);
                        WriteFloatToRegisters((ushort)(Addr + 12), moveRelativeCommand.Band);
                        WriteFoloatToRegisters(Addr, (short)command.Type_C);
                        if (command.Next_C == -1)
                        {
                            NModbusBase.WriteMultipleRegisters(slaveId, (ushort)(Addr + 2), new ushort[] { 65535, 65535 });
                        }
                        else
                        {
                            WriteFoloatToRegisters((ushort)(Addr + 2), (short)command.Next_C);
                            WriteFoloatToRegisters((ushort)(Addr + 3), 0);
                        }
                        break;
                    case CommandType.CommandPrecisePush:
                        PrecisePushCommand precisePushCommand = (PrecisePushCommand)command;
                        WriteFloatToRegisters((ushort)(Addr + 4), precisePushCommand.Distance);
                        WriteFloatToRegisters((ushort)(Addr + 6), precisePushCommand.Force);
                        WriteFloatToRegisters((ushort)(Addr + 8), precisePushCommand.VelocityFactor);
                        WriteFloatToRegisters((ushort)(Addr + 10), precisePushCommand.ImpactFactor);
                        WriteFloatToRegisters((ushort)(Addr + 12), precisePushCommand.BandN);
                        WriteFloatToRegisters((ushort)(Addr + 14), precisePushCommand.BandMs);
                        WriteFoloatToRegisters(Addr, (short)command.Type_C);
                        if (command.Next_C == -1)
                        {
                            NModbusBase.WriteMultipleRegisters(slaveId, (ushort)(Addr + 2), new ushort[] { 65535, 65535 });
                        }
                        else
                        {
                            WriteFoloatToRegisters((ushort)(Addr + 2), (short)command.Next_C);
                            WriteFoloatToRegisters((ushort)(Addr + 3), 0);
                        }
                        break;
                    case CommandType.CommandPreciseTouch:
                        PreciseTouchCommand preciseTouchCommand = (PreciseTouchCommand)command;
                        WriteFloatToRegisters((ushort)(Addr + 4), preciseTouchCommand.Distance);
                        WriteFloatToRegisters((ushort)(Addr + 6), preciseTouchCommand.Velocity);
                        WriteFloatToRegisters((ushort)(Addr + 8), preciseTouchCommand.Acceleration);
                        WriteFloatToRegisters((ushort)(Addr + 10), preciseTouchCommand.ForceThreshold);
                        WriteFloatToRegisters((ushort)(Addr + 12), preciseTouchCommand.BandMm);
                        WriteFoloatToRegisters(Addr, (short)command.Type_C);
                        if (command.Next_C == -1)
                        {
                            NModbusBase.WriteMultipleRegisters(slaveId, (ushort)(Addr + 2), new ushort[] { 65535, 65535 });
                        }
                        else
                        {
                            WriteFoloatToRegisters((ushort)(Addr + 2), (short)command.Next_C);
                            WriteFoloatToRegisters((ushort)(Addr + 3), 0);
                        }
                        break;
                    case CommandType.CommandGoHomeZ:
                        GoHomeZCommand goHomeZCommand = (GoHomeZCommand)command;
                        WriteFloatToRegisters((ushort)(Addr + 4), goHomeZCommand.Distance);
                        WriteFloatToRegisters((ushort)(Addr + 6), goHomeZCommand.Velocity);
                        WriteFloatToRegisters((ushort)(Addr + 8), goHomeZCommand.Acceleration);
                        WriteFloatToRegisters((ushort)(Addr + 10), goHomeZCommand.ForceLimit);
                        WriteFloatToRegisters((ushort)(Addr + 12), goHomeZCommand.BandMm);
                        WriteFoloatToRegisters(Addr, (short)command.Type_C);
                        if (command.Next_C == -1)
                        {
                            NModbusBase.WriteMultipleRegisters(slaveId, (ushort)(Addr + 2), new ushort[] { 65535, 65535 });
                        }
                        else
                        {
                            WriteFoloatToRegisters((ushort)(Addr + 2), (short)command.Next_C);
                            WriteFoloatToRegisters((ushort)(Addr + 3), 0);
                        }
                        break;
                    case CommandType.CommandStartMonitor:
                        StartMonitorCommand startMonitorCommand = (StartMonitorCommand)command;
                        WriteFoloatToRegisters((ushort)(Addr + 4), (short)startMonitorCommand.FreqHz);
                        WriteFoloatToRegisters((ushort)(Addr + 6), (short)startMonitorCommand.Length);
                        WriteFoloatToRegisters((ushort)(Addr + 8), (short)startMonitorCommand.Count);
                        WriteFoloatToRegisters((ushort)(Addr + 10), (short)startMonitorCommand.Var0);
                        WriteFoloatToRegisters((ushort)(Addr + 12), (short)startMonitorCommand.Var1);
                        WriteFoloatToRegisters((ushort)(Addr + 14), (short)startMonitorCommand.Var2);
                        WriteFoloatToRegisters(Addr, (short)command.Type_C);

                        if (command.Next_C == -1)
                        {
                            NModbusBase.WriteMultipleRegisters(slaveId, (ushort)(Addr + 2), new ushort[] { 65535, 65535 });
                        }
                        else
                        {
                            WriteFoloatToRegisters((ushort)(Addr + 2), (short)command.Next_C);
                            // WriteFoloatToRegisters((ushort)(Addr + 3), 0);
                        }
                        break;
                    // Handle other command types here
                    default:
                        throw new ArgumentException("Unsupported command type.");
                }

                // Set Type and Next

            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to write command data to Axis: {ex.Message}");
            }
            finally
            {
                 //Monitor.Exit(lockObject);
            }
        }
        public Command GetCommand(int index)
        {
            Command command = new Command();
            //Monitor.Enter(lockObject);



            ushort command_table_address = 5000;
            ushort command_entry_size = 32 / 2;
            Int16[] commandData;

            try
            {
                ushort Addr = (ushort)(command_table_address + command_entry_size * index);
                ushort[] ushortArray = ReadHoldingRegistersWithRetry(Addr, command_entry_size);
                commandData = new Int16[ushortArray.Length];

                for (int i = 0; i < ushortArray.Length; i++)
                {
                    commandData[i] = (Int16)ushortArray[i];
                }

                command.Type_C = (CommandType)commandData[0];
                command.Next_C = commandData[2];

                switch (command.Type_C)
                {
                    case CommandType.CommandSetHome:
                        SetHomeCommand SetHomeCommand = new SetHomeCommand();
                        SetHomeCommand.OriginOffset = ModbusInt16ArrayToFloat(new Int16[] { commandData[4], commandData[5] });
                        SetHomeCommand.Type = (CommandType)commandData[0];
                        SetHomeCommand.Next = commandData[2];
                        command = SetHomeCommand;
                        break;
                    case CommandType.CommandDelay:
                        DelayCommand delayCommand = new DelayCommand();
                        delayCommand.Ms = commandData[4];
                        delayCommand.Type = (CommandType)commandData[0];
                        delayCommand.Next = commandData[2];
                        command = delayCommand;
                        break;
                    case CommandType.CommandMoveAbsolute:
                        // 设置MoveAbsoluteCommand的属性

                        MoveAbsoluteCommand moveAbsoluteCommand = new MoveAbsoluteCommand();
                        moveAbsoluteCommand.Position = ModbusInt16ArrayToFloat(new Int16[] { commandData[4], commandData[5] });
                        moveAbsoluteCommand.Velocity = ModbusInt16ArrayToFloat(new Int16[] { commandData[6], commandData[7] });
                        moveAbsoluteCommand.Acceleration = ModbusInt16ArrayToFloat(new Int16[] { commandData[8], commandData[9] });
                        moveAbsoluteCommand.Decceleration = ModbusInt16ArrayToFloat(new Int16[] { commandData[10], commandData[11] });
                        moveAbsoluteCommand.Band = ModbusInt16ArrayToFloat(new Int16[] { commandData[12], commandData[13] });
                        moveAbsoluteCommand.Type = (CommandType)commandData[0];
                        moveAbsoluteCommand.Next = commandData[2];
                        command = moveAbsoluteCommand;
                        break;
                    case CommandType.CommandPush:
                        PushCommand pushCommand = new PushCommand();
                        pushCommand.Distance = ModbusInt16ArrayToFloat(new Int16[] { commandData[4], commandData[5] });
                        pushCommand.Velocity = ModbusInt16ArrayToFloat(new Int16[] { commandData[6], commandData[7] });
                        pushCommand.Acceleration = ModbusInt16ArrayToFloat(new Int16[] { commandData[8], commandData[9] });
                        pushCommand.ForceLimit = ModbusInt16ArrayToFloat(new Int16[] { commandData[10], commandData[11] });
                        pushCommand.PosBandMm = ModbusInt16ArrayToFloat(new Int16[] { commandData[12], commandData[13] });
                        pushCommand.TimeBandMs = ModbusInt16ArrayToFloat(new Int16[] { commandData[14], commandData[15] });
                        pushCommand.Type = (CommandType)commandData[0];
                        pushCommand.Next = commandData[2];
                        command = pushCommand;
                        break;
                    case CommandType.CommandMoveRelative:
                        MoveRelativeCommand moveRelativeCommand = new MoveRelativeCommand();
                        moveRelativeCommand.Distance = ModbusInt16ArrayToFloat(new Int16[] { commandData[4], commandData[5] });
                        moveRelativeCommand.Velocity = ModbusInt16ArrayToFloat(new Int16[] { commandData[6], commandData[7] });
                        moveRelativeCommand.Acceleration = ModbusInt16ArrayToFloat(new Int16[] { commandData[8], commandData[9] });
                        moveRelativeCommand.Decceleration = ModbusInt16ArrayToFloat(new Int16[] { commandData[10], commandData[11] });
                        moveRelativeCommand.Band = ModbusInt16ArrayToFloat(new Int16[] { commandData[12], commandData[13] });
                        moveRelativeCommand.Type = (CommandType)commandData[0];
                        moveRelativeCommand.Next = commandData[2];
                        command = moveRelativeCommand;
                        break;
                    case CommandType.CommandPrecisePush:
                        PrecisePushCommand precisePushCommand = new PrecisePushCommand();
                        precisePushCommand.Distance = ModbusInt16ArrayToFloat(new Int16[] { commandData[4], commandData[5] });
                        precisePushCommand.Force = ModbusInt16ArrayToFloat(new Int16[] { commandData[6], commandData[7] });
                        precisePushCommand.VelocityFactor = ModbusInt16ArrayToFloat(new Int16[] { commandData[8], commandData[9] });
                        precisePushCommand.ImpactFactor = ModbusInt16ArrayToFloat(new Int16[] { commandData[10], commandData[11] });
                        precisePushCommand.BandN = ModbusInt16ArrayToFloat(new Int16[] { commandData[12], commandData[13] });
                        precisePushCommand.BandMs = ModbusInt16ArrayToFloat(new Int16[] { commandData[14], commandData[15] });
                        precisePushCommand.Type = (CommandType)commandData[0];
                        precisePushCommand.Next = commandData[2];
                        command = precisePushCommand;
                        break;
                    case CommandType.CommandPreciseTouch:
                        PreciseTouchCommand preciseTouchCommand = new PreciseTouchCommand();
                        preciseTouchCommand.Distance = ModbusInt16ArrayToFloat(new Int16[] { commandData[4], commandData[5] });
                        preciseTouchCommand.Velocity = ModbusInt16ArrayToFloat(new Int16[] { commandData[6], commandData[7] });
                        preciseTouchCommand.Acceleration = ModbusInt16ArrayToFloat(new Int16[] { commandData[8], commandData[9] });
                        preciseTouchCommand.ForceThreshold = ModbusInt16ArrayToFloat(new Int16[] { commandData[10], commandData[11] });
                        preciseTouchCommand.BandMm = ModbusInt16ArrayToFloat(new Int16[] { commandData[12], commandData[13] });
                        preciseTouchCommand.Type = (CommandType)commandData[0];
                        preciseTouchCommand.Next = commandData[2];
                        command = preciseTouchCommand;
                        break;
                    case CommandType.CommandGoHomeZ:
                        GoHomeZCommand goHomeZCommand = new GoHomeZCommand();
                        goHomeZCommand.Distance = ModbusInt16ArrayToFloat(new Int16[] { commandData[4], commandData[5] });
                        goHomeZCommand.Velocity = ModbusInt16ArrayToFloat(new Int16[] { commandData[6], commandData[7] });
                        goHomeZCommand.Acceleration = ModbusInt16ArrayToFloat(new Int16[] { commandData[8], commandData[9] });
                        goHomeZCommand.ForceLimit = ModbusInt16ArrayToFloat(new Int16[] { commandData[10], commandData[11] });
                        goHomeZCommand.BandMm = ModbusInt16ArrayToFloat(new Int16[] { commandData[12], commandData[13] });
                        goHomeZCommand.Type = (CommandType)commandData[0];
                        goHomeZCommand.Next = commandData[2];
                        command = goHomeZCommand;
                        break;
                    case CommandType.CommandStartMonitor:
                        StartMonitorCommand startMonitorCommand = new StartMonitorCommand();
                        startMonitorCommand.FreqHz = commandData[4];
                        startMonitorCommand.Length = commandData[8];
                        startMonitorCommand.Count = commandData[6];
                        startMonitorCommand.Var0 = commandData[10];
                        startMonitorCommand.Var1 = commandData[12];
                        startMonitorCommand.Var2 = commandData[14];
                        startMonitorCommand.Type = (CommandType)commandData[0];
                        startMonitorCommand.Next = commandData[2];
                        command = startMonitorCommand;
                        break;
                }

            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to read command data from Axis: {ex.Message}");
            }
            finally
            {
                 //Monitor.Exit(lockObject);
            }
            command.Type_C = (CommandType)commandData[0];
            command.Next_C = commandData[2];
            return command;

        }
        public void ExecuteCommand(Command command)
        {
            //Monitor.Enter(lockObject);
            try
            {

                if (command.Type_C == CommandType.CommandStartMonitor)
                {
                    SetCommand(40, command);
                    Thread.Sleep(10);
                    //SaveCommand();
                    Thread.Sleep(10);
                    TrigCommand(40);
                }
                else if (command.Type_C == CommandType.CommandMoveRelative)
                {
                    float now_pos = Position();
                    Thread.Sleep(10);
                    WriteFloatToRegisters(4218, now_pos);
                    Thread.Sleep(10);
                    SaveParameters();
                    SetCommand(32, command);
                    Thread.Sleep(10);
                    //SaveCommand();
                    Thread.Sleep(10);
                    TrigCommand(32);
                }
                else
                {
                    SetCommand(32, command);
                    Thread.Sleep(10);
                    //SaveCommand();
                    Thread.Sleep(10);
                    TrigCommand(32);
                }
            }
            catch (Exception ex)
            {
                // throw new Exception("Failed to reconnect to Axis after maximum attempts.");
                return;
            }
            finally
            {
                 //Monitor.Exit(lockObject);
            }
        }

        //通过写入寄存器和线圈来实现命令的触发执行。在触发执行前，
        //将待执行的命令索引写入命令管理器，并通过写入 "virtual_io.command_start" 地址的线圈来触发执行。
        public void TrigCommand(int index)
        {
            //Monitor.Enter(lockObject);
            try
            {
                ushort coilAddress_start = 2;//"virtual_io.command_start"
                bool value_start = true;
                ushort coilAddress = 2000;//"cmd_manager.pending_command_index"
                int value = index;

                if (WriteHoldingInt32WithRetry(coilAddress, value))
                {
                    System.Threading.Thread.Sleep(20);
                    if (WriteCoilWithRetry(coilAddress_start, false))
                    {
                        System.Threading.Thread.Sleep(20);
                        if (WriteCoilWithRetry(coilAddress_start, value_start))
                        { }
                    }
                    else
                    {
                    }
                }
                else
                {

                }
            }
            catch (Exception ex)
            {
                // throw new Exception("Failed to reconnect to Axis after maximum attempts.");

            }
            finally
            {
                 //Monitor.Exit(lockObject);
            }

        }

        //该方法用于加载命令
        public bool LoadCommand()
        {
            //Monitor.Enter(lockObject);
            try
            {
                ushort coilAddress = 12; //"virtual_io.load_commands"
                if (WriteCoilWithRetry(coilAddress, false))
                {
                    System.Threading.Thread.Sleep(10);
                    if (WriteCoilWithRetry(coilAddress, true))
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                // throw new Exception("Failed to reconnect to Axis after maximum attempts.");
                return false;
            }
            finally
            {
                 //Monitor.Exit(lockObject);
            }
        }

        ////该方法用于保存命令
        //public bool SaveCommand()
        //{
        //    //Monitor.Enter(lockObject);
        //    try
        //    {
        //        ushort coilAddress = 11; // "virtual_io.save_commands"
        //        if (WriteCoilWithRetry(coilAddress, false))
        //        {
        //            System.Threading.Thread.Sleep(10);
        //            if (WriteCoilWithRetry(coilAddress, true))
        //            {
        //                return true;
        //            }
        //            else
        //            {
        //                return false;
        //            }
        //        }
        //        else
        //        {
        //            return false;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        // throw new Exception("Failed to reconnect to Axis after maximum attempts.");
        //        return false;
        //    }
        //    finally
        //    {
        //         //Monitor.Exit(lockObject);
        //    }
        //}

        float pos = 0;
        //获取位置信息
        public float Position()
        {
            //if (!Monitor.TryEnter(lockObject)) return pos;
            //Monitor.Enter(lockObject);
            try
            {
                pos = ReadInputRegFloat(0, 2);//"state_observer.position"
                return pos;
            }
            catch (Exception ex)
            {
                // throw new Exception("Failed to reconnect to Axis after maximum attempts.");
                return 0;
            }
            finally
            {
                 //Monitor.Exit(lockObject);
            }
        }

        //获取速度信息
        public float Velocity()
        {
            //Monitor.Enter(lockObject);
            try
            {
                return ReadInputRegFloat(2, 2);//"state_observer.velocity"
            }
            catch (Exception ex)
            {
                // throw new Exception("Failed to reconnect to Axis after maximum attempts.");
                return 0;
            }
            finally
            {
                 //Monitor.Exit(lockObject);
            }
        }

        //获取扭矩信息
        public float Torque()
        {
            //Monitor.Enter(lockObject);
            try
            {
                return ReadInputRegFloat(4, 2);//"state_observer.torque"
            }
            catch (Exception ex)
            {
                // throw new Exception("Failed to reconnect to Axis after maximum attempts.");
                return 0;
            }
            finally
            {
                 //Monitor.Exit(lockObject);
            }
        }

        //用于获取力传感器的测量值
        public float ForceSensor()
        {
            //Monitor.Enter(lockObject);
            try
            {
                return ReadInputRegFloat(16, 2);//"force_sensor.reading"
            }
            catch (Exception ex)
            {
                // throw new Exception("Failed to reconnect to Axis after maximum attempts.");
                return 0;
            }
            finally
            {
                 //Monitor.Exit(lockObject);
            }
        }

        //用于获取待处理命令的索引值
        public int PendingIndex()
        {
            //Monitor.Enter(lockObject);
            try
            {
                return ReadHoldingInt32WithRetry(2000, 2);
            }
            catch (Exception ex)
            {
                // throw new Exception("Failed to reconnect to Axis after maximum attempts.");
                return 0;
            }
            finally
            {
                 //Monitor.Exit(lockObject);
            }
        }

        //如果 ret 的值为 0，则表示没有任何错误。
        //如果 ret 的值为 -10，则表示位置偏差错误。
        //如果 ret 的值为 -20，则表示速度偏差错误。
        //如果 ret 的值为 -40，则表示电机卡住错误。
        //如果 ret 的值同时包含多个错误，例如 -30，则表示同时存在位置偏差错误和速度偏差错误。
        public int ErrorCode()
        {
            EnableErrorPositionDeviationOverflow(true);
            EnableErrorVelocityDeviationOverflow(true);
            EnablStuck(true);
            int ret = 0;
            if (ErrorPositionDeviationOverflow())
                ret -= 10;
            if (ErrorVelocityDeviationOverflow())
                ret -= 20;
            if (MotorStuck())
                ret -= 40;
            return ret;
        }

        //该方法用于加载系统参数
        public bool LoadParameters()
        {
            //Monitor.Enter(lockObject);
            try
            {
                ushort coilAddress = 10; //"virtual_io.load_parameters"
                if (WriteCoilWithRetry(coilAddress, false))
                {
                    System.Threading.Thread.Sleep(10);
                    if (WriteCoilWithRetry(coilAddress, true))
                        return true;
                    else
                        return false;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                // throw new Exception("Failed to reconnect to Axis after maximum attempts.");
                return false;
            }
            finally
            {
                 //Monitor.Exit(lockObject);
            }
        }

        //该方法用于保存系统参数
        public bool SaveParameters()
        {
            //Monitor.Enter(lockObject);
            try
            {
                ushort coilAddress = 9;//"virtual_io.save_commands"
                if (WriteCoilWithRetry(coilAddress, false))
                {
                    System.Threading.Thread.Sleep(10);
                    if (WriteCoilWithRetry(coilAddress, true))
                        return true;
                    else
                        return false;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                // throw new Exception("Failed to reconnect to Axis after maximum attempts.");
                return false;
            }
            finally
            {
                 //Monitor.Exit(lockObject);
            }
        }

        //该方法用于重置系统错误状态
        public bool ResetError()
        {
            //Monitor.Enter(lockObject);
            try
            {
                ushort coilAddress = 0;//"virtual_io.reset_error"
                if (WriteCoilWithRetry(coilAddress, false))
                {
                    System.Threading.Thread.Sleep(10);
                    if (WriteCoilWithRetry(coilAddress, true))
                        return true;
                    else
                        return false;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                // throw new Exception("Failed to reconnect to Axis after maximum attempts.");
                return false;
            }
            finally
            {
                 //Monitor.Exit(lockObject);
            }
        }

        //该方法用于重置力传感器的状态
        public bool ResetForce()
        {
            //Monitor.Enter(lockObject);
            try
            {
                ushort coilAddress = 16;//"virtual_io.reset_force"
                if (WriteCoilWithRetry(coilAddress, false))
                {
                    System.Threading.Thread.Sleep(10);
                    if (WriteCoilWithRetry(coilAddress, true))
                        return true;
                    else
                        return false;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                // throw new Exception("Failed to reconnect to Axis after maximum attempts.");
                return false;
            }
            finally
            {
                 //Monitor.Exit(lockObject);
            }
        }

        //该方法用于控制伺服电机的开关状态
        public void SetServoOnOff(bool on_off)
        {
            //Monitor.Enter(lockObject);
            try
            {
                ushort coilAddress = 1;//"virtual_io.servo_on_off"
                if (WriteCoilWithRetry(coilAddress, !on_off))
                {
                    System.Threading.Thread.Sleep(10);
                    if (WriteCoilWithRetry(coilAddress, on_off))
                    {

                    }

                }
                else
                {

                }
            }
            catch (Exception ex)
            {
                // throw new Exception("Failed to reconnect to Axis after maximum attempts.");

            }
            finally
            {
                 //Monitor.Exit(lockObject);
            }
        }

        //该方法用于执行的指令
        public bool Stop()
        {
            //Monitor.Enter(lockObject);
            try
            {
                ushort coilAddress = 3;//"virtual_io.command_stop"
                if (WriteCoilWithRetry(coilAddress, false))
                {
                    System.Threading.Thread.Sleep(10);
                    if (WriteCoilWithRetry(coilAddress, true))
                        return true;
                    else
                        return false;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                // throw new Exception("Failed to reconnect to Axis after maximum attempts.");
                return false;
            }
            finally
            {
                 //Monitor.Exit(lockObject);
            }
        }
        public bool ErrorPositionDeviationOverflow()
        {
            return ReadInput(1);//"virtual_io.position_deviation_overflow"
        }
        public bool ErrorVelocityDeviationOverflow()
        {
            return ReadInput(2);//"virtual_io.velocity_deviation_overflow"
        }
        public bool MotorStuck()
        {
            return ReadInput(3);//"virtual_io.motor_stuck"
        }
        public bool IsGoneHome()
        {
            return ReadInput(1037);//"virtual_io.gone_home"
        }
        public bool IsInPosition()
        {
            return ReadInput(8);//"virtual_io.in_position"
        }

        //用于启用或禁用位置偏差的错误检测功能
        public void EnableErrorPositionDeviationOverflow(bool on_off)
        {
            //Monitor.Enter(lockObject);
            try
            {
                ushort coilAddress = 2020;//"err_manager.enable.position_deviation_overflow"
                if (WriteCoilWithRetry(coilAddress, !on_off))
                {
                    System.Threading.Thread.Sleep(10);
                    if (WriteCoilWithRetry(coilAddress, on_off))
                    { }
                }
                else
                {

                }
            }
            catch (Exception ex)
            {
                // throw new Exception("Failed to reconnect to Axis after maximum attempts.");

            }
            finally
            {
                 //Monitor.Exit(lockObject);
            }
        }
        public void Restart()
        {
            //Monitor.Enter(lockObject);
            try
            {
                ushort coilAddress_start = 2194;//"virtual_io.restart"
                if (WriteHoldingInt32WithRetry(coilAddress_start, 0))
                {
                    System.Threading.Thread.Sleep(10);
                    if (WriteHoldingInt32WithRetry(coilAddress_start, 1))
                    {

                    }
                }
                else
                {

                }
            }
            catch (Exception ex)
            {
                // throw new Exception("Failed to reconnect to Axis after maximum attempts.");

            }
            finally
            {
                 //Monitor.Exit(lockObject);
            }

        }

        //用于启用或禁用速度偏差的错误检测功能
        public void EnableErrorVelocityDeviationOverflow(bool on_off)
        {
            //Monitor.Enter(lockObject);
            try
            {
                ushort coilAddress = 2018;//"err_manager.enable.velocity_deviation_overflow"

                if (WriteCoilWithRetry(coilAddress, !on_off))
                {
                    System.Threading.Thread.Sleep(10);
                    if (WriteCoilWithRetry(coilAddress, on_off))
                    {
                    }
                }
                else
                {

                }
            }
            catch (Exception ex)
            {
                // throw new Exception("Failed to reconnect to Axis after maximum attempts.");

            }
            finally
            {
                 //Monitor.Exit(lockObject);
            }
        }

        ///用于启用或禁堵转的错误检测功能
        public void EnablStuck(bool on_off)
        {
            //Monitor.Enter(lockObject);
            try
            {
                ushort coilAddress = 2019;//"err_manager.enable.stuck"
                if (WriteCoilWithRetry(coilAddress, !on_off))
                {
                    System.Threading.Thread.Sleep(10);
                    if (WriteCoilWithRetry(coilAddress, on_off))
                    {
                    }
                }
                else
                {

                }
            }
            catch (Exception ex)
            {
                // throw new Exception("Failed to reconnect to Axis after maximum attempts.");

            }
            finally
            {
                 //Monitor.Exit(lockObject);
            }
        }
        public bool isgoHomeDown()
        {
            //Console.WriteLine(ReadInputRegInt(14, 2));
            return ReadInputRegInt(14, 2) == -1 ? true : false;//"state_observer.position"

        }
        //IsReady 方法用于判断系统是否处于准备就绪状态，
        //首先读取伺服电机的开关状态和系统错误码，然后根据条件判断返回相应的布尔值
        public bool IsReady()
        {
            bool servo_on_off = GetOutputSignal(1);//"virtual_io.servo_on_off"
            int ret = ErrorCode();
            if (servo_on_off && ret == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        //该方法用于设置指定索引处的推压命令的力大小
        public bool SetCommandForce(int index, float force)
        {
            if (index < 0 || index > 15)
                return false;
            Command pre_command = GetCommand(index);
            if (pre_command.Type_C != CommandType.CommandPrecisePush)
                return false;
            PrecisePushCommand precisePushCommand = (PrecisePushCommand)pre_command;

            precisePushCommand.Force = force;
            SetCommand(index, pre_command);
            //SaveCommand();

            return true;
        }

        //该方法用于设置特定索引处的命令的位置信息。
        public bool SetCommandPos(int index, float pos)
        {
            if (index < 0 || index > 15)
                return false;
            Command pre_command = GetCommand(index);
            if (pre_command.Type_C != CommandType.CommandMoveAbsolute)
                return false;
            MoveAbsoluteCommand moveAbsoluteCommand = (MoveAbsoluteCommand)pre_command;

            moveAbsoluteCommand.Position = pos;
            SetCommand(index, pre_command);
            //SaveCommand();

            return true;
        }

        //该方法用于获取采样信息。
        public IList<float> ReadSampleResult()
        {
            //Monitor.Enter(lockObject);
            try
            {
                while (!ReadInput(7)) ;        //virtual_io.monitor_full:7
                int temp = ReadInputRegInt(0x5FFF, 2);



                ushort[] sampleSizeData = NModbusBase.ReadInputRegisters(slaveId, 0x5FFF, 2);
                uint sampleSize = (uint)sampleSizeData[1] << 16 | sampleSizeData[0];


                if (sampleSize == 0)
                {
                    return new List<float>();
                }

                byte[] ConvertRegistersToBytes(ushort[] registers)
                {
                    int length = registers.Length;
                    byte[] bytes = new byte[length * 2];

                    for (int i = 0; i < length; i++)
                    {
                        ushort register = registers[i];
                        byte highByte = (byte)(register >> 8);
                        byte lowByte = (byte)(register & 0x00FF);

                        bytes[i * 2 + 1] = highByte;
                        bytes[i * 2] = lowByte;
                    }

                    return bytes;
                }


                uint blockSize = 200;
                uint blockCount = sampleSize / blockSize;
                uint remainderSize = sampleSize - blockCount * blockSize;

                List<byte> sampleBuffer = new List<byte>();


                for (uint i = 0; i < blockCount; i++)
                {

                    ushort[] blockData = NModbusBase.ReadInputRegisters(slaveId, (ushort)(0x6000 + i), (ushort)(blockSize / 2));
                    byte[] blockBytes = ConvertRegistersToBytes(blockData);
                    sampleBuffer.AddRange(blockBytes);


                    // modbus.ReadInputRegisters(slaveId, 0x6000 + i, blockSize / 2, (uint16_t*)(&sampleBuffer[0] + i * blockSize));
                }
                if (remainderSize > 0)
                {
                    ushort[] remainderData = NModbusBase.ReadInputRegisters(slaveId, (ushort)(0x6000 + blockCount), (ushort)Math.Ceiling(remainderSize / 2f));
                    byte[] remainderBytes = ConvertRegistersToBytes(remainderData);
                    sampleBuffer.AddRange(remainderBytes);
                }

                // modbus.ReadInputRegisters(slaveId, 0x6000 + blockCount, remainderSize / 2, (uint16_t*)(&sampleBuffer[0] + blockCount * blockSize));

                List<float> samples = new List<float>();
                for (int i = 0; i < sampleSize; i += 4)
                {
                    if (i + 4 <= sampleBuffer.Count)
                    {
                        float value = BitConverter.ToSingle(sampleBuffer.ToArray(), i);
                        samples.Add(value);
                    }
                }


                return samples;
            }
            catch (Exception ex)
            {
                // throw new Exception("Failed to reconnect to Axis after maximum attempts.");
                return new List<float>();
            }
            finally
            {
                 //Monitor.Exit(lockObject);
            }
        }
    }

}






