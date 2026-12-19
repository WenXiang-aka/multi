/************************************************************************
 * 项目名称 :  Mars.SP.Machine
 * 项目描述 :     
 * 类 名 称 :  AxesMoveModule
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/7/15 13:25:53
 * 更新时间 :  2025/7/15 13:25:53
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.Common;
using Mars.SP.HardWare;
using Mars.SP.HardwareView.MotionCard;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Xml.Serialization;
using static MaterialDesignThemes.Wpf.Theme.ToolBar;

namespace Mars.SP.Machine
{
    public class AxesMoveModule : HardwareModuleBase
    {
        public AxesMoveModule() 
        {
            //this.DemoUIBase = new ModuleBaseDemoView(this);
        }

        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new ModuleBaseDemoView(this);
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }
        private MotionCardBase MotionCard { get; set; }
        public  string MotioncardName { get; set; }
        public AxisPosCollection AxisPosCollection { get; set; } = new AxisPosCollection() { PosName = "位置", };
        public ObservableCollection<string> AxisNameList { get; set; } = new ObservableCollection<string>();
       
        private List<AxisBase> _axisList { get; set; } = new List<AxisBase>();
        public ParamDataItenNum Vel { get; set; } = new ParamDataItenNum() { Label = "速度", DecimalPlaces = 0, Value = 10 };
        public ParamDataItenNum AccTime { get; set; } = new ParamDataItenNum() { Label = "加速时间(s)", DecimalPlaces = 0, Value = 0.1 };
        public ParamDataItenNum ZSafePos { get; set; } = new ParamDataItenNum() { Label = "Z安全高度", DecimalPlaces = 0, Value = 0 };

        public override bool Create()
        {
            ObservableCollection<AxisPos> axisPosList = new ObservableCollection<AxisPos>();
            foreach (var name in AxisNameList)
            {
                AxisPos axisPos = new AxisPos()
                {
                    AxisName = name,
                };
                axisPosList.Add(axisPos);
            }
            AxisPosCollection.AxisList = axisPosList;
            return true;
        }
        public override bool IniHardware()
        {
            HardwareStationBase hardwareStation = this.Parent as HardwareStationBase;
            if (hardwareStation != null)
            {
                List<DeviceBase> devices = hardwareStation.HardWaresAndParams.Devices.ToList();
                if (devices.FirstOrDefault(m => m.Name == MotioncardName && m is MotionCardBase) is MotionCardBase card)
                {
                    this.MotionCard = card;
                }

                foreach (var name in AxisNameList)
                {
                    var axis= this.MotionCard.GetAxis(name);
                    if(axis!=null)
                    {
                        this._axisList.Add((AxisBase)axis);
                        AxisPosCollection.AxisList.FirstOrDefault(a => a.AxisName == name).Axis = axis;
                    }
                    else
                    {
                        this.ErrorInfo = $"轴{name}未找到";
                        return false;
                    }
                } 
            }

            return true;
        }


        public override bool Initialize()
        {
            this.InitialParams();

            this.HardWaresAndParams.Params.Add(Vel);
            this.HardWaresAndParams.Params.Add(AccTime);
            this.HardWaresAndParams.Params.Add(ZSafePos);

            this.HardWaresAndParams.Devices.Add(this.MotionCard);
            this.HardWaresAndParams.DeviceComponents.AddRange(this._axisList);

            this.HardWaresAndParams.AxisPosCollections.Add(AxisPosCollection);
            return true;
        }
  
        /// <summary>
        /// 可以进行单个Z轴避让
        /// </summary>
        /// <param name="axisPosCollection"></param>
        /// <param name="isWait"></param>
        /// <param name="isMoveSafeZ"></param>
        public bool MoveTo(AxisPosCollection axisPosCollection, bool isWait, bool isAvoidZ = false, bool isMoveSafeZ = false, bool isUpAvoid = true)
        {
            bool rtn = false;

            var axes = axisPosCollection.AxisList.Select(a => (AxisBase)a.Axis).ToList();
            var poslist = axisPosCollection.AxisList.Select(a => a.Pos).ToList();
            List<AxisBase> axisBases1 = new List<AxisBase>();
            List<double> poslist1 = new List<double>();
            AxisBase axisZ = null;
            double posZ = 0;

            bool isMoveZFirst = false;
            if (isMoveSafeZ)
            {
                var zAxis = axes.FindAll(a => a.AxisParam.AxisCongigForUser.AxisDir == EAxisDir.Z);
                if (zAxis.Count > 1) return rtn;
                if (zAxis.Count == 1)
                    this.MotionCard.Move(new List<AxisBase> { zAxis[0] }, new List<double> { ZSafePos.Value }, Vel.Value, Vel.Value / AccTime.Value, EMoveMode.Abs, isWait);
            }

            if (isAvoidZ)
            {
                var zAxis = axes.FindAll(a => a.AxisParam.AxisCongigForUser.AxisDir == EAxisDir.Z);
                if (zAxis.Count > 1) return rtn;
                for (int i = 0; i < axes.Count; i++)
                {
                    AxisBase axisBase = axes[i];

                    if (axisBase.AxisParam.AxisCongigForUser.AxisDir == EAxisDir.Z)
                    {
                        axisZ = axisBase;
                        axisBase.GetEncRule(out double zCurrentpos);
                        posZ = poslist[i];
                        isMoveZFirst = (poslist[i] > zCurrentpos) && isUpAvoid;
                    }
                    else
                    {
                        axisBases1.Add(axisBase);
                        poslist1.Add(poslist[i]);
                    }
                }
                if (isMoveZFirst && axisZ != null)
                    this.MotionCard.Move(new List<AxisBase> { axisZ }, new List<double> { posZ }, Vel.Value, Vel.Value / AccTime.Value, EMoveMode.Abs, isWait);

                this.MotionCard.Move(axisBases1, poslist1, Vel.Value, Vel.Value / AccTime.Value, EMoveMode.Abs);

                if (!isMoveZFirst && axisZ != null)
                    this.MotionCard.Move(new List<AxisBase> { axisZ }, new List<double> { posZ }, Vel.Value, Vel.Value / AccTime.Value, EMoveMode.Abs, isWait);
            }
            else
            {
                this.MotionCard.Move(axes, poslist, Vel.Value, Vel.Value / AccTime.Value, EMoveMode.Abs, isWait);
            }

            return rtn;
        }

        public bool MoveTo()
        { 
            return MoveTo(this.AxisPosCollection, true);
        }

    }
}