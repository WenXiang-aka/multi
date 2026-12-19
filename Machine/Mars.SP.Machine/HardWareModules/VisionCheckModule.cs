/************************************************************************
 * 项目名称 :  Mars.SP.Machine
 * 项目描述 :     
 * 类 名 称 :  MoveModule
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/8/12 19:19:36
 * 更新时间 :  2025/8/12 19:19:36
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.Common;
using Mars.SP.Core;
using Mars.SP.HardWare;
using Mars.SP.HardwareView.MotionCard;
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
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Xml.Serialization;

namespace Mars.SP.Machine
{
    public class VisionCheckModule : HardwareModuleBase
    {
        public VisionCheckModule()
        {
            //this.DemoUIBase = new VisionCheckModuleDemoView(this);
        }

        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new VisionCheckModuleDemoView(this);
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }
        public TrayMoveModule TrayMoveModule { get; set; } = new TrayMoveModule();
        [Persistence]
        public List<IONameAndState> BeforeCheckOutputStates { get; set; } = new List<IONameAndState>();
        public List<IONameAndState> AfterCheckOutputStates { get; set; } = new List<IONameAndState>();
        [XmlIgnore]
        protected List<(DigitalOutputBase, bool)> BeforeCheckOutputs { get; set; } = new List<(DigitalOutputBase, bool)>();

        protected List<(DigitalOutputBase, bool)> AfterCheckOutputs { get; set; } = new List<(DigitalOutputBase, bool)>();

        private MachineInitializationModule _machineInitializationModule => ModuleManager.Instance.MachineInitialization;
        private TcpClientHelper _tcpClientHelper => _machineInitializationModule.TcpClientHelper;


        public int CommandCount = 2;

        public ParamDataItenNum NGAlarmThresholdPercentage { get; set; } = new ParamDataItenNum() { Label = "NG报警阈值(%)", DecimalPlaces = 2, Value = 30, Min = 0, Max = 100 };
        public ParamDataItemString CommandStr1 { get; set; } = new ParamDataItemString() { Label = "指令1", Value = "VTFP,0" };
        public ParamDataItemString CommandStr2 { get; set; } = new ParamDataItemString() { Label = "指令2", Value = "VTFP,1" };

        public ParamDataItemString OKStr { get; set; } = new ParamDataItemString() { Label = "OK字符", Value = "1" };
        public ParamDataItemString NGStr { get; set; } = new ParamDataItemString() { Label = "NG字符", Value = "2" };
        public List<string> ReturnStrList { get; set; }

        public ParamDataItemString ReturnStr1 { get; set; } = new ParamDataItemString() { Label = "返回值1" };
        public ParamDataItemString ReturnStr2 { get; set; } = new ParamDataItemString() { Label = "返回值2" };

        public ParamDataItenNum WaitTime { get; set; } = new ParamDataItenNum() { Label = "轴到位等待时间(ms)", DecimalPlaces = 0, Value = 200 };

        [XmlIgnore]
        public List<string> RecheckFilmOffsetResultStrList = new List<string>();

        public override bool Create()
        {
            this.TrayMoveModule.TrayPointType = TrayPointType.XY;
            this.TrayMoveModule.Create();
            this.HardWaresAndParams.DevicesNameList.Add(TrayMoveModule.MotionCardName);
            this.HardWaresAndParams.DeviceComponentsNameList.AddRange(TrayMoveModule.HardWaresAndParams.DeviceComponentsNameList);
            this.HardWaresAndParams.DeviceComponentsNameList.AddRange(BeforeCheckOutputStates.Select(p => p.Name));
            this.HardWaresAndParams.DeviceComponentsNameList.AddRange(AfterCheckOutputStates.Select(p => p.Name));

            this.HardWaresAndParams.Params.Add(CommandStr1);
            this.HardWaresAndParams.Params.Add(CommandStr2);
            this.HardWaresAndParams.Params.Add(OKStr);
            this.HardWaresAndParams.Params.Add(NGStr);
            return true;
        }

        public override bool Initialize()
        {
            this.InitialParams();
            this.TrayMoveModule.Initialize();
            this.HardwareModuleBaseList.Add(this.TrayMoveModule);
            this.HardWaresAndParams.Params.AddRange(TrayMoveModule.HardWaresAndParams.Params);
            this.HardWaresAndParams.DeviceComponents.AddRange(TrayMoveModule.HardWaresAndParams.DeviceComponents);
            this.HardWaresAndParams.AxisPosCollections.AddRange(this.TrayMoveModule.HardWaresAndParams.AxisPosCollections);
            List<IDeviceComponent> deviceComponents = new List<IDeviceComponent>();
            deviceComponents.AddRange(BeforeCheckOutputs.Select(s => s.Item1));
            deviceComponents.AddRange(AfterCheckOutputs.Select(s => s.Item1));

            var distinctDeviceComponents = deviceComponents.Distinct();
            HardWaresAndParams.DeviceComponents.AddRange(distinctDeviceComponents);

            this.HardWaresAndParams.Params.Add(NGAlarmThresholdPercentage);
            this.HardWaresAndParams.Params.Add(CommandStr1);
            this.HardWaresAndParams.Params.Add(CommandStr2);
            this.HardWaresAndParams.Params.Add(OKStr);
            this.HardWaresAndParams.Params.Add(NGStr);
            this.HardWaresAndParams.Params.Add(ReturnStr1);
            this.HardWaresAndParams.Params.Add(ReturnStr2);
            this.HardWaresAndParams.Params.Add(WaitTime);
            return true;
        }

        public override bool IniHardware()
        {
            this.TrayMoveModule.Parent = this.Parent;
            this.TrayMoveModule.ManualResetEvent = this.Parent.ManualResetEvent;
            bool rtn = this.TrayMoveModule.IniHardware();

            HardwareStationBase hardwareStation = this.Parent as HardwareStationBase;
            if (hardwareStation != null)
            {
                List<IDeviceComponent> deviceComponents = hardwareStation.HardWaresAndParams.DeviceComponents.ToList();
                foreach (var item in BeforeCheckOutputStates)
                {
                    if (deviceComponents.FirstOrDefault(m => m.Name == item.Name && m is DigitalOutputBase) is DigitalOutputBase output)
                    {
                        this.BeforeCheckOutputs.Add((output, item.State));
                    }
                    else
                    {
                        return rtn;
                    }
                }

                foreach (var item in AfterCheckOutputStates)
                {
                    if (deviceComponents.FirstOrDefault(m => m.Name == item.Name && m is DigitalOutputBase) is DigitalOutputBase output)
                    {
                        this.AfterCheckOutputs.Add((output, item.State));
                    }
                    else
                    {
                        return rtn;
                    }
                }
            }

            return rtn;
        }

        public bool BeforOutPutSet()
        {
            bool rtn = true;   
            this.BeforeCheckOutputs.ForEach(m => { rtn &= m.Item1.SetOutput(m.Item2); });
            this.Parent.AddInfo($"{rtn}{this.DisplayName}光源开启！");
			return rtn;
        }

        public bool AfterOutPutSet()
        {
            bool rtn = true;
            this.AfterCheckOutputs.ForEach(m => { rtn &= m.Item1.SetOutput(m.Item2); });
			this.Parent.AddInfo($"{rtn}{this.DisplayName}光源关闭！");
			return rtn;
        }

        public bool VisionCheck(out bool isOK, out bool isOK1, out bool isOK2, int row = 1, int col = 1)
        {
            //this.TrayMoveModule.MoveToByRowAndCol();
            //Thread.Sleep(200);
            Thread.Sleep((int)this.WaitTime.Value);
            bool rtn = true;
            this.Parent.AddInfo($"{this.DisplayName},视觉检测开始:行{row},列{col}");
           
            char[] chars = new char[] { ',' };
            rtn &= this._tcpClientHelper.WriteAndReadData(this.CommandStr1.Value, out string data1);
            ReturnStr1.Value = data1;
            isOK1 = GetStringPartBySplit(data1, chars, 1) == this.OKStr.Value;


            rtn &= this._tcpClientHelper.WriteAndReadData(this.CommandStr2.Value, out string data2);
            ReturnStr2.Value = data2;
            isOK2 = GetStringPartBySplit(data2, chars, 1) == this.OKStr.Value;
            isOK = isOK1 && isOK2;

            //if (isOK1)
            {
                //logs.Add($"上角度:{strlist[2]},上距离:{strlist[3]},下角度:{strlist[4]},下距离:{strlist[5]},左角度:{strlist[6]},左距离:{strlist[7]},右角度:{strlist[8]},右距离:{strlist[9]}");
                //logs.Add("行,列,上距离, 下距离, 左距离, 右距离, 上角度, 下角度, 左角度, 右角度");
                var strs = this.GetStringListPartBySplit(data1, new char[] { ',' });
                if (strs.Count == 10)
                {
                    RecheckFilmOffsetResultStrList.Add($"{row},{col},{isOK},{isOK1},{isOK2},{strs[3]},{strs[5]},{strs[7]},{strs[9]},{strs[2]},{strs[4]},{strs[6]},{strs[8]}");
                }
                else
                {
                    RecheckFilmOffsetResultStrList.Add($"{row},{col},{isOK},{isOK1},{isOK2}");
                }
            }
            this.Parent.AddInfo($"{rtn}{this.DisplayName},视觉检测结果:行{row},列{col},结果{isOK}：1:{isOK1}，2:{isOK2}");
            return true; ;
        }

        public bool ProductListVision()
        {
            bool rtn = true;

            try
            {
                this.RecheckFilmOffsetResultStrList.Clear();
                this.StateType = StateType.Normal;
                var noRecheckProductList = this.TrayMoveModule.GetProducts();
                if (rtn) rtn &= this.BeforOutPutSet();

                for (int i = 0; i < noRecheckProductList.Count; i++)
                {
                    Product product = noRecheckProductList[i];
                    if (rtn) rtn &= TrayMoveModule.MoveToByRowAndCol(product.ColIndex, product.RowIndex);
                    Debug.WriteLine($"{rtn}MoveToByRowAndCol");
                    if (rtn)
                    {
                        rtn &= VisionCheck(out bool isOK, out bool isOK1, out bool isOK2, product.RowIndex,product.ColIndex);
                        Debug.WriteLine($"{rtn}VisionCheck");
                        product.IsBehindCheckOK = isOK;
                        product.IsBehindCheckOK1 = isOK1;
                        product.IsBehindCheckOK2 = isOK2;
                        product.IsRechecked = true;
                    }
                    else
                        return false;

                    if (this.StateType == StateType.Stoped) return false;
                }

                this.SaveAttachFilmOffsetData();
                if (rtn) rtn &= this.AfterOutPutSet();
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                rtn &= this.AfterOutPutSet();
            }
          
            return rtn;
        }

        public void SaveAttachFilmOffsetData()
        {

            string fileName = LogHelper.Path + $"{this.Parent.Name}{this.DisplayName}检测数据{DateTime.Now.ToString("MM_dd_HH_mm_ss")}.csv";
            List<string> logs = new List<string>();
            //LogOffsetStrHead = new List<string>() { };
            //logs.Add($"上角度:{strlist[2]},上距离:{strlist[3]},下角度:{strlist[4]},下距离:{strlist[5]},左角度:{strlist[6]},左距离:{strlist[7]},右角度:{strlist[8]},右距离:{strlist[9]}");
            logs.Add("行,列,总结果,结果1,结果2,上距离,下距离,左距离,右距离,上角度,下角度,左角度,右角度");
            for (int i = 0; i < this.RecheckFilmOffsetResultStrList.Count; i++)
            {
                var data = $"{this.RecheckFilmOffsetResultStrList[i]}";
                logs.Add(data);
            }

            LogHelper.WriteFile(logs, fileName);
        }

        private string GetStringPartBySplit(string str, char[] chars, int index)
        {
            string[] strings = str.Split(chars);
            if (strings.Length > index)
                return strings[index];
            return string.Empty;
        }

        private List<string> GetStringListPartBySplit(string str, char[] chars)
        {
            string[] strings = str.Split(chars);
            return strings.ToList();
        }
    }
}