/************************************************************************
 * 项目名称 :  Mars.SP.HardWare
 * 项目描述 :     
 * 类 名 称 :  AxisBase
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/6/16 9:58:14
 * 更新时间 :  2025/6/16 9:58:14
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using System.Xml;

namespace Mars.SP.HardWare
{
    public abstract class AxisBase : IAxis
    {
        public virtual AxisParam AxisParam { get; set; } = new AxisParam();
        public virtual string Name
        {
            get { return this.AxisParam.AxisCongigForUser.AxisName; }
            set { this.AxisParam.AxisCongigForUser.AxisName = value; }
        }
        public virtual string ModuleName
        {
            get { return this.AxisParam.AxisCongigForUser.ModuleName; }
            set { this.AxisParam.AxisCongigForUser.ModuleName = value; }
        }

        private string _id = Guid.NewGuid().ToString();

        public virtual string ID
        {
            set { _id = value; }
            get { return _id; }
        }

        public abstract DemoUIBase DemoControl { get; }
        public virtual Type DviceComponentType => this.GetType();
        public EDeviceComponent EDeviceComponent { get; set; } = EDeviceComponent.Axis;
        public IDevice Parent { get; set; }
        protected uint cardNo => this.AxisParam.CardNo;
        protected uint axisNo => this.AxisParam.AxisCongigForUser.AxisNo;
        protected float perPulse => this.AxisParam.AxisCongigForUser.PerPulse;
        protected uint axisBand => this.AxisParam.AxisCongigForUser.AxisBand;
        protected uint slineTime => this.AxisParam.AxisCongigForUser.SLinetime;
        protected uint staTime => this.AxisParam.AxisCongigForUser.StaTime;
        protected uint speed => (uint)(this.AxisParam.AxisCongigForUser.MaxSpeed * perPulse);
        protected short homeMode => (short)this.AxisParam.AxisCongigForGoHome.HomeMode;
        protected int homeOffset => (int)(this.AxisParam.AxisCongigForGoHome.HomeShift * this.perPulse);
        protected uint homeSpeed1 => (uint)(this.AxisParam.AxisCongigForGoHome.HomeSpeed1 * this.perPulse);
        protected uint homespeed2 => (uint)(this.AxisParam.AxisCongigForGoHome.HomeSpeed2 * this.perPulse);
        protected uint homeAcc => (uint)(this.AxisParam.AxisCongigForGoHome.HomeAcc * this.perPulse);
        protected EIOType axisType => this.AxisParam.AxisCongigForUser.AxisType;
        protected ESetHomeOffsetType homeOffsetType => this.AxisParam.AxisCongigForGoHome.SetHomeOffsetType;
        protected int checkMotionDownInterval => this.AxisParam.AxisCongigForUser.CheckMotionDownInterval;
        protected int checkMotionBeforeWaitTime => this.AxisParam.AxisCongigForUser.CheckMotionBeforeWaitTime;
        protected double errPos => MotionCardParam.ErrPos;

        protected int _moveTime = 0;
        protected int _movePrecisionPlus = 5;//脉冲
        protected bool _isPaused = false;

        public virtual bool CheckMotionDone()
        {
            return CheckMotionDone(_movePrecisionPlus, _moveTime);
        }


        private Stopwatch _checkMotionDoneStopwatch = new Stopwatch();
        /// <summary>
        /// 检查轴运动是否完成
        /// </summary>
        /// <param name="precision">脉冲</param>
        /// <param name="overtime">毫秒</param>
        /// <returns></returns>
        public virtual bool CheckMotionDone(int precision, int overtime)
        {
            bool rtn = true;

            _checkMotionDoneStopwatch = new Stopwatch();
            _checkMotionDoneStopwatch.Start();
            bool isMotionDone = false;
            double currentPos = 0;
            double cmdPos = 0;
            Thread.Sleep((int)checkMotionBeforeWaitTime);
            do
            {
                Thread.Sleep((int)checkMotionDownInterval);
                if (this.Parent.DeviceState == EDeviceState.Pause || this.DeviceState == EDeviceState.Pause)
                {
                    this._isPaused = true;

                }

                if (this.DeviceState == EDeviceState.Stop || this.Parent.DeviceState == EDeviceState.Stop)
                {
                    return false;
                }

                double[] doubles = { 0 };
                this.GetEncPos(out currentPos);
                this.GetCmdPos(out cmdPos);
                //Debug.WriteLine("当前位置：" + currentPos + "目标位置:" + cmdPos + "误差：" + (cmdPos - currentPos));
                if (this.IsInPos() && CalculateIsWithRange(precision, currentPos, cmdPos))
                {
                    Debug.WriteLine($"MM_IMC_轴到位:{this.Name}, 轴号:{this.axisNo}, AxPrfPos:{cmdPos},AxEncPos:{currentPos}");
                    rtn = true;
                    isMotionDone = true;
                    return rtn;
                }

                if (overtime > 0)
                {
                    if (_checkMotionDoneStopwatch.ElapsedMilliseconds > overtime)
                    {
                        rtn = false;
                        //break;
                        throw new Exception($"轴:{this.Name}运动超时,目标位置:{cmdPos},当前位置:{currentPos},误差:{Math.Abs(cmdPos - currentPos)},允许误差:{precision},超时时间:{overtime}ms");
                    }
                }
            }

            while (!isMotionDone);
            return rtn;
        }

        public virtual bool CalculateIsWithRange(double precision, double currentPos, double cmdPos)
        {
            return (Math.Abs(cmdPos - currentPos) < precision);
        }

        public abstract bool IsInPos();

        public abstract bool IsBusy();

        public virtual bool GetCmdRule(out double rule)
        {
            double currentPos = 0;
            bool ret = this.GetCmdPos(out currentPos);
            rule = ret ? currentPos / this.AxisParam.AxisCongigForUser.PerPulse : errPos;
            return ret;
        }

        public virtual bool GetEncRule(out double rule)
        {
            double currentPos = 0;
            bool ret = this.GetEncPos(out currentPos);
            rule = ret ? currentPos / this.AxisParam.AxisCongigForUser.PerPulse : errPos;
            return ret;
        }
        public bool SetEncRule(double pos)
        {
            bool ret = this.SetEncPos(pos * this.AxisParam.AxisCongigForUser.PerPulse);
            return ret;

        }

        public abstract bool GetCmdPos(out double pos);
        public abstract bool GetEncPos(out double pos);
        public abstract bool SetEncPos(double pos);

        public abstract bool Home();

        public virtual bool CheckHomeDone(int overtime = 2000, double tolerance = 0.02)
        {
            return true;
        }

        public abstract bool HomeCancel();
        public abstract bool Jog(double vel, double acc);

        double _pos, _vel, _acc;
        /// <summary>
        /// 运动(子类继承必须调用该函数计算运动时间)
        /// </summary>
        /// <param name="pos"></param>
        /// <param name="vel"></param>
        /// <param name="acc"></param>
        /// <param name="mode"></param>
        /// <returns></returns>
        public virtual bool Move(double pos, double vel, double acc, EMoveMode mode)
        {
            bool rtn = GetCmdRule(out double currentPos);
            this._pos = pos;
            this._vel = vel;
            this._acc = acc;
            double dis = EMoveMode.Rel == mode ? pos : pos - currentPos;
            _moveTime = (int)this.CalculateMoveTime(acc, vel, Math.Abs(dis));

            return rtn;
        }
        public abstract bool ResetStatus();
        public abstract bool ServoOn(bool isOn);
        public virtual bool Stop(bool isImmediatelyStop = false)
        {
            DeviceState = EDeviceState.Stop;
            return true;
        }
        public virtual EDeviceState DeviceState { get; 
            set; }
        public Task HomeTask { get; set; }

        public virtual bool Reset()
        {
            DeviceState = EDeviceState.Initialized;
            return true;
        }


        public virtual bool Pause()
        {
            DeviceState = EDeviceState.Pause;
            _checkMotionDoneStopwatch?.Stop();
            return true;
        }

        public virtual bool Resume()
        {
            DeviceState = EDeviceState.Initialized;
            _checkMotionDoneStopwatch?.Start();
            //bool rtn = GetCmdRule(out double currentPos);
            //_moveTime = (int)this.CalculateMoveTime(_acc, _vel, Math.Abs(_pos - currentPos));
            //this.CheckMotionDone();
            return true;
        }
        public abstract List<Tuple<EAxisStatus, bool>> GetAxisStatus();

        public virtual bool Read(XmlNode note)
        {
            bool rtn = false;
            try
            {
                if (note != null)
                {
                    if (note.Attributes["ID"] != null) this.ID = note.Attributes["ID"].Value;
                    else this.ID = Guid.NewGuid().ToString();
                    AxisParam.Read(note);
                }
            }
            catch (Exception ex)
            {
                Debug.Write(ex.Message);
                rtn = false;
            }
            return rtn;

        }

        public virtual bool Write(XmlTextWriter writer)
        {
            bool rtn = false;
            try
            {
                if (writer != null)
                {
                    writer.WriteAttributeString("ID", this.ID.ToString());
                    AxisParam.Write(writer);
                }
            }
            catch (Exception ex)
            {
                Debug.Write(ex.Message);
                rtn = false;
            }

            return rtn;
        }

        public bool GetAxisStatus(out AxisStatus axisStatus)
        {
            bool rtn = false;
            try
            {
                axisStatus = new AxisStatus();
                List<Tuple<EAxisStatus, bool>> tuples = this.GetAxisStatus();

                var svon = tuples.FirstOrDefault(x => x.Item1 == EAxisStatus.SvOn);
                if (svon != null)
                    axisStatus.SvOn = svon.Item2;

                var alarm = tuples.FirstOrDefault(x => x.Item1 == EAxisStatus.Alarm);
                if (alarm != null)
                    axisStatus.Alarm = alarm.Item2;

                var emg = tuples.FirstOrDefault(x => x.Item1 == EAxisStatus.Emg);
                if (emg != null)
                    axisStatus.Emg = emg.Item2;

                var pel = tuples.FirstOrDefault(x => x.Item1 == EAxisStatus.Pel);
                if (pel != null)
                    axisStatus.Pel = pel.Item2;

                var org = tuples.FirstOrDefault(x => x.Item1 == EAxisStatus.Org);
                if (org != null)
                    axisStatus.Org = org.Item2;

                var mel = tuples.FirstOrDefault(x => x.Item1 == EAxisStatus.Mel);
                if (mel != null)
                    axisStatus.Mel = mel.Item2;

                var moving = tuples.FirstOrDefault(x => x.Item1 == EAxisStatus.Moving);
                if (moving != null)
                    axisStatus.Moving = moving.Item2;

                var inpos = tuples.FirstOrDefault(x => x.Item1 == EAxisStatus.InPos);
                if (inpos != null)
                    axisStatus.InPos = inpos.Item2;

                rtn = true;
            }
            catch (Exception ex)
            {
                rtn = false;
                throw ex;
            }
           
            return rtn;
        }

        public double CalculateMoveTime(double acceleration, double maxSpeed, double distance, bool isAddExWaitTime = true)
        {
            double totalTime = 0;
            try
            {
                if (acceleration == 0 || maxSpeed == 0 || distance == 0) return 0;
                if (acceleration < 0) acceleration = Math.Abs(acceleration); ;
                if (maxSpeed < 0) maxSpeed = Math.Abs(maxSpeed);
                if (distance < 0) distance = Math.Abs(distance);

                double deceleration = acceleration;
                // 计算加减速度阶段时间
                double timeToMaxVelocity = maxSpeed / acceleration;

                // 计算加减速阶段的距离
                double distanceAcceleration = 0.5 * acceleration * Math.Pow(timeToMaxVelocity, 2);

                // 计算匀速阶段的距离
                double distanceConstantVelocity = distance - 2 * distanceAcceleration;

                double timeAtMaxVelocity = 0;
                if (distanceConstantVelocity > 0)
                {
                    // 计算匀速阶段时间
                    timeAtMaxVelocity = distanceConstantVelocity / maxSpeed;
                }



                // 计算总时间
                totalTime = 2 * timeToMaxVelocity +( timeAtMaxVelocity < 0 ? 0 : timeAtMaxVelocity);
            }
            catch
            {
                totalTime = 0;
            }

            // 为了确保运动完成，增加2秒的缓冲时间，并转换为毫秒
            if (isAddExWaitTime) totalTime = (totalTime + 2) * 1000;
            else totalTime = totalTime * 1000;
            return totalTime;
        }

        public abstract bool UpdateMovingSpeed(double vel, double acc, EMoveMode mode);
        public abstract bool UpdateMovingTgtPos(double pos);
        public abstract bool MoveC(List<double> pos, List<double> vel, List<double> acc, EMoveMode mode);

        public virtual bool Move(double pos, double vel, double acc, EMoveMode mode, float band)
        {
            throw new NotImplementedException();
        }

        public virtual bool IsInPos(double tragetPos, double precision,out bool isInPos)
        {
            bool rtn = false;
            rtn = this.GetEncRule(out double rule);
            isInPos = this.CalculateIsWithRange(precision, rule, tragetPos);
            return rtn;
        }
    }
}