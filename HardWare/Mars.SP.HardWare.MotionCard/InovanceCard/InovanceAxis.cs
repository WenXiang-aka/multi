/************************************************************************
 * 项目名称 :  Mars.SP.HardWare.MotionCard.InovanceCard
 * 项目描述 :     
 * 类 名 称 :  InovanceAxis
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/6/17 13:50:40
 * 更新时间 :  2025/6/17 13:50:40
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.Common;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Xaml.Schema;

namespace Mars.SP.HardWare.MotionCard.InovanceCard
{
    public class InovanceAxis : AxisBase
    {
        public InovanceAxis(MotionCardBase motionCard)
        {
            this.Parent = motionCard;
        }
        public override AxisParam AxisParam { get; set; } = new InovanceAxisParam();
        private ulong cardHandle => ((InovanceAxisParam)this.AxisParam).CardHandle;


        private const short axisCount = 1;

        public override DemoUIBase DemoControl => throw new NotImplementedException();

        public override List<Tuple<EAxisStatus, bool>> GetAxisStatus()
        {
            int[] status = { 0 };
            int axisInput = 0;

            bool Alarm = false, Emg = false, SvOn = false, Moving = false, InPos = false, Pel = false, Org = false, Mel = false;
            bool isECATAxis = IsECATAixs();

            uint rtn = InovanceIMC30GEError.ErrCheck(MethodBase.GetCurrentMethod().Name,
            ImcApi.IMC_GetAxSts(this.cardHandle, (short)this.axisNo, status), out string errMsg);
            rtn = InovanceIMC30GEError.ErrCheck(MethodBase.GetCurrentMethod().Name,
                ImcApi.IMC_GetAxEcatDigitalInput(this.cardHandle, (short)this.axisNo, ref axisInput), out errMsg);
            int motionIoStatus = status[0];


            Alarm = (motionIoStatus & 0x01) == 0x01;
            Emg = (motionIoStatus & 0x200) == 0x200;
            SvOn = (motionIoStatus & 0x02) == 0x02;
            Moving = (motionIoStatus & 0x04) == 0x04;//轴忙信号
            InPos = (motionIoStatus & 0x08) == 0x08;
            short pelShort = 0, orgShort = 0, melShort = 0/*, alarmShort = 0, emgShort = 0, svOnShort = 0, movingShort = 0, inPosShort = 0*/;
            ImcApi.IMC_GetLocalSpecialDiBit(this.cardHandle, (short)this.AxisParam.AxisCongigForUser.Index, (short)ImcApi.SPECIAL_IO_POSLMT, ref pelShort);
            ImcApi.IMC_GetLocalSpecialDiBit(this.cardHandle, (short)this.AxisParam.AxisCongigForUser.Index, (short)ImcApi.SPECIAL_IO_HOME, ref orgShort);
            ImcApi.IMC_GetLocalSpecialDiBit(this.cardHandle, (short)this.AxisParam.AxisCongigForUser.Index, (short)ImcApi.SPECIAL_IO_NEGLMT, ref melShort);
            if (isECATAxis)
            {
                Pel = (axisInput & 0x02) == 0x02;
                Org = (axisInput & 0x04) == 0x04;
                Mel = (axisInput & 0x01) == 0x01;
            }
            else
            {
                Pel = pelShort == 1;
                Org = orgShort == 1;
                Mel = melShort == 1;
            }

            //SPECIAL_IO_RDY = (0);  // 准备完成信号
            //SPECIAL_IO_ARRIV = (1);  // 到位信号
            //SPECIAL_IO_ALARM = (2);  // 报警信号
            //SPECIAL_IO_POSLMT = (3);  // 正限位信号
            //SPECIAL_IO_NEGLMT = (4);  // 负限位信号
            //SPECIAL_IO_CLR = (5);  // 清除报警信号
            //SPECIAL_IO_SV = (6);  // 伺服使能信号
            //SPECIAL_IO_HOME = (7);  // 回零输入信号
            //SPECIAL_IO_INDEX = (8);  // 电机Z相信号

            //ImcApi.IMC_GetLocalSpecialDiBit(this.cardHandle, (short)this.AxisParam.AxisCongigForUser.Index, (short)ImcApi.SPECIAL_IO_ALARM, ref alarmShort);
            //ImcApi.IMC_GetLocalSpecialDiBit(this.cardHandle, (short)this.AxisParam.AxisCongigForUser.Index, (short)ImcApi.SPECIAL_IO_ALARM, ref emgShort);
            //ImcApi.IMC_GetLocalSpecialDiBit(this.cardHandle, (short)this.AxisParam.AxisCongigForUser.Index, (short)ImcApi.SPECIAL_IO_SV, ref svOnShort);
            //ImcApi.IMC_GetLocalSpecialDiBit(this.cardHandle, (short)this.AxisParam.AxisCongigForUser.Index, (short)ImcApi.SPECIAL_IO_ARRIV, ref inPosShort);

            //Alarm = alarmShort == 1;
            //Emg = emgShort == 1;
            //SvOn = svOnShort == 0;
            //Moving = inPosShort != 1;
            //InPos = inPosShort == 1;


            return new List<Tuple<EAxisStatus, bool>>()
            {
                new Tuple<EAxisStatus, bool>(EAxisStatus.Alarm,Alarm),
                new Tuple<EAxisStatus, bool>(EAxisStatus.Emg,Emg),
                new Tuple<EAxisStatus, bool>(EAxisStatus.Mel,Mel),
                new Tuple<EAxisStatus, bool>(EAxisStatus.Pel,Pel),
                new Tuple<EAxisStatus, bool>(EAxisStatus.Org,Org),
                new Tuple<EAxisStatus, bool>(EAxisStatus.Moving,Moving),
                new Tuple<EAxisStatus, bool>(EAxisStatus.InPos,InPos),
                new Tuple<EAxisStatus, bool>(EAxisStatus.SvOn,SvOn)
            };
        }

        public override bool IsInPos()
        {
            //AxisStatus axisStatus = new AxisStatus();
            //List<Tuple<EAxisStatus, bool>> tuples = this.GetAxisStatus();

            //var moving = tuples.FirstOrDefault(x => x.Item1 == EAxisStatus.Moving);
            //if (moving != null)
            //    axisStatus.Moving = moving.Item2;

            //var inpos = tuples.FirstOrDefault(x => x.Item1 == EAxisStatus.InPos);
            //if (inpos != null)
            //    axisStatus.InPos = inpos.Item2;
            //if (this.Name == "贴膜Y轴") Debug.WriteLine($"贴膜Y轴到位信号：{axisStatus.InPos}");
            //return axisStatus.InPos && !axisStatus.Moving;

           // Debug.WriteLine($"MM_IMC_GetAxSts:{this.Name} 查询状态:0x08，0x04");
            //0x08到位信号，0x04轴忙信号,检查到位且不忙
            return GetAxisSts(0x08) && (!GetAxisSts(0x04));
        }

        public override bool IsBusy()
        {
            //0x04轴忙信号
            return GetAxisSts(0x04);
        }

        public override bool GetCmdPos(out double pos)
        {
            uint rtn = 0;
            double[] status = { 0 };
            if (axisType == EIOType.Local)
            {
                int[] statusint = { 0 };
                rtn = InovanceIMC30GEError.ErrCheck(MethodBase.GetCurrentMethod().Name,
                ImcApi.IMC_GetLocalCntPos(this.cardHandle, (short)this.axisNo, statusint),
                out string errMsg);
                status[0] = statusint[0];
            }
            else
            {
                rtn = InovanceIMC30GEError.ErrCheck(MethodBase.GetCurrentMethod().Name,
                ImcApi.IMC_GetAxPrfPos(this.cardHandle, (short)this.axisNo, status),
                out string errMsg);
            }
             
            pos = status[0];
            return rtn == 0;
        }

        public override bool GetEncPos(out double pos)
        {
            double[] status = { 0 };
            uint ret = 0;
            if (axisType == EIOType.Local)
            {
                int[] statusint = { 0 };
                ret = InovanceIMC30GEError.ErrCheck(MethodBase.GetCurrentMethod().Name,
                    ImcApi.IMC_GetLocalEncPos(this.cardHandle, (short)this.axisNo, statusint),
                    out string errMsg);
                status[0] = statusint[0];
            }
            else
            {
                ret = InovanceIMC30GEError.ErrCheck(MethodBase.GetCurrentMethod().Name,
                    ImcApi.IMC_GetAxEncPos(this.cardHandle, (short)this.axisNo, status),
                    out string errMsg);
            }
            pos = status[0];

            return ret == 0;
        }

        public override bool SetEncPos(double pos)
        {
            uint ret = 0;
            ret = InovanceIMC30GEError.ErrCheck(MethodBase.GetCurrentMethod().Name,
                      ImcApi.IMC_SetAxCurPos(this.cardHandle, (short)this.axisNo, (int)pos),
                      out string errMsg);
            return ret == 0;
        }

        public override bool Home()
        {
            bool rtn = true;
            //原点命令发出后,延时判断原点OK信号 100ms

            uint ret = 0;

            //写入回原参数
            ImcApi.THomingPara tHomingPara = new ImcApi.THomingPara();
            tHomingPara.homeMethod = homeMode;
            if (homeOffset != 0)
            {
                if (this.homeOffsetType == ESetHomeOffsetType.Direct)
                {
                    tHomingPara.offset = homeOffset;
                }
            }
          
            tHomingPara.highVel = homeSpeed1;
            tHomingPara.lowVel = homespeed2;
            tHomingPara.overtime = 10000; // 超时时间，暂无效
            tHomingPara.acc = homeAcc;

            // 位置数据源： 仅对端子板轴有效， 0：内部计数   1：外部编码器计数 hrj??
            //if (!this.IsECATAixs()) tHomingPara.posSrc = 1;
            this.AxisParam.AxisCongigForGoHome.IsHomeDone = false;

            try
            {
                ret = InovanceIMC30GEError.ErrCheck(MethodBase.GetCurrentMethod().Name,
                    ImcApi.IMC_StartHoming(this.cardHandle, (short)this.axisNo, ref tHomingPara),
                    out string errMsg);//启动回零 
                this.AxisParam.AxisCongigForGoHome.IsHoming = true;
                if (ret == 0)
                {
                    Task task = new Task(() =>
                   {
                       int countVal = 40;
                       int count = countVal;
                       double currentpos = 0;
                       while (true)
                       {
                           short status = 0;
                           Thread.Sleep(100);
                           ret = InovanceIMC30GEError.ErrCheck(MethodBase.GetCurrentMethod().Name,
                               ImcApi.IMC_GetHomingStatus(this.cardHandle, (short)this.axisNo, ref status), out errMsg); //判断回零结果
                           if (ret == 0)
                           {
                               if (status == ImcApi.HOME_SUCESS)
                               {
                                   ////退出回原模式
                                   InovanceIMC30GEError.ErrCheck(MethodBase.GetCurrentMethod().Name,
                                       ImcApi.IMC_FinishHoming(this.cardHandle, (short)this.axisNo), out errMsg);
                                   this.AxisParam.AxisCongigForGoHome.IsHomeDone = true;
                                   this.AxisParam.AxisCongigForGoHome.IsHoming = false;
                                   Debug.WriteLine(this.Name + "回零完成" + this.AxisParam.AxisCongigForGoHome.IsHomeDone);
                                   if (this.AxisParam.AxisCongigForGoHome.HomeShift != 0 && this.homeOffsetType == ESetHomeOffsetType.ABSMove)
                                   {
                                       Thread.Sleep(200);
                                       ImcApi.IMC_SetSingleAxMvPara(this.cardHandle, (short)this.axisNo, homeSpeed1, homeAcc, homeAcc);
                                       ImcApi.IMC_StartPtpMove(this.cardHandle, (short)this.axisNo, homeOffset, (short)EMoveMode.Abs);
                                       bool ss = this.CheckMotionDone(10, (int)CalculateMoveTime(homeAcc, homeSpeed1, homeOffset));
                                       uint a = ImcApi.IMC_SetAxCurPos(this.cardHandle, (short)this.axisNo, 0);
                                   }
                                   else if (this.AxisParam.AxisCongigForGoHome.HomeShift != 0 && this.homeOffsetType == ESetHomeOffsetType.Direct)
                                   {
                                       Thread.Sleep(200);
                                       ImcApi.IMC_SetSingleAxMvPara(this.cardHandle, (short)this.axisNo, homeSpeed1, homeAcc, homeAcc);
                                       ImcApi.IMC_StartPtpMove(this.cardHandle, (short)this.axisNo, 0, (short)EMoveMode.Abs);
                                       bool ss = this.CheckMotionDone(10, (int)CalculateMoveTime(homeAcc, homeSpeed1, homeOffset));
                                   }

                                   rtn = true;
                                   break;
                               }
                               else if (status == ImcApi.HOME_IN_PROGRESS)
                               {
                                   this.GetEncPos(out double pos);
                                   //10个脉冲阈值
                                   if (Math.Abs(currentpos - pos) > 10)
                                   {
                                       currentpos = pos;
                                       count = countVal;
                                   }
                                   else
                                   {
                                       count--;
                                   }

                                   if (count <= 0)
                                   {
                                       this.Stop();
                                       throw new Exception($"{this.Name}回零超时！");
                                   }


                                   Debug.WriteLine(this.Name + "正在回零...");
                               }
                               else
                               {
                                   rtn = false;
                                   Debug.WriteLine(this.Name + "回零失败：" + status);
                                   throw new Exception($"{this.Name}回零失败！");
                               }

                               if (this.Parent.DeviceState == EDeviceState.Stop) break;
                           }
                       }
                   });

                    HomeTask = task;
                    task.Start();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                rtn = false;
            }

            return rtn;
        }

        public override bool CheckMotionDone(int precision, int overtime)
        {
            return base.CheckMotionDone(precision, overtime);   
        }

        public override bool HomeCancel()
        {
            uint ret = InovanceIMC30GEError.ErrCheck(MethodBase.GetCurrentMethod().Name,
                   ImcApi.IMC_StopHoming(this.cardHandle, (short)this.axisNo, 1),
                   out string errMsg);//0：表示平滑停止 1：表示急停
            return ret == 0;
        }

        bool _isJogging = false;
        double _vel = 0;
        double _acc = 0;

        public override bool Jog(double vel, double acc)
        {
            _isJogging = true;
            _vel = vel;
            _acc = acc;
            uint ret = InovanceIMC30GEError.ErrCheck(MethodBase.GetCurrentMethod().Name,
                ImcApi.IMC_SetSingleAxMvPara(this.cardHandle, (short)this.axisNo, Math.Abs(vel) * this.perPulse, acc * this.perPulse, acc * this.perPulse), out string errMsg);
            ret = InovanceIMC30GEError.ErrCheck(MethodBase.GetCurrentMethod().Name,
                ImcApi.IMC_StartJogMove(this.cardHandle, (short)this.axisNo, vel * perPulse),
                   out string errMsg1);
            return ret == 0;
        }

        public override bool Move(double pos, double vel, double acc, EMoveMode mode)
        {
            //while (this.DeviceState == EDeviceState.Pause)
            //{
            //    Thread.Sleep(200);
            //}

            uint ret = 999;
            bool rtn = base.Move(pos, vel, acc, mode);

            //是否使能
            if (!this.GetAxisSts(0x02)) throw new Exception($"{this.Name}轴号{this.axisNo},未上使能！");

            while (this.IsBusy())
            {
                Thread.Sleep(200);
                if (this.DeviceState == EDeviceState.Stop)
                    return false;
            }


            if (rtn)
            {
                ret = InovanceIMC30GEError.ErrCheck(MethodBase.GetCurrentMethod().Name,
                    ImcApi.IMC_SetSingleAxMvPara(this.cardHandle, (short)this.axisNo, vel * this.perPulse, acc * this.perPulse, acc * this.perPulse), out string errMsg);
                Debug.WriteLine($"MM_IMC_SetSingleAxMvPara:{this.Name},ret:{ret}, 轴号:{this.axisNo}");
                //posType绝对位置0，相对位置1
                ret = InovanceIMC30GEError.ErrCheck(MethodBase.GetCurrentMethod().Name,
                    ImcApi.IMC_StartPtpMove(this.cardHandle, (short)this.axisNo, pos * this.perPulse, (short)mode), out errMsg);
                Debug.WriteLine($"MM_IMC_StartPtpMove:{this.Name},ret:{ret}, 轴号:{this.axisNo},目标位置:{pos * this.perPulse}  " + "速度:" + vel + " 加速度:" + acc + " 模式:" + mode.ToString());

                //ret = ImcApi.IMC_SetSingleAxMvPara(this.cardHandle, (short)this.axisNo, vel * this.perPulse, acc * this.perPulse, acc * this.perPulse);
                //Debug.WriteLine($"MM_IMC_SetSingleAxMvPara:{this.Name},ret:{ret}, 轴号:{this.axisNo}");

                //ret = ImcApi.IMC_StartPtpMove(this.cardHandle, (short)this.axisNo, pos * this.perPulse, (short)mode);
                //Debug.WriteLine($"MM_IMC_StartPtpMove:{this.Name},ret:{ret}, 轴号:{this.axisNo},目标位置:{pos * this.perPulse}  " + "速度:" + vel + " 加速度:" + acc + " 模式:" + mode.ToString());
            }
            if (this.DeviceState == EDeviceState.Pause) return true;
            return ret == 0;
        }

        public override bool ResetStatus()
        {
            uint ret = InovanceIMC30GEError.ErrCheck(MethodBase.GetCurrentMethod().Name,
                ImcApi.IMC_ClrAxSts(this.cardHandle, (short)this.axisNo), out string errMsg);
            return ret == 0;
        }

        public override bool ServoOn(bool isOn)
        {
            int count = 10;
            while (count >= 0)
            {
                if (this.GetAxisStatus(out AxisStatus axisStatus))
                {
                    if (axisStatus.Alarm)
                    {
                        ResetStatus();
                    }
                    else
                    {
                        break;
                    }
                      
                    Thread.Sleep(100);
                    count--;
                }
            }

            if(count<=0) return false;

            uint ret = 0;
            if (isOn)
                ret = InovanceIMC30GEError.ErrCheck(MethodBase.GetCurrentMethod().Name,
                    ImcApi.IMC_AxServoOn(this.cardHandle, (short)this.axisNo), out string errMsg);
            else
                ret = InovanceIMC30GEError.ErrCheck(MethodBase.GetCurrentMethod().Name,
                    ImcApi.IMC_AxServoOff(this.cardHandle, (short)this.axisNo), out string errMsg);
            return ret == 0;
        }

        public override bool Stop(bool isStopImmediately = false)
        {
            bool rtn = true;
            uint ret = 0;
            base.Stop(isStopImmediately);
            if (this.AxisParam.AxisCongigForGoHome.IsHoming)
                rtn = HomeCancel(); //如果正在回零，先取消回零
            ret = InovanceIMC30GEError.ErrCheck(MethodBase.GetCurrentMethod().Name,
                 ImcApi.IMC_AxMoveStop(this.cardHandle, (short)this.axisNo, (short)(isStopImmediately ? 1 : 0)), out string errMsg);//StopType=1,急速停止,0平滑停止
            //ret = ImcApi.IMC_AxMoveStop(this.cardHandle, (short)this.axisNo, (short)(isStopImmediately ? 1 : 0));
            Debug.WriteLine($"MM_IMC_AxMoveStop:{this.Name},ret:{ret}, 轴号:{this.axisNo}");

            this._isJogging = false;
            return (ret == 0) && rtn;
        }

        public override bool Pause()
        {
            bool rtn = true;
            uint ret = 0;
            if (rtn) rtn &= base.Pause();
            AxisStatus axisStatus = new AxisStatus();
            if (rtn) rtn &= this.GetAxisStatus(out axisStatus);
            if (rtn && axisStatus.Moving)
            {
                ret = ImcApi.IMC_PauseMove(this.cardHandle, (short)this.axisNo);
                if (this._isJogging) this.UpdateMovingSpeed(0, 200, EMoveMode.Jog);
            }
            else { if (!rtn) throw new Exception("暂停时，获取轴状态异常"); }
            return (ret == 0) && rtn;
        }

        public override bool Resume()
        {
            bool rtn = true;
            uint ret = 0;
            if (this.DeviceState == EDeviceState.Pause)
            {
                ret = ImcApi.IMC_ResumeMove(this.cardHandle, (short)this.axisNo);
                if (this._isJogging) this.UpdateMovingSpeed(this._vel, this._acc, EMoveMode.Jog);
                /*if (rtn) rtn &=*/
                base.Resume();
            }

            return (ret == 0) && rtn;
        }

        private bool IsECATAixs()
        {
            return GetAxisSts(0x400);
        }

        private bool GetAxisSts(int bitNo)
        {
            int[] status = { 0 };
            uint ret = InovanceIMC30GEError.ErrCheck(MethodBase.GetCurrentMethod().Name,
               ImcApi.IMC_GetAxSts(this.cardHandle, (short)this.axisNo, status), out string errMsg);
            //uint ret = ImcApi.IMC_GetAxSts(this.cardHandle, (short)this.axisNo, status);
            int motionIoStatus = status[0];
            //Debug.WriteLine($"MM_IMC_GetAxSts:{this.Name},ret:{ret}, 查询状态:{bitNo}，查询结果:{status[0]}");
            return (motionIoStatus & bitNo) == bitNo;
        }

        public override bool UpdateMovingSpeed(double vel, double acc, EMoveMode mode)
        {
            uint ret = 0;
            if (mode == EMoveMode.Jog)
            {
                if (this.DeviceState != EDeviceState.Pause)
                {
                     _vel = vel;
                     _acc = acc;
                }
                
                ret &= ImcApi.IMC_UpdateJogMvPara(this.cardHandle, (short)this.axisNo, vel * this.perPulse, acc * this.perPulse, acc * this.perPulse);
            }
            else
            {
                ret &= ImcApi.IMC_UpdatePtpMvPara(this.cardHandle, (short)this.axisNo, vel * this.perPulse, acc * this.perPulse, acc * this.perPulse);
            }

            return ret == 0;
        }

        public override bool UpdateMovingTgtPos(double pos)
        {
            uint ret = 0;
            ret += ImcApi.IMC_UpdatePtpTgtPos(this.cardHandle, (short)this.axisNo, pos * this.perPulse);
            return ret == 0;

        }

        public override bool MoveC(List<double> pos, List<double> vel, List<double> acc, EMoveMode mode)
        {
            while (this.IsBusy())
            {
                Thread.Sleep(200);
                if (this.DeviceState == EDeviceState.Stop)
                    return false;
            }

            uint ret = 0;
            for (int i = 0; i < pos.Count; i++)
            {
                double p = pos[i] * this.perPulse;
                double v = vel[i] * this.perPulse;
                double a = acc[i] * this.perPulse;
                double vStart = i == 0 ? 0 : vel[i - 1] * this.perPulse;
                double vEnd = i == pos.Count - 1 ? 0 : v;
                ret += ImcApi.IMC_PTPCAddFixVmData(cardHandle, (short)this.axisNo, p, a, a, v, v, (short)mode);

            }

            ret += ImcApi.IMC_PTPCStart(cardHandle, (short)this.axisNo);
            return ret == 0;
        }
    }
}