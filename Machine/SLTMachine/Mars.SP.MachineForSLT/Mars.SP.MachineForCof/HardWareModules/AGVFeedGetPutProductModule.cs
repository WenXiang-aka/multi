using HalconDotNet;
using Mars.SP.HardWare;
using Mars.SP.HardwareView;
using Mars.SP.Machine;
using Mars.SP.MControl;
using Mars.SP.Vision.Core;
using Mars.SP.Vision.Halcon;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Documents;
using System.Xml.Serialization;

namespace Mars.SP.MachineForSLT
{
    public class AGVFeedGetPutProductModule : AGVGetPutProductBaseModule
    {
        public AGVFeedGetPutProductModule()
        {
            Name = "AGVFeedGetPutProductModule";
            DisplayName = "AGV上料取放模块";
        }

        private DemoUIBase _demoUIBase;

        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                {
                    _demoUIBase = new AGVFeedGetPutProductModuleDemoView(this);
                }
                this.ShowCamWindow();
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }

        [XmlIgnore]
        public AGVFeedModule FeedIOModule { get; private set; }




        [ShowParameter(Category = CategoryCommon, Order = 1)]
        public ParamDataItemInt GripperIndex { get; set; } = new ParamDataItemInt() { Label = "手动夹爪序号", Min = 1, Max = 2, Value = 1 };

        private int _gripperIndex => GripperIndex.Value - 1;

        [ShowParameter(Category = CategoryCommon, Order = 2)]
        public ParamDataItemInt LoadTrayProductIndex { get; set; } = new ParamDataItemInt() { Label = "上料Tray产品序号", Min = 1, Value = 1 };

        private int _loadTrayProductIndex => LoadTrayProductIndex.Value - 1;
        [ShowParameter(Category = CategoryCommon, Order = 3)]
        public ParamDataItemInt LoadTrasferProductIndex { get; set; } = new ParamDataItemInt() { Label = "中转Tray品序号", Min = 1, Value = 1 };


        private int _loadTrasferTrayProductIndex => LoadTrasferProductIndex.Value - 1;

        private MonolayerTrayModule LoadTray;
        private MonolayerTrayModule TransferLoadTray;
        public override bool IniHardware()
        {
            RefreshAllModules();
            this.HardWaresAndParams.DeviceComponents.AddRange(GetPutProductPosModule.HardWaresAndParams.DeviceComponents);
      
            return true;
        }

        private void RefreshAllModules()
        {
            RefreshModules();
            FeedIOModule = GetIOModule<AGVFeedModule>();
            LoadTray = ModuleManager.Instance.GetModuleByName("LoadTray") as MonolayerTrayModule;
            TransferLoadTray = ModuleManager.Instance.GetModuleByName("TransferLoadTray") as MonolayerTrayModule;
        }

        private bool HasTargetProducts() => TargetTrayPositionModule?.Tray?.Products != null && TargetTrayPositionModule.Tray.Products.Count > 0;

        private int GetTargetProductIndex() => GetTargetProductIndex(_loadTrayProductIndex);

        private int GetTargetProductIndex(int productIndex) => productIndex % TargetTrayPositionModule.Tray.Products.Count;

        public bool PositionSourceTray()
        {
            bool rtn = true;

            if (!this._isPostionTray)
            {
                if (IsScanCode)
                {
                    rtn = this.MoveToSafePosition();
                    if (rtn) rtn = ReadScanCode(SourceTrayPositionModule);
                    if (rtn) rtn = this.MoveToSafePosition();
                }

                if (rtn) rtn = SourceTrayPositionModule != null && this.Parent.ShowYesNoMessageBox
                  (
                    "上料tray定位失败,是否重试?", () => SourceTrayPositionModule.PositionTray()
                  );

                if (rtn)
                    this._isPostionTray = true;
            }
            return rtn;
        }

        public bool MoveToSourceProduct()
        {
            return MoveToTrayProduct(SourceTrayPositionModule, _loadTrayProductIndex, _gripperIndex);
        }


