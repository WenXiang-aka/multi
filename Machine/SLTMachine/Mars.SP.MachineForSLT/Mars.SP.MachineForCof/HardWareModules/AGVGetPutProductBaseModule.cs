using HalconDotNet;
using Mars.SP.HardWare;
using Mars.SP.HardwareView;
using Mars.SP.Machine;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using System;
using System.ComponentModel;
using System.IO;
using System.Linq;
using Mars.SP.Vision.Halcon;
using System.Threading;
using System.Xml.Serialization;

namespace Mars.SP.MachineForSLT
{
    public abstract class AGVGetPutProductBaseModule : HardwareModuleBase
    {
        #region 子模块名称

        [Browsable(true), DisplayName("取放位置模块"), Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(ModulesHelper), SourceMethod = "GetModulesNameList", WindowTitle = "选择取放位置模块")]
        public string GetPutProductPosModuleName { get; set; }

        [Browsable(true), DisplayName("取料Tray定位模块"), Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(ModulesHelper), SourceMethod = "GetModulesNameList", WindowTitle = "选择取料Tray定位模块")]
        public string SourceTrayPositionModuleName { get; set; }

        [Browsable(true), DisplayName("放料Tray定位模块"), Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(ModulesHelper), SourceMethod = "GetModulesNameList", WindowTitle = "选择放料Tray定位模块")]
        public string TargetTrayPositionModuleName { get; set; }

        [Browsable(true), DisplayName("龙门气缸夹爪模块"), Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(ModulesHelper), SourceMethod = "GetModulesNameList", WindowTitle = "选择龙门气缸夹爪模块")]
        public string GantryGripperModuleName { get; set; }

        [Browsable(true), DisplayName("IO模块"), Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(ModulesHelper), SourceMethod = "GetModulesNameList", WindowTitle = "选择IO模块")]
        public string CommonIOModuleName { get; set; }

        [Browsable(true), DisplayName("夹紧气缸模块"), Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(ModulesHelper), SourceMethod = "GetModulesNameList", WindowTitle = "选择夹紧气缸模块")]
        public string ClampCylinderModuleName { get; set; }

        [Browsable(true), DisplayName("移栽气缸模块"), Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(ModulesHelper), SourceMethod = "GetModulesNameList", WindowTitle = "选择移栽气缸模块")]
        public string TransferCylinderModuleName { get; set; }

        #endregion

        #region 子模块对象

        [XmlIgnore]
        public AGVGetPutProductPosModule GetPutProductPosModule { get; set; }

        [XmlIgnore]
        public PositionTrayMoveModule SourceTrayPositionModule { get; set; }

        [XmlIgnore]
        public PositionTrayMoveModule TargetTrayPositionModule { get; set; }

        [XmlIgnore]
        public AMRGripperModule GantryGripperModule { get; set; }

        [XmlIgnore]
        public HardwareModuleBase CommonIOModule { get; set; }

        [XmlIgnore]
        public CylinderModule ClampCylinderModule { get; set; }

        [XmlIgnore]
        public CylinderModule TransferCylinderModule { get; set; }
        #region 扫码识别
        public CameraCommmonParam ScanCamCameraCommmonParam { get; set; } = new CameraCommmonParam();

        [XmlIgnore]
        public AlgorithmDataCode2D DataCodeAlgorithm { get; private set; } = new AlgorithmDataCode2D();
        [ShowParameter(Category = CategoryCommon, Order = 4)]
        public ParamDataItemString ScanCodeResultString { get; set; } = new ParamDataItemString() { Label = "二维码内容" };
        [ShowParameter(Category = CategoryCommon, Order = 4)]
        public ParamDataItemBool IsScanCode { get; set; } = new ParamDataItemBool() { Label = "是否读取二维码" };
        private string _scanCodeResult = "";
        private int _scanCodeErrExTimes = 3;

        [XmlIgnore]
        public string ScanCodeResult
        {
            get => _scanCodeResult;
            private set => UpdateProperty(ref _scanCodeResult, value);
        }

        [XmlIgnore]
        private HWindow _scanCodeWindow;

        public void SetScanCodeWindow(HWindow window) => _scanCodeWindow = window;

        private void InitializeDataCodeAlgorithm()
        {
            DataCodeAlgorithm.AlgorParamPath = Path.Combine(SourceTrayPositionModule.AlgorParamPath, "DataCode2D");
            DataCodeAlgorithm.Ini();
        }

        public bool MoveToScanCodeCamPos() => GetPutProductPosModule.MoveToScanCodeCamPos();

        public bool ReadScanCode(PositionTrayMoveModule trayModule, bool isMove = true)
        {
            ScanCodeResult = string.Empty;
            bool rtn = trayModule != null;

            if (rtn && isMove) rtn = MoveToScanCodeCamPos();

            var cam = trayModule?.TPMarkCamera;

            if (rtn && cam == null) rtn = false;
            if (rtn) rtn = ScanCamCameraCommmonParam.SetCommonParamToCamera(cam);

            if (rtn)
            {
                for (int i = 0; i < _scanCodeErrExTimes; i++)
                {
                    if (this.StateType == Core.StateType.Stoped) return false;

                    Thread.Sleep(trayModule.InPosWaitTime.Value);

                    MImage image = cam.GetOneImage();
                    if (image == null) continue;

                    ScanCodeResult = DataCodeAlgorithm.Read(_scanCodeWindow, image.Bitmap.Bitmap2HObjectBpp8());
                    ScanCodeResultString.Value = ScanCodeResult;

                    if (!string.IsNullOrEmpty(ScanCodeResult)) break;
                }
            }

            return !string.IsNullOrEmpty(ScanCodeResult);
        }

        #endregion

        #endregion


        public event Action ShowCamWindowEvent;
        public void ShowCamWindow() => ShowCamWindowEvent?.Invoke();

        public override bool Initialize()
        {
            base.Initialize();
            /* InitialParams()*/
            RefreshModules();
            RefreshCommonView();
            InitializeDataCodeAlgorithm();
            return true;
        }

        public virtual void RefreshModules()
        {
            UnbindTrayMoveBeforeEvent();

            GetPutProductPosModule = GetModule<AGVGetPutProductPosModule>(GetPutProductPosModuleName);
            SourceTrayPositionModule = GetModule<PositionTrayMoveModule>(SourceTrayPositionModuleName);
            TargetTrayPositionModule = GetModule<PositionTrayMoveModule>(TargetTrayPositionModuleName);
            GantryGripperModule = GetModule<AMRGripperModule>(GantryGripperModuleName);
            CommonIOModule = GetModule<HardwareModuleBase>(CommonIOModuleName);
            ClampCylinderModule = GetModule<CylinderModule>(ClampCylinderModuleName);
            TransferCylinderModule = GetModule<CylinderModule>(TransferCylinderModuleName);

            HardwareModuleBaseList.Clear();
            AddRuntimeModule(GetPutProductPosModule);
            AddRuntimeModule(SourceTrayPositionModule);
            AddRuntimeModule(TargetTrayPositionModule);
            AddRuntimeModule(GantryGripperModule);
            AddRuntimeModule(CommonIOModule);
            AddRuntimeModule(ClampCylinderModule);
            AddRuntimeModule(TransferCylinderModule);

            BindTrayMoveBeforeEvent();
        }

        private void BindTrayMoveBeforeEvent()
        {
            if (SourceTrayPositionModule != null)
            {
                SourceTrayPositionModule.MoveBeforeEvent -= TrayPositionModule_MoveBeforeEvent;
                SourceTrayPositionModule.MoveBeforeEvent += TrayPositionModule_MoveBeforeEvent;
            }

            if (TargetTrayPositionModule != null && TargetTrayPositionModule != SourceTrayPositionModule)
            {
                TargetTrayPositionModule.MoveBeforeEvent -= TrayPositionModule_MoveBeforeEvent;
                TargetTrayPositionModule.MoveBeforeEvent += TrayPositionModule_MoveBeforeEvent;
            }
        }

        private void UnbindTrayMoveBeforeEvent()
        {
            if (SourceTrayPositionModule != null) SourceTrayPositionModule.MoveBeforeEvent -= TrayPositionModule_MoveBeforeEvent;
            if (TargetTrayPositionModule != null && TargetTrayPositionModule != SourceTrayPositionModule) TargetTrayPositionModule.MoveBeforeEvent -= TrayPositionModule_MoveBeforeEvent;
        }

        private bool TrayPositionModule_MoveBeforeEvent() => MoveToSafePosition();

        public bool MoveToSafePosition()
        {

            bool rtn = GantryGripperModule.RetractAllCylinder();
            if (rtn) rtn &= GetPutProductPosModule.MoveToSafeZ();
            return rtn;
        }

        protected bool MoveToTrayProduct(PositionTrayMoveModule trayModule, int productIndex)
        {
            return MoveToTrayProduct(trayModule, productIndex, 0);
        }

        protected bool MoveToTrayProduct(PositionTrayMoveModule trayModule, int productIndex, int gripperIndex, double compensateX = 0, double compensateY = 0)
        {
            if (trayModule?.Tray?.Products == null || trayModule.AxisX == null || trayModule.AxisY == null)
            {
                return false;
            }

            if (productIndex < 0 || productIndex >= trayModule.Tray.Products.Count)
            {
                return false;
            }

            if (GantryGripperModule == null)
            {
                return false;
            }

            Product product = trayModule.Tray.Products[productIndex];
            var pos = trayModule.GetPos(product.ColIndex, product.RowIndex);

            if (pos == null || pos.Count < 2)
            {
                return false;
            }

            if (!GantryGripperModule.GetGripperOffset(gripperIndex, out double offsetX, out double offsetY))
            {
                AddErrorInfo($"夹爪{gripperIndex + 1}XY坐标无效");
                return false;
            }

            double targetX = pos[0] + offsetX + compensateX;
            double targetY = pos[1] + offsetY + compensateY;

            bool rtn = MoveToSafePosition();
            if (rtn) rtn &= trayModule.MoveToTragetXY(targetX, targetY);

            return rtn;
        }

        protected T GetIOModule<T>() where T : class => CommonIOModule as T;

        protected T GetModule<T>(string moduleName) where T : class
        {
            if (Parent == null || string.IsNullOrWhiteSpace(moduleName)) return null;
            return Parent.Modules.FirstOrDefault(m => m.Name == moduleName || m.DisplayName == moduleName) as T;
        }

        protected void AddErrorInfo(string msg) => Parent?.AddError($"{DisplayName}：{msg}");

        protected void RefreshCommonView()
        {
            HardWaresAndParams.ParamDataAndCommands.Clear();
            AddCommandAndParam(_commands, _paramItems, "通用", CategoryCommon);
        }

        private void AddRuntimeModule(HardwareModuleBase module)
        {
            if (module != null && !HardwareModuleBaseList.Contains(module)) HardwareModuleBaseList.Add(module);
        }
    }
}