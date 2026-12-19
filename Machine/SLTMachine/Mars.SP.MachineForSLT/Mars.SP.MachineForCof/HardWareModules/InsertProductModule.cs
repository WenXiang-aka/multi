using HalconDotNet;
using HandyControl.Controls;
using Mars.SP.Common;
using Mars.SP.HardWare;
using Mars.SP.HardwareView.MotionCard;
using Mars.SP.Machine;
using Mars.SP.MControl;
using Mars.SP.Vision.Core;
using Mars.SP.Vision.Halcon;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Xml.Serialization;

namespace Mars.SP.MachineForSLT
{
    public class InsertProductModule : InsertOrPulloutProductBaseModule
    {
        public InsertProductModule()
        {
            this.Name = "InsertProductModule";
            this.DisplayName = "插产品模块";
        }


        public override bool Create()
        {
            base.Create();
            Insert_PullOutPosxyr.AxisList = new ObservableCollection<AxisPos>();
            if (!string.IsNullOrEmpty(AxisXName)) Insert_PullOutPosxyr.AxisList.Add(new AxisPos() { AxisName = "X", Pos = 0 });
            if (!string.IsNullOrEmpty(AxisYName)) Insert_PullOutPosxyr.AxisList.Add(new AxisPos() { AxisName = "Y", Pos = 0 });
            if (!string.IsNullOrEmpty(AxisRName)) Insert_PullOutPosxyr.AxisList.Add(new AxisPos() { AxisName = "R", Pos = 0 });

            return true;
        }


        [XmlIgnore]
        public PositionTrayMoveModule TrasferTrayPositionModule;
        public override bool Initialize()
        {
            base.Initialize();
            TrasferTrayPositionModule = ModuleManager.Instance.GetModuleByName("AGVTransferLoadPositionTrayMoveModule") as PositionTrayMoveModule;
            return true;
        }

        public bool GetProduct()
        {
            bool rtn = false;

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
                TaskHelper.MultiFuncExcute(out var gripperPreActionTaskList, false, 10*1000,
                    new Func<bool>(() => this.PosProductCylinder.Stretch()),
                    new Func<bool>(() => this.Get_Put_RobotGripperListModule.ServoCylinderListModule.RestractAllGripper()),
                    new Func<bool>(() =>
                    {
                        bool rtn1 = this.Get_Put_RobotGripperListModule.ServoGripperListModule.StretchAllGripper();
                        //if (rtn1) rtn1 &= this.Get_Put_RobotGripperListModule.ServoCylinderListModule.StretchAllGripper();
                        return rtn1;
                    })
                  );

                if (rtn) rtn &= this.InsertOrPulloutProductPosModule.MoveToProGetOrPutProductRelZHeight();
                if (rtn) rtn &= this.InsertOrPulloutProductPosModule.MoveToGetOrPutProductPosxyr();
                if (rtn) rtn &= this.HeadUnLock();
                
                if (rtn) rtn &= TaskHelper.WaitTasksCompletion(5 * 1000, gripperPreActionTaskList);

                if (rtn) rtn &= this.InsertOrPulloutProductPosModule.MoveToGetOrPutProductZHeight();
                if (rtn) rtn &= this.Get_Put_RobotGripperListModule.ServoCylinderListModule.StretchAllGripper();
                if (rtn) rtn &= this.Get_Put_RobotGripperListModule.ServoGripperListModule.RestractAllGripper();
               

                //if (rtn && IsEnableDownCamLocate.Value)rtn &= this.DownCamLocateModule.ProductLocate();

                TaskHelper.MultiFuncExcute(out var gripperRestractTaskList, false, 10 * 1000,
                    new Func<bool>(() => this.PosProductCylinder.Retract()),
                    new Func<bool>(() => this.Get_Put_RobotGripperListModule.ServoCylinderListModule.RestractAllGripper())
                  );
                if (rtn && IsEnableDownCamLocate) this.DownCamLocateModule.ProductLocate();

                if (rtn) rtn &= this.InsertOrPulloutProductPosModule.MoveToProGetOrPutProductRelZHeight();

                if (rtn) rtn &= TaskHelper.WaitTasksCompletion(5 * 1000, gripperRestractTaskList);
                if (rtn) rtn &= this.InsertOrPulloutProductPosModule.MoveToSafePosxyzr();
            }