        public bool MoveToTargetProduct()
        {
            return HasTargetProducts() && MoveToTrayProduct(TargetTrayPositionModule, _loadTrasferTrayProductIndex, _gripperIndex);
        }

        public bool GetProduct(int gripperIndex, int productIndex)
        {
            bool rtn = false;
            bool isRetray = false;
            rtn = MoveToTrayProduct(SourceTrayPositionModule, productIndex, gripperIndex);
            if (this.Parent.ShowYesNoMessageBox("取产品失败是否重试！", () =>
            {
                if (isRetray)
                {
                    rtn = true;
                    if (rtn) rtn &= GantryGripperModule.GetGripperModule(gripperIndex).ServoGripper.Reset();
                    if (rtn) rtn &= GantryGripperModule.MoveToGripperPutProductPos(gripperIndex);
                    if (rtn) rtn &= MoveToTrayProduct(SourceTrayPositionModule, productIndex, gripperIndex);
                    if (rtn) rtn &= GantryGripperModule.RetractCylinder(gripperIndex);
                }
                else
                    isRetray = true;

            if (rtn) rtn &= GantryGripperModule.MoveToGripperPutProductPos(gripperIndex);
            if (rtn) rtn &= GantryGripperModule.StretchCylinder(gripperIndex);
            if (rtn) rtn &= GantryGripperModule.MoveToGripperStretchPos(gripperIndex);
            if (rtn) rtn &= GetPutProductPosModule.MoveToGetProductZPreClampPos();
            if (rtn) rtn &= GantryGripperModule.MoveToGripperPreClampPos(gripperIndex);
            if (rtn) rtn &= GetPutProductPosModule.MoveToGetProductZClampPos();
            if (rtn) rtn &= GantryGripperModule.MoveToGripperRetractPos(gripperIndex);
            if (rtn) rtn &= GantryGripperModule.RetractCylinder(gripperIndex);
            if (rtn) rtn &= GetPutProductPosModule.MoveToSafeZ();

            return rtn;

            }))
            {
                rtn = true;
            }
            else rtn = false;

            return rtn;
        }

        public bool GetProduct() => GetProduct(_gripperIndex, _loadTrayProductIndex);

        public bool PutProduct(int gripperIndex, int productIndex)
        {

            if (!HasTargetProducts()) { return false; }
            bool rtn = MoveToTrayProduct(TargetTrayPositionModule, productIndex, gripperIndex);
            if (rtn) rtn &= ClampCylinderModule.Stretch();
            if (rtn) rtn &= GantryGripperModule.StretchCylinder(gripperIndex);
            if (rtn) rtn &= ClampCylinderModule.Retract();
            if (rtn) rtn &= GetPutProductPosModule.MoveToPutProductZ();
            if (rtn) rtn &= GantryGripperModule.MoveToGripperPutProductPos(gripperIndex);
            if (rtn) rtn &= GetPutProductPosModule.MoveToSafeZ();
            if (rtn) rtn &= GantryGripperModule.RetractCylinder(gripperIndex);
            if (rtn) rtn &= ClampCylinderModule.Stretch();

            return rtn;
        }

        public bool PutProduct() => PutProduct(_gripperIndex, _loadTrasferTrayProductIndex);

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

        public bool PreparePutBatch()
        {
            bool rtn = TransferCylinderModule.Retract();
            if (rtn) rtn &= ClampCylinderModule.Retract();
            return rtn;
        }

        public bool FinishPutBatch()
        {
            bool rtn = ClampCylinderModule.Stretch();
            if (rtn) rtn &= TransferCylinderModule.Stretch();
            return rtn;
        }

        public bool ClampThenTransferStretch() => FinishPutBatch();

        public bool TransferRetractThenClampRelease() => PreparePutBatch();

        public Product GetLoadTrayIsHaveProductByGripperIndex(int gripperIndex)
        {
            return SourceTrayPositionModule.Tray.Products.ToList().FirstOrDefault(p => p.IsEnable && p.IsHaveProduct && ((p.GipperIndex - 1) == gripperIndex || p.GipperIndex < 0));
        }

