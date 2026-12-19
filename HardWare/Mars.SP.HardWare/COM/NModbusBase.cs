using Mars.SP.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.HardWare.COM
{
    public abstract class NModbusBase : CommonCommunicationDeviceBase, INModbus
    {
        public override EDeviceType DeviceType => EDeviceType.Modbus;

        public override ConfigUIBase ParmConfigControl => throw new NotImplementedException();

        public override DemoUIBase DemoControl => throw new NotImplementedException();

        public override void AddInfo(string info)
        {
            AddInfo(info, LogType.Modbus);
        }

        public override string AddWarning(string warning)
        {
            return AddWarning(warning, LogType.Modbus);
        }

        public override string AddError(string error, LogType logType = LogType.Error)
        {
            return AddError(error, LogType.Modbus, logType);
        }

        public byte SlaveID;
        public abstract bool[] ReadCoils(ushort startAddress, ushort numberOfPoints);
        public abstract ushort[] ReadHoldingRegisters(ushort startAddress, ushort numberOfPoints);
        public abstract bool[] ReadInputs(ushort startAddress, ushort numberOfPoints);
        public abstract ushort[] ReadInputRegisters(ushort startAddress, ushort numberOfPoints);
        public abstract void WriteMultipleCoils(ushort startAddress, bool[] data);
        public abstract void WriteMultipleRegisters(ushort startAddress, ushort[] data);
        public abstract void WriteSingleCoil(ushort coilAddress, bool value);
        public abstract void WriteSingleRegister(ushort registerAddress, ushort value);
        public abstract bool[] ReadCoils(byte slaveAddress, ushort startAddress, ushort numberOfPoints);
        public abstract Task<bool[]> ReadCoilsAsync(byte slaveAddress, ushort startAddress, ushort numberOfPoints);
        public abstract bool[] ReadInputs(byte slaveAddress, ushort startAddress, ushort numberOfPoints);
        public abstract Task<bool[]> ReadInputsAsync(byte slaveAddress, ushort startAddress, ushort numberOfPoints);
        public abstract ushort[] ReadHoldingRegisters(byte slaveAddress, ushort startAddress, ushort numberOfPoints);
        public abstract Task<ushort[]> ReadHoldingRegistersAsync(byte slaveAddress, ushort startAddress, ushort numberOfPoints);
        public abstract ushort[] ReadInputRegisters(byte slaveAddress, ushort startAddress, ushort numberOfPoints);
        public abstract Task<ushort[]> ReadInputRegistersAsync(byte slaveAddress, ushort startAddress, ushort numberOfPoints);
        public abstract void WriteSingleCoil(byte slaveAddress, ushort coilAddress, bool value);
        public abstract Task WriteSingleCoilAsync(byte slaveAddress, ushort coilAddress, bool value);
        public abstract void WriteSingleRegister(byte slaveAddress, ushort registerAddress, ushort value);
        public abstract Task WriteSingleRegisterAsync(byte slaveAddress, ushort registerAddress, ushort value);
        public abstract void WriteMultipleRegisters(byte slaveAddress, ushort startAddress, ushort[] data);
        public abstract Task WriteMultipleRegistersAsync(byte slaveAddress, ushort startAddress, ushort[] data);
        public abstract void WriteMultipleCoils(byte slaveAddress, ushort startAddress, bool[] data);
        public abstract Task WriteMultipleCoilsAsync(byte slaveAddress, ushort startAddress, bool[] data);
        public abstract ushort[] ReadWriteMultipleRegisters(byte slaveAddress, ushort startReadAddress, ushort numberOfPointsToRead, ushort startWriteAddress, ushort[] writeData);
        public abstract uint[] ReadHoldingRegisters32(byte slaveAddress, ushort startAddress, ushort numberOfPoints);
        public override bool SetDefultParam(IDeviceParam defultParm)
        {
            throw new NotImplementedException();
        }

        public override bool SetParam(IDeviceParam parm)
        {
            throw new NotImplementedException();
        }

        public override bool SetParam(string parm)
        {
            throw new NotImplementedException();
        }
    }
}
