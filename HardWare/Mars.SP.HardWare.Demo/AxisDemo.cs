/************************************************************************
 * 项目名称 :  Mars.SP.HardWare.Demo
 * 项目描述 :     
 * 类 名 称 :  AxisDemo
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/6/17 8:45:13
 * 更新时间 :  2025/6/17 8:45:13
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.HardWare.Demo
{
    public class AxisDemo : AxisBase
    {
        public override DemoUIBase DemoControl => new DemoUIBase();

        public override Type DviceComponentType => this.GetType();

        public override bool CheckMotionDone(int precision, int overtime)
        {
            return true;
        }

        public override List<Tuple<EAxisStatus, bool>> GetAxisStatus()
        {
            return new List<Tuple<EAxisStatus, bool>>();
        }

      

        public override bool GetCmdPos(out double pos)
        {
            pos = 0;
            return true;
        }


        public override bool GetEncPos(out double pos)
        {
            pos = 0;
            return true;
        }

        public override bool Home()
        {
            return true;
        }


        public override bool HomeCancel()
        {
            return true;
        }

        public override bool IsBusy()
        {
            return true;
        }

        public override bool IsInPos()
        {
            return true;
        }

        public override bool Jog(double vel, double acc)
        {
            return true;
        }

        public override bool Move(double pos, double vel, double acc, EMoveMode mode)
        {
            return true;
        }

        public override bool MoveC(List<double> pos, List<double> vel, List<double> acc, EMoveMode mode)
        {
            throw new NotImplementedException();
        }

        public override bool ResetStatus()
        {
            return true;
        }

        public override bool ServoOn(bool isOn)
        {
            return true;
        }

        public override bool SetEncPos(double pos)
        {
            throw new NotImplementedException();
        }

        public override bool Stop(bool isImmediatelyStop = false)
        {
            base.Stop(isImmediatelyStop);
            return true;
        }

        public override bool UpdateMovingSpeed(double vel, double acc, EMoveMode mode)
        {
            throw new NotImplementedException();
        }

        public override bool UpdateMovingTgtPos(double pos)
        {
            throw new NotImplementedException();
        }
    }
}