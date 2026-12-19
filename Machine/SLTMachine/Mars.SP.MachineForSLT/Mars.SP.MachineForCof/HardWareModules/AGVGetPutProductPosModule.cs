using Mars.SP.HardWare;
using Mars.SP.HardwareView.MotionCard;
using Mars.SP.Machine;
using Mars.SP.MControl;
using System.Collections.ObjectModel;
using System.Xml.Serialization;

namespace Mars.SP.MachineForSLT
{
    public class AGVGetPutProductPosModule : HardwareModuleWithMulitAxisAndCam
    {
        public AGVGetPutProductPosModule()
        {
            Name = "AGVGetPutProductPosModule";
            DisplayName = "AGV取放产品位置模块";
        }

        private DemoUIBase _demoUIBase;

        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                {
                    _demoUIBase = new AGVGetPutProductPosModuleDemoView(this);
                }

                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }

        public AxisPosCollection SafePosxyzr { get; set; } = new AxisPosCollection() { PosName = "安全位置", AxisNum = 3 };

        public AxisPosCollection PutProductPosxyr { get; set; } = new AxisPosCollection() { PosName = "固定放料位置", AxisNum = 3 };

        public AxisPosCollection ScanCodeCamPosxyz { get; set; } = new AxisPosCollection() { PosName = "扫码拍照位置", AxisNum = 3 };

        [ShowParameter(Category = CategoryCommon, Order = 2)]
        public ParamDataItenNum GetProductZPreClampPos { get; set; } = new ParamDataItenNum() { Label = "取料预夹紧Z位置", DecimalPlaces = 3 };

        [ShowParameter(Category = CategoryCommon, Order = 3)]
        public ParamDataItenNum GetProductZClampPos { get; set; } = new ParamDataItenNum() { Label = "取料夹紧Z位置", DecimalPlaces = 3 };

        [ShowParameter(Category = CategoryCommon, Order = 4)]
        public ParamDataItenNum PutProductZPos { get; set; } = new ParamDataItenNum() { Label = "放料Z位置", DecimalPlaces = 3 };

        [ShowParameter(Category = CategoryCommon, Order = 5)]
        public ParamDataItenNum PutOffsetX { get; set; } = new ParamDataItenNum() { Label = "固定放料补偿X", DecimalPlaces = 3 };

        [ShowParameter(Category = CategoryCommon, Order = 6)]
        public ParamDataItenNum PutOffsetY { get; set; } = new ParamDataItenNum() { Label = "固定放料补偿Y", DecimalPlaces = 3 };
        [ShowParameter(Category = CategoryCommon, Order = 7)]
        public ParamDataItenNum GetOffsetX { get; set; } = new ParamDataItenNum() { Label = "固定取料补偿X", DecimalPlaces = 3 };

        [ShowParameter(Category = CategoryCommon, Order = 8)]
        public ParamDataItenNum GetOffsetY { get; set; } = new ParamDataItenNum() { Label = "固定取料补偿Y", DecimalPlaces = 3 };

        public override bool Create()
        {
            base.Create();
            EnsureAxisPosData();
            SafePosxyzr.ProMoveCheckEvent -= SafePosxyzr_ProMoveCheckEvent;
            SafePosxyzr.ProMoveCheckEvent += SafePosxyzr_ProMoveCheckEvent;
            ScanCodeCamPosxyz.ProMoveCheckEvent -= SafePosxyzr_ProMoveCheckEvent;
            ScanCodeCamPosxyz.ProMoveCheckEvent += SafePosxyzr_ProMoveCheckEvent;
            return true;
        }

        private bool SafePosxyzr_ProMoveCheckEvent()
        {
            return true;
            //bool rtn = GantryGripperModule.RetractAllCylinder();
            //if (rtn) rtn &= GetPutProductPosModule.MoveToSafeZ();
            //return rtn;
        }

        public override bool Initialize()
        {
            base.Initialize();
            RefreshViewData();
            return true;
        }

        public override bool IniHardware()
        {
            bool rtn = base.IniHardware();
            RefreshViewData();
            return rtn;
        }

        private void RefreshViewData()
        {
            EnsureAxisPosData();
            BindAxis();
            RefreshAxisPosCollections();
            RefreshCommonView();
            AddAxisToDeviceComponents();
        }

        private void EnsureAxisPosData()
        {
            SafePosxyzr = EnsureAxisPosCollection(SafePosxyzr, "安全位置");
            PutProductPosxyr = EnsureAxisPosCollection(PutProductPosxyr, "固定放料位置");
            ScanCodeCamPosxyz = EnsureAxisPosCollection(ScanCodeCamPosxyz, "扫码拍照位置");
        }