        public bool CheckLoadTrayHaveAllProduct()
        {
            return SourceTrayPositionModule.Tray.Products.ToList().All(p => p.IsHaveProduct && p.IsEnable);
        }

        public bool CheckLoadTrayNotHaveProduct()
        {
            return SourceTrayPositionModule.Tray.Products.ToList().FirstOrDefault(p => p.IsHaveProduct && p.IsEnable) == null;
        }

        public void RefreshLoadTrayProduct(bool isHaveProduct)
        {
            this.SourceTrayPositionModule.Tray = this.LoadTray.Tray.Clone();
            foreach (var item in SourceTrayPositionModule.Tray.Products)
            {
                item.IsHaveProduct = isHaveProduct;
            }
        }

        public bool CheckLoadTrasferTrayHaveAnyProduct()
        {
            return TargetTrayPositionModule.Tray.Products.ToList().Any(p => p.IsHaveProduct && p.IsEnable);
        }

        public bool CheckLoadTrasferTrayNotHaveAnyProduct()
        {
            return TargetTrayPositionModule.Tray.Products.ToList().FirstOrDefault(p => p.IsHaveProduct && p.IsEnable) == null;
        }

        public void RefreshTrasferTrayProduct(bool isHaveProduct)
        {
            this.TargetTrayPositionModule.Tray = this.TransferLoadTray.Tray.Clone();
            foreach (var item in TargetTrayPositionModule.Tray.Products)
            {
                item.IsHaveProduct = isHaveProduct;
            }
        }

        public Product GetTrasferLoadTrayIsNotHaveProductByGripperIndex(int gripperIndex)
        {
            return TargetTrayPositionModule.Tray.Products.ToList().FirstOrDefault(p => p.IsEnable && !p.IsHaveProduct && ((p.GipperIndex - 1) == gripperIndex || p.GipperIndex < 0));
        }

        public bool CheckTrasferLoadTrayAllHaveProduct()
        {
            return TargetTrayPositionModule.Tray.Products.ToList().All(p => p.IsHaveProduct && p.IsEnable);
        }

        public bool CheckTrayState()
        {
            bool rtn = true;


            if (this.GantryGripperModule.GripperList.Count < 2 && this.GantryGripperModule.GripperList.Count > 0)
            {
                if (this.Parent.ShowYesNoMessageBox("夹爪是否重置未空，重新取料！"))
                {
                    this.GantryGripperModule.RefreshGripperProductIndexList();
                }
            }
            else this.GantryGripperModule.RefreshGripperProductIndexList();


            if (!this.CheckLoadTrayHaveAllProduct())
            {
                if (this.Parent.ShowYesNoMessageBox("是否为满料上料Tray，从第1个产品开始取料？"))
                {
                    this.RefreshLoadTrayProduct(true);
                }
            }

            if (this.CheckLoadTrasferTrayHaveAnyProduct())
            {
                if (this.Parent.ShowYesNoMessageBox("中转Tray上有料，是否清空中转Tray，从第1个产品开始放料？"))
                {
                    this.RefreshTrasferTrayProduct(false);
                }
            }

            return rtn;
        }

