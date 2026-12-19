/************************************************************************
 * 项目名称 :  Mars.SP.Machine
 * 项目描述 :     
 * 类 名 称 :  MachineParamModule
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/8/12 9:37:13
 * 更新时间 :  2025/8/12 9:37:13
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.Common;
using Mars.SP.HardWare;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using Mars.SP.MControl.WPFUserControlLibrary;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using Unity.Injection;

namespace Mars.SP.Machine
{
    public class MachineParamModule : HardwareModuleBase
    {
        public MachineParamModule() { }

        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new MachineParamModuleDemoView(this);
                UpdateProperty(nameof(StationParamManageUser));
                this.GetStationParamsItemByAuthor();
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }
        public string SaveDataFilePath { get; set; } = "D://SScionData//";
        public string SaveImgFilePath
        {
            get
            {
                string path = Path.Combine(SaveDataFilePath + "Img//");
                if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                return path;
            }
        }

        public override bool IniHardware()
        {
            return true;
        }

        public override bool Initialize()
        {
            this.InitialParams();
            return true;
        }

        #region Yield
        public ObservableCollection<ParamDataItem> YieldItemCollection
        {
            get
            {
                return new ObservableCollection<ParamDataItem>()
                {
                    Yields,
                    OKYields,
                    NGYields,

                    PrevCheckYields,
                    PrevCheckOKYields,
                    PrevCheckNGYields,

                    ReCheckYields,
                    ReCheckOKYields,
                    ReCheckNGYields,

                    AttachYields,
                    ExceptYields,
                    OKRata,
                    PrevCheckOKRata,
                    ReCheckOKRata,

                    AttachFilmAverageTime
                };
            }
        }

        public void YieldReset()
        {
            Yields.Value = 0;
            OKYields.Value = 0;
            NGYields.Value = 0;

            PrevCheckYields.Value = 0;
            PrevCheckOKYields.Value = 0;
            PrevCheckNGYields.Value = 0;

            ReCheckYields.Value = 0;
            ReCheckOKYields.Value = 0;
            ReCheckNGYields.Value = 0;
            AttachYields.Value = 0;
            ExceptYields.Value = 0;
            OKRata.Value = 0;
            PrevCheckOKRata.Value = 0;
            ReCheckOKRata.Value = 0;
            AttachFilmAverageTime.Value = 0;
        }

        public ParamDataItenNum Yields { get; set; } = new ParamDataItenNum() { Name = "Yields", Label = "总产量", Value = 0, Min = 0, Max = 10000000, DecimalPlaces = 0, IsReadOnly = true };
        public ParamDataItenNum OKYields { get; set; } = new ParamDataItenNum() { Name = "OKYields", Label = "OK数量", Value = 0, Min = 0, Max = 10000000, DecimalPlaces = 0, IsReadOnly = true };
        public ParamDataItenNum NGYields { get; set; } = new ParamDataItenNum() { Name = "NGYields", Label = "NG数量", Value = 0, Min = 0, Max = 10000000, DecimalPlaces = 0, IsReadOnly = true };
        public ParamDataItenNum PrevCheckYields { get; set; } = new ParamDataItenNum() { Label = "预检数量", Value = 0, Min = 0, Max = 10000000, DecimalPlaces = 0, IsReadOnly = true };
        public ParamDataItenNum PrevCheckOKYields { get; set; } = new ParamDataItenNum() { Label = "预检OK数量", Value = 0, Min = 0, Max = 10000000, DecimalPlaces = 0, IsReadOnly = true };
        public ParamDataItenNum PrevCheckNGYields { get; set; } = new ParamDataItenNum() { Label = "预检NG数量", Value = 0, Min = 0, Max = 10000000, DecimalPlaces = 0, IsReadOnly = true };
        public ParamDataItenNum ReCheckYields { get; set; } = new ParamDataItenNum() { Label = "复检数量", Value = 0, Min = 0, Max = 10000000, DecimalPlaces = 0, IsReadOnly = true };
        public ParamDataItenNum ReCheckOKYields { get; set; } = new ParamDataItenNum() { Label = "复检OK数量", Value = 0, Min = 0, Max = 10000000, DecimalPlaces = 0, IsReadOnly = true };
        public ParamDataItenNum ReCheckNGYields { get; set; } = new ParamDataItenNum() { Label = "复检NG数量", Value = 0, Min = 0, Max = 10000000, DecimalPlaces = 0, IsReadOnly = true };
        public ParamDataItenNum AttachYields { get; set; } = new ParamDataItenNum() { Label = "贴膜数量", Value = 0, Min = 0, Max = 10000000, DecimalPlaces = 0, IsReadOnly = true };
        public ParamDataItenNum ExceptYields { get; set; } = new ParamDataItenNum() { Label = "异常数量", Value = 0, Min = 0, Max = 10000000, DecimalPlaces = 0, IsReadOnly = true };
        public ParamDataItenNum OKRata { get; set; } = new ParamDataItenNum() { Label = "良率(%)", Value = 0, Min = 0, Max = 10000000, DecimalPlaces = 2, IsReadOnly = true };
        public ParamDataItenNum PrevCheckOKRata { get; set; } = new ParamDataItenNum() { Label = "预检良率(%)", Value = 0, Min = 0, Max = 10000000, DecimalPlaces = 2, IsReadOnly = true };
        public ParamDataItenNum ReCheckOKRata { get; set; } = new ParamDataItenNum() { Label = "复检良率(%)", Value = 0, Min = 0, Max = 10000000, DecimalPlaces = 2, IsReadOnly = true };
        public ParamDataItenNum AttachFilmAverageTime { get; set; } = new ParamDataItenNum() { Label = "贴膜平均时间(s)", Value = 0, Min = 0, Max = 10000000, DecimalPlaces = 2, IsReadOnly = true };

        #endregion

        private EnumUser _stationParamManageUser = EnumUser.Administrator;
        public EnumUser StationParamManageUser
        {
            get => this._stationParamManageUser;
            set 
            {
                //bool isChanged = this._stationParamManageUser != value;
                UpdateProperty(ref this._stationParamManageUser, value);
                //GetStationParamsItemByAuthor();
            }
        }

        public ObservableCollection<StationComParamsAndPosParamsItem> StationComParamsAndPosParamsItems { get; set; } = new ObservableCollection<StationComParamsAndPosParamsItem>();

        public void GetStationParamsItemByAuthor()
        {
            var list = StationsParamManager.Instance.GetStationParamsItemByAuthor(AuthorityManager.Instance.CurrentUser);
            StationComParamsAndPosParamsItems.Clear();
            if (list != null)
            {
                foreach (var item in list)
                {
                    StationComParamsAndPosParamsItem paramsItem = new StationComParamsAndPosParamsItem();
                    paramsItem.Name = item.Name;
                    foreach (var param in item.StationParamList)
                    {
                        if (param is StationCommonParam p)
                        {
                            paramsItem.StationCommonParams.Add(p.Value);
                        }
                        if (param is StationAxisPosParam p1)
                        {
                            paramsItem.StationAxisPosParams.Add(p1.Value);
                        }
                    }

                    StationComParamsAndPosParamsItems.Add(paramsItem);
                }
            }
    
        }
    }
}