            if (rtn) this.Get_Put_RobotGripperListModule.RefreshGripperProductIndexList();
            this.VerifyPlaneModule.ResetPosIndex();

            return rtn;
        }

        public bool InsertProduct(int gripperIndex)
        {
            bool rtn = false;
            TaskHelper.MultiFuncExcute(out var gripperRestractTaskList, false, 10 * 1000,
                 new Func<bool>(() => this.Insert_PutOut_RobotGripperListModule.ServoCylinderListModule.RestractAllGripper()));
            rtn = this.MoveToTragetInsert_PullOutPointXYR();
            if (rtn) rtn &= TaskHelper.WaitTasksCompletion(5 * 1000, gripperRestractTaskList);

            if (rtn) rtn &= this.HeadUnLock();
            if (rtn) rtn &= Insert_PullOutZMoveProcess();

            if (rtn) rtn &= this.HeadLock();
            if (rtn) rtn &= this.Insert_PutOut_RobotGripperListModule.Insert(gripperIndex, true);
            //if (rtn) this.ResetInsert_PullOutPointXYR();
            rtn &= this.HeadUnLock();
            return rtn;
        }

     
        public bool InsertOneProduct()
        {
            bool rtn = this.GetProduct();
            //if (rtn) rtn &= this.MoveToHeadToProDrawerPos();
            //if (rtn) rtn &= PositionDrawer(this._drawerIndex);
            //if (rtn) rtn &= DrawerOpenPosCheck();
            if (rtn) rtn &= VerifyPlane(this._productIndex);
            //this.ProductIndex.Value = (int)(this.GetEmptyProduct()?.Index + 1);
            //this.GripperIndex.Value = this.RobotGripperListModule.GetIndexGripper()+1;
            if (rtn) rtn &= PositionSeverTray();
            if (rtn) rtn &= PositionProduct(this._productIndex, this._gripperIndex);
            if (rtn) rtn &= InsertProduct(this._gripperIndex);
            if (rtn) rtn &= MoveToHeadUpliftToSafePos();

            return rtn;
        }

        public override bool Action()
        {
            bool rtn = true;
            //int gripperProductIndex = this.Get_Put_RobotGripperListModule.CurrentGripperIndex;
            //this.Get_Put_RobotGripperListModule.RefreshGripperProductIndexList();
            if (this.Parent.IsAutoRun)
            {
                while (true)
                {
                    if (this.StateType == Core.StateType.Stoped) return rtn;
                    if (TrasferTrayIsFull() && !this.Parent.GetPrevStationListAnyIsBusy() && TransferProductCylinder.IsStretch(out bool isStretch) && isStretch)
                        break;
                    Thread.Sleep(200);
                } 

                rtn = this.GetProduct();
            }
            else 
                rtn = CheckSeverTrayAndGripperState();

            while (rtn)
            {
                if (this.StateType == Core.StateType.Stoped) return rtn;

                Product product = GetSeverTrayEmptyProduct();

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
                        if (rtn) rtn &= InsertProduct(gripperProductIndex);
                        if (rtn) product.IsHaveProduct = true;
                        if (rtn) rtn &= MoveToHeadUplift();
                    }
                    else
                    {

                        if (rtn && this.Parent.ShowYesNoMessageBox("请放料料后继续!"))
                        {
                            this.VerifyPlaneModule.Insert_PullOutPosZ.Value = double.NaN;
                            if (rtn) rtn = this.GetProduct();
                        }
                        else
                            return rtn;

                    }
                }

