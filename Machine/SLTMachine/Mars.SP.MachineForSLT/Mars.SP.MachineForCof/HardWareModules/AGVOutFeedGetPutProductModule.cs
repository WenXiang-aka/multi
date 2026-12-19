using HalconDotNet;
using Mars.SP.HardWare;
using Mars.SP.HardwareView;
using Mars.SP.Machine;
using Mars.SP.MControl;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Documents;
using System.Xml.Serialization;

namespace Mars.SP.MachineForSLT
{
    public class AGVOutFeedGetPutProductModule : AGVGetPutProductBaseModule
    {
        public AGVOutFeedGetPutProductModule()
        {
            Name = "AGVOutFeedGetPutProductModule";
            DisplayName = "AGV下料取放模块";
        }

        private DemoUIBase _demoUIBase;

        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                {
                    _demoUIBase = new AGVOutFeedGetPutProductModuleDemoView(this);
                }

                this.ShowCamWindow();
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }

        [XmlIgnore]
        public AGVOutFeedModule OutFeedIOModule { get; private set; }

        [ShowParameter(Category = CategoryCommon, Order = 1)]
        public ParamDataItemInt GripperIndex { get; set; } = new ParamDataItemInt() { Label = "手动夹爪序号", Min = 1, Max = 2, Value = 1 };

        private int _gripperIndex => GripperIndex.Value - 1;
        [ShowParameter(Category = CategoryCommon, Order = 2)]
        public ParamDataItemInt UnLoadTrayProductIndex { get; set; } = new ParamDataItemInt() { Label = "下料Tray产品序号", Min = 1, Value = 1 };

        private int _unLoadTrayProductIndex => UnLoadTrayProductIndex.Value - 1;
        [ShowParameter(Category = CategoryCommon, Order = 3)]
        public ParamDataItemInt UnLoadTrasferProductIndex { get; set; } = new ParamDataItemInt() { Label = "中转Tray品序号", Min = 1, Value = 1 };

        private int _unLoadTrasferTrayProductIndex => UnLoadTrasferProductIndex.Value - 1;
        private MonolayerTrayModule UnLoadTray;
        private MonolayerTrayModule TransferUnLoadTray;


        public override bool IniHardware()
        {
            RefreshAllModules();
            this.HardWaresAndParams.DeviceComponents.AddRange(GetPutProductPosModule.HardWaresAndParams.DeviceComponents);

            return true;
        }

        private void RefreshAllModules()
        {
            RefreshModules();
            OutFeedIOModule = GetIOModule<AGVOutFeedModule>();
            UnLoadTray = ModuleManager.Instance.GetModuleByName("UnLoadTray") as MonolayerTrayModule;
            TransferUnLoadTray = ModuleManager.Instance.GetModuleByName("TransferUnLoadTray") as MonolayerTrayModule;
        }

        private bool HasSourceProducts() => SourceTrayPositionModule?.Tray?.Products != null && SourceTrayPositionModule.Tray.Products.Count > 0;

        private bool HasTargetProducts() => TargetTrayPositionModule?.Tray?.Products != null && TargetTrayPositionModule.Tray.Products.Count > 0;

        private int GetSourceProductIndex() => GetSourceProductIndex(_unLoadTrasferTrayProductIndex);

        private int GetSourceProductIndex(int productIndex) => productIndex % SourceTrayPositionModule.Tray.Products.Count;

        public bool PositionTargetTray()
        {
            bool rtn = true;

            if (!this._isPostionTray)
            {
                if (IsScanCode)
                {
                    rtn = this.MoveToSafePosition();
                    if (rtn) rtn = ReadScanCode(TargetTrayPositionModule);
                    if (rtn) rtn = this.MoveToSafePosition();
                }
                if (rtn) rtn = TargetTrayPositionModule != null && this.Parent.ShowYesNoMessageBox
                  (
                    "下料tray定位失败,是否重试?", () => TargetTrayPositionModule.PositionTray()
                  );
                if (rtn)
                    this._isPostionTray = true;
            }
            return rtn;
        }

        public bool MoveToSourceProduct()
        {
            return HasSourceProducts() && MoveToTrayProduct(SourceTrayPositionModule, _unLoadTrasferTrayProductIndex, _gripperIndex);
        }

        public bool MoveToTargetProduct()
        {
            return HasTargetProducts() && MoveToTrayProduct(TargetTrayPositionModule, _unLoadTrayProductIndex, _gripperIndex);
        }

