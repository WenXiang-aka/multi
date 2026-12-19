/************************************************************************
 * 项目名称 :  Mars.SP.HardWare
 * 项目描述 :     
 * 类 名 称 :  MotionCardBase
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/6/16 9:58:54
 * 更新时间 :  2025/6/16 9:58:54
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.Common;
using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Documents;

namespace Mars.SP.HardWare
{
    public abstract class MotionCardBase : DeviceBase, IMotionCard, IIOCard
    {
        public MotionCardBase()
        {
            this.Parent = DevicesManager.Instance;
            deviceParam = new MotionCardParam(this);
        }

        public MotionCardParam deviceParam;
        public override IDeviceParam DeviceParam { get => deviceParam; set => deviceParam = (MotionCardParam)value; }
        public override List<List<IDeviceComponent>> DeviceComponents { get; set; } = new List<List<IDeviceComponent>>();
        public override EDeviceType DeviceType => EDeviceType.MotionCard;

        private List<IDigitInput> _digitInputs => this.deviceParam.DigitInputs;
        public List<IDigitOutput> _digitOutputs => this.deviceParam.DigitOutputs;
        public List<IAnalogInput> _analogInputs => this.deviceParam.AnalogInputs;
        public List<IAnalogOutput> _analogOutputs => this.deviceParam.AnalogOutputs;
   

        //hrj0625 
        public T GetIObyID<T>(string ioID) where T : IDeviceComponent
        {
            T io = default;

            for (int i = 0; i < DeviceComponents.Count; i++)
            {
                if (DeviceComponents[i].Count > 0)
                {
                    if (DeviceComponents[i][0] is T)
                    {
                        io = (T)DeviceComponents[i].FirstOrDefault(c => c.ID == ioID);
                        if (io != null)
                            return io;
                    }
                    else
                        continue;
                }
            }

            return io;
        }

        public virtual bool CheckMotionDone(List<AxisBase> axes)
        {
            bool rtn = true;
            if (axes != null && axes.Count > 0)
            {
                axes.ForEach(a => rtn &= a.CheckMotionDone());
            }
            else rtn = false;

            return rtn;
        }

        public virtual bool Home(List<AxisBase> axes)
        {
            bool rtn = true;
            List<List<IAxis>> axisBaseHomeList = new List<List<IAxis>>();
            List<AxisBase> orderAxisList = axes.OrderBy(a => a.AxisParam.AxisCongigForGoHome.HomePriority).ToList();
            int homePriority = -1;

            for (int i = 0; i < orderAxisList.Count; i++)
            {
                AxisBase axisBase = orderAxisList[i];
                if (homePriority != axisBase.AxisParam.AxisCongigForGoHome.HomePriority)
                {
                    homePriority = (int)axisBase.AxisParam.AxisCongigForGoHome.HomePriority;
                    axisBaseHomeList.Add(new List<IAxis>());
                    axisBaseHomeList[axisBaseHomeList.Count - 1].Add(axisBase);
                }
                else
                {
                    axisBaseHomeList[axisBaseHomeList.Count - 1].Add(axisBase);
                }
            }

            axisBaseHomeList.ForEach(axisList =>
            {
                List<Task> tasks = new List<Task>();
                axisList.ForEach(a =>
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
                axisList.ForEach(a => { if (a.AxisParam.AxisCongigForGoHome.IsHomeDone) count++; });
                if (count != axisList.Count)
                {
                    throw new Exception("回零失败！");
                }
            });

            return rtn;
        }

        public virtual bool Jog(List<AxisBase> axes, List<double> speeds)
        {
            bool rtn = false;
            for (int i = 0; i < axes.Count; i++)
            {
                AxisBase axis = axes[i];
                double spd = speeds[i];
                double acc = speeds[i] * 10;
                axis.Jog(spd, acc);
            }

            return rtn;
        }
        public virtual bool Move(List<AxisBase> axes, List<double> pos, double speed, double acc, EMoveMode mode, bool isWait = true)
        {
            bool rtn = true;
            if (axes != null && pos != null && axes.Count == pos.Count && axes.Count > 0)
            {
                for (int i = 0; i < axes.Count; i++)
                {
                    AxisBase axis = axes[i];
                    double tragetPos = pos[i];
                    if (rtn) rtn &= axis.Move(tragetPos, speed, acc, mode);
                }
            }
            else
            {
                rtn = false;
            }

            if (isWait && rtn) rtn &= CheckMotionDone(axes);

            return rtn;
        }

        public bool GetCurrentRulerPos(List<AxisBase> axes, out List<double> pos)
        {
            bool rtn = true;
            pos = new List<double>();
            foreach (AxisBase a in axes)
            {
                if (a.GetEncRule(out double currentPos))
                {
                    pos.Add(currentPos);
                }
                else
                {
                    rtn = false;
                }
            }

            if (pos.Count != axes.Count) rtn = false;

            return rtn;
        }

        public virtual bool ResetStatus(List<AxisBase> axes)
        {
            bool rtn = true;
            axes.ForEach(a => rtn &= a.ResetStatus());
            return rtn;
        }
        public virtual bool Stop(List<AxisBase> axes)
        {
            bool rtn = true;
            this._coords.ForEach(c => this.StopCoord(c));
            Thread.Sleep(200);
            axes.ForEach(a => rtn &= a.Stop());
            return rtn;
        }
        public abstract bool IniCoord(short coordNo, short dimension, List<AxisBase> axes, double Maxspeed, double acc);

        protected List<short> _coords = new List<short>();
        public virtual bool StartCoord(short coordNo)
        {
            if (!this._coords.Contains(coordNo)) this._coords.Add(coordNo);
            return true;
        }
        public virtual bool StopCoord(short coordNo, bool isClearCoord = true)
        {
            if (isClearCoord) this._coords.Remove(coordNo);
            return true;
        }

        public abstract bool Line(short coordNo, List<AxisBase> axes, List<double> pointsList, double speed, double acc, double blendRatio);
        public abstract bool Circle(short coordNo, List<AxisBase> axes, List<double> pointsList, double speed, double acc, double blendRatio);
        public abstract bool VirtualInitialize(List<String> lAxis, List<String> lDI, List<String> lDO, List<String> lAI, List<String> lAO);
        public abstract bool SetPosCompareParam(PosCompareParam posCompareParam);
        public abstract bool SetSingleAxisCompareData(short comPort, AxisBase axis, List<double> points, List<double> err);
        public abstract bool SetPosCompareData(short comPort, List<AxisBase> axes, List<List<double>> points, List<double> err);
        public abstract bool PosCompareStart(short comPort);
        public abstract bool PosCompareStop(short comPort);
        public abstract bool CheckPosCompareDone(short comPort, int number);
        public abstract bool CompareManualOutput(PosCompareParam posCompareParam);

        public abstract bool GetRealTrigPos(List<AxisBase> axes, List<List<double>> points);
        public bool BaseStop()
        {
            return base.Stop();
        }
        public override bool Stop()
        {
            bool rtn = true;
            if (rtn) rtn &= base.Stop();
            this._coords.ForEach(c => this.StopCoord(c));
            MotionCardParam param = this.deviceParam;
            param.Axes.ForEach(a => { /*if (rtn)*/ rtn &= a.Stop(true); });
            //param.Axes.ForEach(a => { /*if (rtn)*/ rtn &= a.ResetStatus(); });

            return rtn;
        }

        public bool BaseReset()
        {
            return base.Reset();
        }
        public override bool Reset()
        {
            bool rtn = true;
            if (rtn) rtn &= base.Reset();
            MotionCardParam param = this.deviceParam;
            param.Axes.ForEach(a => { rtn &= a.Reset(); });
            return rtn;
        }

        public override bool Pause()
        {
            bool rtn = true;
            if (rtn) rtn &= base.Pause();
            this._coords.ForEach(c => this.StopCoord(c, false));

            MotionCardParam param = this.deviceParam;
            param.Axes.ForEach(a => { rtn &= a.Pause(); });
            return rtn;
        }

        public override bool Resume()
        {
            bool rtn = true;
            if (rtn) rtn &= base.Resume();
            this._coords.ForEach(c => this.StartCoord(c));
            MotionCardParam param = this.deviceParam;
            param.Axes.ForEach(a => { rtn &= a.Resume(); });
            return rtn;
        }

        public virtual bool GetInput(int startIndex, int lenght, out double[] values)
        {
            bool rtn = true;
            values = new double[lenght];
            List<IAnalogInput>  analogInputs = this._analogInputs;
            int index = 0;
            for (int i = startIndex; i < lenght; i++)
            {
                IAnalogInput analogInput = analogInputs.FirstOrDefault(a => a.Index == i);
                if (analogInput != null )
                {
                    rtn &= analogInput.GetInput(out double value);
                    values[index] = value;
                }
            }

            return rtn;
        }
        public virtual bool GetOutput(int startIndex, int lenght, out double[] values)
        {
            bool rtn = true;
            values = new double[lenght];
            List<IAnalogOutput> analogOutputs = this._analogOutputs;
            int index = 0;
            for (int i = startIndex; i < lenght; i++)
            {
                IAnalogOutput analogOutput = analogOutputs.FirstOrDefault(a => a.Index == i);
                if (analogOutput != null)
                {
                    rtn &= analogOutput.GetOutput(out double value);
                    values[index] = value;
                }

                index++;
            }

            return rtn;
        }
        public virtual bool SetOutput(int startIndex, int lenght, double[] values)
        {
            bool rtn = true;
            if (lenght == values.Length)
            {
                List<IAnalogOutput> analogOutputs = this._analogOutputs;
                int index = 0;
                for (int i = startIndex; i < lenght; i++)
                {
                    IAnalogOutput analogOutput = analogOutputs.FirstOrDefault(d => d.Index == i);
                    if (analogOutput != null)
                    {
                        rtn &= analogOutput.SetOutput(values[index]);
                    }

                    index++;
                }
            }
            else rtn = false;


            return rtn;
        }

        public virtual bool GetInput(int startIndex, int lenght, out bool[] values)
        {
            bool rtn = true;
            values = new bool[lenght];
            List<IDigitInput> digitInputs = this._digitInputs;
            for (int i = startIndex; i < lenght; i++)
            {
                IDigitInput digitInput = digitInputs.FirstOrDefault(d => d.Index == i);
                int index = 0;
                if (digitInput != null)
                {
                    rtn &= digitInput.GetInput(out bool value);
                    values[i] = value;
                }
                
                index++;
            }

            return rtn;
        }

        public virtual bool GetOutput(int startIndex, int lenght, out bool[] values)
        {
            bool rtn = true;
            values = new bool[lenght];
            List<IDigitOutput> digitOutputs = this._digitOutputs;
            int index = 0;
            for (int i = startIndex; i < lenght; i++)
            {
                IDigitOutput digitOutput = digitOutputs.FirstOrDefault(d => d.Index == i);
                if (digitOutput != null)
                {
                    rtn &= digitOutput.GetOutput(out bool value);
                    values[index] = value;
                }
                
                index++;
            }

            return rtn;
        }

        public virtual bool SetOutput(int startIndex, int lenght, bool[] values)
        {
            bool rtn = true;
            if (lenght == values.Length)
            {
                List<IDigitOutput> digitOutputs = this._digitOutputs;
                int index = 0;
                for (int i = startIndex; i < lenght; i++)
                {
                    IDigitOutput digitOutput = digitOutputs.FirstOrDefault(d => d.Index == i);
                    if (digitOutput != null)
                    {
                        rtn &= digitOutput.SetOutput(values[index]);
                    }

                    index++;
                }
            }
            else rtn = false;
         

            return rtn;
        }

        public IAxis GetAxis(string axisXName)
        {
            return this.deviceParam.Axes.FirstOrDefault(a => a.Name == axisXName);
        }

        public bool Line(short coordNo, List<AxisBase> axes, List<List<double>> pointsList, List<double> speeds, List<double> accs, List<double> blendRatios)
        {
            bool rtn = false;
            for (int i = 0; i < pointsList.Count; i++)
            {
                rtn &= this.Line(coordNo, axes, pointsList[i], speeds[i], accs[i], blendRatios[i]);
            }

            return rtn;
        }
        public abstract bool Circle(short coordNo, List<AxisBase> axes, List<List<double>> pointsList, List<double> speeds, List<double> accss, List<double> blendRatios);
        public abstract bool CheckCoordMoveDone(short coordNo);

        public override void AddInfo(string info)
        {
            AddInfo(info, LogType.MotionCard);
        }

        public override string AddWarning(string warning)
        {
            return AddWarning(warning, LogType.MotionCard);
        }

        public override string AddError(string error, LogType logType = LogType.Error)
        {
            return AddError(error, LogType.MotionCard, logType);
        }

    }
}