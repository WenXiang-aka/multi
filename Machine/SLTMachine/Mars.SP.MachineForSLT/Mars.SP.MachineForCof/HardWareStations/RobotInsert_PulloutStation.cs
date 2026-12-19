using Mars.SP.Common;
using Mars.SP.HardWare;
using Mars.SP.HardwareView.MotionCard;
using Mars.SP.Machine;
using Mars.SP.MachineForCof;
using Mars.SP.MControl.WPFControlLibrary;
using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Xml.Serialization;
using static System.Net.Mime.MediaTypeNames;

namespace Mars.SP.MachineForSLT
{
    public class RobotInsert_PulloutStation : HardwareStationBase
    {
        public RobotInsert_PulloutStation()
        {
            this.Name = "RobotInsert_PulloutStation";
            this.DisplayName = "机械手插拔模块";
        }
        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new RobotInsert_PulloutStationDemoView(this);
                return _demoUIBase;
            }

            set => _demoUIBase = value;
        }

        public string DrawerPosModuleName { get; set; } = "DrawerPosModule";

        [XmlIgnore]
        public DrawerPosModule DrawerPosModule;

        [XmlIgnore]
        public RobotGripperListModule RobotGripperListModule;

        public string PositionServerTrayMoveModuleName = "PositionServerTrayMoveModule";
        [XmlIgnore]
        public RobotPositionTrayMoveModule PositionTrayMoveModule;


        public string InsertProductModuleName = "InsertProductModule";
        [XmlIgnore]
        public InsertProductModule InsertProductModule;

        public string PullOutProductModuleName = "PullOutProductModule";
        [XmlIgnore]
        public PullOutProductModule PullOutProductModule;


        public override LogType LogType { get; set; } = LogType.RobotInsert_Pullout;
        public override bool IniHardware()
        {
            this.PositionTrayMoveModule = Modules.FirstOrDefault(m => m.Name == this.PositionServerTrayMoveModuleName) as RobotPositionTrayMoveModule;
            this.InsertProductModule = Modules.FirstOrDefault(m => m.Name == this.InsertProductModuleName) as InsertProductModule;
            this.PullOutProductModule = Modules.FirstOrDefault(m => m.Name == this.PullOutProductModuleName) as PullOutProductModule;
            return base.IniHardware();
        }
        public override bool Initialize()
        {
            foreach (var item in Modules)
            {
                item.Initialize();
            }

            return base.Initialize();
        }

        public ESLTTaskType CurrentTaskType { get; set; }
        private bool _isFLoadLUnLoadOneTime = false;

        public bool MoveToRobotSafePos()
        {
            bool rtn = false;
            if (this.StateType != Core.StateType.Running)
            {
                this.InsertProductModule.InsertOrPulloutProductPosModule.Reset();
                rtn = this.InsertProductModule.HeadUnLock();
                if (rtn) rtn = this.InsertProductModule.InsertOrPulloutProductPosModule.MoveToSafePosxyzr();
            }
            else
                this.ShowErrMessageBox("运行中，请停止运行后移动！");
            return rtn;
        }

        public override bool PreDoAction()
        {
            bool rtn = this.InsertProductModule.InsertOrPulloutProductPosModule.SafePosxyzr.CheckAxisPosCollectionInPos(1.0f);
            if (!rtn)
            {
                this.ShowErrMessageBox("机械手当前位置不在安全位置，请手动移动到安全位置后重新启动！");
                return rtn;
            }

            this.CurrentTaskType = StickFilmMachineStationManager.Instance.CurrentTask.ESLTTaskType;
            this.PullOutProductModule.VerifyPlaneModule.ResetPosIndex();
            if (this.CurrentTaskType == ESLTTaskType.Load)
            {
                if (rtn) rtn = this.InsertProductModule.CheckSeverTrayAndGripperState(false);
            }
            else if (this.CurrentTaskType == ESLTTaskType.UnLoad)
            {
                if (rtn) rtn = this.PullOutProductModule.CheckSeverTrayAndGripperState();
            }
            else if (this.CurrentTaskType == ESLTTaskType.FLoadLUnLoad)
            {
                this.IniVerifyPlaneAndPositionTrayResultDic();
                if (this.CurrentTaskType == ESLTTaskType.FLoadLUnLoad && MessageBoxHelper.ShowYesNo("是否无限循环?"))
                {

                    _isFLoadLUnLoadOneTime = false;
                }

                if (MessageBoxHelper.ShowYesNo("机械手插拔料站，是否为初始状态?"))
                {
                    this.InsertProductModule.Get_Put_RobotGripperListModule.RefreshGripperProductIndexList();
                    this.InsertProductModule.RefreshSeverTrayProduct(false);
                    this.PullOutProductModule.Get_Put_RobotGripperListModule.RefreshGripperProductIndexList();
                    this.PullOutProductModule.RefreshSeverTrayProduct(false);
                }
                else
                {
                    if (rtn) rtn = this.InsertProductModule.CheckSeverTrayAndGripperState(false);
                    if (rtn) rtn = this.PullOutProductModule.CheckSeverTrayAndGripperState();
                }

                if (MessageBoxHelper.ShowYesNo("先上后下？"))
                {
                    this._isSeverTrayFull = false;
                }
                else
                {
                    this._isSeverTrayFull = true;
                    this.PullOutProductModule.RefreshSeverTrayProduct(true);
                }
            }
            else if (this.CurrentTaskType == ESLTTaskType.FUnLoadLLoad)
            {
                this.IniVerifyPlaneAndPositionTrayResultDic();

                if (MessageBoxHelper.ShowYesNo("机械手插拔料站，是否为初始状态?"))
                {
                    this.InsertProductModule.Get_Put_RobotGripperListModule.RefreshGripperProductIndexList();
                    this.PullOutProductModule.Get_Put_RobotGripperListModule.RefreshGripperProductIndexList();
                    this.InsertProductModule.RefreshSeverTrayInsertAndPullOutProduct();
                }
                else
                {
                    if (rtn) rtn = this.InsertProductModule.CheckSeverTrayAndGripperState(false);
                    if (rtn) rtn = this.PullOutProductModule.CheckSeverTrayAndGripperState();
                }

                //this._isMoveAGV = true;
                this._isDrawerPositioned = false;
            }

            return rtn;
        }

        bool _isSeverTrayFull = false;
        bool _isMoveAGV = false;//hrj 0818 AGV可移动后，将_isMoveAGV相关代码放开可测试（未测试）action内应添加每个抽屉只定位一次
        bool _isDrawerPositioned = false;//当前抽屉是否已完成定位和打开检测
        public override bool Action(bool isContinual)
        {
            bool rtn = true;
            if (this.CurrentTaskType == ESLTTaskType.Load)
            {
                rtn = InsertProduct(GetInsertProduct, CheckInsertSeverTrayIsFull);
            }
            else if (this.CurrentTaskType == ESLTTaskType.UnLoad)
            {
                rtn = PullOutProduct(this.GetPullOutProduct);
            }
            else if (this.CurrentTaskType == ESLTTaskType.FLoadLUnLoad)
            {
                if (this._isSeverTrayFull)
                {
                    rtn = PullOutProduct(this.GetPullOutProduct, _isFLoadLUnLoadOneTime);

                    if (!_isFLoadLUnLoadOneTime && this.PullOutProductModule.CheckSeverTrayIsEmpty())
                    {
                        this.InsertProductModule.RefreshSeverTrayProduct(false);
                    }

                    if (_isFLoadLUnLoadOneTime && this.PullOutProductModule.CheckSeverTrayIsEmpty())
                    {
                        this.StateType = Core.StateType.Stoped;
                        return rtn;
                    }
                }
                else
                {
                    rtn = InsertProduct(GetInsertProduct, CheckInsertSeverTrayIsFull, _isFLoadLUnLoadOneTime);

                    if (!_isFLoadLUnLoadOneTime && this.InsertProductModule.CheckSeverTrayIsFull())
                    {
                        this.PullOutProductModule.RefreshSeverTrayProduct(true);
                        this.IniVerifyPlaneAndPositionTrayResultDic();
                    }
                }
            }
            else if (this.CurrentTaskType == ESLTTaskType.FUnLoadLLoad)
            {
                if (this.InsertProductModule.DrawerPosModule.IsDrawerPosInFlow.Value && !this._isDrawerPositioned)
                {
                    //只做抽屉定位、小车不动：在抽屉定位模块勾选[跳过小车(AGV)调度]即可
                    rtn = this.InsertProductModule.AGVAnd2_5DCamTest1();
                    if (!rtn)
                    {
                        this.ShowErrMessageBox("抽屉定位失败！");
                        return rtn;
                    }
                    MessageBoxHelper.ShowMessage($"抽屉定位成功！请手动打开抽屉！");
                    if (rtn) rtn = this.InsertProductModule.DrawerOpenPosCheck();
                    if (!rtn) return rtn;
                    this._isDrawerPositioned = true;
                }

                if (rtn) rtn = PullOutProduct(this.GetFPLIPullOutProcut, false);
                if (rtn) rtn = InsertProduct(this.GetFPLIInsertProcut, this.CheckFPLIInsertSeverTrayIsFull);
                if (rtn && this.CheckFPLIInsertSeverTrayIsFull())
                {
                    this.IniVerifyPlaneAndPositionTrayResultDic();
                    if (this.InsertProductModule.DrawerPosModule.IsDrawerPosInFlow.Value)
                    {
                        MessageBoxHelper.ShowMessage("插拔完成，请手动关闭抽屉，完成后点击确定！");
                        rtn = this.InsertProductModule.DrawerPosModule.MachineWorkCompleted();
                        if (!rtn)
                        {
                            this.ShowErrMessageBox("通知AGV工作完成失败，请检查AGV通信！");
                            return rtn;
                        }
                    }
                    this.StateType = Core.StateType.Stoped;
                    return rtn;
                }
            }

            return rtn;
        }

        private void IniVerifyPlaneAndPositionTrayResultDic()
        {
            this.InsertProductModule.IniPositionSeverTrayHom2DDic();
            this.PullOutProductModule.PositionSeverTrayHom2DDic = this.InsertProductModule.PositionSeverTrayHom2DDic;
            this.InsertProductModule.VerifyPlaneModule.IniVerifyPlaneResultDataDic();
            this.PullOutProductModule.VerifyPlaneModule.IniVerifyPlaneResultDataDic();
        }

        public bool InsertProduct(Func<int, Product> GetInsertProduct, Func<bool> CheckSeverTrayIsFullFunc, bool isOneTime = true)
        {
            bool rtn = true;

            if (this.IsAutoRun)
            {
                while (true)
                {
                    if (this.StateType == Core.StateType.Stoped) return rtn;
                    if (this.InsertProductModule.TrasferTrayIsFull() && this.InsertProductModule.TransferProductCylinder.IsStretch(out bool isStretch) && isStretch)
                    {
                        break;
                    }

                    Thread.Sleep(200);
                }

                rtn = this.InsertProductModule.GetProduct();
                if (rtn)
                {
                    this.InsertProductModule.TrasferTrayClear();
                    Task.Run(() => this.InsertProductModule.TransferProductCylinder.Retract());
                }
            }
            else
                rtn = this.InsertProductModule.CheckSeverTrayAndGripperState();

            while (rtn)
            {
                if (this.StateType == Core.StateType.Stoped) return rtn;
                int gripperProductIndex = this.InsertProductModule.Get_Put_RobotGripperListModule.CheckGripperIndex();
                Product product = GetInsertProduct?.Invoke(gripperProductIndex);

                if (product != null)
                {
                    if (gripperProductIndex >= 0)
                    {
                        int productIndex = product.Index - 1;

                        if (product.InsertGripperIndex < 0)
                            gripperProductIndex = this.InsertProductModule.Get_Put_RobotGripperListModule.GetGripperIndex();
                        else
                            gripperProductIndex = this.InsertProductModule.Get_Put_RobotGripperListModule.GetGripperIndex(product.InsertGripperIndex - 1);

                        bool isReRetry = false;
                        if (this.ShowYesNoMessageBox("插产品失败是否重试！", () =>
                        {
                            if (isReRetry)
                            {
                                rtn = true;
                                this.InsertProductModule.Get_Put_RobotGripperListModule.ServoCylinderListModule.GripperModules[gripperProductIndex].ResetServoGripper();
                                this.InsertProductModule.Get_Put_RobotGripperListModule.ServoGripperListModule.GripperModules[gripperProductIndex].ResetServoGripper();
                                this.InsertProductModule.Get_Put_RobotGripperListModule.ServoGripperListModule.RetractGripper(gripperProductIndex);
                                this.InsertProductModule.Get_Put_RobotGripperListModule.ServoCylinderListModule.RetractGripper(gripperProductIndex);
                                if (rtn) rtn &= this.InsertProductModule.HeadUnLock();
                            }
                            else
                                isReRetry = true;

                            this.InsertProductModule.VerifyPlaneModule.GetPlaneMeasurePos(productIndex);
                            if (this.InsertProductModule.VerifyPlaneModule.IsChangedPosIndex)
                            {
                                if (rtn) rtn &= this.InsertProductModule.VerifyPlane(productIndex);
                                if (rtn) rtn &= this.InsertProductModule.PositionSeverTray();
                            }

                            if (rtn) rtn &= this.InsertProductModule.PositionProduct(productIndex, gripperProductIndex);
                            if (rtn) rtn &= this.InsertProductModule.InsertProduct(gripperProductIndex);
                            return rtn;
                        }))
                        {
                            rtn = true;
                        }
                        else rtn = false;

                        if (rtn)
                        {
                            product.IsHaveProduct = true;
                            product.IsInserted = true;
                        }

                        //if (rtn) rtn &= this.InsertProductModule.MoveToHeadUplift();
                        if (rtn) rtn &= this.InsertProductModule.PositionTrayMoveModule.MoveToCameraTPProductMarkZ1();
                    }
                    else
                    {
                        if (this.IsAutoRun)
                        {
                            this.InsertProductModule.VerifyPlaneModule.Insert_PullOutPosZ.Value = double.NaN;
                            //if (this.InsertProductModule.TrasferTrayIsFull() && this.InsertProductModule.TransferProductCylinder.IsStretch(out bool isStretch) && isStretch)
                            //{
                            //}
                            //else RZ不能先转，要离开后才能转hrj 0814

                            if (this.CurrentTaskType != ESLTTaskType.FUnLoadLLoad)
                                if (rtn) rtn &= this.InsertProductModule.InsertOrPulloutProductPosModule.MoveToSafePosxyzr();

                            if (CheckSeverTrayIsFullFunc != null && CheckSeverTrayIsFullFunc.Invoke())
                            {
                                if (!this.IsAutoRun) this.ShowInfoMessageBox("服务器产品已插拔完成！");
                                this.InsertProductModule.VerifyPlaneModule.ResetPosIndex();
                                this._isSeverTrayFull = true;
                                if (isOneTime && this.CurrentTaskType == ESLTTaskType.Load)
                                    this.StateType = Core.StateType.Stoped;
                                return rtn;
                            }
                            else
                                return rtn;
                        }
                        else
                        {
                            if (rtn && this.ShowYesNoMessageBox("请放料料后继续!"))
                            {
                                this.InsertProductModule.VerifyPlaneModule.Insert_PullOutPosZ.Value = double.NaN;
                                if (rtn) rtn = this.InsertProductModule.GetProduct();
                            }
                            else
                                return rtn;
                        }
                    }
                }

                if (CheckSeverTrayIsFullFunc != null && CheckSeverTrayIsFullFunc.Invoke())
                {
                    if (rtn) rtn &= this.InsertProductModule.InsertOrPulloutProductPosModule.MoveToSafePosxyzr();
                    if (!this.IsAutoRun) this.ShowInfoMessageBox("服务器产品已插拔完成！");
                    this.InsertProductModule.VerifyPlaneModule.ResetPosIndex();
                    this._isSeverTrayFull = true;
                    if (isOneTime && this.CurrentTaskType == ESLTTaskType.Load)
                        this.StateType = Core.StateType.Stoped;
                    return rtn;
                }

            }


            return rtn;
        }

        private Product GetInsertProduct(int gripperIndex)
        {
            return this.InsertProductModule.GetSeverTrayEmptyProduct();
        }

        private bool CheckInsertSeverTrayIsFull()
        {
            return this.InsertProductModule.CheckSeverTrayIsFull();
        }

        private bool CheckFPLIInsertSeverTrayIsFull()
        {
            return this.PositionTrayMoveModule.Tray.Products.FirstOrDefault(p => !p.IsInserted && p.IsEnable) == null;
        }

        private Product GetFPLIInsertProcut(int gripperIndex)
        {
            return this.InsertProductModule.GetSeverTrayNotInsertProduct(gripperIndex);
        }


        private bool PullOutProduct(Func<int, Product> GetPullOutProductFunc, bool isMoveSafeAfterPutProduct = true, bool isOneTime = true)
        {
            bool rtn = true;

            while (rtn)
            {
                if (this.StateType == Core.StateType.Stoped) return rtn;
                int gripperProductIndex = this.PullOutProductModule.Get_Put_RobotGripperListModule.CheckGripperIndex();
                Product product = GetPullOutProductFunc?.Invoke(gripperProductIndex);

                if (product != null)
                {
                    int productIndex = product.Index - 1;
                    if (gripperProductIndex >= 0)
                    {
                        if (product.PullOutGripperIndex < 0)
                            gripperProductIndex = this.PullOutProductModule.Get_Put_RobotGripperListModule.GetGripperIndex();
                        else
                            gripperProductIndex = this.PullOutProductModule.Get_Put_RobotGripperListModule.GetGripperIndex(product.PullOutGripperIndex - 1);
                        this.AddInfo($"当前夹爪号{gripperProductIndex + 1}");
                        bool isReRetry = false;
                        if (this.ShowYesNoMessageBox("拔产品失败是否重试！", () =>
                        {
                            if (isReRetry)
                            {
                                rtn = true;
                                this.PullOutProductModule.Get_Put_RobotGripperListModule.ServoCylinderListModule.GripperModules[gripperProductIndex].ResetServoGripper();
                                this.PullOutProductModule.Get_Put_RobotGripperListModule.ServoGripperListModule.GripperModules[gripperProductIndex].ResetServoGripper();
                                this.PullOutProductModule.Get_Put_RobotGripperListModule.ServoGripperListModule.StretchGripper(gripperProductIndex);
                                this.PullOutProductModule.Get_Put_RobotGripperListModule.ServoCylinderListModule.RetractGripper(gripperProductIndex);
                                if (rtn) rtn &= this.InsertProductModule.HeadUnLock();
                            }
                            else
                                isReRetry = true;

                            this.PullOutProductModule.VerifyPlaneModule.GetPlaneMeasurePos(productIndex);
                            if (this.PullOutProductModule.VerifyPlaneModule.IsChangedPosIndex)
                            {
                                if (rtn) rtn &= this.PullOutProductModule.VerifyPlane(productIndex);
                                if (rtn) rtn &= this.PullOutProductModule.PositionSeverTray();
                            }

                            if (rtn) rtn &= this.PullOutProductModule.PositionProduct(productIndex, gripperProductIndex);
                            if (rtn) rtn &= this.PullOutProductModule.PullOutProduct(gripperProductIndex);

                            return rtn;
                        }))
                        {
                            rtn = true;
                        }
                        else rtn = false;

                        if (rtn)
                        {
                            product.IsHaveProduct = false;
                            product.IsPullOuted = true;
                        }

                        // if (rtn) rtn &= this.PullOutProductModule.MoveToHeadUplift();
                        if (rtn) rtn &= this.PullOutProductModule.PositionTrayMoveModule.MoveToCameraTPProductMarkZ1();
                    }
                    else
                    {

                        bool isStretch = false;
                        //if (this.CurrentTaskType == ESLTTaskType.FUnLoadLLoad)
                        //{
                        //    if (this.PullOutProductModule.TrasferTrayIsEmpty() && this.PullOutProductModule.TransferProductCylinder.IsStretch(out isStretch) && isStretch &&
                        //        this.InsertProductModule.TrasferTrayIsFull() && this.InsertProductModule.TransferProductCylinder.IsStretch(out isStretch) && isStretch)
                        //    { }
                        //    else//RZ不能先转，要离开后才能转hrj 0814
                        //    {
                        //        if (rtn) rtn &= this.PullOutProductModule.InsertOrPulloutProductPosModule.MoveToSafePosxyzr();
                        //    }
                        //}
                        //else//需添加过度点
                        {
                            if (rtn) rtn &= this.PullOutProductModule.InsertOrPulloutProductPosModule.MoveToSafePosxyzr();
                        }


                        while (true)
                        {
                            if (this.StateType == Core.StateType.Stoped) return rtn;
                            if (this.PullOutProductModule.TrasferTrayIsEmpty() && this.PullOutProductModule.TransferProductCylinder.IsStretch(out isStretch) && isStretch)
                            {
                                break;
                            }

                            Thread.Sleep(200);
                        }

                        if (this.CurrentTaskType == ESLTTaskType.FUnLoadLLoad)
                        {
                            isStretch = false;
                            while (true)
                            {
                                if (this.StateType == Core.StateType.Stoped) return rtn;
                                if (this.InsertProductModule.TrasferTrayIsFull() && this.InsertProductModule.TransferProductCylinder.IsStretch(out isStretch) && isStretch)
                                {
                                    break;
                                }

                                Thread.Sleep(200);
                            }
                        }

                        if (rtn) rtn &= this.PullOutProductModule.PutProduct(isMoveSafeAfterPutProduct);
                        if (rtn)
                        {
                            this.PullOutProductModule.SetTrasferTrayState();
                            Task.Run(() =>
                            {
                                this.PullOutProductModule.TransferProductCylinder.Retract();
                            });
                        }

                        if (this.IsAutoRun)
                        {
                            this.PullOutProductModule.VerifyPlaneModule.Insert_PullOutPosZ.Value = double.NaN;
                            return rtn;
                        }
                        else
                        {
                            if (rtn) rtn &= this.PullOutProductModule.PosProductCylinder.Retract();
                            if (rtn && this.ShowYesNoMessageBox("请在中转取料后继续后继续!"))
                            {
                                this.PullOutProductModule.VerifyPlaneModule.Insert_PullOutPosZ.Value = double.NaN;
                            }
                            else
                                return rtn;
                        }
                    }
                }
                else
                {
                    if (rtn) rtn &= this.PullOutProductModule.InsertOrPulloutProductPosModule.MoveToSafePosxyzr();
                    while (true)
                    {
                        if (this.StateType == Core.StateType.Stoped) return rtn;
                        if (this.PullOutProductModule.TrasferTrayIsEmpty() && this.PullOutProductModule.TransferProductCylinder.IsStretch(out bool isStretch) && isStretch)
                        {
                            break;
                        }

                        Thread.Sleep(200);
                    }

                    if (this.CurrentTaskType == ESLTTaskType.FUnLoadLLoad)
                    {
                        while (true)
                        {
                            if (this.StateType == Core.StateType.Stoped) return rtn;
                            if (this.InsertProductModule.TrasferTrayIsFull() && this.InsertProductModule.TransferProductCylinder.IsStretch(out bool isStretch) && isStretch)
                            {
                                break;
                            }

                            Thread.Sleep(200);
                        }
                    }

                    if (rtn) rtn &= this.PullOutProductModule.PutProduct(isMoveSafeAfterPutProduct);
                    this.PullOutProductModule.VerifyPlaneModule.ResetPosIndex();

                    if (rtn)
                    {
                        this.PullOutProductModule.SetTrasferTrayState();
                        Task.Run(() => { this.PullOutProductModule.TransferProductCylinder.Retract(); });
                    }

                    if (this.IsAutoRun)
                    {
                        this._isSeverTrayFull = false;
                        if (isOneTime && this.CurrentTaskType == ESLTTaskType.UnLoad)
                            this.StateType = Core.StateType.Stoped;
                        return rtn;
                    }
                    else
                    {
                        if (rtn) rtn &= this.PullOutProductModule.PosProductCylinder.Stretch();
                        this.ShowInfoMessageBox("服务器产品已拔料完成！");
                        return rtn;
                    }
                }
            }

            return rtn;
        }

        private Product GetPullOutProduct(int gripperIndex = 0)
        {
            return this.PullOutProductModule.GetSeverTrayHaveProduct();
        }
        private Product GetFPLIPullOutProcut(int gripperIndex = 0)
        {
            return this.PullOutProductModule.GetSeverTrayNotPullOutProduct(gripperIndex);
        }

        private bool FirstPullOutLastInsert()
        {
            bool rtn = false;
            return rtn;
        }
    }
}
