using Mars.SP.Common;
using Mars.SP.HardWare.COM;
using Mars.SP.HardwareView;
using Mars.SP.HardwareView.MotionCard;
using Microsoft.Win32;
using NModbus;
using NModbus.Device;
using NModbus.Extensions.Enron;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mars.SP.HardWare.ModbusDevice
{
    public abstract class NModbusMasterDeviceBase : NModbusBase
    {
        [XmlIgnore]
        protected static ModbusFactory modbusFactory = new ModbusFactory();
        [XmlIgnore]
        protected IModbusMaster _modbusMaster;
        [XmlIgnore]
        public IModbusMaster GetModbusMaster => this._modbusMaster;
        //public IModbusMaster ModbusMaster => this._modbusMaster;


        private ConfigUIBase _configUI = null;
        [XmlIgnore]
        public override ConfigUIBase ParmConfigControl
        {
            get
            {
                if (this._configUI == null)
                    this._configUI = new CommomConfigView(this);
                return this._configUI;
            }
        }

        private DemoUIBase _demoUIBase;
        [XmlIgnore]
        public override DemoUIBase DemoControl
        {
            get
            {
                if (this._demoUIBase == null)
                    this._demoUIBase = new ModbusDemoView(this);
                return this._demoUIBase;
            }
        }

        public override bool Close()
        {
            _modbusMaster?.Dispose();
            base.Close();
            return true;
        }
        public override bool[] ReadCoils(ushort startAddress, ushort numberOfPoints)
        {
            return ExpcetHandle(() =>
            {
                bool[] coils = new bool[numberOfPoints];
                this.AddInfo($"读取多个线圈,SlaveID：{SlaveID},startAddress:{startAddress},numberOfPoints:{numberOfPoints}");
                coils = this._modbusMaster?.ReadCoils(this.SlaveID, startAddress, numberOfPoints);
                this.AddInfo($"读取多个线圈的值：{ValuesToString(coils)}");
                return coils;
            });
        }



        public override bool[] ReadInputs(ushort startAddress, ushort numberOfPoints)
        {
            return ExpcetHandle(() =>
            {
                bool[] registers = new bool[numberOfPoints];
                this.AddInfo($"读取多个输入存器,SlaveID：{SlaveID},startAddress:{startAddress},numberOfPoints:{numberOfPoints}");
                registers = this._modbusMaster?.ReadInputs(this.SlaveID, startAddress, numberOfPoints);
                this.AddInfo($"读取多个输入存器的值：{ValuesToString(registers)}");
                return registers;
            });
        }

        public override ushort[] ReadHoldingRegisters(ushort startAddress, ushort numberOfPoints)
        {
            return ExpcetHandle(() =>
            {
                ushort[] registers = new ushort[numberOfPoints];
                this.AddInfo($"读取多个保持寄存器,SlaveID：{SlaveID},startAddress:{startAddress},numberOfPoints:{numberOfPoints}");
                registers = this._modbusMaster?.ReadHoldingRegisters(SlaveID, startAddress, numberOfPoints);
                this.AddInfo($"读取多个保持寄存器的值：{ValuesToString(registers)}");
                return registers;
            });
        }

        public override ushort[] ReadInputRegisters(ushort startAddress, ushort numberOfPoints)
        {
            return ExpcetHandle(() =>
            {
                ushort[] registers = new ushort[numberOfPoints];
                this.AddInfo($"读取多个输入寄存器,SlaveID：{SlaveID},startAddress:{startAddress},numberOfPoints:{numberOfPoints}");
                registers = this._modbusMaster?.ReadInputRegisters(SlaveID, startAddress, numberOfPoints);
                this.AddInfo($"读取多个输入寄存器的值：{ValuesToString(registers)}");
                return registers;
            });
        }

        private static string ValuesToString<T>(T[] registers)
        {
            string s = string.Empty;
            if (registers != null)
            {
                foreach (T value in registers)
                {
                    s += $"{value}, ";
                }
            }
            
            return s;
        }

        public override void WriteMultipleCoils(ushort startAddress, bool[] data)
        {
            ExpcetHandle(() =>
            {
                this.AddInfo($"写入保持寄存器,SlaveID：{SlaveID},startAddress:{startAddress},data:{data}");
                this._modbusMaster?.WriteMultipleCoils(SlaveID, startAddress, data);
            });
        }

        public override void WriteMultipleRegisters(ushort startAddress, ushort[] data)
        {
            ExpcetHandle(() =>
            {
                this.AddInfo($"写入多个保持寄存器,SlaveID：{SlaveID},startAddress:{startAddress},data:{data}");
                this._modbusMaster?.WriteMultipleRegisters(SlaveID, startAddress, data);
            });
        }

        public override void WriteSingleCoil(ushort coilAddress, bool value)
        {
            ExpcetHandle(() =>
            {
                this.AddInfo($"写入单个线圈,SlaveID：{SlaveID},coilAddress:{coilAddress},value:{value}");
                this._modbusMaster?.WriteSingleCoil(SlaveID, coilAddress, value);
            });
        }

        public override void WriteSingleRegister(ushort registerAddress, ushort value)
        {
            ExpcetHandle(() =>
            {
                this.AddInfo($"写入单个保持寄存器,SlaveID：{SlaveID},registerAddress:{registerAddress},value:{value}");
                this._modbusMaster?.WriteSingleRegister(SlaveID, registerAddress, value);
            });
        }

        private T[] ExpcetHandle<T>(Func<T[]> func)
        {
            try
            {
                lock (_lock)
                {
                    return func?.Invoke();
                }
            }
            catch (Exception ex)
            {
                this.AddError(ex.Message);
                throw ex;
            }
        }

        private readonly object _lock = new object();
        private T ExpcetHandle<T>(Func<T> func)
        {
            try
            {
                lock (_lock)
                {
                    return func.Invoke();
                }
            }
            catch (Exception ex)
            {
                this.AddError(ex.Message);
                throw ex;
            }
        }
        private void ExpcetHandle(Action action)
        {
            try
            {
                lock (_lock)
                {
                    action?.Invoke();
                }
            }
            catch (Exception ex)
            {
                this.AddError(ex.Message);
                throw ex;
            }
        }

        public override bool[] ReadCoils(byte slaveAddress, ushort startAddress, ushort numberOfPoints)
        {
            return ExpcetHandle(() =>
            {
                return this._modbusMaster?.ReadCoils(slaveAddress, startAddress, numberOfPoints);
            });
        }

        public override Task<bool[]> ReadCoilsAsync(byte slaveAddress, ushort startAddress, ushort numberOfPoints)
        {
            return ExpcetHandle(() =>
            {
                return this._modbusMaster?.ReadCoilsAsync(slaveAddress, startAddress, numberOfPoints);
            });
        }

        public override bool[] ReadInputs(byte slaveAddress, ushort startAddress, ushort numberOfPoints)
        {
            return ExpcetHandle(() =>
            {
                return this._modbusMaster?.ReadInputs(slaveAddress, startAddress, numberOfPoints);
            });
        }

        public override Task<bool[]> ReadInputsAsync(byte slaveAddress, ushort startAddress, ushort numberOfPoints)
        {
            return ExpcetHandle(() =>
            {
                return this._modbusMaster?.ReadInputsAsync(slaveAddress, startAddress, numberOfPoints);
            });
        }

        public override ushort[] ReadHoldingRegisters(byte slaveAddress, ushort startAddress, ushort numberOfPoints)
        {
            return ExpcetHandle(() =>
            {
                return this._modbusMaster?.ReadHoldingRegisters(slaveAddress, startAddress, numberOfPoints);
            });
        }

        public override Task<ushort[]> ReadHoldingRegistersAsync(byte slaveAddress, ushort startAddress, ushort numberOfPoints)
        {
            return ExpcetHandle(() =>
            {
                return this._modbusMaster?.ReadHoldingRegistersAsync(slaveAddress, startAddress, numberOfPoints);
            });
        }

        public override ushort[] ReadInputRegisters(byte slaveAddress, ushort startAddress, ushort numberOfPoints)
        {
            return ExpcetHandle(() =>
            {
                return this._modbusMaster?.ReadInputRegisters(slaveAddress, startAddress, numberOfPoints);
            });
        }

        public override Task<ushort[]> ReadInputRegistersAsync(byte slaveAddress, ushort startAddress, ushort numberOfPoints)
        {
            return ExpcetHandle(() =>
            {
                return this._modbusMaster?.ReadInputRegistersAsync(slaveAddress, startAddress, numberOfPoints);
            });
        }

        public override void WriteSingleCoil(byte slaveAddress, ushort coilAddress, bool value)
        {
            ExpcetHandle(() =>
           {
               this._modbusMaster?.WriteSingleCoil(slaveAddress, coilAddress, value);
           });
        }

        public override Task WriteSingleCoilAsync(byte slaveAddress, ushort coilAddress, bool value)
        {
            return ExpcetHandle(() =>
            {
                return this._modbusMaster?.WriteSingleCoilAsync(slaveAddress, coilAddress, value);
            });
        }

        public override void WriteSingleRegister(byte slaveAddress, ushort registerAddress, ushort value)
        {
            ExpcetHandle(() =>
           {
               this._modbusMaster?.WriteSingleRegister(slaveAddress, registerAddress, value);
           });
        }

        public override Task WriteSingleRegisterAsync(byte slaveAddress, ushort registerAddress, ushort value)
        {
            return ExpcetHandle(() =>
            {
                return this._modbusMaster?.WriteSingleRegisterAsync(slaveAddress, registerAddress, value);
            });
        }

        public override void WriteMultipleRegisters(byte slaveAddress, ushort startAddress, ushort[] data)
        {
            ExpcetHandle(() =>
           {
               this._modbusMaster?.WriteMultipleRegisters(slaveAddress, startAddress, data);
           });
        }

        public override Task WriteMultipleRegistersAsync(byte slaveAddress, ushort startAddress, ushort[] data)
        {
            return ExpcetHandle(() =>
            {
                return this._modbusMaster?.WriteMultipleRegistersAsync(slaveAddress, startAddress, data);
            });
        }

        public override void WriteMultipleCoils(byte slaveAddress, ushort startAddress, bool[] data)
        {
            this._modbusMaster?.WriteMultipleCoils(slaveAddress, startAddress, data);
        }

        public override Task WriteMultipleCoilsAsync(byte slaveAddress, ushort startAddress, bool[] data)
        {
            return ExpcetHandle(() =>
            {
                return this._modbusMaster?.WriteMultipleCoilsAsync(slaveAddress, startAddress, data);
            });
        }

        public override ushort[] ReadWriteMultipleRegisters(byte slaveAddress, ushort startReadAddress, ushort numberOfPointsToRead, ushort startWriteAddress, ushort[] writeData)
        {
            return ExpcetHandle(() =>
            {
                return this._modbusMaster?.ReadWriteMultipleRegisters(slaveAddress, startReadAddress, numberOfPointsToRead, startWriteAddress, writeData);
            });
        }
        public override uint[] ReadHoldingRegisters32(byte slaveAddress, ushort startAddress, ushort numberOfPoints)
        {
            return ExpcetHandle(() =>
            {
                return this._modbusMaster?.ReadHoldingRegisters32(slaveAddress, startAddress, numberOfPoints);
            });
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
