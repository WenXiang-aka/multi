using Mars.SP.MControl;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mars.SP.HardwareView
{
    public abstract class PosCollection<T> : NotifyPropertyChanged, IPosCollection where T : PosData, new()
    {
        public double Vel = 20;
        public double Acc = 20;

        private string _posName;
        public string PosName
        {
            get { return _posName; }
            set
            {
                UpdateProperty(ref this._posName, value);
            }
        }

        public bool _isZInverse = false;
        public bool IsZInverse
        {
            get { return _isZInverse; }
            set
            {
                UpdateProperty(ref this._isZInverse, value);
            }
        }

        [XmlIgnore]
        public virtual List<string> axisNameList { get; set; } = new List<string>() { "X", "Y", "Z", "R" }; 

        // 保留虚事件，派生类可订阅/覆盖
        public virtual event Func<bool> ProMoveCheckEvent;


        // --- IPosCollection 实现（无反射） ---
        public virtual IEnumerable<PosData> AxisListAsPosData => AxisList.Cast<PosData>();

        public virtual bool MoveToContainSingleZAxis()
        {
            //if (this.ProMoveCheckEvent == null || this.ProMoveCheckEvent.Invoke())
            //{
            return MoveToContainSingleZAxis(Vel, Acc, 1);
            //}
            //else { throw new Exception("运动前检查异常，请手动操作！"); }
        }
        public abstract bool MoveToContainSingleZAxis(double vel, double acc, double zVelRate, bool isMoveBeforeCheak = true);

        public abstract void RefreshAxisPos();

        private ObservableCollection<T> _axisList = new ObservableCollection<T>();
        public ObservableCollection<T> AxisList
        {
            get { return _axisList; }
            set
            {
                UpdateProperty(ref this._axisList, value);
            }
        }

        public int AxisNum = 0;
        public virtual void Initialize()
        {
            int minNum = Math.Min(AxisNum, axisNameList.Count);

            AxisList.Clear();
            for (int i = 0; i < minNum; i++)
            {
                T axisPos = new T
                {
                    AxisName = axisNameList[i],
                    Pos = 0
                };
                AxisList.Add(axisPos);
            }
        }

        public void SetXY(double x, double y)
        {
            if (AxisList.Count >= 2)
            {
                AxisList[0].Pos = x;
                AxisList[1].Pos = y;
            }
        }

        public void SetPos(int index, double pos)
        {
            if (AxisList.Count > index)
            {
                AxisList[index].Pos = pos;
            }
        }

        public void SetY(double y)
        {
            if (AxisList.Count >= 2)
            {
                AxisList[1].Pos = y;
            }
        }

        public void SetXYZ(double x, double y, double z)
        {
            if (AxisList.Count >= 3)
            {
                AxisList[0].Pos = x;
                AxisList[1].Pos = y;
                AxisList[2].Pos = z;
            }
        }

        public List<double> GetPosXYZ()
        {
            if (AxisList.Count >= 3)
            {

                return new List<double>
                {
                    AxisList[0].Pos,
                    AxisList[1].Pos,
                    AxisList[2].Pos
                };
            }
            else
            {
                return new List<double> { 0, 0, 0 };
            }
        }
        public List<double> GetPosXY()
        {
            if (AxisList.Count >= 2)
            {
                return new List<double>
                {
                    AxisList[0].Pos,
                    AxisList[1].Pos
                };
            }
            else
            {
                return new List<double> { 0, 0 };
            }
        }
        public virtual List<double> GetPosXYZR()
        {
            if (AxisList.Count >= 4)
            {
                return new List<double>
                {
                    AxisList[0].Pos,
                    AxisList[1].Pos,
                    AxisList[2].Pos,
                    AxisList[3].Pos
                };
            }
            else
            {
                return new List<double> { 0, 0, 0, 0 };
            }
        }

        public double GetX()
        {
            if (AxisList.Count >= 1)
            {
                return AxisList[0].Pos;
            }
            return 0;
        }
        public double GetY()
        {
            if (AxisList.Count >= 2)
            {
                return AxisList[1].Pos;
            }
            return 0;
        }
        public double GetZ()
        {
            if (AxisList.Count >= 3)
            {
                return AxisList[2].Pos;
            }
            return 0;
        }
        public double GetR()
        {
            if (AxisList.Count >= 4)
            {
                return AxisList[3].Pos;
            }
            return 0;
        }
        public double GetPos(int index)
        {
            if (AxisList.Count - 1 >= index)
            {
                return AxisList[index].Pos;
            }
            return 0;
        }

        public List<double> GetPosList()
        {
            List<double> list = new List<double>();
            if (AxisList != null)
            {
                AxisList.ToList().ForEach(p => list.Add(p.Pos));
            }

            return list;
        }

        public void SetXYZR(double x, double y, double z, double r)
        {
            if (AxisList.Count >= 4)
            {
                AxisList[0].Pos = x;
                AxisList[1].Pos = y;
                AxisList[2].Pos = z;
                AxisList[3].Pos = r;
            }
        }


    }


}
