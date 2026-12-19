/************************************************************************
 * 项目名称 :  Mars.SP.Machine
 * 项目描述 :     
 * 类 名 称 :  AttachStation
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/7/18 15:51:34
 * 更新时间 :  2025/7/18 15:51:34
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using HalconDotNet;
using Mars.SP.HardWare;
using Mars.SP.MControl.WPFControlLibrary;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Serialization;

namespace Mars.SP.Machine
{
    public class AttachStation : HardwareStationBase
    {
        public AttachStation() 
        {
            this.DemoUIBase = new AttachStationDemoView(this);
        }

        private MUserControl mUserControl;
        [XmlIgnore]
        public MUserControl MUserControl
        {
            get { return mUserControl; }
            set { UpdateProperty(ref mUserControl, value); }
        }

        private IModule _module;
        [XmlIgnore]
        public IModule Module
        {
            get { return _module; }
            set { UpdateProperty(ref _module, value); }
        }

    

        [XmlIgnore]
        public HWindow HWindow;
        private AttachModule _attachModule = new AttachModule();
        [XmlIgnore]
        public AttachModule AttachModule
        {
            get => _attachModule;
            set => UpdateProperty(ref this._attachModule, value);
        }
        public string AttachModuleName { get; set; }

        private SuckerMultiBlowChanelModule _suckerMultiBlowChanelModule = new SuckerMultiBlowChanelModule();
        [XmlIgnore]
        public SuckerMultiBlowChanelModule SuckerMultiBlowChanelModule
        {
            get => this._suckerMultiBlowChanelModule;
            set => UpdateProperty(ref this._suckerMultiBlowChanelModule, value);
        }
        public string SuckerMultiBlowChanelModuleName { get; set; }

        private FeederModule _feederModule = new FeederModule();
        [XmlIgnore]
        public FeederModule FeederModule
        {
            get => this._feederModule;
            set=> UpdateProperty(ref this._feederModule, value);
        }

        public string FeederModuleName { get; set; }
        private TrayMoveModule _trayModule = new TrayMoveModule();
        [XmlIgnore]
        public TrayMoveModule TrayMoveModule
        {
            get => this._trayModule;
            set => UpdateProperty(ref this._trayModule, value);
        }

        public ParamDataItenNum FilmFeederIndexX { get; set; } = new ParamDataItenNum() { Label = "膜供料器X索引", DecimalPlaces = 0 , Min = 1 };
        private int _filmFeederIndexX => (int)FilmFeederIndexX.Value - 1;
        public ParamDataItenNum FilmFeederIndexY { get; set; } = new ParamDataItenNum() { Label = "膜供料器Y索引", DecimalPlaces = 0, Min = 1 };
        private int _filmFeederIndexY=> (int)FilmFeederIndexY.Value - 1;
        public ParamDataItenNum ProductFeederIndexX { get; set; } = new ParamDataItenNum() { Label = "产品供料器X索引", DecimalPlaces = 0, Min = 1 };

        private int _productFeederIndexX => (int)ProductFeederIndexX.Value - 1;
        public ParamDataItenNum ProductFeederIndexY { get; set; } = new ParamDataItenNum() { Label = "产品供料器X索引", DecimalPlaces = 0 , Min = 1 };
        private int _productFeederIndexY => (int)ProductFeederIndexY.Value - 1;
        public string TrayMoveModuleName { get; set; }

        [XmlIgnore]
        public TrayModule _filmTrayModule;
        [XmlIgnore]
        public TrayModule _productTrayModule;
        private string productTrayModuleName = "ProductTray";
        private string filmTrayModuleName = "FilmTray";
        public override bool Create()
        {
            AttachModuleCreate();
            SuckerModuleCreate();
            FeederModuleCreate();
            TrayModuleCreate();
            foreach (var module in Modules)
            {
                module.Save();
            }

            base.Create();
            return true;
        }
        

        private void AttachModuleCreate()
        {
            AttachModule.Parent = this;
            AttachModule.Name = "AttachModule";
            this.AttachModuleName = "AttachModule";
            AttachModule.DisplayName = "贴附模块";
            AttachModule.UpFilmCamConverterName = "FilmUpCameraCalib";
            AttachModule.DownFilmCamConverterName = "FilmDownCameraCalib";
            AttachModule.UpProductCamConverterName = "ProductUpCameraCalib";
            AttachModule.DownFilm2UpFilmConverterName = "FilmDownCamera2FilmUpCameraCalib";
            AttachModule.DownFilm2UpProductConverterName = "FilmDownCamera2ProductUpCameraCalib";
            AttachModule.SuckerCenterPosUpFilmConverterName = "AttachSuckerCalib_FilmUpCameraCalib";
            AttachModule.SuckerCenterPosUpProductConverterName = "AttachSuckerCalib_ProductUpCameraCalib";
            AttachModule.MotionCardName = "MotionCard0";
            AttachModule.AxisXName = "贴膜X轴";
            AttachModule.AxisYName = "贴膜Y轴";
            AttachModule.AxisZName = "贴膜Z轴";
            AttachModule.AxisRName = "贴膜U轴";
            AttachModule.UpFilmCameraName = "FilmUpCamera";
            AttachModule.DownFilmCameraName = "FilmDownCamera";
            AttachModule.UpProductCameraName = "ProductUpCamera";
            AttachModule.Create();
            this.ModulesName.Add(AttachModule.Name);
            this.Modules.Add(AttachModule);
        }

        private void SuckerModuleCreate()
        {
            SuckerMultiBlowChanelModule.Parent = this;
            SuckerMultiBlowChanelModule.Name = "FilmSucker";
            this.SuckerMultiBlowChanelModuleName = "FilmSucker";
            SuckerMultiBlowChanelModule.DisplayName = "真空模块";
            SuckerMultiBlowChanelModule.SuckOutputStates = new List<IONameAndState>()
            {
                new IONameAndState(){  Name="贴膜吸头真空控制0",State= true},
                new IONameAndState(){  Name="贴膜吸头真空控制1",State= true},
                new IONameAndState(){  Name="贴膜吸头真空控制2",State= true},
                new IONameAndState(){  Name="贴膜吸头真空控制供气0",State= true},
                new IONameAndState(){  Name="贴膜吸头真空控制供气1",State= true},
                new IONameAndState(){  Name="贴膜吸头真空控制供气2",State= true}
            };

         

            SuckerMultiBlowChanelModule.SuckInputStates = new List<IONameAndState>()
            {
                new IONameAndState(){  Name="贴膜吸头真空检测0",State= true},
                new IONameAndState(){  Name="贴膜吸头真空检测1",State= true},
                new IONameAndState(){  Name="贴膜吸头真空检测2",State= true}
            };
            SuckerMultiBlowChanelModule.AnalogIONameAndStates = new List<AnalogIONameAndState>()
            {
                new AnalogIONameAndState{Name="贴膜吸头流量设定0",State=5},
                new AnalogIONameAndState{Name="贴膜吸头流量设定1",State=5},
                new AnalogIONameAndState{Name="贴膜吸头流量设定2",State=5},
            };
            SuckerMultiBlowChanelModule.ChanelNum.Value = 3;
            SuckerMultiBlowChanelModule.Create();
            this.ModulesName.Add(SuckerMultiBlowChanelModule.Name);
            this.Modules.Add(SuckerMultiBlowChanelModule);
        }

        private void FeederModuleCreate()
        {
            this.FeederModule.Parent = this;
            this.FeederModule.Name = "AttachFilmFeeder";
            this.FeederModuleName = "AttachFilmFeeder";
            this.FeederModule.DisplayName = "供料器模块";
            this.FeederModule.TrayMoveModule.Name = "FilmFeederTray";
            this.FeederModule.TrayMoveModule.MotioncardName = "MotionCard0";
            this.FeederModule.TrayMoveModule.AxisXName = "贴膜X轴";
            this.FeederModule.TrayMoveModule.AxisYName = "贴膜Y轴";

            this.FeederModule.SetOutPutGetInputModule.OutputStates =
                new List<IONameAndState>() { new IONameAndState() { Name = "贴膜通知供料器供料", State = true } };
            this.FeederModule.SetOutPutGetInputModule.InputStates =
                new List<IONameAndState>() { new IONameAndState() { Name = "贴膜供料器出料完成", State = true } };
            this.FeederModule.Create();
            this.ModulesName.Add(FeederModule.Name);
            this.Modules.Add(FeederModule);
        }

        private void TrayModuleCreate()
        {
            this.TrayMoveModule.Parent = this;
            this.TrayMoveModule.Name = "AttachProductFeeder";
            this.TrayMoveModuleName = "AttachProductFeeder";
            this.TrayMoveModule.DisplayName = "产品供料模块";
            this.TrayMoveModule.MotioncardName = "MotionCard0";
            this.TrayMoveModule.AxisXName = "移载X2轴";
            this.TrayMoveModule.AxisYName = "贴膜Y轴";
            this.TrayMoveModule.TrayPointType = TrayPointType.XY;
            this.TrayMoveModule.Create();
            this.ModulesName.Add(TrayMoveModule.Name);
            this.Modules.Add(TrayMoveModule);
        }

        public override void DoAction()
        {
            throw new NotImplementedException();
        }

        public override bool IniHardware()
        {
            this.AttachModule = this.Modules.FirstOrDefault(m => m.Name == this.AttachModuleName) as AttachModule;
            this.FeederModule = this.Modules.FirstOrDefault(m => m.Name == this.FeederModuleName) as FeederModule;
            this.TrayMoveModule = this.Modules.FirstOrDefault(m=>m.Name == this.TrayMoveModuleName) as TrayMoveModule;
            this.SuckerMultiBlowChanelModule = this.Modules.FirstOrDefault(m => m.Name == this.SuckerMultiBlowChanelModuleName) as SuckerMultiBlowChanelModule;
            return base.IniHardware();
        }
        public override bool Initialize()
        {
            this._productTrayModule = ModuleManager.Instance.GetModuleByName(productTrayModuleName) as TrayModule;
            this._filmTrayModule = ModuleManager.Instance.GetModuleByName(filmTrayModuleName) as TrayModule;
            this._feederModule.TrayMoveModule.Tray = this._filmTrayModule.Tray;
            this._trayModule.Tray = this._productTrayModule.Tray;

            _attachModule.Initialize();
            _suckerMultiBlowChanelModule.Initialize();
            _feederModule.Initialize();
            _trayModule.Initialize();
            this.HardWaresAndParams.Params.Add(FilmFeederIndexX);
            this.HardWaresAndParams.Params.Add(FilmFeederIndexY);
            this.HardWaresAndParams.Params.Add(ProductFeederIndexX);
            this.HardWaresAndParams.Params.Add(ProductFeederIndexY);

            this.AttachModule.SuckEvent += AttachModule_SuckEvent;
            this.AttachModule.BlowEvent += AttachModule_BlowEvent;

           
            return true;
        }

        private bool AttachModule_BlowEvent()
        {
            return this.SuckerMultiBlowChanelModule.Suck();
        }

        private bool AttachModule_SuckEvent()
        {
            return this.SuckerMultiBlowChanelModule.Blow(true);
        }

        public void SuckFilm()
        {
            List<double> xy = this.FeederModule.GetPos(_filmFeederIndexX, _filmFeederIndexY);
            if (xy.Count == 2)
            {
                this.AttachModule.UpTPFilmPosxyz.SetXY(xy[0], xy[1]);

                this.AttachModule.FilmTpAndSuck();
            }
           
        }

        public void Attach()
        {
            List<double> xy = this.TrayMoveModule.GetPos(_productFeederIndexX, _productFeederIndexY);
            if (xy.Count == 2)
            {
                this.AttachModule.UpTPProductPosxyz.SetXY(xy[0], xy[1]);
                this.AttachModule.FilmTpAndAttachToProduct();
            }                
        }
    }
}