        private AxisPosCollection EnsureAxisPosCollection(AxisPosCollection posCollection, string posName)
        {
            if (posCollection == null) posCollection = new AxisPosCollection() { PosName = posName, AxisNum = 3 };
            if (string.IsNullOrWhiteSpace(posCollection.PosName)) posCollection.PosName = posName;
            if (posCollection.AxisList == null) posCollection.AxisList = new ObservableCollection<AxisPos>();

            posCollection.AxisNum = 3;

            while (posCollection.AxisList.Count < 3) posCollection.AxisList.Add(new AxisPos());
            while (posCollection.AxisList.Count > 3) posCollection.AxisList.RemoveAt(posCollection.AxisList.Count - 1);

            posCollection.AxisList[0].AxisName = "X";
            posCollection.AxisList[1].AxisName = "Y";
            posCollection.AxisList[2].AxisName = "Z";

            return posCollection;
        }

        private void BindAxis()
        {
            BindAxis(SafePosxyzr);
            BindAxis(PutProductPosxyr);
            BindAxis(ScanCodeCamPosxyz);
        }

        private void BindAxis(AxisPosCollection posCollection)
        {
            if (posCollection?.AxisList == null || posCollection.AxisList.Count < 3) return;

            posCollection.AxisList[0].Axis = AxisX;
            posCollection.AxisList[0].AxisName = "X";
            posCollection.AxisList[1].Axis = AxisY;
            posCollection.AxisList[1].AxisName = "Y";
            posCollection.AxisList[2].Axis = AxisZ;
            posCollection.AxisList[2].AxisName = "Z";
        }

        private void RefreshAxisPosCollections()
        {
            if (HardWaresAndParams?.AxisPosCollections == null) return;

            HardWaresAndParams.AxisPosCollections.Clear();
            HardWaresAndParams.AxisPosCollections.Add(SafePosxyzr);
            HardWaresAndParams.AxisPosCollections.Add(PutProductPosxyr);
            HardWaresAndParams.AxisPosCollections.Add(ScanCodeCamPosxyz);
        }

        private void RefreshCommonView()
        {
            _commands = MethodButtonService.GetMethodCommands(this);
            _paramItems = ShowParamService.GetShowParamDataItems(this);

            if (HardWaresAndParams?.ParamDataAndCommands == null) return;

            HardWaresAndParams.ParamDataAndCommands.Clear();
            AddCommandAndParam(_commands, _paramItems, "通用", CategoryCommon);
        }

        private void AddAxisToDeviceComponents()
        {
            if (HardWaresAndParams?.DeviceComponents == null) return;

            if (AxisR != null && HardWaresAndParams.DeviceComponents.Contains(AxisR)) HardWaresAndParams.DeviceComponents.Remove(AxisR);
            if (AxisX != null && !HardWaresAndParams.DeviceComponents.Contains(AxisX)) HardWaresAndParams.DeviceComponents.Add(AxisX);
            if (AxisY != null && !HardWaresAndParams.DeviceComponents.Contains(AxisY)) HardWaresAndParams.DeviceComponents.Add(AxisY);
            if (AxisZ != null && !HardWaresAndParams.DeviceComponents.Contains(AxisZ)) HardWaresAndParams.DeviceComponents.Add(AxisZ);
        }

        public bool MoveToSafePosxyz() => MoveTo(SafePosxyzr);

        public bool MoveToScanCodeCamPos() => MoveTo(ScanCodeCamPosxyz);
        public bool MoveToGetProductZPreClampPos() => MoveToZ(GetProductZPreClampPos.Value);

        public bool MoveToGetProductZClampPos() => MoveToZ(GetProductZClampPos.Value);

        public bool MoveToPutProductZ() => MoveToZ(PutProductZPos.Value);

        public bool MoveToProGetProductZ() => MoveToGetProductZPreClampPos();

        public bool MoveToGetProductZ() => MoveToGetProductZClampPos();

        public bool MoveToPutProductZ1() => MoveToPutProductZ();

        public bool MoveToPutProductZ2() => MoveToPutProductZ();

        public bool MoveToProPutProductRelZ() => MoveToPutProductZ();

        public bool MoveToPutProductPosxy()
        {
            if (PutProductPosxyr?.AxisList == null || PutProductPosxyr.AxisList.Count < 2) return false;

            AxisPosCollection putPos = new AxisPosCollection()
            {
                PosName = "固定放料补偿位置",
                AxisNum = 2,
                AxisList = new ObservableCollection<AxisPos>()
                {
                    new AxisPos() { Axis = AxisX, AxisName = "X", Pos = PutProductPosxyr.AxisList[0].Pos + PutOffsetX.Value },
                    new AxisPos() { Axis = AxisY, AxisName = "Y", Pos = PutProductPosxyr.AxisList[1].Pos + PutOffsetY.Value }
                }
            };

            return MoveTo(putPos);
        }

       

        [Buttonable("移动到取料预夹紧Z位置", Category = CategoryCommon, Order = 2)]
        public void GetProductZPreClampPosForBtn()
        {
            Reset();
            MoveToGetProductZPreClampPos();
        }

        [Buttonable("移动到取料夹紧Z位置", Category = CategoryCommon, Order = 3)]
        public void GetProductZClampPosForBtn()
        {
            Reset();
            MoveToGetProductZClampPos();
        }

        [Buttonable("移动到放料Z位置", Category = CategoryCommon, Order = 4)]
        public void MoveToPutProductZForBtn()
        {
            Reset();
            MoveToPutProductZ();
        }
    }
}