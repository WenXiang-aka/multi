using Mars.SP.Common;
using Mars.SP.HardWare;
using Mars.SP.HardwareView.MotionCard;
using Mars.SP.Machine;
using Mars.SP.MControl;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mars.SP.MachineForSLT
{
    public class PullOutProductModule : InsertOrPulloutProductBaseModule
    {
        public PullOutProductModule()
        {
            this.Name = "PullOutProductModule";
            this.DisplayName = "拔产品模块";
        }

        [XmlIgnore]
        public PositionTrayMoveModule TrasferTrayPositionModule;
        public override bool Initialize()
        {
            base.Initialize();
            TrasferTrayPositionModule = ModuleManager.Instance.GetModuleByName("AGVTransferUnLoadPositionTrayMoveModule") as PositionTrayMoveModule;
            return true;
        }

        public override bool Action()
        {
            bool rtn = false;
            this.VerifyPlaneModule.ResetPosIndex();
            rtn = CheckSeverTrayAndGripperState();

            while (rtn)
            {
                if (this.StateType == Core.StateType.Stoped) return rtn;

                Product product = GetSeverTrayHaveProduct();

                if (product != null)
                {
                    int gripperProductIndex = this.Get_Put_RobotGripperListModule.GetGripperIndex();
                    int productIndex = product.Index - 1;
                    if (gripperProductIndex >= 0)
                    {
                        this.VerifyPlaneModule.GetPlaneMeasurePos(productIndex);
                        if (this.VerifyPlaneModule.IsChangedPosIndex)
                        {
                            if (rtn) rtn &= VerifyPlane(productIndex);
                            if (rtn) rtn &= PositionSeverTray();
                        }

                        if (rtn) rtn &= PositionProduct(productIndex, gripperProductIndex);
                        if (rtn) rtn &= PullOutProduct(gripperProductIndex);
                        if (rtn) product.IsHaveProduct = false;
                        if (rtn) rtn &= MoveToHeadUplift();

                    }
                    else
                    {
                        if (rtn) rtn &= this.PutProduct();
                        if (rtn) rtn &= this.PosProductCylinder.Stretch();
                        if (rtn && this.Parent.ShowYesNoMessageBox("请在中转取料后继续后继续!"))
                        {
                            this.VerifyPlaneModule.Insert_PullOutPosZ.Value = double.NaN;
                        }
                        else
                            return rtn;
                    }
                }
                else
                {
                    if (rtn) rtn &= this.PutProduct();
                    if (rtn) rtn &= this.PosProductCylinder.Stretch();
                    this.Parent.ShowInfoMessageBox("服务器产品已拔料完成！");
                    return rtn;
                }
            }

            this.VerifyPlaneModule.ResetPosIndex();
            return rtn;
        }

        public bool CheckSeverTrayAndGripperState()
        {
            bool rtn = false;
            if (this.Get_Put_RobotGripperListModule.GripperList.Count < 3)
            {
                if (this.Parent.ShowYesNoMessageBox("夹爪是否重置未空，重新取料！"))
                {
                    this.Get_Put_RobotGripperListModule.RefreshGripperProductIndexList();
                }
                else
                    rtn = true;
            }

            if (!this.CheckSeverTrayHaveAllProduct())
            {
                if (this.Parent.ShowYesNoMessageBox("是否为满料服务器，从第1个产品开始拔？"))
                {
                    this.RefreshSeverTrayProduct(true);
                }
                else
                    rtn = true;
            }
            else
                rtn = true;
            return true;
        }

        public bool CheckSeverTrayIsEmpty()
        {
            return PositionTrayMoveModule.Tray.Products.ToList().FirstOrDefault(p => p.IsHaveProduct && p.IsEnable) == null;
        }
        public bool CheckSeverTrayHaveAllProduct()
        {
            return PositionTrayMoveModule.Tray.Products.ToList().All(p => p.IsHaveProduct && p.IsEnable);
        }
        public Product GetSeverTrayHaveProduct()
        {
            Product product = null;
            product = this.PositionTrayMoveModule.Tray.Products.FirstOrDefault(p => p.IsHaveProduct && p.IsEnable);
            return product;
        }

        public Product GetSeverTrayNotPullOutProduct(int gripperIndex)
        {
            return this.PositionTrayMoveModule.Tray.Products.FirstOrDefault(p => !p.IsPullOuted && p.IsEnable /*&& (gripperIndex == (p.PullOutGripperIndex - 1) || p.PullOutGripperIndex < 0)*/);
        }


        public bool TrasferTrayIsEmpty()
        {
            return this.TrasferTrayPositionModule.Tray.Products.ToList().FirstOrDefault(p => p.IsHaveProduct && p.IsEnable) == null;
        }
        public bool PullOutProduct(int gripperIndex)
        {
            bool rtn = false;
            this.AddInfo("拔料开始...");
            TaskHelper.MultiFuncExcute(out var gripperRestractTaskList, false, 10 * 1000,
                 new Func<bool>(() => this.Insert_PutOut_RobotGripperListModule.ServoCylinderListModule.RestractAllGripper()));
            rtn = this.MoveToTragetInsert_PullOutPointXYR();
            if (rtn) rtn &= TaskHelper.WaitTasksCompletion(5 * 1000, gripperRestractTaskList);

            if (rtn) rtn &= Insert_PullOutZMoveProcess();

            if (rtn) rtn &= this.HeadLock();
 
            if (rtn) rtn &= this.Insert_PutOut_RobotGripperListModule.PullOut(gripperIndex);
            if (rtn) this.ResetInsert_PullOutPointXYR();
            rtn &= this.HeadUnLock();
            this.AddInfo(rtn,"拔料结束");
            return rtn;
        }

        public bool PullOutOneProduct()
        {

            //if (rtn) rtn &= this.MoveToHeadToProDrawerPos();
            //if (rtn) rtn &= PositionDrawer(this._drawerIndex);
            //if (rtn) rtn &= DrawerOpenPosCheck();
            bool rtn = VerifyPlane(this._productIndex);
            //this.ProductIndex.Value = (int)(this.GetEmptyProduct()?.Index + 1);
            //this.GripperIndex.Value = this.RobotGripperListModule.GetIndexGripper()+1;
            if (rtn) rtn &= PositionSeverTray();
            if (rtn) rtn &= PositionProduct(this._productIndex, this._gripperIndex);
            if (rtn) rtn &= PullOutProduct(this._gripperIndex);
            if (rtn) rtn &= MoveToHeadUpliftToSafePos();

            if (rtn) rtn &= this.PutProduct();

            return rtn;
        }


        public bool PutProduct(bool isMoveSafeAfterPutProduct = true)
        {
            bool rtn = false;

            this.AddInfo("放料开始...");
            rtn = TransferProductCylinder.IsStretch(out bool isStretch) && isStretch;
            if (!rtn)
            {
                if (this.Parent.ShowYesNoMessageBox($"{this.DisplayName}{TransferProductCylinder.DisplayName} 未伸出，是否伸出？"))
                {
                    rtn = TransferProductCylinder.Stretch();
                }
            }

            if (rtn)
            {
                //rtn = this.InsertOrPulloutProductPosModule.MoveToSafePosxyzr();

                TaskHelper.MultiFuncExcute(out var gripperPreActionTaskList, false, 10 * 1000,
                 new Func<bool>(() => this.PosProductCylinder.Retract()),
                 new Func<bool>(() => this.Get_Put_RobotGripperListModule.ServoCylinderListModule.RestractAllGripper()));

                if (rtn) rtn &= this.InsertOrPulloutProductPosModule.MoveToProGetOrPutProductRelZHeight();
                if (rtn) rtn &= this.InsertOrPulloutProductPosModule.MoveToGetOrPutProductPosxyr();

                if (rtn) rtn &= TaskHelper.WaitTasksCompletion(5 * 1000, gripperPreActionTaskList);

                if (rtn) rtn &= this.InsertOrPulloutProductPosModule.MoveToGetOrPutProductZHeight();
                if (rtn) rtn &= this.Get_Put_RobotGripperListModule.ServoCylinderListModule.StretchAllGripper();
                if (rtn) rtn &= this.Get_Put_RobotGripperListModule.ServoGripperListModule.StretchAllGripper();



                TaskHelper.MultiFuncExcute(out var gripperRestractTaskList, false, 10 * 1000,
                    new Func<bool>(() => this.PosProductCylinder.Stretch()),
                    new Func<bool>(() => this.Get_Put_RobotGripperListModule.ServoCylinderListModule.RestractAllGripper())
                  );

                if (rtn) rtn &= this.InsertOrPulloutProductPosModule.MoveToProGetOrPutProductRelZHeight();
                if (rtn) rtn &= TaskHelper.WaitTasksCompletion(5 * 1000, gripperRestractTaskList);
                if (isMoveSafeAfterPutProduct) if (rtn) rtn &= this.InsertOrPulloutProductPosModule.MoveToSafePosxyzr();
            }

            if (rtn) this.Get_Put_RobotGripperListModule.RefreshGripperProductIndexList();
            this.VerifyPlaneModule.ResetPosIndex();

            this.AddInfo(rtn,"放料结束");
            return rtn;
        }


        public void SetTrasferTrayState()
        {
            foreach (var item in this.TrasferTrayPositionModule.Tray.Products)
            {
                if (item.IsEnable) item.IsHaveProduct = true;
            }

        }



        [Buttonable("重置服务器产品（满）", Category = CategoryCommon, Order = 10)]
        public void ResetSeverTrayProductForBtn()
        {
            this.Reset();
            this.RefreshSeverTrayProduct(true);
        }

   


        [Buttonable("拔产品", Category = CategoryInsertOrPulloutProduct, Order = 5)]
        public void PullOutProductForBtn()
        {
            this.Reset();
            this.PullOutProduct(this._gripperIndex);
        }


        [Buttonable("拔单个产品流程", Category = CategoryInsertOrPulloutProduct, Order = 11)]
        public void PullOutProgramForBtn()
        {
            this.Reset();
            this.PullOutOneProduct();
        }

        [Buttonable("放产品", Category = CategoryInsertOrPulloutProduct, Order = 12)]
        public void GetProductForBtn()
        {
            this.Reset();
            this.PutProduct();
        }
    }
}
