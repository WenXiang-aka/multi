/************************************************************************
 * 项目名称 :  Mars.SP.HardwareView.MotionCard
 * 项目描述 :     
 * 类 名 称 :  AxisPos
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/7/4 14:33:25
 * 更新时间 :  2025/7/4 14:33:25
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.Common;
using Mars.SP.HardWare;
using Mars.SP.MControl;
using Mars.SP.Vision.Core;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Forms;
using System.Windows.Media.Media3D;
using System.Xml.Serialization;

namespace Mars.SP.HardwareView.MotionCard
{
    public class AxisPos : PosData
    {
        [XmlIgnore]
        public IAxis Axis { get; set; }
        //[XmlIgnore]
        //public IMotionCard MotionCard =>Axis.Parent as IMotionCard;

        public bool IsAxisInPos(out bool isInPos, float precision = 0.01f)
        {
            bool rtn = false;
            isInPos = false;
            if (Axis != null)
            {
                //if (Axis.GetEncRule(out double rule))
                //{
                //    rtn = Math.Abs(rule - Pos) <= precision;
                //}

                rtn = Axis.IsInPos(Pos, precision, out isInPos);
            }

            return rtn;
        }

        public double GetAxisPos()
        {
            Axis.GetEncRule(out double rule);
            return rule;
        }
    }

    public class AxisPosCollection : PosCollection<AxisPos>
    {
        public override event Func<bool> ProMoveCheckEvent;

        [XmlIgnore]
        public override List<string> axisNameList { get; set; } = new List<string>() { "X", "Y", "Z", "R" };

        public override void RefreshAxisPos()
        {
            foreach (var a in AxisList)
            {
                if (a.Axis.GetEncRule(out double pos))
                    a.Pos = pos;
            }
        }

        private MotionCardBase _motionCardBase;
        public override bool MoveToContainSingleZAxis(double vel, double acc, double zVelRate, bool isMoveBeforeCheck = true)
        {
            foreach (var item in AxisList)
            {
                item.Axis.Reset();
            }

            bool rtn = false;
            var axislist = AxisList;
            
            bool isCheckedOK = true;
            if (isMoveBeforeCheck)
            {
                isCheckedOK = this.ProMoveCheckEvent == null || this.ProMoveCheckEvent.Invoke();
            }

            if (isCheckedOK)
            {
                rtn = true;
          
                var axes = this.AxisList.Select(a => (AxisBase)a.Axis).ToList();
                if (axes.Count > 0) this._motionCardBase = axes[0].Parent as MotionCardBase;
                if (this._motionCardBase == null) return rtn;
                else
                {
                    this._motionCardBase.Reset();
                }

                var poslist = this.AxisList.Select(a => a.Pos).ToList();
                List<AxisBase> axisBases1 = new List<AxisBase>();
                List<double> poslist1 = new List<double>();
                AxisBase axisZ = null;
                double posZ = 0;

                double zvel = vel * zVelRate;
                double zacc = acc * zVelRate;
                bool isMoveZFirst = false;

                var zAxis = axes.FindAll(a => a.AxisParam.AxisCongigForUser.AxisDir == EAxisDir.Z);
                if (zAxis.Count == 1)
                {
                    axes.ForEach(a => a.Reset());
                    for (int i = 0; i < axes.Count; i++)
                    {
                        AxisBase axisBase = axes[i];

                        if (axisBase.AxisParam.AxisCongigForUser.AxisDir == EAxisDir.Z)
                        {
                            axisZ = axisBase;
                            axisBase.GetEncRule(out double zCurrentpos);
                            posZ = poslist[i];
                            isMoveZFirst = (poslist[i] > zCurrentpos);
                            if (this.IsZInverse)
                            {
                                isMoveZFirst = !isMoveZFirst;
                            }
                        }
                        else
                        {
                            axisBases1.Add(axisBase);
                            poslist1.Add(poslist[i]);
                        }
                    }

                    if (isMoveZFirst && axisZ != null)
                    {
                        if (rtn) rtn &= axisZ.Move(posZ, zvel, zacc, HardWare.EMoveMode.Abs);
                        if (rtn) rtn &= axisZ.CheckMotionDone();
                    }


                    //for (int i = 0; i < axisBases1.Count; i++)
                    //{
                    //    var a = axisBases1[i];
                    //    var p = poslist1[i];
                    //    if (a.AxisParam.AxisCongigForUser.AxisDir == EAxisDir.X || a.AxisParam.AxisCongigForUser.AxisDir == EAxisDir.Y)
                    //    {
                    //        if (rtn) rtn &= a.Move(p, vel, acc, HardWare.EMoveMode.Abs);
                    //    }
                    //    else
                    //    {
                    //        if (rtn) rtn &= a.Move(p, zvel, zacc, HardWare.EMoveMode.Abs);
                    //    }
                    //}

                    if (rtn) rtn &= MoveAxisList(axisBases1, poslist1, vel, zvel, acc, zacc);

                    if (!isMoveZFirst && axisZ != null)
                    {
                        if (rtn) rtn &= axisZ.Move(posZ, zvel, zacc, HardWare.EMoveMode.Abs);
                        if (rtn) rtn &= axisZ.CheckMotionDone();
                    }
                }
                else if (zAxis.Count == 0)
                {
                    if (rtn) rtn &= MoveAxisList(axes, poslist, vel, zvel, acc, zacc);
                }
                else
                {
                    throw new NotImplementedException("Z轴数量超过1个，请使用其他函数");
                }
            }
            else { throw new Exception("运动前检查异常,请确认！"); }

            Debug.WriteLine($"运动结果{rtn}");
            return rtn;
        }

        private bool MoveAxisList(List<AxisBase> axisBases, List<double> poslist, double vel, double zvel, double acc, double zacc)
        {
            bool rtn = true;
            List<AxisBase> axisListxy = new List<AxisBase>();
            List<double> posListxy = new List<double>();

            List<AxisBase> axisListzr = new List<AxisBase>();
            List<double> posListzr = new List<double>();
            if (axisBases != null && axisBases.Count > 0)
            {
                for (int i = 0; i < axisBases.Count; i++)
                {
                    var a = axisBases[i];
                    var p = poslist[i];
                    if (a.AxisParam.AxisCongigForUser.AxisDir == EAxisDir.X || a.AxisParam.AxisCongigForUser.AxisDir == EAxisDir.Y)
                    {
                        axisListxy.Add(a);
                        posListxy.Add(p);
                    }
                    else
                    {
                        axisListzr.Add(a);
                        posListzr.Add(p);
                    }
                }
            }
            else rtn = false;

            if (rtn && axisListxy.Count > 0) rtn &= this._motionCardBase.Move(axisListxy, posListxy, vel, acc, HardWare.EMoveMode.Abs);
            if (rtn && axisListzr.Count > 0) rtn &= this._motionCardBase.Move(axisListzr, posListzr, zvel, zacc, HardWare.EMoveMode.Abs);

            if (rtn && axisBases.Count > 0) rtn &= this._motionCardBase.CheckMotionDone(axisBases);
            return rtn;
        }

        public bool CheckAxisPosCollectionInPos(float precision = 0.01f)
        {
            bool rtn = true;
            foreach (var item in AxisList)
            {
                rtn &= (item.IsAxisInPos(out bool isInpos, precision) && isInpos);
            }
            return rtn;
        }

        public List<double> GetAxisPosCollectionRuler()
        {
            List<double> doubles = new List<double>();
            foreach (var item in AxisList)
            {
                doubles.Add(item.GetAxisPos());
            }

            return doubles;
        }

        public AxisPosCollection Clone()
        {
            var axisPosCollection = CloneHelper.DeepCopyXML(this);
            for (int i = 0; i < AxisList.Count; i++)
            {
                var item = AxisList[i];
                axisPosCollection.AxisList[i].Axis = this.AxisList[i].Axis;
            }

            return axisPosCollection;
        }

        public bool SetRelOffsetPos( PointXYZ pointOffset)
        {
            bool rtn = false;
            if (this.AxisList.Count >= 3)
            {
                this.AxisList[0].Pos += pointOffset.X;
                this.AxisList[1].Pos += pointOffset.Y;
                this.AxisList[2].Pos += pointOffset.Z;
                rtn = true;
            }

            return rtn;
        }

        public bool SetPos(PointXYZ pointOffset)
        {
            bool rtn = false;
            if (this.AxisList.Count >= 3)
            {
                this.AxisList[0].Pos = pointOffset.X;
                this.AxisList[1].Pos = pointOffset.Y;
                this.AxisList[2].Pos = pointOffset.Z;
                rtn = true;
            }

            return rtn;
        }
    }

    public class AxisPosCollectionList : NotifyPropertyChanged
    {
        public AxisPosCollectionList() { }
        private string _posListName;
        public string PosListName
        {
            get { return _posListName; }
            set
            {
                UpdateProperty(ref this._posListName, value);
            }
        }

        private ObservableCollection<AxisPosCollection> _axisPosCollections = new ObservableCollection<AxisPosCollection>();
        public ObservableCollection<AxisPosCollection> AxisPosCollections
        {
            get { return _axisPosCollections; }
            set
            {
                UpdateProperty(ref this._axisPosCollections, value);
            }
        }



        [XmlIgnore]
        public List<IAxis> AxisList { get; set; } = new List<IAxis>();
        public List<string> AxisNameList { get; set; } = new List<string>();
        public void InitializeAxisList()
        {
            //if (AxisList != null && AxisList.Count > 0 && AxisList.Count == AxisNameList.Count)
            //{
            //    AxisPosCollection axisPosCollection = new AxisPosCollection();
            //    axisPosCollection.AxisNum = AxisList.Count;
            //    for (int i = 0; i < AxisList.Count; i++)
            //    {
            //        axisPosCollection.AxisList.Add(new AxisPos());
            //        axisPosCollection.AxisList[i].Axis = AxisList[i];
            //        axisPosCollection.AxisList[i].AxisName = AxisNameList[i];
            //        AxisPosCollections.Add(axisPosCollection);
            //    }
            //}
        }

        public void InitializeAxisList(List<IAxis> axisList, List<string> axisNameList)
        {
            if (axisList != null && axisNameList != null && axisList.Count > 0 && axisList.Count == axisNameList.Count)
            {
                AxisList = axisList;
                AxisNameList = axisNameList;
                InitializeAxisList();
            }
            else
            {
                throw new Exception("轴列表和轴名称列表不能为空且数量必须相同！");
            }
        }

        public void InitializeAxisList(List<string> axisNameList, int collectionCount)
        {
            if (axisNameList != null && axisNameList.Count > 0)
            {
                AxisNameList = axisNameList;
                for (int i = 0; i < collectionCount; i++)
                {
                    AxisPosCollection axisPosCollection = new AxisPosCollection();
                    axisPosCollection.AxisNum = AxisList.Count;
                    axisPosCollection.PosName = $"第{i + 1}点";
                    for (int j = 0; j < AxisNameList.Count; j++)
                    {
                        axisPosCollection.AxisList.Add(new AxisPos());
                        axisPosCollection.AxisList[j].AxisName = AxisNameList[j];
                    }

                    AxisPosCollections.Add(axisPosCollection);
                }

            }
        }

        public void SetAxisList(List<IAxis> axisList)
        {
            if (axisList != null && AxisPosCollections.Count > 0 && AxisPosCollections[0].AxisList.Count == axisList.Count)
            {
                foreach (var axisPosCollection in AxisPosCollections)
                {
                    for (int i = 0; i < axisList.Count; i++)
                    {
                        axisPosCollection.AxisList[i].Axis = axisList[i];
                    }
                }
            }
            else
            {
                throw new Exception("轴列表不能为空且数量必须与现有轴数量相同！");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index">从0开始</param>
        /// <param name="count"></param>
        /// <returns></returns>
        public List<float> GetPos(uint index, uint count)
        {
            List<float> posList = new List<float>();
            if (AxisPosCollections.Count >= (index + 1))
            {
                if (AxisPosCollections[(int)index].AxisList.Count >= count)
                {
                    for (int i = 0; i < count; i++)
                    {
                        var item = AxisPosCollections[(int)index].AxisList[i];
                        posList.Add((float)item.Pos);
                    }
                }
            }

            return posList;
        }

        public List<double> GetAxisRulers()
        {
            List<double> rulers = new List<double>();
            if (AxisPosCollections.Count > 0)
            {
                rulers.AddRange(AxisPosCollections[0].GetAxisPosCollectionRuler());
            }
            
            return rulers;
        }
    }

    public class RectAxisListRegion
    {
        public AxisPosCollectionList AxisPosCollectionList { get; set; }

        public RectAxisListRegion()
        {
        }
        public RectAxisListRegion(List<IAxis> axisList, List<string> axisNameList)
        {
            AxisPosCollectionList.InitializeAxisList(axisList, axisNameList);
        }
    }

    public class RectAxis2DRegion : NotifyPropertyChanged
    {
        private string _rectListName;
        public string RectListName
        {
            get { return _rectListName; }
            set
            {
                UpdateProperty(ref this._rectListName, value);
            }
        }

        public AxisPosCollectionList AxisPosCollectionList { get; set; }= new AxisPosCollectionList();
        public RectAxis2DRegion()
        {
            AxisPosCollectionList.InitializeAxisList(new List<string>() { "X", "Y" }, 2);
        }


        public void SetXYAxis(IAxis xAxis, IAxis yAxis)
        {
            AxisPosCollectionList.SetAxisList(new List<IAxis> { xAxis, yAxis });
        }

        public PointF GetCurrentPos()
        {
            PointF result = new PointF();
            List<double> doubles = AxisPosCollectionList.GetAxisRulers();
            if (doubles.Count == 2)
                result = new PointF((float)doubles[0], (float)doubles[1]);

            return result;
        }

        public PointF GetFirstPosXY()
        {
            var point = this.AxisPosCollectionList.GetPos(0, 2);
            if (point.Count == 2)
                return new PointF(point[0], point[1]);
            else return new PointF(0, 0);
        }

        public PointF GetSecondPosXY()
        {
            var point = this.AxisPosCollectionList.GetPos(1, 2);
            if (point.Count == 2)
                return new PointF(point[0], point[1]);
            else return new PointF(0, 0);
        }

        public (PointF firstPos, PointF secondPos) GetFirstAndSecondPosXY()
        {
            PointF firstPos = GetFirstPosXY();
            PointF secondPos = GetSecondPosXY();
            return (firstPos, secondPos);
        }

        public bool IsInRect()
        {
            PointF currentPos = this.GetCurrentPos();
            var points = GetFirstAndSecondPosXY();
            PointF firstPos = points.firstPos;
            PointF secondPos = points.secondPos;
            PointF leftDownPos = new PointF();
            if (firstPos.X <= secondPos.X && firstPos.Y <= secondPos.Y)
            {
                leftDownPos = firstPos;
            }
            else
            {
                leftDownPos = secondPos;
            }

            RectangleF rectangleF = new RectangleF(leftDownPos, new SizeF(Math.Abs(firstPos.X - secondPos.X), Math.Abs(firstPos.Y - secondPos.Y)));
            return rectangleF.IntersectsWith(new RectangleF(currentPos, new Size(1, 1)));
        }

        public bool IsInRect(PointF pointF)
        {
            var points = GetFirstAndSecondPosXY();
            PointF firstPos = points.firstPos;
            PointF secondPos = points.secondPos;
            RectangleF rectangleF = new RectangleF(firstPos, new SizeF(Math.Abs(firstPos.X - secondPos.X), Math.Abs(firstPos.Y - secondPos.Y)));
            return rectangleF.IntersectsWith(new RectangleF(pointF, new Size(1, 1)));
        }

    }

    public class RectAxis3DRegion
    {
        public  AxisPosCollectionList AxisPosCollectionList { get; }
        public RectAxis3DRegion()
        {
            //AxisPosCollectionList = new AxisPosCollectionList()
            //{
            //    PosListName = "3D区域",
            //    AxisPosCollections = new ObservableCollection<AxisPosCollection>() {  
            //        new ObservableCollection<AxisPos>()
            //        {
            //            new AxisPos() { AxisName = "X轴", Axis = AxisX, Pos = this.XCenterPos },
            //            new AxisPos() { AxisName = "Y轴", Axis = AxisY, Pos = this.YCenterPos },
            //            new AxisPos() { AxisName = "R轴", Axis = AxisR, Pos = this.RCenterPos }
            //        }, PosName = "中心坐标" }
            //};
        }

        public RectAxis3DRegion(List<IAxis> axisList)
        {
            AxisPosCollectionList.InitializeAxisList(axisList, new List<string>() { "X", "Y", "Z" });
        }

        public void SetXYZAxis(IAxis xAxis, IAxis yAxis, IAxis zAxis)
        {
            AxisPosCollectionList.SetAxisList(new List<IAxis> { xAxis, yAxis, zAxis });
        }

        public Point3D GetFirstPosXYZ()
        {
            var point = this.AxisPosCollectionList.GetPos(0, 3);
            if (point.Count == 3)
                return new Point3D(point[0], point[1], point[2]);
            else return new Point3D(0, 0, 0);                                                                                                                       
        }

        public Point3D GetSecondPosXYZ()
        {
            var point = this.AxisPosCollectionList.GetPos(1, 3);
            if (point.Count == 3)
                return new Point3D(point[0], point[1], point[2]);
            else return new Point3D(0, 0, 0);
        }

        public (Point3D firstPos, Point3D secondPos) GetFirstAndSecondPosXYZ()
        {
            Point3D firstPos = GetFirstPosXYZ();
            Point3D secondPos = GetSecondPosXYZ();
            return (firstPos, secondPos);
        }

        public bool IntersectsWith(PointF pointF)
        {
           
            return false;
        }
    }
}