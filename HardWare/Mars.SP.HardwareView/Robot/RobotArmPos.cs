using Mars.SP.Common;
using Mars.SP.HardWare;
using Mars.SP.HardwareView.MotionCard;
using Mars.SP.MControl;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Documents;
using System.Xml.Serialization;

namespace Mars.SP.HardwareView
{
    //public class SixAxisRobotArmPosCollection : PosCollection<PosData>
    public class SixAxisRobotArmPosCollection : AxisPosCollection
    {
        [XmlIgnore]
        public short RobotUser { get; set; } = 1;
        [XmlIgnore]
        public short RobotTool { get; set; } = 3;

        private string _coordStr => $"user={this.RobotUser},tool={this.RobotTool}";

        public SixAxisRobotArmPosCollection()
        {
            this.AxisNum = 6;
            //Initialize();
        }

        [XmlIgnore]
        public SixAxisRobotArmBase SixAxisRobotArmBase { get; set; }
        [XmlIgnore]
        public override List<string> axisNameList { get; set; } = new List<string>() { "X", "Y", "Z", "Rx", "Ry", "Rz" };

        public override event Func<bool> ProMoveCheckEvent;

        public override List<double> GetPosXYZR()
        {
            //机器人速度，按照百分比设定

            this.Vel = 20;
            this.Acc = 20;
            if (AxisList.Count >= 6)
            {
                return new List<double>
                {
                    AxisList[0].Pos,
                    AxisList[1].Pos,
                    AxisList[2].Pos,
                    AxisList[5].Pos
                };
            }
            else
            {
                return new List<double> { 0, 0, 0, 0 };
            }
        }


        public override bool MoveToContainSingleZAxis(double vel, double acc, double zVelRate, bool isMoveBeforeCheck = true)
        {
            return MoveArm(() =>
            {
                bool isCheckedOK = true;
                if (isMoveBeforeCheck)
                {
                    isCheckedOK = this.ProMoveCheckEvent == null || this.ProMoveCheckEvent.Invoke();
                }

                if (isCheckedOK)
                {
                    bool rtn = this.SixAxisRobotArmBase.MoveLinear(new RobotPose()
                    {
                        X = this.AxisList[0].Pos,
                        Y = this.AxisList[1].Pos,
                        Z = this.AxisList[2].Pos,
                        Rx = this.AxisList[3].Pos,
                        Ry = this.AxisList[4].Pos,
                        Rz = this.AxisList[5].Pos,
                    },
                    new MotionParameters() { Velocity = vel, Acceleration = acc, Deceleration = acc });

                    rtn &= this.SixAxisRobotArmBase.CheckMotionDone();

                    return rtn;
                }
                else
                {
                    throw new Exception("运动前检查异常,请确认！");
                }
            }, _coordStr);
        }

        public override void RefreshAxisPos()
        {
            MoveArm(() =>
            {
                if (this.SixAxisRobotArmBase != null)
                {
                    var pos = this.SixAxisRobotArmBase.GetCurrentPose();
                    if (pos != null && pos.PosArray.Length >= 6 && this.AxisList.Count >= 6)
                    {
                        for (var i = 0; i < this.AxisList.Count; i++)
                        {
                            var axis = this.AxisList[i];
                            axis.Pos = pos.PosArray[i];
                        }
                    }
                }
            }, _coordStr);
        }

        public static implicit operator RobotPose(SixAxisRobotArmPosCollection posCollection)
        {
            RobotPose robotPose = new RobotPose();
            if (posCollection != null)
            {
                List<double> list = new List<double>();
                if (list.Count >= 6)
                {
                    robotPose.X = list[0];
                    robotPose.Y = list[1];
                    robotPose.Z = list[2];
                    robotPose.Rx = list[3];
                    robotPose.Ry = list[4];
                    robotPose.Rz = list[5];
                }
            }

            return robotPose;
        }

        public TResult MoveArm<TResult>(Func<TResult> func, string coordStr)
        {
            try
            {
                this.SixAxisRobotArmBase.CoordStr = coordStr;
                return func();
            }
            catch
            {
                throw;
            }
            finally { this.SixAxisRobotArmBase.CoordStr = null; }
        }

        public void MoveArm(Action action, string coordStr)
        {
            try
            {
                this.SixAxisRobotArmBase.CoordStr = coordStr;
                action();
            }
            catch
            {
                throw;
            }
            finally { this.SixAxisRobotArmBase.CoordStr = null; }
        }

        public new AxisPosCollection Clone()
        {
            var axisPosCollection = CloneHelper.DeepCopyXML(this);
            for (int i = 0; i < AxisList.Count; i++)
            {
                var item = AxisList[i];
                axisPosCollection.AxisList[i].Axis = this.AxisList[i].Axis;

                axisPosCollection.SixAxisRobotArmBase = SixAxisRobotArmBase;
            }

            return axisPosCollection;
        }
    }



}