        public bool GetProduct(int gripperIndex, int sourceProductIndex)
        {

            bool rtn = MoveToTrayProduct(SourceTrayPositionModule, sourceProductIndex, gripperIndex);

            if (rtn) rtn &= GantryGripperModule.StretchCylinder(gripperIndex);
            if (rtn) rtn &= GantryGripperModule.MoveToGripperStretchPos(gripperIndex);

            if (rtn) rtn &= GetPutProductPosModule.MoveToGetProductZPreClampPos();
            if (rtn) rtn &= GantryGripperModule.MoveToGripperPreClampPos(gripperIndex);

            if (rtn) rtn &= GetPutProductPosModule.MoveToGetProductZClampPos();
            if (rtn) rtn &= GantryGripperModule.MoveToGripperRetractPos(gripperIndex);
            if (rtn) rtn &= this.ClampCylinderModule.Retract();
            if (rtn) rtn &= GantryGripperModule.RetractCylinder(gripperIndex);
            if (rtn) rtn &= GetPutProductPosModule.MoveToSafeZ();
            if (rtn) rtn &= this.ClampCylinderModule.Stretch();

            return rtn;
        }

        public bool GetProduct()
        {
            if (!HasSourceProducts()) return false;
            return GetProduct(_gripperIndex, this._unLoadTrasferTrayProductIndex);
        }
        public bool PutProduct() => PutProduct(_gripperIndex, _unLoadTrayProductIndex);
        public bool PutProduct(int gripperIndex, int targetProductIndex)
        {
            if (!HasTargetProducts()) { return false; }
            bool rtn = MoveToTrayProduct(TargetTrayPositionModule, targetProductIndex, gripperIndex);
            if (rtn) rtn &= GantryGripperModule.StretchCylinder(gripperIndex);
            if (rtn) rtn &= GetPutProductPosModule.MoveToPutProductZ();
            if (rtn) rtn &= GantryGripperModule.MoveToGripperPutProductPos(gripperIndex);
            if (rtn) rtn &= GetPutProductPosModule.MoveToSafeZ();
            if (rtn) rtn &= GantryGripperModule.RetractCylinder(gripperIndex);
            return rtn;
        }

        public bool GetPutProduct()
        {
            bool rtn = GetProduct();
            if (rtn) rtn &= PutProduct();
            return rtn;
        }

        public bool ClampStretch()
        {

            return ClampCylinderModule != null && ClampCylinderModule.Stretch();
        }

        public bool ClampRetract()
        {

            return ClampCylinderModule != null && ClampCylinderModule.Retract();
        }

        public bool TransferStretch()
        {

            return TransferCylinderModule != null && TransferCylinderModule.Stretch();
        }

        public bool TransferRetract()
        {

            return TransferCylinderModule != null && TransferCylinderModule.Retract();
        }

        public bool MoveToRobotPutPosition()
        {
            bool rtn = TransferCylinderModule.Stretch();
            if (rtn) rtn &= ClampCylinderModule.Retract();
            return rtn;
        }


        public bool ClampAndTransferRetract()
        {

            bool rtn = ClampCylinderModule.Retract();
            if (rtn) rtn &= TransferCylinderModule.Retract();
            return rtn;
        }

        private bool WaitRobotPutProducts()
        {
            if (OutFeedIOModule == null)
            {
                return false;
            }

            return OutFeedIOModule.WaitUnloadArrive();
        }

        #region 取放料盘状态
        public Product GetUnLoadTrayIsNotHaveProductByGripperIndex(int gripperIndex)
        {
            return TargetTrayPositionModule.Tray.Products.ToList().FirstOrDefault(p => p.IsEnable && !p.IsHaveProduct && ((p.GipperIndex - 1) == gripperIndex || p.GipperIndex < 0));
        }

        public bool CheckUnLoadTrayHaveAnyProduct()
        {
            return TargetTrayPositionModule.Tray.Products.ToList().Any(p => p.IsHaveProduct && p.IsEnable);
        }

        public void RefreshUnLoadTrayProduct(bool isHaveProduct)
        {
            this.TargetTrayPositionModule.Tray = this.UnLoadTray.Tray.Clone();
            foreach (var item in TargetTrayPositionModule.Tray.Products)
            {
                item.IsHaveProduct = isHaveProduct;
            }
        }

        public bool IsUnLoadTrayIsFullProduct()
        {
            return TargetTrayPositionModule.Tray.Products.ToList().FirstOrDefault(p => !p.IsHaveProduct && p.IsEnable) == null;
        }

