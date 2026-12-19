/************************************************************************
 * 项目名称 :  Mars.SP.MPrim
 * 项目描述 :     
 * 类 名 称 :  IPrim
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/7/15 9:48:47
 * 更新时间 :  2025/7/15 9:48:47
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.MTask
{
    public interface IPrim : IDisposable, ICloneable
    {
        PrimParam PrimParam { get; set; }
        string Name { get; set; }
        string ID { get; set; }
        string Description { get; set; }
        IModule Parent { get; set; }
        bool Initialize();
        bool DoAction();
        void Save();
        void Load(string name);
    }

    public class PrimParam
    {
        private IPrim _prim;
        public PrimParam(IPrim prim)
        {
            this.Name = prim.Name;
        }
        public bool IsSelected { get; set; }
        public bool IsExcuteSucceed { get; set; }

        public string Name
        {
            get => _prim?.Name;
            set
            {
                if (_prim != null)
                {
                    _prim.Name = value;
                }
            }
        }

        [DisplayName("超时时间")]
        [Category("基本设置")]
        [Browsable(true)]
        public int TimeOut { get; set; } = 0;



        [DisplayName("执行次数")]
        [Category("基本设置")]
        [Browsable(true)]
        public int RunTimes { get; set; } = 1;

        [DisplayName("保存中间数据")]
        [Category("基本设置")]
        [Browsable(true)]
        public bool IsSaveProcessData { get; set; } = false;


        [DisplayName("报警代码")]
        [Category("基本设置")]
        [Browsable(true)]
        public string AlarmId { get; set; } = "0";


        [DisplayName("基元屏蔽")]
        [Category("基本设置")]
        [Browsable(true)]
        public bool IsPrimShield { get; set; } = false;

        public string ErrorInfo { get; set; }

        //public StateType StateType { get; set; } = StateType.Normal;

    }

    //public enum StateType
    //{
    //    Normal = 0,
    //    Running = 1,
    //    Success = 2,
    //    Fail = 3,
    //    Timeout = 4,
    //    Stoped = 5,
    //    Error = 6,
    //}
}