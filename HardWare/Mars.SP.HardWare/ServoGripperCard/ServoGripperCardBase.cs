using Mars.SP.Common;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Mars.SP.HardWare
{
    public abstract class ServoGripperCardBase : DeviceWithCommunicationModule, IServoGripperCard
    {
        public override EDeviceType DeviceType => EDeviceType.ServoGripperCard;

        public override Bitmap Icon { get; }

        public ServoGripperCardParam ServoGripperCardParam = new ServoGripperCardParam();
        public override IDeviceParam DeviceParam { get => ServoGripperCardParam; set => ServoGripperCardParam = (ServoGripperCardParam)value; }

        public override void AddInfo(string info)
        {
            AddInfo(info, LogType.ServoGripperCard);
        }

        public override string AddWarning(string warning)
        {
            return AddWarning(warning, LogType.ServoGripperCard);
        }

        public override string AddError(string error, LogType logType = LogType.Error)
        {
            return AddError(error, LogType.ServoGripperCard, logType);
        }


        public abstract bool Connect();
        public abstract void Disconnect();
        public bool Enable(List<IServoGripper> servoGrippers, bool enable)
        {
            bool rtn = true;
            List<Task> tasks = new List<Task>();
            servoGrippers.ForEach(a =>
            {
                Thread.Sleep(100);
                a.ServoOn(enable);
                tasks.Add(a.HomeTask);
            });

            Task.WaitAll(tasks.ToArray());
            int count = 0;
            servoGrippers.ForEach(a => { if (a.AxisParam.IsServoOn) count++; });
            if (count != servoGrippers.Count)
            {
                throw new Exception("使能失败！");
            }

            return rtn;
        }
        public bool Home(List<IServoGripper> servoGrippers)
        {
            bool rtn = true;
            List<Task> tasks = new List<Task>();
            servoGrippers.ForEach(a =>
            {
                if (a.AxisParam.AxisCongigForGoHome.IsNeedHome)
                {
                    Thread.Sleep(100);
                    a.Home();
                    tasks.Add(a.HomeTask);
                }
            });

            Task.WaitAll(tasks.ToArray());
            int count = 0;
            servoGrippers.ForEach(a => { if (a.AxisParam.AxisCongigForGoHome.IsHomeDone) count++; });
            if (count != servoGrippers.Count)
            {
                throw new Exception("回零失败！");
            }

            return rtn;
        }

        public bool ClearError(List<IServoGripper> servoGrippers)
        {
            bool rtn = true;
            List<Task> tasks = new List<Task>();
            servoGrippers.ForEach(a =>
            {
                Thread.Sleep(100);
                a.ClearError();
                tasks.Add(a.HomeTask);
            });

            Task.WaitAll(tasks.ToArray());
            int count = 0;
            servoGrippers.ForEach(a => { if (!a.AxisParam.AxisStatus.Alarm) count++; });
            if (count != servoGrippers.Count)
            {
                throw new Exception("清错失败！");
            }

            return rtn;
        }

        public override bool Initialize()
        {
            if (Connect())
            {
                this.DeviceState = EDeviceState.Initialized;
                foreach (var item in this.DeviceComponents)
                {
                    item.ForEach(d=>d.Parent = this);
                }
                
                return true;
            }
            else return false;
           
        }

        public override bool Close()
        {
            this.Disconnect();
            return base.Close();
        }

        public abstract bool VirtualInitialize(List<string> gripperNames);
    }
}