        public bool CheckUnLoadTrasferTrayHaveAllProduct()
        {
            return SourceTrayPositionModule.Tray.Products.ToList().All(p => p.IsHaveProduct && p.IsEnable);
        }

        public void RefreshTrasferTrayProduct(bool isHaveProduct)
        {
            this.SourceTrayPositionModule.Tray = this.TransferUnLoadTray.Tray.Clone();
            foreach (var item in SourceTrayPositionModule.Tray.Products)
            {
                item.IsHaveProduct = isHaveProduct;
            }
        }

        public Product GetTrasferUnLoadTrayIsHaveProductByGripperIndex(int gripperIndex)
        {
            return SourceTrayPositionModule.Tray.Products.ToList().FirstOrDefault(p => p.IsEnable && p.IsHaveProduct && ((p.GipperIndex - 1) == gripperIndex || p.GipperIndex < 0));
        }

        public bool CheckTrasferTrayNotHaveProduct()
        {
            return SourceTrayPositionModule.Tray.Products.ToList().FirstOrDefault(p => p.IsHaveProduct && p.IsEnable) == null;
        }

        public bool CheckTrasferTrayFullProduct()
        {
            return SourceTrayPositionModule.Tray.Products.ToList().FirstOrDefault(p => !p.IsHaveProduct && p.IsEnable) == null;
        }
        public int GetTrasferTrayHaveProductNumb()
        {
            var products = SourceTrayPositionModule.Tray.Products.ToList().FindAll(p => p.IsHaveProduct && p.IsEnable);
            if (products != null)
                return products.Count;
            else return 0;
        }
        #endregion

        public bool _isPostionTray = false;
        public bool GetPutProgram()
        {
            bool rtn = false;
            this._isPostionTray = false;
            rtn = this.TransferCylinderModule.Retract();
            if (rtn) rtn = this.ClampCylinderModule.Stretch();
            if (this.OutFeedIOModule.CheckBeltIsHaveTray(out bool isBeltHaveTray) && isBeltHaveTray)
            {
                rtn = this.OutFeedIOModule.BeltUnLoadTray();
            }



            while (rtn)
            {
                if (this.StateType == Core.StateType.Stoped) return false;
                if (this.GantryGripperModule.GripperList.Count > 0)
                {
                    if (this.GetTrasferTrayHaveProductNumb() < this.GantryGripperModule.GripperList.Count)
                    {
                        if (rtn) rtn = this.ClampCylinderModule.Retract();
                        if (rtn && this.Parent.ShowYesNoMessageBox("中转Tray盘产品取料完成,请继续放产品!"))
                        {
                            this.RefreshTrasferTrayProduct(true);
                            if (rtn) rtn = this.ClampCylinderModule.Stretch();
                        }
                        else
                            return false;
                    }

                    //取料
                    foreach (var gripperIndex in this.GantryGripperModule.GripperList)
                    {

                        Product unloadTransferProduct = null;
                        if (gripperIndex >= 0)
                        {
                            unloadTransferProduct = GetTrasferUnLoadTrayIsHaveProductByGripperIndex(gripperIndex);
                            if (unloadTransferProduct != null)
                            {
                                int productIndex = unloadTransferProduct.Index - 1;
                                if (rtn) rtn &= GetProduct(gripperIndex, productIndex);
                                if (rtn) unloadTransferProduct.IsHaveProduct = false;
                            }
                        }
                    }
                }

                //放料
                if (rtn)
                {
                    this.GantryGripperModule.RefreshGripperProductIndexList();
                    foreach (var gripperIndex in this.GantryGripperModule.GripperList)
                    {
                        Product unloadProduct = null;
                        if (gripperIndex >= 0)
                        {
                            rtn = PositionTargetTray();
                            unloadProduct = GetUnLoadTrayIsNotHaveProductByGripperIndex(gripperIndex);

                            if (unloadProduct != null)
                            {
                                int productIndex = unloadProduct.Index - 1;
                                if (rtn) rtn &= PutProduct(gripperIndex, productIndex);
                                if (rtn) unloadProduct.IsHaveProduct = true;
                            }
                            else
                            {
                                this.OutFeedIOModule.BeltFlowOutTray();
                                if (this.Parent.ShowYesNoMessageBox("下料Tray盘已放满！手动拿走后继续！"))
                                {
                                    this.RefreshUnLoadTrayProduct(false);
                                }
                                else
                                {
                                    return false;
                                }
                            }
                        }
                    }

                    if (this.IsUnLoadTrayIsFullProduct())
                    {
                        this.OutFeedIOModule.BeltFlowOutTray();
                        this.Parent.ShowYesNoMessageBox("下料Tray盘已放满！手动拿走后重新开始！");

                        return rtn;
                    }
                }
            }

            return rtn;
        }

