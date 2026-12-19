using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.HardWare
{
    internal interface INModbus
    {
        //
        // 摘要:
        //     Reads from 1 to 2000 contiguous coils status.
        //
        // 参数:
        //   slaveAddress:
        //     Address of device to read values from.
        //
        //   startAddress:
        //     Address to begin reading.
        //
        //   numberOfPoints:
        //     Number of coils to read.
        //
        // 返回结果:
        //     Coils status.
        bool[] ReadCoils(ushort startAddress, ushort numberOfPoints);

        //
        // 摘要:
        //     Reads from 1 to 2000 contiguous discrete input status.
        //
        // 参数:
        //   slaveAddress:
        //     Address of device to read values from.
        //
        //   startAddress:
        //     Address to begin reading.
        //
        //   numberOfPoints:
        //     Number of discrete inputs to read.
        //
        // 返回结果:
        //     Discrete inputs status.
        bool[] ReadInputs(ushort startAddress, ushort numberOfPoints);

        //
        // 摘要:
        //     Reads contiguous block of holding registers.
        //
        // 参数:
        //   slaveAddress:
        //     Address of device to read values from.
        //
        //   startAddress:
        //     Address to begin reading.
        //
        //   numberOfPoints:
        //     Number of holding registers to read.
        //
        // 返回结果:
        //     Holding registers status.
        ushort[] ReadHoldingRegisters(ushort startAddress, ushort numberOfPoints);

        //
        // 摘要:
        //     Reads contiguous block of input registers.
        //
        // 参数:
        //   slaveAddress:
        //     Address of device to read values from.
        //
        //   startAddress:
        //     Address to begin reading.
        //
        //   numberOfPoints:
        //     Number of holding registers to read.
        //
        // 返回结果:
        //     Input registers status.
        ushort[] ReadInputRegisters(ushort startAddress, ushort numberOfPoints);
        //
        // 摘要:
        //     Writes a single coil value.
        //
        // 参数:
        //   slaveAddress:
        //     Address of the device to write to.
        //
        //   coilAddress:
        //     Address to write value to.
        //
        //   value:
        //     Value to write.
        void WriteSingleCoil(ushort coilAddress, bool value);

        //
        // 摘要:
        //     Writes a single holding register.
        //
        // 参数:
        //   slaveAddress:
        //     Address of the device to write to.
        //
        //   registerAddress:
        //     Address to write.
        //
        //   value:
        //     Value to write.
        void WriteSingleRegister(ushort registerAddress, ushort value);

        //
        // 摘要:
        //     Writes a block of 1 to 123 contiguous registers.
        //
        // 参数:
        //   slaveAddress:
        //     Address of the device to write to.
        //
        //   startAddress:
        //     Address to begin writing values.
        //
        //   data:
        //     Values to write.
        void WriteMultipleRegisters(ushort startAddress, ushort[] data);

        //
        // 摘要:
        //     Writes a sequence of coils.
        //
        // 参数:
        //   slaveAddress:
        //     Address of the device to write to.
        //
        //   startAddress:
        //     Address to begin writing values.
        //
        //   data:
        //     Values to write.
        void WriteMultipleCoils(ushort startAddress, bool[] data);
        //
        // 摘要:
        //     Reads from 1 to 2000 contiguous coils status.
        //
        // 参数:
        //   slaveAddress:
        //     Address of device to read values from.
        //
        //   startAddress:
        //     Address to begin reading.
        //
        //   numberOfPoints:
        //     Number of coils to read.
        //
        // 返回结果:
        //     Coils status.
        bool[] ReadCoils(byte slaveAddress, ushort startAddress, ushort numberOfPoints);

        //
        // 摘要:
        //     Asynchronously reads from 1 to 2000 contiguous coils status.
        //
        // 参数:
        //   slaveAddress:
        //     Address of device to read values from.
        //
        //   startAddress:
        //     Address to begin reading.
        //
        //   numberOfPoints:
        //     Number of coils to read.
        //
        // 返回结果:
        //     A task that represents the asynchronous read operation.
        Task<bool[]> ReadCoilsAsync(byte slaveAddress, ushort startAddress, ushort numberOfPoints);

        //
        // 摘要:
        //     Reads from 1 to 2000 contiguous discrete input status.
        //
        // 参数:
        //   slaveAddress:
        //     Address of device to read values from.
        //
        //   startAddress:
        //     Address to begin reading.
        //
        //   numberOfPoints:
        //     Number of discrete inputs to read.
        //
        // 返回结果:
        //     Discrete inputs status.
        bool[] ReadInputs(byte slaveAddress, ushort startAddress, ushort numberOfPoints);

        //
        // 摘要:
        //     Asynchronously reads from 1 to 2000 contiguous discrete input status.
        //
        // 参数:
        //   slaveAddress:
        //     Address of device to read values from.
        //
        //   startAddress:
        //     Address to begin reading.
        //
        //   numberOfPoints:
        //     Number of discrete inputs to read.
        //
        // 返回结果:
        //     A task that represents the asynchronous read operation.
        Task<bool[]> ReadInputsAsync(byte slaveAddress, ushort startAddress, ushort numberOfPoints);

        //
        // 摘要:
        //     Reads contiguous block of holding registers.
        //
        // 参数:
        //   slaveAddress:
        //     Address of device to read values from.
        //
        //   startAddress:
        //     Address to begin reading.
        //
        //   numberOfPoints:
        //     Number of holding registers to read.
        //
        // 返回结果:
        //     Holding registers status.
        ushort[] ReadHoldingRegisters(byte slaveAddress, ushort startAddress, ushort numberOfPoints);

        //
        // 摘要:
        //     Asynchronously reads contiguous block of holding registers.
        //
        // 参数:
        //   slaveAddress:
        //     Address of device to read values from.
        //
        //   startAddress:
        //     Address to begin reading.
        //
        //   numberOfPoints:
        //     Number of holding registers to read.
        //
        // 返回结果:
        //     A task that represents the asynchronous read operation.
        Task<ushort[]> ReadHoldingRegistersAsync(byte slaveAddress, ushort startAddress, ushort numberOfPoints);

        //
        // 摘要:
        //     Reads contiguous block of input registers.
        //
        // 参数:
        //   slaveAddress:
        //     Address of device to read values from.
        //
        //   startAddress:
        //     Address to begin reading.
        //
        //   numberOfPoints:
        //     Number of holding registers to read.
        //
        // 返回结果:
        //     Input registers status.
        ushort[] ReadInputRegisters(byte slaveAddress, ushort startAddress, ushort numberOfPoints);

        //
        // 摘要:
        //     Asynchronously reads contiguous block of input registers.
        //
        // 参数:
        //   slaveAddress:
        //     Address of device to read values from.
        //
        //   startAddress:
        //     Address to begin reading.
        //
        //   numberOfPoints:
        //     Number of holding registers to read.
        //
        // 返回结果:
        //     A task that represents the asynchronous read operation.
        Task<ushort[]> ReadInputRegistersAsync(byte slaveAddress, ushort startAddress, ushort numberOfPoints);

        //
        // 摘要:
        //     Writes a single coil value.
        //
        // 参数:
        //   slaveAddress:
        //     Address of the device to write to.
        //
        //   coilAddress:
        //     Address to write value to.
        //
        //   value:
        //     Value to write.
        void WriteSingleCoil(byte slaveAddress, ushort coilAddress, bool value);

        //
        // 摘要:
        //     Asynchronously writes a single coil value.
        //
        // 参数:
        //   slaveAddress:
        //     Address of the device to write to.
        //
        //   coilAddress:
        //     Address to write value to.
        //
        //   value:
        //     Value to write.
        //
        // 返回结果:
        //     A task that represents the asynchronous write operation.
        Task WriteSingleCoilAsync(byte slaveAddress, ushort coilAddress, bool value);

        //
        // 摘要:
        //     Writes a single holding register.
        //
        // 参数:
        //   slaveAddress:
        //     Address of the device to write to.
        //
        //   registerAddress:
        //     Address to write.
        //
        //   value:
        //     Value to write.
        void WriteSingleRegister(byte slaveAddress, ushort registerAddress, ushort value);

        //
        // 摘要:
        //     Asynchronously writes a single holding register.
        //
        // 参数:
        //   slaveAddress:
        //     Address of the device to write to.
        //
        //   registerAddress:
        //     Address to write.
        //
        //   value:
        //     Value to write.
        //
        // 返回结果:
        //     A task that represents the asynchronous write operation.
        Task WriteSingleRegisterAsync(byte slaveAddress, ushort registerAddress, ushort value);

        //
        // 摘要:
        //     Writes a block of 1 to 123 contiguous registers.
        //
        // 参数:
        //   slaveAddress:
        //     Address of the device to write to.
        //
        //   startAddress:
        //     Address to begin writing values.
        //
        //   data:
        //     Values to write.
        void WriteMultipleRegisters(byte slaveAddress, ushort startAddress, ushort[] data);

        //
        // 摘要:
        //     Asynchronously writes a block of 1 to 123 contiguous registers.
        //
        // 参数:
        //   slaveAddress:
        //     Address of the device to write to.
        //
        //   startAddress:
        //     Address to begin writing values.
        //
        //   data:
        //     Values to write.
        //
        // 返回结果:
        //     A task that represents the asynchronous write operation.
        Task WriteMultipleRegistersAsync(byte slaveAddress, ushort startAddress, ushort[] data);

        //
        // 摘要:
        //     Writes a sequence of coils.
        //
        // 参数:
        //   slaveAddress:
        //     Address of the device to write to.
        //
        //   startAddress:
        //     Address to begin writing values.
        //
        //   data:
        //     Values to write.
        void WriteMultipleCoils(byte slaveAddress, ushort startAddress, bool[] data);

        //
        // 摘要:
        //     Asynchronously writes a sequence of coils.
        //
        // 参数:
        //   slaveAddress:
        //     Address of the device to write to.
        //
        //   startAddress:
        //     Address to begin writing values.
        //
        //   data:
        //     Values to write.
        //
        // 返回结果:
        //     A task that represents the asynchronous write operation.
        Task WriteMultipleCoilsAsync(byte slaveAddress, ushort startAddress, bool[] data);

        //
        // 摘要:
        //     Performs a combination of one read operation and one write operation in a single
        //     Modbus transaction. The write operation is performed before the read.
        //
        // 参数:
        //   slaveAddress:
        //     Address of device to read values from.
        //
        //   startReadAddress:
        //     Address to begin reading (Holding registers are addressed starting at 0).
        //
        //   numberOfPointsToRead:
        //     Number of registers to read.
        //
        //   startWriteAddress:
        //     Address to begin writing (Holding registers are addressed starting at 0).
        //
        //   writeData:
        //     Register values to write.
        ushort[] ReadWriteMultipleRegisters(byte slaveAddress, ushort startReadAddress, ushort numberOfPointsToRead, ushort startWriteAddress, ushort[] writeData);
        uint[] ReadHoldingRegisters32(byte slaveAddress, ushort startAddress, ushort numberOfPoints);

    }
}
