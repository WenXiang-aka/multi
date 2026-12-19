/************************************************************************
 * 项目名称 :  Mars.SP.Machine
 * 项目描述 :     
 * 类 名 称 :  SuckerModuleThreeBlowChanel
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/7/16 15:35:32
 * 更新时间 :  2025/7/16 15:35:32
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.Common;
using Mars.SP.Core;
using Mars.SP.HardWare;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;
using static MaterialDesignThemes.Wpf.Theme.ToolBar;

namespace Mars.SP.Machine
{
    public class SuckerMultiBlowChanelModule : SuckerModule
    {
        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new SuckerMultiBlowChanelModuleDemoView(this);
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }
        [Persistence]
        public ParamDataItenNum ChanelNum { get; set; } = new ParamDataItenNum() { Label = "通道数量", DecimalPlaces = 0 };
        [Persistence]
        public ObservableCollection<BlowChanel> BlowChanels { get; set; }= new ObservableCollection<BlowChanel>();
        [Persistence]
        public List<AnalogIONameAndState> AnalogIONameAndStates { get; set; } = new List<AnalogIONameAndState>();

        [XmlIgnore]
        public List<(AnalogOutputBase, double)> BlowFlowAnalogList { get; set; } = new List<(AnalogOutputBase, double)>();

        public List<List<IONameAndState>> StopSuckOutputStatesList { get; set; } = new List<List<IONameAndState>>();

        protected List<List<(DigitalOutputBase, bool)>> StopSuckOutputsList { get; set; } = new List<List<(DigitalOutputBase, bool)>>();
        public override bool Create()
        {
            BlowChanels = new ObservableCollection<BlowChanel>();

            if (ChanelNum.Value != StopSuckOutputStatesList.Count) throw new Exception("多路停止IO数量和通道数量不一致！");
            for (int i = 0; i < ChanelNum.Value; i++)
            {
                BlowChanels.Add(new BlowChanel()
                {
                    BlowStartTime = new ParamDataItenNum() { Label = $"通道{i}开始时间(ms)", DecimalPlaces = 3 },
                    BlowEndTime = new ParamDataItenNum() { Label = $"通道{i}结束时间(ms)", DecimalPlaces = 3 },
                    BlowFlow = new ParamDataItenNum() { Label = $"通道{i}流量", DecimalPlaces = 1 },
                    Index = new ParamDataItenNum() { Label = "顺序", DecimalPlaces = 1 }
                });
            }
          
            this.HardWaresAndParams.DeviceComponentsNameList.AddRange(this.AnalogIONameAndStates.Select(p => p.Name));
            return base.Create();
        }
        public override bool IniHardware()
        {
            HardwareStationBase hardwareStation = this.Parent as HardwareStationBase;
            bool result = false;
            if (hardwareStation != null)
            {
                List<IDeviceComponent> deviceComponents = hardwareStation.HardWaresAndParams.DeviceComponents.ToList();
                for (int i = 0; i < AnalogIONameAndStates.Count; i++)
                {
                    var item= AnalogIONameAndStates[i];
                    double value = 0;
                    if (i < BlowChanels.Count)
                    {
                        value = BlowChanels[i].BlowFlow.Value;
                    }

                    if (deviceComponents.FirstOrDefault(m => m.Name == item.Name && m is AnalogOutputBase) is AnalogOutputBase output)
                    {
                        this.BlowFlowAnalogList.Add((output, value));
                    }
                    else
                    {
                        return result;
                    }
                }

                for (int i = 0; i < StopSuckOutputStatesList.Count; i++)
                {
                    List<(DigitalOutputBase, bool)> values = new List<(DigitalOutputBase, bool)>();
                    var stopSuckOutputStates = StopSuckOutputStatesList[i];
                    for (int j = 0; j < stopSuckOutputStates.Count; j++)
                    {
                        var stopSuckOutputState= stopSuckOutputStates[j];
                        if (deviceComponents.FirstOrDefault(m => m.Name == stopSuckOutputState.Name && m is DigitalOutputBase) is DigitalOutputBase output)
                        {
                            values.Add((output, stopSuckOutputState.State));
                        }
                        else
                        {
                            return result;
                        }

                    }

                    this.StopSuckOutputsList.Add(values);
                }
            }

            result = base.IniHardware();
            return result;
        }

        public override bool Initialize()
        {
            this.InitialParams();
            bool rtn = base.Initialize();


            foreach (var item in BlowChanels)
            {
                this.HardWaresAndParams.Params.Add(item.BlowStartTime);
                this.HardWaresAndParams.Params.Add(item.BlowEndTime);
                this.HardWaresAndParams.Params.Add(item.BlowFlow);
            }

            HardWaresAndParams.DeviceComponents.AddRange(BlowFlowAnalogList.Select(b => b.Item1));
            return rtn;
        }

        public override bool Blow(bool isStop, bool value)
        {
            this.WaitOne();
            if (this.StateType == StateType.Stoped) return false;

            if (!isStop) return base.Blow(isStop, value);

            if (this.BlowChanels.Count == this.BlowOutputs.Count)
            {
                //var orderBlowChanels = this.BlowChanels.OrderBy(b => b.Index);
                foreach (var item in BlowChanels)
                {
                    item.IsOpen = false;
                    item.IsOpenedAndClosed = false;
                }

                double valuedouble = this.BlowChanels.Max(b => b.BlowEndTime.Value);
                Stopwatch sw = Stopwatch.StartNew();
                if (this.BlowChanels.Count == this.StopSuckOutputsList.Count)
                {
                    while (true)
                    {
                        for (int i = 0; i < BlowChanels.Count; i++)
                        {
                            BlowChanel blowChanel = BlowChanels[i];
                            var blowOutput = this.BlowOutputs[i];
                            double startTime = BlowChanels[i].BlowStartTime.Value;
                            double endTime = BlowChanels[i].BlowEndTime.Value;
                            List<(DigitalOutputBase, bool)> stopOutputs = StopSuckOutputsList[i];
                            if (sw.ElapsedMilliseconds > startTime && !blowChanel.IsOpen)
                            {
                                blowChanel.IsOpen = true;
                                this.SetOutPutsWaitInputs(stopOutputs, new List<(DigitalInputBase, bool)>(), false, 0);
                                blowOutput.Item1.SetOutput(blowOutput.Item2);
                                Debug.WriteLine($"{blowOutput.Item1.Name}时刻{sw.ElapsedMilliseconds}:{blowOutput.Item2}");
                            }

                            if (sw.ElapsedMilliseconds > endTime && blowChanel.IsOpen && !blowChanel.IsOpenedAndClosed)
                            {
                                blowOutput.Item1.SetOutput(!blowOutput.Item2);
                                Debug.WriteLine($"{blowOutput.Item1.Name}时刻{sw.ElapsedMilliseconds}:{!blowOutput.Item2}");
                                blowChanel.IsOpenedAndClosed = true;
                            }
                        }

                        Thread.Sleep(0);
                        if (sw.ElapsedMilliseconds > valuedouble)
                        {
                            for (int i = 0; i < BlowChanels.Count; i++)
                            {
                                BlowChanel blowChanel = BlowChanels[i];
                                var blowOutput = this.BlowOutputs[i];
                                if (!blowChanel.IsOpenedAndClosed)
                                {
                                    blowOutput.Item1.SetOutput(!blowOutput.Item2);
                                    Debug.WriteLine($"最终{blowOutput.Item1.Name}时刻{sw.ElapsedMilliseconds}:{!blowOutput.Item2}");
                                }
                            }


                            break;
                        }

                    }
                }
           
            }
            return true;
        }

        public bool BlowChannel(List<int> channelIndexList, bool isBlow)
        {
            bool rtn = true;
            this.WaitOne();
            if (this.StateType == StateType.Stoped) return false;

            int maxIndex = channelIndexList.Max();
            int minIndex = channelIndexList.Min();
            if (StopSuckOutputsList.Count == this.BlowOutputs.Count &&
                minIndex >= 0 && maxIndex < this.BlowOutputs.Count)
            {
                for (int i = 0; i < channelIndexList.Count; i++)
                {
                    int channelIndex = channelIndexList[i];
                    var blowOutput = this.BlowOutputs[channelIndex];
                    if (isBlow)
                    {

                        List<(DigitalOutputBase, bool)> stopOutputs = StopSuckOutputsList[channelIndex];
                        if (rtn) rtn &= this.SetOutPutsWaitInputs(stopOutputs, new List<(DigitalInputBase, bool)>(), false, 0);
                        if (rtn) rtn &= blowOutput.Item1.SetOutput(blowOutput.Item2);
                    }
                    else
                    {
                        if (rtn) rtn &= blowOutput.Item1.SetOutput(!blowOutput.Item2);
                    }
                }
            }
            else rtn = false;

            return rtn;
        }

        //public override bool Load(string path)
        //{
        //    bool rtn = false;
        //    SuckerMultiBlowChanelModule module = SerializeHelper.Load(this, path);
        //    CloneHelper.MapProperties(module, this, typeof(PersistenceAttribute));
        //    this.IniHardware();
        //    this.Initialize();
        //    return rtn;
        //}

        public bool SetBlowFlowAnalogValue()
        {
            bool rtn = true;
            for (int i = 0; i < this.BlowFlowAnalogList.Count; i++)
            {
                var blowChanel = this.BlowFlowAnalogList[i].Item1;
                rtn &= blowChanel.SetOutput(BlowChanels[i].BlowFlow.Value);
            }

            return rtn;
        }

        public bool SetHardWareParam()
        {
            return SetBlowFlowAnalogValue();
        }
    }

    public class BlowChanel
    {
        public ParamDataItenNum BlowStartTime { get; set; }
        public ParamDataItenNum BlowEndTime { get; set; }
        public ParamDataItenNum BlowFlow {  get; set; }
        public ParamDataItenNum Index { get; set; }

        public bool IsOpen { get; set; }

        public bool IsOpenedAndClosed { get; set; }
    }
}