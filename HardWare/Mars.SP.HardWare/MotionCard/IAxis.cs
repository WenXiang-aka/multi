/************************************************************************
 * 项目名称 :  Mars.SP.HardWare
 * 项目描述 :     
 * 类 名 称 :  IAxis
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/6/16 9:58:28
 * 更新时间 :  2025/6/16 9:58:28
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.Core;
using Mars.SP.MControl;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;

namespace Mars.SP.HardWare
{
    public interface IAxis : IDeviceComponent
    {
        AxisParam AxisParam { get; set; }
        bool ServoOn(bool isOn);
        bool GetCmdRule(out double rule);
        bool GetEncRule(out double rule);
        bool GetCmdPos(out double pos);
        bool GetEncPos(out double pos);
        bool SetEncRule(double pos);
        bool SetEncPos(double pos);
        bool Move(double pos, double vel, double acc, EMoveMode mode);
        bool Move(double pos, double vel, double acc, EMoveMode mode,float band);
        bool UpdateMovingSpeed(double vel, double acc,EMoveMode mode);
        bool UpdateMovingTgtPos(double pos);
        bool MoveC(List<double> pos, List<double> vel, List<double> acc, EMoveMode mode);
        bool Jog(double vel, double acc);
        bool Stop(bool isImmediatelyStop = false);
        bool Reset();
        bool Pause();
        bool Resume();
        bool Home();
        bool HomeCancel();
        bool CheckMotionDone();
        bool CheckMotionDone(int precision, int overtime);
        bool IsInPos();
        bool IsInPos(double tragetPos, double precision,out bool isInPos);
        bool IsBusy();
        bool ResetStatus();
        List<Tuple<EAxisStatus, bool>> GetAxisStatus();
        bool GetAxisStatus(out AxisStatus axisStatus);
        Task HomeTask { get; set; }
    }

    public interface IAxisEtherCat : IAxis
    {
        bool GetEtherCatMode(out short Sts);
    }

    public enum EMoveMode
    {
        Abs = 0,
        Rel = 1,
        Jog = 2,
    }

    public class AxisParam : NotifyPropertyChanged
    {
        public string ID { get; set; }
        public uint CardNo { get; set; }
        public string CardID { get; set; }
        public double Pos { get; set; }
        public List<Tuple<EAxisStatus, bool>> AxisStatusList { get; set; }
        public bool IsEnble { get; set; }
        public bool IsServoOn { get; set; }
        public AxisCongigForGoHome AxisCongigForGoHome { get; set; } = new AxisCongigForGoHome();
        public AxisConfigForUser AxisCongigForUser { get; set; } = new AxisConfigForUser();

        public double defAccTime = 0.2;// 默认加速时间，单位秒

        private AxisStatus _axisStatus = new AxisStatus();
        public AxisStatus AxisStatus
        {
            get => _axisStatus;
            set
            {
                UpdateProperty(ref _axisStatus, value);
            }
        }

        public void Write(XmlTextWriter writer)
        {
            if (writer != null)
            {
                writer.WriteAttributeString("CardNo", this.CardNo.ToString());
                writer.WriteAttributeString("CardID", this.CardID);
                writer.WriteStartElement("AxisCongigForGoHome");
                AxisCongigForGoHome.Write(writer, AxisCongigForUser);
                writer.WriteEndElement();
                writer.WriteStartElement("AxisCongigForUser");
                AxisCongigForUser.Write(writer);
                writer.WriteEndElement();
            }
        }

        public void Read(XmlNode xmlNode)
        {
            if (xmlNode != null)
            {
                if (xmlNode.Attributes["CardNo"] != null) this.CardNo = uint.TryParse(xmlNode.Attributes["CardNo"].Value, out uint card) ? card : 0;
                if (xmlNode.Attributes["CardID"] != null) this.CardID = xmlNode.Attributes["CardID"].Value;
                XmlNode xmlNodeAxisCongigForGoHome = xmlNode.SelectSingleNode("AxisCongigForGoHome");
                AxisCongigForGoHome.Read(xmlNodeAxisCongigForGoHome);
                XmlNode xmlNodeAxisCongigForUser = xmlNode.SelectSingleNode("AxisCongigForUser");
                AxisCongigForUser.Read(xmlNodeAxisCongigForUser);
            }
        }
    }

    public class AxisCongig
    {
        [DataGridColumn("模块号")]
        public string ModuleName { get; set; }

        [DataGridColumn("轴名称")]
        public string AxisName { get; set; }

        [DataGridColumn("轴号")]
        public uint AxisNo { get; set; }

        public virtual void Write(XmlTextWriter writer)
        {
            if (writer != null)
            {
                writer.WriteAttributeString("ModuleName", this.ModuleName);
                writer.WriteAttributeString("AxisName", this.AxisName);
                writer.WriteAttributeString("AxisNo", this.AxisNo.ToString());
            }
        }

        public virtual void Read(XmlNode xmlNode)
        {
            if (xmlNode != null)
            {
                if (xmlNode.Attributes["ModuleName"] != null) this.ModuleName = xmlNode.Attributes["ModuleName"].Value;
                if (xmlNode.Attributes["AxisName"] != null) this.AxisName = xmlNode.Attributes["AxisName"].Value;
                if (xmlNode.Attributes["AxisNo"] != null) this.AxisNo = uint.TryParse(xmlNode.Attributes["AxisNo"].Value, out uint axisNo) ? axisNo : 0;
            }
        }
    }

    public class AxisConfigForUser : NotifyPropertyChanged
    {
        [DataGridColumn("模块号")]
        public string ModuleName { get; set; }

        [DataGridColumn("轴名称")]
        public string AxisName { get; set; }

        [DataGridColumn("轴号")]
        public uint AxisNo { get; set; }

        [DataGridColumn("轴方向")]
        public EAxisDir AxisDir { get; set; }

        [DataGridColumn("加速度")]
        public uint Acc { get; set; }

        [DataGridColumn("减速度")]
        public uint Dec { get; set; }

        [DataGridColumn("速度")]
        public int Speed { get; set; } = 10;

        [DataGridColumn("最大速度")]
        public uint MaxSpeed { get; set; }

        [DataGridColumn("Jog速度")]
        public int JogSpeed { get; set; } = 10;

        [DataGridColumn("脉冲比")]
        public float PerPulse { get; set; }

        [DataGridColumn("软极限-")]
        public float SoftLimitPL { get; set; }

        [DataGridColumn("软极限+")]
        public float SoftLimitML { get; set; }

        [DataGridColumn("AxisBand")]
        public uint AxisBand { get; set; }

        [DataGridColumn("StaTime")]
        public uint StaTime { get; set; }

        [DataGridColumn("SLinetime")]
        public uint SLinetime { get; set; }
        [DataGridColumn("Index")]
        public uint Index { get; set; }

        [DataGridColumn("轴类型")]
        public EIOType AxisType { get; set; } = EIOType.Local;

        [DataGridColumn("到位检查周期（ms）")]
        public int CheckMotionDownInterval { get; set; } = 1;
        [DataGridColumn("到位检查前延时（ms）")]
        public int CheckMotionBeforeWaitTime { get; set; } = 1;
        public double RelativePos { get; set; }
        public double AbsPos { get; set; }

        private double _curentAbsPos;
        public double CurentAbsPos
        {
            get { return _curentAbsPos; }
            set { UpdateProperty(ref _curentAbsPos, value); }
        }

        public void Write(XmlTextWriter writer)
        {
            if (writer != null)
            {
                writer.WriteAttributeString("ModuleName", this.ModuleName);
                writer.WriteAttributeString("AxisName", this.AxisName);
                writer.WriteAttributeString("AxisNo", this.AxisNo.ToString());
                writer.WriteAttributeString("Acc", this.Acc.ToString());
                writer.WriteAttributeString("Dec", this.Dec.ToString());
                writer.WriteAttributeString("MaxSpeed", this.MaxSpeed.ToString());
                writer.WriteAttributeString("PerPulse", this.PerPulse.ToString());
                writer.WriteAttributeString("SoftLimitPL", this.SoftLimitPL.ToString());
                writer.WriteAttributeString("SoftLimitML", this.SoftLimitML.ToString());
                writer.WriteAttributeString("AxisBand", this.AxisBand.ToString());
                writer.WriteAttributeString("StaTime", this.StaTime.ToString());
                writer.WriteAttributeString("SLinetime", this.SLinetime.ToString());
                writer.WriteAttributeString("AxisDir", this.AxisDir.ToString());
                writer.WriteAttributeString("AxisType", this.AxisType.ToString());
                writer.WriteAttributeString("CheckMotionDownInterval", this.CheckMotionDownInterval.ToString());
                writer.WriteAttributeString("CheckMotionBeforeWaitTime", this.CheckMotionBeforeWaitTime.ToString());
            }
        }

        public void Read(XmlNode xmlNode)
        {
            if (xmlNode != null)
            {
                if (xmlNode.Attributes["ModuleName"] != null) this.ModuleName = xmlNode.Attributes["ModuleName"].Value;
                if (xmlNode.Attributes["AxisName"] != null) this.AxisName = xmlNode.Attributes["AxisName"].Value;
                if (xmlNode.Attributes["AxisNo"] != null) this.AxisNo = uint.TryParse(xmlNode.Attributes["AxisNo"].Value, out uint axisNo) ? axisNo : 0;
                if (xmlNode.Attributes["Acc"] != null) this.Acc = uint.TryParse(xmlNode.Attributes["Acc"].Value, out uint acc) ? acc : 0;
                if (xmlNode.Attributes["Dec"] != null) this.Dec = uint.TryParse(xmlNode.Attributes["Dec"].Value, out uint dec) ? dec : 0;
                if (xmlNode.Attributes["MaxSpeed"] != null) this.MaxSpeed = uint.TryParse(xmlNode.Attributes["MaxSpeed"].Value, out uint maxSpeed) ? maxSpeed : 0;
                if (xmlNode.Attributes["PerPulse"] != null) this.PerPulse = uint.TryParse(xmlNode.Attributes["PerPulse"].Value, out uint perPulse) ? perPulse : 0;
                if (xmlNode.Attributes["SoftLimitPL"] != null) this.SoftLimitPL = float.TryParse(xmlNode.Attributes["SoftLimitPL"].Value, out float softLimitPL) ? softLimitPL : 0;
                if (xmlNode.Attributes["SoftLimitML"] != null) this.SoftLimitML = float.TryParse(xmlNode.Attributes["SoftLimitML"].Value, out float softLimitML) ? softLimitML : 0;
                if (xmlNode.Attributes["AxisBand"] != null) this.AxisBand = uint.TryParse(xmlNode.Attributes["AxisBand"].Value, out uint axisBand) ? axisBand : 0;
                if (xmlNode.Attributes["StaTime"] != null) this.StaTime = uint.TryParse(xmlNode.Attributes["StaTime"].Value, out uint stime) ? stime : 0;
                if (xmlNode.Attributes["SLinetime"] != null) this.SLinetime = uint.TryParse(xmlNode.Attributes["SLinetime"].Value, out uint stime) ? stime : 0;
                if (xmlNode.Attributes["AxisDir"] != null) this.AxisDir = EAxisDir.TryParse(xmlNode.Attributes["AxisDir"].Value, out EAxisDir value) ? value : EAxisDir.X;
                if (xmlNode.Attributes["AxisType"] != null) this.AxisType = EIOType.TryParse(xmlNode.Attributes["AxisType"].Value, out EIOType value) ? value : EIOType.ECAT;
                if (xmlNode.Attributes["CheckMotionDownInterval"] != null) this.CheckMotionDownInterval = int.TryParse(xmlNode.Attributes["CheckMotionDownInterval"].Value, out int value) ? value : 1;
                if (xmlNode.Attributes["CheckMotionBeforeWaitTime"] != null) this.CheckMotionBeforeWaitTime = int.TryParse(xmlNode.Attributes["CheckMotionBeforeWaitTime"].Value, out int value) ? value : 1;
            }
        }
    }

    public class AxisCongigForGoHome
    {
        [DataGridColumn("模块号", true)]
        public string ModuleName { get; set; }

        [DataGridColumn("轴名称", true)]
        public string AxisName { get; set; }

        [DataGridColumn("轴号", true)]
        public uint AxisNo { get; set; }

        [DataGridColumn("是否回零")]
        public bool IsNeedHome { get; set; }

        [DataGridColumn("回零速度1")]
        public uint HomeSpeed1 { get; set; }

        [DataGridColumn("回零速度2")]
        public uint HomeSpeed2 { get; set; }

        [DataGridColumn("回零加速度")]
        public uint HomeAcc { get; set; }

        [DataGridColumn("回零减速度")]
        public uint HomeDec { get; set; }

        [DataGridColumn("回零模式")]
        public int HomeMode { get; set; }

        [DataGridColumn("零点偏移")]
        public float HomeShift { get; set; }

        public float HomePos { get; set; }

        [DataGridColumn("回零方向")]
        public EHomeDir HomeDir { get; set; }

        [DataGridColumn("零点偏移方式")]
        public ESetHomeOffsetType SetHomeOffsetType { get; set; } = ESetHomeOffsetType.Direct;

        [DataGridColumn("回零优先级")]
        public uint HomePriority { get; set; }

        public bool IsHomeDone { get; set; } = false;
        public bool IsHoming { get; set; } = false;

        public void Write(XmlTextWriter writer, AxisConfigForUser axisConfigForUser)
        {
            if (writer != null)
            {
                this.ModuleName = axisConfigForUser.ModuleName;
                this.AxisName = axisConfigForUser.AxisName;
                this.AxisNo = axisConfigForUser.AxisNo;
                writer.WriteAttributeString("ModuleName", this.ModuleName);
                writer.WriteAttributeString("AxisName", this.AxisName);
                writer.WriteAttributeString("AxisNo", this.AxisNo.ToString());
                writer.WriteAttributeString("IsNeedHome", this.IsNeedHome.ToString());
                writer.WriteAttributeString("HomeSpeed1", this.HomeSpeed1.ToString());
                writer.WriteAttributeString("HomeSpeed2", this.HomeSpeed2.ToString());
                writer.WriteAttributeString("HomeAcc", this.HomeAcc.ToString());
                writer.WriteAttributeString("HomeDec", this.HomeDec.ToString());
                writer.WriteAttributeString("HomeMode", this.HomeMode.ToString());
                writer.WriteAttributeString("HomeShift", this.HomeShift.ToString());
                writer.WriteAttributeString("HomePos", this.HomePos.ToString());
                writer.WriteAttributeString("HomeDir", this.HomeDir.ToString());
                writer.WriteAttributeString("HomePriority", this.HomePriority.ToString());
                writer.WriteAttributeString("SetHomeOffsetType", this.SetHomeOffsetType.ToString());
            }
        }

        public void Read(XmlNode xmlNode)
        {
            if (xmlNode != null)
            {
                if (xmlNode.Attributes["ModuleName"] != null) this.ModuleName = xmlNode.Attributes["ModuleName"].Value;
                if (xmlNode.Attributes["AxisName"] != null) this.AxisName = xmlNode.Attributes["AxisName"].Value;
                if (xmlNode.Attributes["AxisNo"] != null) this.AxisNo = uint.TryParse(xmlNode.Attributes["AxisNo"].Value, out uint axisNo) ? axisNo : 0;
                if (xmlNode.Attributes["IsNeedHome"] != null) this.IsNeedHome = bool.TryParse(xmlNode.Attributes["IsNeedHome"].Value, out bool value) ? value : false;
                if (xmlNode.Attributes["HomeSpeed1"] != null) this.HomeSpeed1 = uint.TryParse(xmlNode.Attributes["HomeSpeed1"].Value, out uint homeSpeed1) ? homeSpeed1 : 0;
                if (xmlNode.Attributes["HomeSpeed2"] != null) this.HomeSpeed2 = uint.TryParse(xmlNode.Attributes["HomeSpeed2"].Value, out uint homeSpeed2) ? homeSpeed2 : 0;
                if (xmlNode.Attributes["HomeAcc"] != null) this.HomeAcc = uint.TryParse(xmlNode.Attributes["HomeAcc"].Value, out uint homeAcc) ? homeAcc : 0;
                if (xmlNode.Attributes["HomeDec"] != null) this.HomeDec = uint.TryParse(xmlNode.Attributes["HomeDec"].Value, out uint homeDec) ? homeDec : 0;
                if (xmlNode.Attributes["HomeMode"] != null) this.HomeMode = int.TryParse(xmlNode.Attributes["HomeMode"].Value, out int homeMode) ? homeMode : 0;
                if (xmlNode.Attributes["HomeShift"] != null) this.HomeShift = float.TryParse(xmlNode.Attributes["HomeShift"].Value, out float homeShift) ? homeShift : 0;
                if (xmlNode.Attributes["HomePos"] != null) this.HomePos = uint.TryParse(xmlNode.Attributes["HomePos"].Value, out uint homePos) ? homePos : 0;
                if (xmlNode.Attributes["HomeDir"] != null) this.HomeDir = Enum.TryParse<EHomeDir>(xmlNode.Attributes["HomeDir"].Value, out EHomeDir homeDir) ? homeDir : EHomeDir.Positive;
                if (xmlNode.Attributes["HomePriority"] != null) this.HomePriority = uint.TryParse(xmlNode.Attributes["HomePriority"].Value, out uint homePriority) ? homePriority : 0;
                if (xmlNode.Attributes["SetHomeOffsetType"] != null) this.SetHomeOffsetType = Enum.TryParse<ESetHomeOffsetType>(xmlNode.Attributes["SetHomeOffsetType"].Value, out ESetHomeOffsetType setHomeOffsetType) ? setHomeOffsetType : ESetHomeOffsetType.Direct;            }
        }
    }

    public class AxisStatus : NotifyPropertyChanged
    {
        private bool _alarm = false;
        public bool Alarm
        {
            get => _alarm;
            set
            {
                UpdateProperty(ref _alarm, value);
            }
        }

        private bool _emg = false;
        public bool Emg
        {
            get => _emg;
            set
            {
                UpdateProperty(ref _emg, value);
            }
        }

        private bool _svOn = false;
        public bool SvOn
        {
            get => _svOn;
            set { UpdateProperty(ref _svOn, value); }
        }

        private bool _moving = false;
        public bool Moving
        {
            get => _moving;
            set { UpdateProperty(ref _moving, value); }
        }

        private bool _inPos = false;
        public bool InPos
        {
            get => _inPos;
            set { UpdateProperty(ref _inPos, value); }
        }

        private bool _pel = false;
        public bool Pel
        {
            get => _pel;
            set { UpdateProperty(ref _pel, value); }
        }

        private bool _org = false;
        public bool Org
        {
            get => _org;
            set
            {
                UpdateProperty(ref _org, value);
            }
        }
        private bool _mel = false;
        public bool Mel
        {
            get => _mel;
            set
            {
                UpdateProperty(ref _mel, value);
            }
        }
    }
    public enum EHomeDir
    {
        Positive = 0,
        Negative = 1,
    }

    public enum ESetHomeOffsetType
    {
        Direct = 0,
        ABSMove = 1,
    }

    public enum EAxisDir
    {
        X = 0,
        Y = 1,
        Z = 2,
        RX = 10,
        RY = 11,
        RZ = 12,
    }

    public enum EAxisStatus
    {
        Alarm = 0,
        Normal = 1,
        Moving = 2,
        Pel = 3,
        Mel = 4,
        Org = 5,
        Emg = 6,
        SvOn = 7,
        InPos = 8,
        Error1 = 20,
        Error2 = 21,
        Error3 = 22,
        Error4 = 23,
    }
}