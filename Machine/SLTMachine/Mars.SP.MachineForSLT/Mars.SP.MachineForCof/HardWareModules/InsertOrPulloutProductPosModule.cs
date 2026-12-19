using Mars.SP.HardWare;
using Mars.SP.HardwareView.MotionCard;
using Mars.SP.Machine;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using Microsoft.Xaml.Behaviors.Media;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mars.SP.MachineForSLT
{
    public class InsertOrPulloutProductPosModule : HardwareModuleWithMulitAxisAndCam
    {
        public InsertOrPulloutProductPosModule()
        {
            this.Name = "InsertOrPulloutProductPosModule";
            this.DisplayName = "插/拔产品位置模块";
        }

        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new InsertOrPulloutProductPosModuleDemoView(this);
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }


        public AxisPosCollectionList AxisPosCollectionList { get; set; }
        public AxisPosCollection axisPosCollection
        {
            get
            {
                return new AxisPosCollection()
                {
                    PosName = "1",
                    AxisList = new ObservableCollection<AxisPos>()
                    {
                        new AxisPos() { Axis = AxisX, AxisName = "X", Pos = 0 },
                        new AxisPos() { Axis = AxisY, AxisName = "Y", Pos = 0 },
                        new AxisPos() { Axis = AxisY, AxisName = "Z", Pos = 0 },
                        new AxisPos() { Axis = AxisR, AxisName = "Rx", Pos = 0 },
                        new AxisPos() { Axis = AxisY, AxisName = "Ry", Pos = 0 },
                        new AxisPos() { Axis = AxisR, AxisName = "Rz", Pos = 0 },
                    }
                };
            }
        }

        [Browsable(true)]
        [DisplayName("Rx轴名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetAxisNames",
            WindowTitle = "选择轴")]
        public string AxisRxName { get; set; }
        [XmlIgnore]
        public AxisBase AxisRx { get; set; }

        [Browsable(true)]
        [DisplayName("Ry轴名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetAxisNames",
            WindowTitle = "选择轴")]
        public string AxisRyName { get; set; }
        [XmlIgnore]
        public AxisBase AxisRy { get; set; }


        public AxisPosCollection SafePosxyzr { get; set; } = new AxisPosCollection() { PosName = "安全位置", AxisNum = 6 };
        public AxisPosCollection GetOrPutProductPosxyr { get; set; } = new AxisPosCollection() { PosName = "取料位置", AxisNum = 5 };
        [Browsable(true)]
        public string GetOrPutProductPosxyrName { get; set; } = "取/放料位置";

        public AxisPosCollection OutDrawerPosxy { get; set; } = new AxisPosCollection() { PosName = "退出抽屉位置", AxisNum = 2 };


        [ShowParameter(Category = CategoryCommon, Order = 1)]
        public ParamDataItenNum GetOrPutProductZHeight { get; set; } = new ParamDataItenNum() { Label = "取料Z位置", DecimalPlaces = 3 };
        [Browsable(true)]
        public string GetOrPutProductZHeightName { get; set; } = "取/放料Z位置";

        [ShowParameter(Category = CategoryCommon, Order = 2)]
        public ParamDataItenNum ProGetOrPutProductUpliftZHeight { get; set; } = new ParamDataItenNum() { Label = "取料预抬起位置", DecimalPlaces = 3 };

        [Browsable(true)]
        public string ProGetOrPutProductUpliftZHeightName { get; set; } = "取/放料预抬起位置";

        [ShowParameter(Category = CategoryCommon, Order = 3)]
        public ParamDataItenNum InsertOrPullOutProductZHeight { get; set; } = new ParamDataItenNum() { Label = "插料Z位置", DecimalPlaces = 3 };

        [Browsable(true)]
        public string InsertOrPullOutProductZHeightName { get; set; } = "插/拔料Z位置";

        [ShowParameter(Category = CategoryCommon, Order = 4)]
        public ParamDataItenNum ProInsetOrPullOuProductRelZHeight { get; set; } = new ParamDataItenNum() { Label = "插料预抬起高度", DecimalPlaces = 3 };


        [Browsable(true)]
        public string ProInsetOrPullOuProductRelZHeightName { get; set; } = "插/拔预抬起高度";

        public override bool Create()
        {
            this.AxisPosCollectionList = new AxisPosCollectionList()
            {
                PosListName = "中间路径",
                AxisPosCollections = new System.Collections.ObjectModel.ObservableCollection<AxisPosCollection>() { axisPosCollection }
            };

            SafePosxyzr.AxisList = new ObservableCollection<AxisPos>() {
                new AxisPos() { AxisName = "X", Pos = 0 },
                new AxisPos() { AxisName = "Y", Pos = 0 },
                new AxisPos() { AxisName = "Z", Pos = 0 },
                new AxisPos() { AxisName = "Rx", Pos = 0 },
                new AxisPos() { AxisName = "Ry", Pos = 0 },
                new AxisPos() { AxisName = "Rz", Pos = 0 },
            };

            GetOrPutProductPosxyr.PosName = GetOrPutProductPosxyrName;
            GetOrPutProductPosxyr.AxisList = new ObservableCollection<AxisPos>() {
                new AxisPos() { AxisName = "X", Pos = 0 },
                new AxisPos() { AxisName = "Y", Pos = 0 },
                new AxisPos() { AxisName = "Rx", Pos = 0 },
                new AxisPos() { AxisName = "Ry", Pos = 0 },
                new AxisPos() { AxisName = "Rz", Pos = 0 },
            };

            OutDrawerPosxy.AxisList = new ObservableCollection<AxisPos>() {
                new AxisPos() { AxisName = "X", Pos = 0 },
                new AxisPos() { AxisName = "Y", Pos = 0 },
            };

            GetOrPutProductZHeight.Label= GetOrPutProductZHeightName;
            ProGetOrPutProductUpliftZHeight.Label= ProGetOrPutProductUpliftZHeightName;
            InsertOrPullOutProductZHeight.Label = InsertOrPullOutProductZHeightName;
            ProInsetOrPullOuProductRelZHeight.Label = ProInsetOrPullOuProductRelZHeightName;

            return base.Create();
        }

        public override bool IniHardware()
        {
            bool rtn = base.IniHardware();
            HardwareStationBase hardwareStation = this.Parent as HardwareStationBase;
            if (hardwareStation != null && this.MotionCard != null)
            {
                CameraBaseList.Clear();
                List<DeviceBase> devices = hardwareStation.HardWaresAndParams.Devices.ToList();
                IDevice device = devices.FirstOrDefault(d => d.Name == MotionCardName);

                AxisRx = (AxisBase)MotionCard.GetAxis(AxisRxName);
                AxisRy = (AxisBase)MotionCard.GetAxis(AxisRyName);

                if (AxisRx == null || AxisRy == null )
                    throw new Exception("One or more axes are not found in the motion card.");

                this.HardWaresAndParams.DeviceComponents.Add(AxisRx);
                this.HardWaresAndParams.DeviceComponents.Add(AxisRy);
            }

            return rtn;
        }

        public override bool Initialize()
        {
            base.Initialize();

            this.CommonParamDataAndCommandItem = this.GetParamDataAndCommandItem(this._commands, this._paramItems, "通用", CategoryCommon);
            this.HardWaresAndParams.ParamDataAndCommands.Add(this.CommonParamDataAndCommandItem);

            foreach (var item in AxisPosCollectionList.AxisPosCollections)
            {
                foreach (var item1 in item.AxisList)
                {
                    if (item.AxisList.Count == 6)
                    {
                        item.AxisList[0].Axis = this.AxisX;
                        item.AxisList[1].Axis = this.AxisY;
                        item.AxisList[2].Axis = this.AxisZ;
                        item.AxisList[3].Axis = this.AxisRx;
                        item.AxisList[4].Axis = this.AxisRy;
                        item.AxisList[5].Axis = this.AxisR;
                    }
                }
            }

            SafePosxyzr.AxisList[0].Axis = this.AxisX;
            SafePosxyzr.AxisList[1].Axis = this.AxisY;
            SafePosxyzr.AxisList[2].Axis = this.AxisZ;
            SafePosxyzr.AxisList[3].Axis = this.AxisRx;
            SafePosxyzr.AxisList[4].Axis = this.AxisRy;
            SafePosxyzr.AxisList[5].Axis = this.AxisR;

            GetOrPutProductPosxyr.AxisList[0].Axis = this.AxisX;
            GetOrPutProductPosxyr.AxisList[1].Axis = this.AxisY;
            GetOrPutProductPosxyr.AxisList[2].Axis = this.AxisRx;
            GetOrPutProductPosxyr.AxisList[3].Axis = this.AxisRy;
            GetOrPutProductPosxyr.AxisList[4].Axis = this.AxisR;

            OutDrawerPosxy.AxisList[0].Axis = this.AxisX;
            OutDrawerPosxy.AxisList[1].Axis = this.AxisY;

            this.HardWaresAndParams.AxisPosCollections.Add(SafePosxyzr);
            this.HardWaresAndParams.AxisPosCollections.Add(GetOrPutProductPosxyr);
            this.HardWaresAndParams.AxisPosCollections.Add(OutDrawerPosxy);

            return true;
        }


        public bool MoveToGetOrPutProductZHeight() => this.MoveToZ(GetOrPutProductZHeight.Value);
        public bool MoveToProGetOrPutProductRelZHeight()
        {
            if (this.AxisZ.IsInPos(ProGetOrPutProductUpliftZHeight.Value, 0.5, out bool isInPos) && isInPos)
                return true;
            return this.MoveToZ(ProGetOrPutProductUpliftZHeight.Value);
        }

        public bool MoveToInsertOrPullOutProductZHeight(double offset = 0) => this.MoveToZ(InsertOrPullOutProductZHeight.Value + offset);
        public bool MoveToProInsetOrPullOuProductRelZHeight()
        {
            return this.MoveToZ(InsertOrPullOutProductZHeight + ProInsetOrPullOuProductRelZHeight.Value);
        }

        public bool MoveToSafePosxyzr()
        {
            if (SafePosxyzr.CheckAxisPosCollectionInPos(1f))
                return true;
            else return this.MoveTo(SafePosxyzr);
        }
        public bool MoveToGetOrPutProductPosxyr() => this.MoveTo(GetOrPutProductPosxyr);
        public bool MoveToOutDrawerPosxy() => this.MoveTo(OutDrawerPosxy);

        public bool MoveMidPath()
        {
            bool rtn = AxisPosCollectionList?.AxisPosCollections.Count > 0;
            foreach (var item in AxisPosCollectionList.AxisPosCollections)
            {
                if (rtn) rtn &= this.MoveTo(item);
            }

            return rtn;
        }

        [Buttonable("移动到取/放料Z位置", Category = CategoryCommon)]
        public void MoveToGetOrPutProductZHeightForBtn()
        {
            this.Reset();
            this.MoveToGetOrPutProductZHeight();
        }

        [Buttonable("移动到取/放料预抬起位置", Category = CategoryCommon)]
        public void MoveToProGetOrPutProductRelZHeightForBtn()
        {
            this.Reset();
            this.MoveToProGetOrPutProductRelZHeight();
        }

        [Buttonable("插/拔料Z位置", Category = CategoryCommon)]
        public void MoveToInsertOrPullOutProductZHeightForBtn()
        {
            this.Reset();
            this.MoveToInsertOrPullOutProductZHeight();
        }

       [Buttonable("插/拔预抬起高度", Category = CategoryCommon)]
        public void MoveToProInsetOrPullOuProductRelZHeightForBtnt()
        {
            this.Reset();
            this.MoveToProInsetOrPullOuProductRelZHeight();
        }
        
        public void MoveMidPathForBtn()
        {
            this.Reset();
            this.MoveToGetOrPutProductZHeight();
        }

    }
}