        public bool _isPostionTray = false;
        public bool GetPutProgram()
        {
            bool rtn = false;
            this._isPostionTray = false;
            rtn = this.TransferCylinderModule.Retract();
            if (rtn) rtn = this.ClampCylinderModule.Stretch();
            if (this.FeedIOModule.CheckBeltIsHaveTray(out bool isBeltHaveTray) && isBeltHaveTray)
            {
                if(rtn) rtn= this.FeedIOModule.BeltLoadTray();
            }

            while (rtn)
            {
                if (this.StateType == Core.StateType.Stoped) return false;

                int gripperListCount = this.GantryGripperModule.GripperList.Count;
                if (gripperListCount > 0)
                {

                    //取料
                    for (int i = 0; i < gripperListCount; i++)
                    {
                        int gripperIndex = this.GantryGripperModule.GripperList[i];
                        rtn = PositionSourceTray();
                        Product loadProduct = null;
                        if (gripperIndex >= 0)
                        {
                            loadProduct = GetLoadTrayIsHaveProductByGripperIndex(gripperIndex);

                            if (loadProduct == null)
                            {
                                if (this.CheckLoadTrayNotHaveProduct())
                                {
                                    this.Parent.ShowInfoMessageBox("Tray盘产品取料完成,请继续放Tray盘");//hrj 0804
                                    return false;
                                }
                            }

                            if (loadProduct != null)
                            {
                                int productIndex = loadProduct.Index - 1;
                                if (rtn) rtn &= GetProduct(gripperIndex, productIndex);
                                if (rtn) loadProduct.IsHaveProduct = false;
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
                        if (CheckTrasferLoadTrayAllHaveProduct())
                        {
                            if (this.Parent.IsAutoRun)
                            {
                                if (rtn) rtn = this.TransferCylinderModule.Stretch();
                                this.Parent.IsPutProductCompleted = true;
                                return rtn;
                            }
                            else
                            {
                                this.ClampCylinderModule.Stretch();

                                if (this.Parent.ShowYesNoMessageBox("中转Tray盘已放满！，手动拿走后继续！"))
                                {
                                    this.TransferCylinderModule.Retract();
                                    this.ClampCylinderModule.Stretch();
                                    this.RefreshTrasferTrayProduct(false);
                                }
                                else
                                {
                                    return false;
                                }
                            }
                        }

                        Product loadTransferProduct = null;
                        if (gripperIndex >= 0)
                        {
                            loadTransferProduct = GetTrasferLoadTrayIsNotHaveProductByGripperIndex(gripperIndex);

                            if (loadTransferProduct != null)
                            {
                                int productIndex = loadTransferProduct.Index - 1;
                                if (rtn) rtn &= PutProduct(gripperIndex, productIndex);
                                if (rtn) loadTransferProduct.IsHaveProduct = true;
                            }
                            else
                            {
                                throw new Exception("找不到对应产品！请确认上料中转Tray盘,");
                            }
                        }
                    }

                    if (CheckTrasferLoadTrayAllHaveProduct())
                    {
                        this.TransferCylinderModule.Stretch();
                        if (this.Parent.IsAutoRun)
                        {
                            this.Parent.IsPutProductCompleted = true;
                            return rtn;

                        }
                        else
                        {
                            this.Parent.ShowYesNoMessageBox("中转Tray盘已放满！，手动拿走后继续！");
                        }
                    }
                }

                if (rtn && this.CheckLoadTrayNotHaveProduct())
                {
                    this.Parent.ShowInfoMessageBox("Tray盘产品取料完成!");//hrj 0804
                    return rtn;
                }
            }

            return rtn;
        }

        [Buttonable("取料Tray定位", Category = CategoryCommon, Order = 1)]
        public void PositionSourceTrayForBtn()
        {
            Reset();
            this._isPostionTray = false;
            PositionSourceTray();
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

        [Buttonable("皮带线上料", Category = CategoryCommon, Order = 6)]
        public void BeltLoadTrayForBtn()
        {
            Reset();
            this.FeedIOModule.BeltLoadTray();
        }

        [Buttonable("上料取放流程运行", Category = CategoryCommon, Order = 6)]
        public void GetPutProgramForBtn()
        {
            Reset();
            this.CheckTrayState();
            this.GetPutProgram();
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
        public bool SidePushStretchForBtn() =>  this.FeedIOModule.SidePushStretch();
        [Buttonable("侧推缩回", Category = CategoryCommon, Order = 12)]
        public bool SidePushRetractForBtn() => this.FeedIOModule.SidePushRetract();

        [Buttonable("扫码识别", Category = CategoryCommon, Order = 13)]
        public void ReadScanCodeForBtn()
        {
            Reset();
            ReadScanCode(SourceTrayPositionModule);
        }
    }
}