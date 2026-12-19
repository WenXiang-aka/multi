/************************************************************************
 * 项目名称 :  Mars.SP.HardWare.MotionCard.InovanceCard
 * 项目描述 :     
 * 类 名 称 :  InovanceAxisParam
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/6/17 14:27:48
 * 更新时间 :  2025/6/17 14:27:48
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.HardWare.MotionCard.InovanceCard
{
    public class InovanceCardParam : MotionCardParam
    {
        public InovanceCardParam(MotionCardBase motionCardBase) : base(motionCardBase)
        {
        }

        public ulong CardHandle {  get; set; }
    }
}