        public bool CheckTrayAndGripperState()
        {
            bool rtn = false;
            if (this.GantryGripperModule.GripperList.Count < 2 && this.GantryGripperModule.GripperList.Count > 0)
            {
                if (this.Parent.ShowYesNoMessageBox("夹爪是否重置未空，重新取料！"))
                {
                    this.GantryGripperModule.RefreshGripperProductIndexList();
                }
                else
                    rtn = true;
            }
            else this.GantryGripperModule.RefreshGripperProductIndexList();

            if (!this.CheckUnLoadTrasferTrayHaveAllProduct())
            {
                if (this.Parent.ShowYesNoMessageBox("中转Tray是否满料，从第1个产品开始取料？"))
                {
                    this.RefreshTrasferTrayProduct(true);
                }
                else
                    rtn = true;
            }
            else
                rtn = true;
            if (this.CheckUnLoadTrayHaveAnyProduct())
            {
                if (this.Parent.ShowYesNoMessageBox("是否为空下料Tray，从第1个产品开始放料？"))
                {
                    this.RefreshUnLoadTrayProduct(false);
                }
                else
                    rtn = true;
            }

            return true;
        }

        [Buttonable("放料Tray定位", Category = CategoryCommon, Order = 1)]
        public void PositionTargetTrayForBtn()
        {
            Reset();
            this._isPostionTray = false;
            PositionTargetTray();
        }

        [Buttonable("移动到取料产品坐标", Category = CategoryCommon, Order = 2)]
        public void MoveToSourceProductForBtn()
        {
            Reset();
            MoveToSourceProduct();
        }

        [Buttonable("移动到放料产品坐标", Category = CategoryCommon, Order = 3)]
        public void MoveToTargetProductForBtn()
        {
            Reset();
            MoveToTargetProduct();
        }

        [Buttonable("取产品", Category = CategoryCommon, Order = 4)]
        public void GetProductForBtn()
        {
            Reset();
            GetProduct();
        }

        [Buttonable("放产品", Category = CategoryCommon, Order = 5)]
        public void PutProductForBtn()
        {
            Reset();
            PutProduct();
        }
        [Buttonable("皮带线下料", Category = CategoryCommon, Order = 6)]
        public void BeltLoadTrayForBtn()
        {
            Reset();
            this.OutFeedIOModule.BeltUnLoadTray();
        }
        [Buttonable("皮带线出料", Category = CategoryCommon, Order = 6)]
        public void BeltFlowOutTrayForBtn()
        {
            Reset();
            this.OutFeedIOModule.BeltFlowOutTray();
        }


        [Buttonable("下料取放流程运行", Category = CategoryCommon, Order = 6)]
        public void GetPutProgramForBtn()
        {
            Reset();
            CheckTrayAndGripperState();
            GetPutProgram();
        }
        [Buttonable("停止", Category = CategoryCommon, Order = 6)]
        public void StopForBtn()
        {
            this.Stop();
        }
        [Buttonable("夹紧伸出", Category = CategoryCommon, Order = 7)]
        public void ClampStretchForBtn()
        {
            Reset();
            ClampStretch();
        }

        [Buttonable("夹紧缩回", Category = CategoryCommon, Order = 8)]
        public void ClampRetractForBtn()
        {
            Reset();
            ClampRetract();
        }

        [Buttonable("移栽伸出", Category = CategoryCommon, Order = 9)]
        public void TransferStretchForBtn()
        {
            Reset();
            TransferStretch();
        }

        [Buttonable("移栽缩回", Category = CategoryCommon, Order = 10)]
        public void TransferRetractForBtn()
        {
            Reset();
            TransferRetract();
        }

        [Buttonable("侧推伸出", Category = CategoryCommon, Order = 11)]
        public bool SidePushStretchForBtn() => this.OutFeedIOModule.SidePushStretch();
        [Buttonable("侧推缩回", Category = CategoryCommon, Order = 12)]
        public bool SidePushRetractForBtn() => this.OutFeedIOModule.SidePushRetract();
        [Buttonable("扫码识别", Category = CategoryCommon, Order = 13)]
        public void ReadScanCodeForBtn()
        {
            Reset();
            ReadScanCode(TargetTrayPositionModule);
        }

    }
}