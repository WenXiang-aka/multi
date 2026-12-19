/************************************************************************
 * 项目名称 :  Mars.SP.Machine
 * 项目描述 :     
 * 类 名 称 :  PointMeasureLaserModule
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/7/22 10:55:37
 * 更新时间 :  2025/7/22 10:55:37
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using HandyControl.Controls;
using Mars.SP.Common;
using Mars.SP.HardWare;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mars.SP.Machine
{
    public class PointMeasureLaserModule : HardwareModuleBase
    {
        public PointMeasureLaserModule() 
        {
            //this.DemoUIBase = new PointMeasureLaserModuleDemoView(this);
        }

        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new PointMeasureLaserModuleDemoView(this);
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }

        public TrayMoveModule TrayMoveModule { get; set; } = new TrayMoveModule();

        private PointMeasureLaserBase _laser;

        public string LaserName { get; set; }

        public ParamDataItenNum Chanel { get; set; } = new ParamDataItenNum() { Label = "通道", DecimalPlaces = 0, Value = 0 };
        public ParamDataItemInt ProgramNumber { get; set; } = new ParamDataItemInt() { Label = "程序号", Value = 0, Min = 0, Max = 7 };
        public ParamDataItenNum MeasureValue { get; set; } = new ParamDataItenNum() { Label = "测量高度", DecimalPlaces =3, Value = 0 };
        public override bool Create()
        {
            bool rtn = false;
            base.Create();
            this.TrayMoveModule.TrayPointType = TrayPointType.XY;
            this.TrayMoveModule.Create();

            this.HardWaresAndParams.DevicesNameList.Add(TrayMoveModule.MotionCardName);
            this.HardWaresAndParams.DeviceComponentsNameList.Add(TrayMoveModule.AxisXName);
            this.HardWaresAndParams.DeviceComponentsNameList.Add(TrayMoveModule.AxisYName);

            this.HardWaresAndParams.DevicesNameList.Add(LaserName);
            this.HardWaresAndParams.Params.Add(Chanel);

            return rtn;
        }

        public override bool IniHardware()
        {
            bool rtn = false;
            HardwareStationBase hardwareStation = this.Parent as HardwareStationBase;
            if (hardwareStation != null)
            {
                List<DeviceBase> devices = hardwareStation.HardWaresAndParams.Devices.ToList();
                IDevice device = devices.FirstOrDefault(d => d.Name ==  this.LaserName );
                _laser = device as PointMeasureLaserBase;
                if (_laser == null)
                    throw new ArgumentNullException(nameof(_laser), "PointMeasureLaserBase cannot be null.");
            }

            this.TrayMoveModule.Parent = this.Parent;
            this.TrayMoveModule.ManualResetEvent = this.Parent.ManualResetEvent;
            this.TrayMoveModule.IniHardware();

            return rtn;
        }

        public override bool Initialize()
        {
            this.InitialParams();
            this.TrayMoveModule.Initialize();
            this.HardwareModuleBaseList.Add(this.TrayMoveModule);

            this.HardWaresAndParams.Params.Add(Chanel);
            this.HardWaresAndParams.Params.AddRange(this.TrayMoveModule.HardWaresAndParams.Params);

            this.HardWaresAndParams.Devices.Add(_laser);
            this.HardWaresAndParams.Devices.AddRange(this.TrayMoveModule.HardWaresAndParams.Devices);

            this.HardWaresAndParams.DeviceComponents.AddRange(this.TrayMoveModule.HardWaresAndParams.DeviceComponents);

            this.HardWaresAndParams.AxisPosCollections.AddRange(this.TrayMoveModule.HardWaresAndParams.AxisPosCollections);

            return true;
        }

        public List<double> GetPos(int xNumb, int yNumb)
        {
            return this.TrayMoveModule.GetPos(xNumb, yNumb);
        }

        public bool MoveToByRowAndCol(int xNumb, int yNumb)
        {
            return this.TrayMoveModule.MoveToByRowAndCol(xNumb, yNumb);
        }

        public bool GetLaserMeaserData(int chanel, out double value)
        {
           
            if (_laser == null)
                throw new InvalidOperationException("Laser is not initialized.");
            return _laser.GetSingleData(chanel, out value);
        }

        public bool ClearLaserMeaserData(int chanel)
        {
            if (_laser == null)
                throw new InvalidOperationException("Laser is not initialized.");
            return _laser.ClearData((int)chanel);
        }

        public bool GetExTriggerMeasureData(out double value)
        {
            return GetLaserMeaserData((int)EChanel.Ex, out value);
        }

        public bool ClearExTriggerMeasureData()
        {
           return this.ClearLaserMeaserData((int)EChanel.Ex);
        }

        public bool GetContinuousTriggerMeasureData(out double value)
        {
            return GetLaserMeaserData((int)EChanel.Contiouns, out value);
        }

        private List<double> doubles;
        public bool ProductListPointMeasureLaser()
        {
            bool rtn = true;

            try
            {
                this.StateType =  Core.StateType.Normal;
                doubles = new List<double>();
                var noMeasureProductList = this.TrayMoveModule.GetProducts(true);
                for (int i = 0; i < noMeasureProductList.Count; i++)
                {
                    Product product = noMeasureProductList[i];
                    if (rtn) rtn &= TrayMoveModule.MoveToByRowAndCol(product.ColIndex, product.RowIndex);
                    Debug.WriteLine($"{rtn}MoveToByRowAndCol");
                    if (rtn)
                    {
                        rtn &= this.GetLaserMeaserData((int)this.Chanel.Value, out double value);;
                        product.LaserMeasureData = value;
                        doubles.Add(value);
                        Debug.WriteLine($"{rtn}GetLaserMeaserData");
                    }
                    else
                        return false;

                    if (this.StateType == Core.StateType.Stoped) return false;
                }

                this.SaveLaserMeasureData(this.TrayMoveModule.Tray);

            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
            }

            return rtn;
        }

        public void SaveLaserMeasureData(Tray tray)
        {

            string fileName = LogHelper.Path + $"激光测高数据{DateTime.Now.ToString("MM_dd_HH_mm_ss")}.csv";
            List<string> logs = new List<string>();
            //LogOffsetStrHead = new List<string>() { };
            //logs.Add($"上角度:{strlist[2]},上距离:{strlist[3]},下角度:{strlist[4]},下距离:{strlist[5]},左角度:{strlist[6]},左距离:{strlist[7]},右角度:{strlist[8]},右距离:{strlist[9]}");

            if (!File.Exists(fileName))
            {
                //logs.Add("行,列,是否有料,是否异常,预检完成,预检OK,预检OK1,预检OK2,贴膜完成,复检完成,复检OK,复检OK1,复检OK2,是否取出,是否更换OK");
            }

            if (tray?.Products?.Count > 0)
            {
                for (int i = 0; i < tray.YNumb.Value; i++)
                {
                    string str = string.Empty;
                    for (int j = 0; j < tray.XNumb.Value; j++)
                    {
                        var product = tray.Products.FirstOrDefault(p => p.RowIndex == (i+1) && p.ColIndex == (j+1));
                        if (product != null)
                        {
                            str += $"{product.LaserMeasureData},";
                            
                        }
                    }

                    logs.Add(str);
                }


                LogHelper.WriteFile(logs, fileName);
            }
        }

        public bool SetHardWareParam()
        {
           return this._laser.SetProgramNo(this.ProgramNumber.Value);
        }

        //控制器设置
        public enum EChanel
        {
            Ex = 0,
            Contiouns = 1,
        }
    }
}