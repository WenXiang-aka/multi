/************************************************************************
 * 项目名称 :  Mars.SP.Machine
 * 项目描述 :     
 * 类 名 称 :  TrayModule
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/7/16 18:15:09
 * 更新时间 :  2025/7/16 18:15:09
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.Common;
using Mars.SP.HardWare;
using Mars.SP.HardwareView.MotionCard;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using Mars.SP.Vision.Core;
using MaterialDesignThemes.Wpf.Converters;
using Secs4Net;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Xml.Serialization;
using static MaterialDesignThemes.Wpf.Theme.ToolBar;

namespace Mars.SP.Machine
{
    public class TrayMoveModule : HardwareModuleAxisAndCam
    {
        public TrayMoveModule()
        {
            //this.DemoUIBase = new TrayMoveModuleDemoView(this);
        }
        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new TrayMoveModuleDemoView(this);
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }

        public double AccTime { get; set; } = 0.1;

        [Browsable(true)]
        [DisplayName("X轴名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetAxisNames",
                 WindowTitle = "选择轴")]
        public string AxisXName { get; set; }

        [Browsable(true)]
        [DisplayName("Y轴名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetAxisNames",
           WindowTitle = "选择轴")]
        public string AxisYName { get; set; }

        [Browsable(true)]
        [DisplayName("R轴名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetAxisNames",
          WindowTitle = "选择轴")]
        public string AxisRName { get; set; }


        [Browsable(true)]
        [DisplayName("Z轴名称")]
        [Editor(typeof(SmartSelectorEditor), typeof(SmartSelectorEditor))]
        [SelectorDataSource(SourceType = typeof(HardwareModuleBase), SourceMethod = "GetAxisNames",
            WindowTitle = "选择轴")]
        public string AxisZName { get; set; }

        [XmlIgnore]
        public AxisBase AxisZ { get; set; }

        [XmlIgnore]
        public AxisBase AxisX { get; set; }
        [XmlIgnore]
        public AxisBase AxisY { get; set; }
        [XmlIgnore]
        public AxisBase AxisR { get; set; }

        [XmlIgnore]
        public virtual Tray Tray { get; 
            set; } = new Tray();
        public AxisPosCollection BasePosxy { get; set; } = new AxisPosCollection() { PosName = "基准位置" };
        [Browsable(true)]
        public TrayPointType TrayPointType { get; set; } = TrayPointType.XY;
        public ParamDataItemBool IsXInverse { get; set; } = new ParamDataItemBool() { Label = "X方向取反" };
        public ParamDataItemBool IsYInverse { get; set; } = new ParamDataItemBool() { Label = "Y方向取反" };
        public ParamDataItenNum ColIndex { get; set; } = new ParamDataItenNum() { Label = "列序号（X）", Min = 1, DecimalPlaces = 0 };
        public ParamDataItenNum RowIndex { get; set; } = new ParamDataItenNum() { Label = "行序号（Y）", Min = 1, DecimalPlaces = 0 };
        public ParamDataItenNum ZWorkPos { get; set; } = new ParamDataItenNum() { Label = "Z轴工作位置", DecimalPlaces = 3 };
        public CarryModule CarryModule { get; set; } = new CarryModule();

        public bool IsColMoveSuccess { get; set; } = false;

        public bool IsLoaded { get; set; } = false;
        public override bool Create()
        {
            this.HardWaresAndParams.DevicesNameList.Add(MotionCardName);
            if (!string.IsNullOrEmpty(AxisXName)) this.HardWaresAndParams.DeviceComponentsNameList.Add(AxisXName);
            if (!string.IsNullOrEmpty(AxisYName)) this.HardWaresAndParams.DeviceComponentsNameList.Add(AxisYName);
            if (!string.IsNullOrEmpty(AxisRName)) this.HardWaresAndParams.DeviceComponentsNameList.Add(AxisRName);

            if (this.TrayPointType == TrayPointType.X)
            {
                this.BasePosxy.AxisNum = 1;
                this.BasePosxy.Initialize();
            }

            if (this.TrayPointType == TrayPointType.Y)
            {
                this.BasePosxy.AxisNum = 1;
                this.BasePosxy.AxisList = new ObservableCollection<AxisPos>()
                {
                    new AxisPos(){  AxisName="Y"}
                };
            }

            if (this.TrayPointType == TrayPointType.XY)
            {
                this.BasePosxy.AxisNum = 2;
                this.BasePosxy.Initialize();
            }

            if (this.TrayPointType == TrayPointType.XYR)
            {
                this.BasePosxy.AxisNum = 3;
                this.BasePosxy.AxisList = new ObservableCollection<AxisPos>()
                {
                    new AxisPos() { AxisName = "X" },
                    new AxisPos() { AxisName = "Y" },
                    new AxisPos() { AxisName = "R" },
                };
            }

            this.CarryModule.Create();
            this.HardWaresAndParams.DeviceComponentsNameList.AddRange(CarryModule.HardWaresAndParams.DeviceComponentsNameList);

            return true;
        }

        public override bool IniHardware()
        {
            bool rtn = false;
            HardwareStationBase hardwareStation = this.Parent as HardwareStationBase;
            if (hardwareStation != null)
            {
                List<DeviceBase> devices = hardwareStation.HardWaresAndParams.Devices.ToList();
                if (devices.FirstOrDefault(m => m.Name == MotionCardName && m is MotionCardBase) is MotionCardBase card)
                {
                    this.MotionCard = card;
                    if (this.MotionCard != null)
                    {
                        this.AxisX = (AxisBase)this.MotionCard.GetAxis(this.AxisXName);
                        this.AxisY = (AxisBase)this.MotionCard.GetAxis(this.AxisYName);
                        this.AxisR = (AxisBase)this.MotionCard.GetAxis(this.AxisRName);

                        if (this.AxisX == null || this.AxisY == null || this.AxisY == null)
                            rtn = false;
                        else
                            rtn = true;
                    }
                }

                if (this.TrayPointType == TrayPointType.X && this.BasePosxy.AxisList.Count > 0) this.BasePosxy.AxisList[0].Axis = this.AxisX;
                if (this.TrayPointType == TrayPointType.Y && this.BasePosxy.AxisList.Count > 0) this.BasePosxy.AxisList[0].Axis = this.AxisY;
                if (this.TrayPointType == TrayPointType.XY && this.BasePosxy.AxisList.Count > 1)
                {
                    this.BasePosxy.AxisList[0].Axis = this.AxisX;
                    this.BasePosxy.AxisList[1].Axis = this.AxisY;
                }

                if (this.TrayPointType == TrayPointType.XYR)
                {
                    this.BasePosxy.AxisList[0].Axis = this.AxisX;
                    this.BasePosxy.AxisList[1].Axis = this.AxisY;
                    this.BasePosxy.AxisList[2].Axis = this.AxisR;
                }

                this.BasePosxy.ProMoveCheckEvent -= Pos_ProMoveCheckEvent;
                this.BasePosxy.ProMoveCheckEvent += Pos_ProMoveCheckEvent;

                this.CarryModule.Parent = this.Parent;
                this.CarryModule.ManualResetEvent = this.Parent.ManualResetEvent;
                this.CarryModule.IniHardware();
            }


            return rtn;
        }

       

        protected bool Pos_ProMoveCheckEvent()
        {
            return this.MoveBeforeAction();
        }

        public override bool Initialize()
        {
            this.InitialParams();

            this.HardWaresAndParams.Params.AddRange(Tray.SimpleParams);
            this.HardWaresAndParams.Params.Add(this.IsXInverse);
            this.HardWaresAndParams.Params.Add(this.IsYInverse);
            this.HardWaresAndParams.DeviceComponents.Add(this.AxisX);
            this.HardWaresAndParams.DeviceComponents.Add(this.AxisY);
            this.HardWaresAndParams.DeviceComponents.Add(this.AxisR);
            this.HardWaresAndParams.AxisPosCollections.Add(this.BasePosxy);

            this.CarryModule.Initialize();
            this.HardwareModuleBaseList.Add(CarryModule);
            this.HardWaresAndParams.DeviceComponents.AddRange(this.CarryModule.HardWaresAndParams.DeviceComponents);
            base.Initialize();
            return true;
        }

        public virtual List<double> GetPos(int colNumb, int rowNumb)
        {

            List<double> doubles = new List<double>();
            if (colNumb <= Tray.XNumb.Value && rowNumb <= Tray.YNumb.Value)
            {
                double colinterval = IsXInverse.Value ? -Tray.XInterval.Value : Tray.XInterval.Value;
                double rowinterval = IsYInverse.Value ? -Tray.YInterval.Value : Tray.YInterval.Value;

                if (TrayPointType.X == TrayPointType || TrayPointType.XY == TrayPointType || TrayPointType.XYR == TrayPointType)
                {
                    doubles.Add(BasePosxy.AxisList[0].Pos + (colNumb - 1) * colinterval);
                }

                if (TrayPointType.Y == TrayPointType || TrayPointType.XY == TrayPointType || TrayPointType.XYR == TrayPointType)
                {
                    int index = BasePosxy.AxisList.Count > 1 ? 1 : 0;
                    doubles.Add(BasePosxy.AxisList[index].Pos + (rowNumb - 1) * rowinterval);
                }
            }
            else
                throw new Exception($"输入Tray盘行列超出界限，Tray盘列数：{Tray.XNumb.Value}行数：{Tray.YNumb.Value}，输入索引{colNumb}，{rowNumb}");


            if (this.ConvertPos(doubles, out List<double> convertPos))
                return convertPos;
            else return doubles;
        }

        [XmlIgnore]
        public PointF[,] ProductsMovePointF;

        public List<Product> GetProducts(bool isNewTray = false)
        {
            var list = new List<Product>();
            var productList = new List<Product>();
            ProductsMovePointF = new PointF[(int)this.Tray.YNumb.Value + 1, (int)this.Tray.XNumb.Value + 1];
            bool isChangeXYNumb = this.Tray.IsApartRowAndCol.Value ?
                 (this.Tray.Products.Max(p => p.RowIndex) != (int)this.Tray.EndRow.Value ||
                 this.Tray.Products.Min(p => p.RowIndex) != (int)this.Tray.StartRow.Value ||
                 this.Tray.Products.Max(p => p.ColIndex) != (int)this.Tray.EndCol.Value ||
                 this.Tray.Products.Min(p => p.ColIndex) != (int)this.Tray.StartCol.Value)
                  : ((int)(this.Tray.YNumb.Value * this.Tray.XNumb.Value) != this.Tray.Products.Count ||
                this.Tray.Products.Max(p => p.RowIndex) != (int)this.Tray.YNumb.Value);
            if (isChangeXYNumb)
            {
                this.Parent.AddWarning($"{this.DisplayName}获取产品行列数与之前不一致,重新生成！");
                isNewTray = true;
            }

            if (isNewTray)
                productList = this.Tray.GetAllProducts();
            else
                productList = this.Tray.Products.ToList();

            this.Parent.AddInfo($"{this.DisplayName}获取产品列表,isNewTray：{isNewTray},行数：{this.Tray.YNumb.Value},列数：{this.Tray.XNumb.Value}");
            if (productList.Count == 0)
                return list;
            for (int i = 0; i < productList.Count; i++)
            {
                PointF pointF = new PointF();
                Product product = productList[i];
                if (this.TrayPointType == TrayPointType.X)
                {
                    pointF = new PointF((float)((IsXInverse.Value ? -product.Position.X : product.Position.X) + BasePosxy.AxisList[0].Pos), 0);
                }

                else if (this.TrayPointType == TrayPointType.Y)
                {
                    pointF = new PointF(0, (float)((IsYInverse.Value ? -product.Position.Y : product.Position.Y) + BasePosxy.AxisList[0].Pos));
                }

                else if (this.TrayPointType == TrayPointType.XY || this.TrayPointType == TrayPointType.XYR)
                {
                    pointF = new PointF((float)((IsXInverse.Value ? -product.Position.X : product.Position.X) + BasePosxy.AxisList[0].Pos),
                   (float)((IsYInverse.Value ? -product.Position.Y : product.Position.Y) + BasePosxy.AxisList[1].Pos));
                    ProductsMovePointF[(int)product.RowIndex, (int)product.ColIndex] = pointF;
                }
                product.MovePostion = pointF;
                list.Add(product);

            }

            return list;
        }


        /// <summary>
        /// 更新Tray中产品坐标
        /// </summary>
        /// <param name="tray"></param>
        /// <returns></returns>
        public void RefershTrayMovePostion(Tray tray)
        {
            var list = new List<Product>();
            var productList = new List<Product>();
            ProductsMovePointF = new PointF[(int)tray.YNumb.Value + 1, (int)tray.XNumb.Value + 1];

            productList = tray.Products.ToList();
            this.Parent.AddInfo($"{this.DisplayName}获取产品列表,行数：{tray.YNumb.Value},列数：{tray.XNumb.Value}");
            if (productList.Count == 0)
                return /*list*/;
            for (int i = 0; i < productList.Count; i++)
            {
                PointF pointF = new PointF();
                Product product = productList[i];
                if (this.TrayPointType == TrayPointType.X)
                {
                    pointF = new PointF((float)((IsXInverse.Value ? -product.Position.X : product.Position.X) + BasePosxy.AxisList[0].Pos), 0);
                }

                else if (this.TrayPointType == TrayPointType.Y)
                {
                    pointF = new PointF(0, (float)((IsYInverse.Value ? -product.Position.Y : product.Position.Y) + BasePosxy.AxisList[0].Pos));
                }

                else if (this.TrayPointType == TrayPointType.XY || this.TrayPointType == TrayPointType.XYR)
                {
                    pointF = new PointF((float)((IsXInverse.Value ? -product.Position.X : product.Position.X) + BasePosxy.AxisList[0].Pos),
                   (float)((IsYInverse.Value ? -product.Position.Y : product.Position.Y) + BasePosxy.AxisList[1].Pos));
                    ProductsMovePointF[(int)product.RowIndex, (int)product.ColIndex] = pointF;
                }

                product.MovePostion = pointF;
            }
        }


        //public List<PointF> GetProductPointFs()
        //{
        //    var list = new List<PointF>();
        //    var productPosList = this.Tray.GetProductPosList();
        //    if (productPosList.Count == 0)
        //        return list;
        //    for (int i = 0; i < productPosList.Count; i++)
        //    {
        //        PointF pointF = new PointF();

        //        if (this.TrayPointType == TrayPointType.X)
        //        {
        //            pointF = new PointF((float)((IsXInverse.Value ? -productPosList[i].X : productPosList[i].X) + BasePosxy.AxisList[0].Pos), 0);
        //        }

        //        else if (this.TrayPointType == TrayPointType.Y)
        //        {
        //            pointF = new PointF(0, (float)((IsYInverse.Value ? -productPosList[i].Y: productPosList[i].Y) + BasePosxy.AxisList[0].Pos));
        //        }

        //        else if (this.TrayPointType == TrayPointType.XY)
        //        {
        //            pointF = new PointF((float)((IsXInverse.Value ? -productPosList[i].X : productPosList[i].X) + BasePosxy.AxisList[0].Pos),
        //           (float)((IsYInverse.Value ? -productPosList[i].Y : productPosList[i].Y) + BasePosxy.AxisList[1].Pos));
        //        }

        //        list.Add(pointF);

        //    }

        //    return list;
        //}

        public bool MoveToByRowAndCol()
        {
            return MoveToByRowAndCol((int)this.ColIndex.Value, (int)this.RowIndex.Value);
        }

        public event Func<bool> MoveBeforeEvent; 
        public bool MoveToByRowAndCol(int colNumb, int rowNumb)
        {
            bool rtn = true;
            rtn = MoveBeforeAction();

            List<double> pos = GetPos(colNumb, rowNumb);
            if (TrayPointType == TrayPointType.X && pos.Count == 1)
            {
                if (rtn) rtn &= this.MoveTo((AxisBase)AxisX, pos[0]);
            }
            else if (TrayPointType == TrayPointType.Y && pos.Count == 1)
            {
                if (rtn) rtn &= this.MoveTo((AxisBase)AxisY, pos[0]);
            }
            else if ((TrayPointType == TrayPointType.XY || this.TrayPointType == TrayPointType.XYR) && pos.Count == 2)
            {
                if (rtn) rtn = this.MoveToTragetXY(pos[0], pos[1]);
                //if (rtn) rtn &= this.MoveTo((AxisBase)AxisX, pos[0], false);
                //Debug.WriteLine($"{rtn}{AxisX.Name}移动");
                //if (rtn) rtn &= this.MoveTo((AxisBase)AxisY, pos[1], false);
                //Debug.WriteLine($"{rtn}{AxisY.Name}移动");
                //rtn &= AxisX.CheckMotionDone();
                //Debug.WriteLine($"{rtn}{AxisX.Name}到位");
                //rtn &= AxisY.CheckMotionDone();
                //Debug.WriteLine($"{rtn}{AxisY.Name}到位");
            }
            return rtn;
        }

        protected bool MoveBeforeAction()
        {
            bool rtn = true;
            if (this.MoveBeforeEvent != null)
            {
                rtn = this.MoveBeforeEvent.Invoke();
                this.AddInfo(rtn, "运动前动作");
            }

            return rtn;
        }

        public virtual bool ConvertPos(List<double> doubles, out List<double> convertPos)
        {
            convertPos = doubles;
            return true;
        }
        public bool MoveToByCol(int colNumb)
        {
            this.IsColMoveSuccess = false;
            bool rtn = true;
            List<double> pos = GetPos(colNumb, 0);
            if (TrayPointType == TrayPointType.X && pos.Count == 1)
            {
                if (rtn) rtn &= this.MoveTo((AxisBase)AxisX, pos[0]);
            }

            else if ((TrayPointType == TrayPointType.XY || this.TrayPointType == TrayPointType.XYR) && pos.Count == 2)
            {
                if (rtn) rtn &= this.MoveTo((AxisBase)AxisX, pos[0]);
            }

            this.IsColMoveSuccess = true;
            return rtn;
        }

        public bool MoveToByColPos(double colPos)
        {
            bool rtn = true;
            this.IsColMoveSuccess = false;
            List<double> pos = new List<double>() { colPos, 0 };
            if (TrayPointType == TrayPointType.X && pos.Count == 1)
            {
                if (rtn) rtn &= this.MoveTo((AxisBase)AxisX, pos[0]);
            }

            else if ((TrayPointType == TrayPointType.XY || this.TrayPointType == TrayPointType.XYR) && pos.Count == 2)
            {
                if (rtn) rtn &= this.MoveTo((AxisBase)AxisX, pos[0]);
            }
            this.IsColMoveSuccess = true;
            rtn = true;
            return rtn;
        }

        public bool ChechColMoveSuccess()
        {
            bool rtn = IsOverTime(() => this.IsColMoveSuccess, 3);
            if (rtn)
            {
                this.IsColMoveSuccess = false;
                this.ErrorInfo = "列移动失败";
                this.Parent.AddError(this.ErrorInfo);
            }

            this.Parent.AddInfo("列移动成功!");
            return !rtn;
        }



        public bool MoveToByRow(int rowNumb)
        {
            bool rtn = false;
            List<double> pos = GetPos(1, rowNumb);
            if (TrayPointType == TrayPointType.Y && pos.Count == 1)
            {

                AxisY.Move(pos[0], this._vel, this._acc, EMoveMode.Abs);
                AxisX.CheckMotionDone();
            }
            else if ((TrayPointType == TrayPointType.XY || this.TrayPointType == TrayPointType.XYR) && pos.Count == 2)
            {
                AxisY.Move(pos[1], this._vel, this._acc, EMoveMode.Abs);
                AxisY.CheckMotionDone();
            }
            return rtn;
        }

        public bool MoveToTragetXY(double x, double y)
        {
            bool rtn = false;
            this.AddInfo($"XY目标运动开始...，X:{x:F4},Y:{y:F4}");
            if (MotionCard != null)
            {
                List<double> pos = new List<double> { x, y };
                List<AxisBase> axes = new List<AxisBase> { (AxisBase)AxisX, (AxisBase)AxisY };
                rtn = MotionCard.Move(axes, pos, _vel, this._acc, EMoveMode.Abs);
            }
            this.AddInfo(rtn,"XY目标运动完成！");
            return rtn;
        }

        [Buttonable("移动到工作Z", Category = CategoryCommon)]
        public void MoveToWorkZForBtn()
        {
            this.Reset();
            this.MoveToWorkZ();
        }

        [Buttonable("移动到安全Z", Category = CategoryCommon)]
        public void MoveToSafeZForBtn()
        {
            this.Reset();
            this.MoveToSafeZ();
        }

        public bool MoveToWorkZ()
        {
            if (MotionCard != null)
            {
                return MoveTo(AxisZ, ZWorkPos.Value);
            }
            else return false;
        }

        public bool MoveToSafeZ()
        {
            if (MotionCard != null)
            {
                return MoveTo(AxisZ, ZSafePos.Value);
            }
            else return false;
        }
    }

    public class Tray: ProductBase
    {
        public Tray()
        {
            CreateTime = DateTime.Now;
        }


        private Tray _child;
        public Tray Child
        {
            get => _child;
            set => UpdateProperty(ref _child, value);
        }

        [XmlIgnore]
        public Tray Parent { get; set; }
        public Tray MutiLevelControlTray { get; set; } 
        public DateTime CreateTime { get; set; }

        [XmlIgnore]
        public string CreateTimeStr => CreateTime.ToString("yy_MM_dd_HH_mm_ss");
        public DateTime EndTime { get; set; }
        public ParamDataItenNum ProductWidth { get; set; } = new ParamDataItenNum() { Label = "产品宽度X" };
        public ParamDataItenNum ProducHeight { get; set; } = new ParamDataItenNum() { Label = "产品高度Y" };
        public ParamDataItenNum XInterval { get; set; } = new ParamDataItenNum() { Label = "列间距（X）" };
        public ParamDataItenNum YInterval { get; set; } = new ParamDataItenNum() { Label = "行间距（Y）" };
        public ParamDataItenNum XNumb { get; set; } = new ParamDataItenNum() { Label = "列数", DecimalPlaces = 0 };
        public ParamDataItenNum YNumb { get; set; } = new ParamDataItenNum() { Label = "行数", DecimalPlaces = 0 };
        public ParamDataItenNum Width { get; set; } = new ParamDataItenNum() { Label = "治具宽度X" };
        public ParamDataItenNum Length { get; set; } = new ParamDataItenNum() { Label = "治具长度Y" };
        public ParamDataItenNum Height { get; set; } = new ParamDataItenNum() { Label = "治具厚度Z" };
        public ParamDataItemBool XInvert { get; set; } = new ParamDataItemBool() { Label = "X反向" };
        public ParamDataItemBool YInvert { get; set; } = new ParamDataItemBool() { Label = "Y反向" };
        public ParamDataItemBool ByRow { get; set; } = new ParamDataItemBool() { Label = "按行" };
        public ParamDataItemEnum<EPathhModel> PathhModel { get; set; } = new ParamDataItemEnum<EPathhModel>() { Label = "路径模式", Value = EPathhModel.Z };
        public ParamDataItemBool IsApartRowAndCol { get; set; } = new ParamDataItemBool() { Label = "部分行列" };
        public ParamDataItenNum StartRow { get; set; } = new ParamDataItenNum() { Label = "起始行", DecimalPlaces = 0, Min = 1 };
        public ParamDataItenNum StartCol { get; set; } = new ParamDataItenNum() { Label = "起始列", DecimalPlaces = 0, Min = 1 };
        public ParamDataItenNum EndRow { get; set; } = new ParamDataItenNum() { Label = "结束行", DecimalPlaces = 0, Min = 1 };
        public ParamDataItenNum EndCol { get; set; } = new ParamDataItenNum() { Label = "结束列", DecimalPlaces = 0, Min = 1 };

        public ParamDataItemBool IsUseMultiLevelControl { get; set; } = new ParamDataItemBool() { Label = "是否使用多层控制", Value = false };

        public ObservableCollection<Product> Products { get; set; } = new ObservableCollection<Product>();

    
        public Product CurrentProduct { get; set; }
        public ObservableCollection<ParamDataItem> Params => new ObservableCollection<ParamDataItem>()
        {
           ProductWidth, ProducHeight,YInterval, XInterval, YNumb,XNumb, Width,Length, Height,XInvert,YInvert,ByRow,PathhModel,IsApartRowAndCol,StartRow,StartCol,EndRow,EndCol
        };

        public ObservableCollection<ParamDataItem> MultiLevelControlParam => new ObservableCollection<ParamDataItem>()
        {
           IsUseMultiLevelControl,XInvert,YInvert,ByRow,PathhModel,/*IsApartRowAndCol,StartRow,StartCol,EndRow,EndCol*/
        };

        public ObservableCollection<ParamDataItem> SimpleParams => new ObservableCollection<ParamDataItem>()
        {
            XInterval, YInterval, XNumb,YNumb,XInvert,YInvert,ByRow
        };


        public void Ini()
        {
            StartRow.Max = YNumb.Value;
            StartCol.Max = XNumb.Value;
            EndRow.Max = YNumb.Value;
            EndCol.Max = XNumb.Value;
            if (this.MutiLevelControlTray == null) this.MutiLevelControlTray = new Tray() { Name="多层控制参数"};
        }

        //public List<PointF> GetProductPosList()
        //{
        //    var list = new List<PointF>();
        //    if (XNumb.Value <= 0 || YNumb.Value <= 0)
        //        return list;
        //    if (this.ByRow.Value)
        //    {
        //        List<List<PointF>> listXList = new List<List<PointF>>();
        //        for (int j = 0; j < YNumb.Value; j++)
        //        {
        //            var listX = new List<PointF>();
        //            for (int i = 0; i < XNumb.Value; i++)
        //            {

        //                PointF pointF = new PointF(
        //                    (float)(i * XInterval.Value),
        //                    (float)(j * YInterval.Value));

        //                listX.Add(pointF);
        //                if (this.XInvert.Value) listX.Reverse();
        //            }
        //            listXList.Add(listX);
        //            if (this.YInvert.Value) listXList.Reverse();
        //        }

        //        foreach (var item in listXList)
        //        {
        //            list.AddRange(item);
        //        }
        //    }
        //    else
        //    {

        //        List<List<PointF>> listYList = new List<List<PointF>>();
        //        for (int i = 0; i < XNumb.Value; i++)
        //        {
        //            var listY = new List<PointF>();
        //            for (int j = 0; j < YNumb.Value; j++)
        //            {
        //                PointF pointF = new PointF(
        //                    (float)(i * XInterval.Value),
        //                    (float)(j * YInterval.Value));
        //                listY.Add(pointF);

        //                if (YInvert.Value) listY.Reverse();


        //            }

        //            listYList.Add(listY);
        //            if (XInvert.Value) listYList.Reverse();
        //        }

        //        foreach (var items in listYList)
        //        {
        //            list.AddRange(items);
        //        }
        //    }

        //    return list;
        //}

        public List<Product> GetProductList()
        {
            this.CreateTime = DateTime.Now;
            var list = new List<Product>();
            if (XNumb.Value <= 0 || YNumb.Value <= 0)
                return list;
            if (this.ByRow.Value)
            {
                List<List<Product>> listXList = new List<List<Product>>();
                for (int j = 0; j < YNumb.Value; j++)
                {
                    var listX = new List<Product>();
                    for (int i = 0; i < XNumb.Value; i++)
                    {
                        Product product = new Product()
                        {
                            Position = new PointF(
                            (float)(i * XInterval.Value + this.Position.X),
                            (float)(j * YInterval.Value) + this.Position.Y),
                            RowIndex = j + 1,
                            ColIndex = i + 1,
                            Width1 = this.ProductWidth.Value,
                            Height1 = this.ProducHeight.Value,
                            Level = this.Level,
                            Index = j * (int)this.XNumb.Value + i + 1,
                        };

                        listX.Add(product);
                    }

                    if (this.XInvert.Value) listX.Reverse();
    
                    if (this.PathhModel.Value == EPathhModel.S && (j % 2 == 1)) listX.Reverse();

                    listXList.Add(listX);
                }

                if (this.YInvert.Value) listXList.Reverse();

                foreach (var item in listXList)
                {
                    list.AddRange(item);
                }
            }
            else
            {
                List<List<Product>> listYList = new List<List<Product>>();
                for (int i = 0; i < XNumb.Value; i++)
                {
                    var listY = new List<Product>();
                    for (int j = 0; j < YNumb.Value; j++)
                    {
                        Product product = new Product()
                        {
                            Position = new PointF(
                             (float)(i * XInterval.Value + this.Position.X),
                             (float)(j * YInterval.Value + this.Position.Y)),
                            RowIndex = j + 1,
                            ColIndex = i + 1,
                            Width1 = this.ProductWidth.Value,
                            Height1 = this.ProducHeight.Value,
                            Level = this.Level,
                            Index = i * (int)this.YNumb.Value + j + 1
                        };

                        listY.Add(product);

                    }

                    if (YInvert.Value)
                    {
                        listY.Reverse();
                    }

                    if (this.PathhModel.Value == EPathhModel.S && (i % 2 == 1)) listY.Reverse();

                    listYList.Add(listY);
                }

                if (XInvert.Value) listYList.Reverse();

                foreach (var items in listYList)
                {
                    list.AddRange(items);
                }
            }

            var apartlist = new List<Product>();
            if (this.IsApartRowAndCol.Value)
            {
                if ((this.StartRow.Value > this.EndRow.Value) || (this.StartCol.Value > this.EndCol.Value))
                {
                    throw new Exception("已启用部分行列功能，起始行列大于结束行列，请检查！");
                }
                for (int i = 0; i < list.Count; i++)
                {
                    Product item = list[i];

                    if ((item.RowIndex >= this.StartRow.Value) && (item.RowIndex <= this.EndRow.Value) &&
                        (item.ColIndex >= this.StartCol.Value) && (item.ColIndex <= this.EndCol.Value))
                    {
                        apartlist.Add(item);
                    }
                }
                //Products = apartlist;
                return apartlist;
            }
            else
            {
                //Products = list;
                return list;
            }
        }

        public void GenProducts()
        {
            var products= this.GetProductList();
            this.Products.Clear();
            for (int i = 0; i < products.Count; i++)
            {
                var item = products[i];
                products[i].Name = $"{i + 1}";
                this.Products.Add(item);
            } 
        }

        public List<Tray> GetTrayList()
        {
            this.CreateTime = DateTime.Now;
            var list = new List<Tray>();
            if (XNumb.Value <= 0 || YNumb.Value <= 0)
                return list;
            if (this.ByRow.Value)
            {
                List<List<Tray>> listXList = new List<List<Tray>>();
                for (int j = 0; j < YNumb.Value; j++)
                {
                    var listX = new List<Tray>();
                    for (int i = 0; i < XNumb.Value; i++)
                    {
                        Tray tray = this.Child.Clone();

                        tray.Position = new PointF((float)(i * XInterval.Value + this.Position.X), (float)(j * YInterval.Value + this.Position.Y));
                        tray.RowIndex = j + 1;
                        tray.ColIndex = i + 1;
                        tray.Index = i + (int)(j * YNumb.Value) + 1;
                        listX.Add(tray);
                    }

                    if (this.XInvert.Value) listX.Reverse();

                    if (this.PathhModel.Value == EPathhModel.S && (j % 2 == 1)) listX.Reverse();

                    listXList.Add(listX);
                }

                if (this.YInvert.Value) listXList.Reverse();

                foreach (var item in listXList)
                {
                    list.AddRange(item);
                }
            }
            else
            {
                List<List<Tray>> listYList = new List<List<Tray>>();
                for (int i = 0; i < XNumb.Value; i++)
                {
                    var listY = new List<Tray>();
                    for (int j = 0; j < YNumb.Value; j++)
                    {
                        Tray tray = this.Child.Clone();
                        tray.Position = new PointF((float)(i * XInterval.Value + this.Position.X), (float)(j * YInterval.Value + this.Position.Y));
                        tray.RowIndex = j + 1;
                        tray.ColIndex = i + 1;
                        tray.Index = (int)(i * XNumb.Value) + j + 1;
                        listY.Add(tray);

                    }

                    if (YInvert.Value)
                    {
                        listY.Reverse();
                    }

                    if (this.PathhModel.Value == EPathhModel.S && (i % 2 == 1)) listY.Reverse();

                    listYList.Add(listY);
                }

                if (XInvert.Value) listYList.Reverse();

                foreach (var items in listYList)
                {
                    list.AddRange(items);
                }
            }

            var apartlist = new List<Tray>();
            if (this.IsApartRowAndCol.Value)
            {
                if ((this.StartRow.Value > this.EndRow.Value) || (this.StartCol.Value > this.EndCol.Value))
                {
                    throw new Exception("已启用部分行列功能，起始行列大于结束行列，请检查！");
                }
                for (int i = 0; i < list.Count; i++)
                {
                    Tray item = list[i];

                    if ((item.RowIndex >= this.StartRow.Value) && (item.RowIndex <= this.EndRow.Value) &&
                        (item.ColIndex >= this.StartCol.Value) && (item.ColIndex <= this.EndCol.Value))
                    {
                        apartlist.Add(item);
                    }
                }
                //Products = apartlist;
                return apartlist;
            }
            else
            {
                //Products = list;
                return list;
            }
        }

        [XmlIgnore]
        public List<Product> productAllLevel = new List<Product>();
        public List<Product> GetAllProducts()
        {
            productAllLevel.Clear();
            List<Product> products = new List<Product>();
            List<Tray> trays = new List<Tray>();
            trays.Add(this);
            this.Name = "第1层";
            this.Level = 1;
            Tray tray = this.Child;
            if (tray != null)
                tray.Parent = this;
            int index = 2;
            while (tray != null)
            {
                tray.Name = $"第{index}层";
                tray.Level = index;
                trays.Add(tray);
                if (tray.Child != null)
                    tray.Child.Parent = tray;
                tray = tray.Child;
                index++;
            }

            List<List<Tray>> trayNotLastLevel = new List<List<Tray>>();
            List<List<Product>> productLastLevel = new List<List<Product>>();


            if (trays.Count > 1)
            {
                for (int i = 0; i < trays.Count - 1; i++)
                {
                    var trayi = trays[i];
                    if (i == 0)
                    {
                        trayNotLastLevel.Add(trayi.GetTrayList());
                        productAllLevel.AddRange(trayi.GetProductList());
                    }
                    else
                    {
                        List<Tray> levelTrayLevel = new List<Tray>();
                        foreach (var trayj in trayNotLastLevel[i - 1])
                        {
                            levelTrayLevel.AddRange(trayj.GetTrayList());
                        }

                        trayNotLastLevel.Add(levelTrayLevel);
                    }
                }
            }
            else
            {
                if (trays.Count > 0)
                {
                    trayNotLastLevel.Add(trays);
                }
            }


            if (trayNotLastLevel.Count > 0)
            {
                foreach (var trayk in trayNotLastLevel[trayNotLastLevel.Count - 1])
                {
                    var list = trayk.GetProductList();
                    products.AddRange(list);
                    productAllLevel.AddRange(list);
                }
            }


            List<Product> productsMutiLevelControl = new List<Product>();
            Dictionary<double, List<Product>> posDict = new Dictionary<double, List<Product>>();

            if (MutiLevelControlTray != null && MutiLevelControlTray.IsUseMultiLevelControl.Value && (this.Child != null))
            {
                return ReOrderAllProducts(products, MutiLevelControlTray, productsMutiLevelControl, posDict);
            }
            else
            {
                Products.Clear();
                Products.AddRange(products);
            }

            return products;
        }

        private List<Product> ReOrderAllProducts(List<Product> products, Tray controlTray, List<Product> productsMutiLevelControl, Dictionary<double, List<Product>> posDict)
        {
            if (controlTray.ByRow.Value)
            {
                products.ForEach(p1 =>
                {
                    double y = p1.Position.Y;
                    if (!posDict.ContainsKey(y))
                    {
                        posDict.Add(y, new List<Product>());
                    }

                    if (posDict.ContainsKey(y)) posDict[y].Add(p1);

                });

                IOrderedEnumerable<KeyValuePair<double, List<Product>>> orderByYList;
                orderByYList = controlTray.YInvert.Value ? posDict.OrderByDescending(k => k.Key) : posDict.OrderBy(k => k.Key);
                for (int i = 0; i < orderByYList.Count(); i++)
                {
                    var item = orderByYList.ElementAt(i);
                    var list = controlTray.XInvert.Value ?
                    item.Value.OrderByDescending(px => px.Position.X).ToList() :
                    item.Value.OrderBy(px => px.Position.X).ToList();

                    if ((controlTray.PathhModel.Value == EPathhModel.S) && (i % 2 == 1)) list.Reverse();
                    productsMutiLevelControl.AddRange(list);
                }
            }
            else
            {
                products.ForEach(p1 =>
                {
                    double x = p1.Position.X;
                    if (!posDict.ContainsKey(x))
                    {
                        posDict.Add(x, new List<Product>());
                    }

                    if (posDict.ContainsKey(x)) posDict[x].Add(p1);
                });

                IOrderedEnumerable<KeyValuePair<double, List<Product>>> orderByYList;
                orderByYList = controlTray.XInvert.Value ? posDict.OrderByDescending(k => k.Key) : posDict.OrderBy(k => k.Key);
                for (int i = 0; i < orderByYList.Count(); i++)
                {
                    var item = orderByYList.ElementAt(i);
                    var list = controlTray.YInvert.Value ?
                    item.Value.OrderByDescending(px => px.Position.Y).ToList() :
                    item.Value.OrderBy(px => px.Position.Y).ToList();

                    if ((controlTray.PathhModel.Value == EPathhModel.S) && (i % 2 == 1)) list.Reverse();
                    productsMutiLevelControl.AddRange(list);
                }
            }

            Products.Clear();
            Products.AddRange( productsMutiLevelControl);
            return productsMutiLevelControl;
        }

        public List<Product> GetProduct(bool isHaveProduct)
        {
            return this.Products.ToList().FindAll(p => p.IsHaveProduct == isHaveProduct);
        }

        public Tray Clone()
        {
            return CloneHelper.DeepCopyXML(this);
        }
    }

    public class ProductBase : NotifyPropertyChanged
    {
        private string _name;
        public string Name
        {
            get { return _name; }
            set { UpdateProperty(ref _name, value); }
        }

        public int RowIndex { get; set; }
        public int ColIndex { get; set; }

        private bool _enabled = true;
        public bool IsEnable
        {
            get { return _enabled; }
            set { UpdateProperty(ref this._enabled, value); }
        }

        [XmlIgnore]
        public double Width1;
        [XmlIgnore]
        public double Height1;
        public PointF Position { get; set; } = new PointF(0, 0);
        public PointF MovePostion = new PointF(0, 0);
        public int Level = 0;
        public int Index { get; set; } = 0;

        private bool _isHaveProduct = true;
        public bool IsHaveProduct
        {
            get { return _isHaveProduct; }
            set { UpdateProperty(ref this._isHaveProduct, value); }
        }
    }

    public class Product: ProductBase
    {
        //public ParamDataItenNum LengthY { get; set; } = new ParamDataItenNum() { Label = "产品长度Y" };
        //public ParamDataItenNum WidthX { get; set; } = new ParamDataItenNum() { Label = "产品宽度X" };
        //public ParamDataItenNum HeightZ { get; set; } = new ParamDataItenNum() { Label = "产品高度Z" };
       
     
        public bool IsFrontCheckOK = false;
        public bool IsFrontCheckOK1 = false;
        public bool IsFrontCheckOK2 = false;

        public bool IsBehindCheckOK = false;
        public bool IsBehindCheckOK1 = false;
        public bool IsBehindCheckOK2 = false;

        public bool IsFrontChecked = false;
        public bool IsRechecked = false;
        public bool IsAttached = false;

        public bool IsTakeOut = false;

        public bool IsException = false;
        public bool IsCheckOK => IsFrontCheckOK && IsBehindCheckOK;

        public bool IsCheckNG => !IsFrontCheckOK || !IsBehindCheckOK;

        public bool IsChangedOK = false;

        public List<EProductState> ProductStates { get; set; } = new List<EProductState>();

        public double LaserMeasureData = 0;

        private int _gripperIndex = -1;

        /// <summary>
        /// 夹爪序号，从1开始，使用时需看情况是否减1
        /// </summary>
        public int GipperIndex
        {
            get { return _gripperIndex; }
            set { UpdateProperty(ref _gripperIndex, value); }
        }

        private int _insertGripperIndex = -1;
        /// <summary>
        /// 夹爪序号，从1开始，使用时需看情况是否减1
        /// </summary>
        public int InsertGripperIndex
        {
            get { return _insertGripperIndex; }
            set { UpdateProperty(ref _insertGripperIndex, value); }
        }


        private int _pullOutGripperIndex = -1;
        /// <summary>
        /// 夹爪序号，从1开始，使用时需看情况是否减1
        /// </summary>
        public int PullOutGripperIndex
        {
            get { return _pullOutGripperIndex; }
            set { UpdateProperty(ref _pullOutGripperIndex, value); }
        }
        public bool IsInserted { get; set; }    
        public bool IsPullOuted { get; set; }

        public bool IsCamPositioned { get; set; }

        //public ObservableCollection<ParamDataItem> Params => new ObservableCollection<ParamDataItem>()
        //{
        //    LengthY, WidthX, HeightZ
        //};
    }

    public enum EProductState
    {
        None = 0,
        FrontCheckNG = 1,
        BehindCheckNG = 2,
        InProcess = 3,
        Finished = 4,
        Error = 5
    }

    public enum TrayPointType
    {
        X = 0,
        Y = 1,
        XY = 2,
        XYR = 3,
    }


    public enum EPathhModel
    {
        [Description("S型")]
        S,
        [Description("Z型")]
        Z
    }

}