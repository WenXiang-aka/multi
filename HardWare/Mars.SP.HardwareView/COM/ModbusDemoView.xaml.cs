using Mars.SP.HardWare.COM;
using Mars.SP.MControl;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Mars.SP.HardwareView
{
    /// <summary>
    /// ModbusDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class ModbusDemoView
    {
        private bool _isConnected = false;

        public ObservableCollection<CoilData> CoilsData { get; set; }

        public ObservableCollection<CoilData> InputsData { get; set; }
        public ObservableCollection<HoldingRegisterData> HoldingsData { get; set; }
        public ObservableCollection<HoldingRegisterData> InputsRegisterData { get; set; }
        public ModbusDemoView()
        {
            InitializeComponent();
            this.DataContext = this;
            CoilsData = new ObservableCollection<CoilData>();
            InputsData = new ObservableCollection<CoilData>();
            HoldingsData = new ObservableCollection<HoldingRegisterData>();
            InputsRegisterData = new ObservableCollection<HoldingRegisterData>();
            dgCoils.ItemsSource = CoilsData;
            dgHoldings.ItemsSource = HoldingsData;
            dgInputs.ItemsSource = InputsData;
            dgInputRegisters.ItemsSource = InputsRegisterData;
        }


        private NModbusBase _modbusBase;
        public ModbusDemoView(NModbusBase modbusBase):this()
        {
            _modbusBase = modbusBase;
        }


        private void ConnectBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                this._modbusBase.Initialize();
                _isConnected = true;
                AddLog($"连接成功: ");
            }, "", true);
        }

        private void DisConnectBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                this._modbusBase.Close();
                _isConnected = false;
                AddLog("连接已断开");
            }, "", true);
        }


        private async void BtnReadCoils_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateConnection() || !ValidateInputs(txtCoilSlave, txtCoilStart, txtCoilCount))
                return;

            byte slaveId = byte.Parse(txtCoilSlave.Text);
            ushort startAddress = ushort.Parse(txtCoilStart.Text);
            ushort numPoints = ushort.Parse(txtCoilCount.Text);

            try
            {
                bool[] coils = await Task.Run(() =>
                {
                    this._modbusBase.SlaveID = slaveId;
                    return this._modbusBase.ReadCoils(startAddress, numPoints);
                });

                UpdateCoilsData(coils, startAddress);
                AddLog($"成功读取{numPoints}个线圈状态");
            }
            catch (Exception ex)
            {
                AddLog($"读取线圈错误: {ex.Message}");
            }
        }

        private async void BtnWriteCoil_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateConnection() || !ValidateInputs(txtCoilSlave, txtCoilStart))
                return;

            byte slaveId = byte.Parse(txtCoilSlave.Text);
            ushort address = ushort.Parse(txtCoilStart.Text);
            bool value = true; // 默认写入true

            try
            {
                this._modbusBase.SlaveID= slaveId;
                await Task.Run(() => this._modbusBase.WriteSingleCoil(address, value));
                AddLog($"线圈{address}写入成功: {value}");
            }
            catch (Exception ex)
            {
                AddLog($"写入线圈错误: {ex.Message}");
            }
        }
        private async void BtnWriteHolding_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateConnection() || !ValidateInputs(txtHoldingSlave, txtHoldingStart))
                return;

            byte slaveId = byte.Parse(txtHoldingSlave.Text);
            ushort address = ushort.Parse(txtHoldingStart.Text);
            ushort value = 1234; // 示例值

            try
            {
                this._modbusBase.SlaveID = slaveId;
                await Task.Run(() => this._modbusBase.WriteSingleRegister(address, value));
                AddLog($"寄存器{address}写入成功: {value}");
            }
            catch (Exception ex)
            {
                AddLog($"写入寄存器错误: {ex.Message}");
            }
        }

        private async void BtnReadHoldings_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateConnection() || !ValidateInputs(txtHoldingSlave, txtHoldingStart, txtHoldingCount))
                return;

            byte slaveId = byte.Parse(txtHoldingSlave.Text);
            ushort startAddress = ushort.Parse(txtHoldingStart.Text);
            ushort numPoints = ushort.Parse(txtHoldingCount.Text);

            try
            {
                this._modbusBase.SlaveID = slaveId;
                ushort[] holdings = await Task.Run(() =>
                    this._modbusBase.ReadHoldingRegisters(startAddress, numPoints));

                UpdateHoldingsData(holdings, startAddress);
                AddLog($"成功读取{numPoints}个保持寄存器");
            }
            catch (Exception ex)
            {
                AddLog($"读取保持寄存器错误: {ex.Message}");
            }
        }


        
        private bool ValidateConnection()
        {
            if (!_isConnected)
            {
                AddLog("请先建立连接");
                return false;
            }
            return true;
        }

        private void AddLog(string message)
        {
            Dispatcher.Invoke(() =>
            {
                txtLog.AppendText($"{DateTime.Now:HH:mm:ss} - {message}\n");
                txtLog.ScrollToEnd();
            });
        }

        private bool ValidateInputs(params System.Windows.Controls.TextBox[] textBoxes)
        {
            foreach (var textBox in textBoxes)
            {
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    AddLog($"请输入{textBox.Name}的值");
                    return false;
                }
            }
            return true;
        }

        private void UpdateCoilsData(bool[] coils, ushort startAddress)
        {
            Dispatcher.Invoke(() =>
            {
                CoilsData.Clear();
                for (int i = 0; i < coils.Length; i++)
                {
                    CoilsData.Add(new CoilData
                    {
                        Address = (ushort)(startAddress + i),
                        Value = coils[i]
                    });
                }
            });
        }

        private void UpdateInputsData(bool[] coils, ushort startAddress)
        {
            Dispatcher.Invoke(() =>
            {
                InputsData.Clear();
                for (int i = 0; i < coils.Length; i++)
                {
                    InputsData.Add(new CoilData
                    {
                        Address = (ushort)(startAddress + i),
                        Value = coils[i]
                    });
                }
            });
        }

        private void UpdateHoldingsData(ushort[] holdings, ushort startAddress)
        {
            Dispatcher.Invoke(() =>
            {
                HoldingsData.Clear();
                for (int i = 0; i < holdings.Length; i++)
                {
                    HoldingsData.Add(new HoldingRegisterData
                    {
                        Address = (ushort)(startAddress + i),
                        DecimalValue = holdings[i]
                    });
                }
            });
        }

        private void UpdateInputsRegisterData(ushort[] holdings, ushort startAddress)
        {
            Dispatcher.Invoke(() =>
            {
                InputsRegisterData.Clear();
                for (int i = 0; i < holdings.Length; i++)
                {
                    InputsRegisterData.Add(new HoldingRegisterData
                    {
                        Address = (ushort)(startAddress + i),
                        DecimalValue = holdings[i]
                    });
                }
            });
        }

        private async void BtnWriteMultiCoils_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateConnection() || !ValidateInputs(txtCoilSlave, txtCoilStart, txtCoilCount))
                return;

            byte slaveId = byte.Parse(txtCoilSlave.Text);
            ushort startAddress = ushort.Parse(txtCoilStart.Text);
            ushort numPoints = ushort.Parse(txtCoilCount.Text);
            bool[] bools = new bool[numPoints];
            try
            {
                this._modbusBase.SlaveID = slaveId;
                await Task.Run(() =>
                    this._modbusBase.WriteMultipleCoils(startAddress, bools));


                AddLog($"成功写入{numPoints}个线圈状态");

                foreach (var item in CoilsData)
                {
                    item.Value = false;
                }
            }
            catch (Exception ex)
            {
                AddLog($"写入线圈错误: {ex.Message}");
            }
        }

        private async void BtnWriteMultiHoldings_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateConnection() || !ValidateInputs(txtHoldingSlave, txtHoldingStart, txtHoldingCount))
                return;

            byte slaveId = byte.Parse(txtHoldingSlave.Text);
            ushort startAddress = ushort.Parse(txtHoldingStart.Text);
            ushort numPoints = ushort.Parse(txtHoldingCount.Text);
            ushort[] ushorts = new ushort[numPoints];
            try
            {
                this._modbusBase.SlaveID = slaveId;
                await Task.Run(() =>
                    this._modbusBase.WriteMultipleRegisters(startAddress, ushorts));

                AddLog($"成功写入{numPoints}个保持寄存器");
                foreach (var item in this.HoldingsData)
                {
                    item.DecimalValue = 0;
                }
            }
            catch (Exception ex)
            {
                AddLog($"写入保持寄存器错误: {ex.Message}");
            }
        }

        private async void BtnReadInputs_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateConnection() || !ValidateInputs(txtInputSlave, txtInputStart, txtInputCount))
                return;

            byte slaveId = byte.Parse(txtInputSlave.Text);
            ushort startAddress = ushort.Parse(txtInputStart.Text);
            ushort numPoints = ushort.Parse(txtInputCount.Text);

            try
            {
                this._modbusBase.SlaveID = slaveId;
                bool[] inputs = await Task.Run(() =>
                    this._modbusBase.ReadInputs(startAddress, numPoints));

                UpdateInputsData(inputs, startAddress);
                AddLog($"成功读取{numPoints}个输入寄存器状态");
            }
            catch (Exception ex)
            {
                AddLog($"读取输入寄存器错误: {ex.Message}");
            }
        }

       
        private async void btnReadRegisterInputs_Click(object sender, RoutedEventArgs e)
        {

            if (!ValidateConnection() || !ValidateInputs(txtInputSlave, txtInputStart, txtInputCount))
                return;

            byte slaveId = byte.Parse(txtInputSlave.Text);
            ushort startAddress = ushort.Parse(txtInputStart.Text);
            ushort numPoints = ushort.Parse(txtInputCount.Text);

            try
            {
                this._modbusBase.SlaveID = slaveId;
                ushort[] inputs = await Task.Run(() =>
                    this._modbusBase.ReadInputRegisters(startAddress, numPoints));

                UpdateInputsRegisterData(inputs, startAddress);
                AddLog($"成功读取{numPoints}个输入寄存器状态");
            }
            catch (Exception ex)
            {
                AddLog($"读取输入寄存器错误: {ex.Message}");
            }
        }
    }


    public class CoilData
    {
        public ushort Address { get; set; }
        public bool Value { get; set; }
        public string Status => Value ? "ON" : "OFF";
        public bool IsChecked { get; set; }
    }

    public class HoldingRegisterData
    {
        public ushort Address { get; set; }
        public ushort DecimalValue { get; set; }
        public string HexValue => $"0x{DecimalValue:X4}";
        public string BinaryValue => Convert.ToString(DecimalValue, 2).PadLeft(16, '0');
    }
}