                if (this.CheckSeverTrayIsFull())
                {
                    this.Parent.ShowInfoMessageBox("服务器产品已插拔完成！");
                    return rtn;
                }

            }

            this.VerifyPlaneModule.ResetPosIndex();
            return rtn;
        }


        public bool CheckSeverTrayAndGripperState(bool isGetProduct = true)
        {
            bool rtn = true;

            if (this.Get_Put_RobotGripperListModule.GripperList.Count < 2 && this.Get_Put_RobotGripperListModule.GripperList.Count > 0)
            {
                if (this.Parent.ShowYesNoMessageBox("是否重置夹爪产品列表，重新取料？"))
                {
                    if (isGetProduct) rtn = this.GetProduct();
                    else
                    {
                        this.Get_Put_RobotGripperListModule.RefreshGripperProductIndexList();
                    }
                }
                else
                    rtn = true;
            }
            else
            {
                if (isGetProduct) rtn = this.GetProduct();
            }


            if (this.CheckSeverTrayHaveAnyNotEmpty())
            {
                if (this.Parent.ShowYesNoMessageBox("是否清空服务器产品列表，从第1个产品开始插拔？"))
                {
                    this.RefreshSeverTrayProduct(false);
                }
                else
                    rtn = true;
            }
            else
                rtn = true;
            return true;
        }

        public bool TrasferTrayIsFull()
        {
            return this.TrasferTrayPositionModule.Tray.Products.ToList().FirstOrDefault(p => !p.IsHaveProduct && p.IsEnable) == null;
        }


        public void TrasferTrayClear()
        {
            foreach (var item in this.TrasferTrayPositionModule.Tray.Products)
            {
                if (item.IsEnable) item.IsHaveProduct = false;
            }

        }

        public bool CheckSeverTrayHaveAnyNotEmpty()
        {
            return PositionTrayMoveModule.Tray.Products.ToList().Any(p => p.IsHaveProduct && p.IsEnable);
        }

        public bool CheckSeverTrayIsFull()
        {
            return PositionTrayMoveModule.Tray.Products.ToList().FirstOrDefault(p => !p.IsHaveProduct && p.IsEnable) == null;
        }

        public Product GetSeverTrayEmptyProduct()
        {
            Product product = null;
            product = this.PositionTrayMoveModule.Tray.Products.FirstOrDefault(p => !p.IsHaveProduct && p.IsEnable);
            return product;
        }

        public void RefreshSeverTrayInsertAndPullOutProduct()
        {
            foreach (var item in PositionTrayMoveModule.Tray.Products)
            {
                item.IsPullOuted = false;
                item.IsInserted = false;
            }
        }

        public Product GetSeverTrayNotInsertProduct(int gripperIndex)
        {
           return this.PositionTrayMoveModule.Tray.Products.FirstOrDefault(p => !p.IsInserted && p.IsEnable /*&& (gripperIndex == (p.InsertGripperIndex - 1) || p.InsertGripperIndex < 0)*/);
        }


        [Buttonable("清空服务器产品", Category = CategoryCommon, Order = 10)]
        public void ClearSeverTrayProductForBtn()
        {
            this.Reset();
            this.RefreshSeverTrayProduct(false);
        }


        [Buttonable("取产品", Category = CategoryInsertOrPulloutProduct, Order = 1)]
        public void GetProductForBtn()
        {
            this.Reset();
            this.GetProduct();
        }

        [Buttonable("插产品", Category = CategoryInsertOrPulloutProduct, Order = 5)]
        public void InsertProductForBtn()
        {
            this.Reset();
            this.InsertProduct(this._gripperIndex);
        }

        [Buttonable("插单个产品流程", Category = CategoryInsertOrPulloutProduct, Order = 12)]
        public void InsertProgramForBtn()
        {
            this.Reset();
            this.InsertOneProduct();
        }

    }
}
