using Mars.SP.Core;
using Mars.SP.MControl;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Security.Authentication.ExtendedProtection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media.Converters;
using System.Windows.Media.TextFormatting;
using System.Xml;

namespace Mars.SP.HardWare
{
    public interface IServoGripper : IAxis, IDeviceComponent
    {
        bool ClearError();
        bool Push(PushParam pushParam);
        bool PrecisePush(PrecisePushParam precisePushParam);
        bool PreciseTouch(PreciseTouchParam preciseTouchParam);
        bool GetMoveStatus(out EGripperMoveStateType moveStateType);
        bool GetForceVaue(out float forceVaue);
    }

    public class ParamBase : NotifyPropertyChanged
    {
        public ParamBase() { }
        private string _name;
        public string Name
        {
            get => this._name;
            set => this._name = value;
        }
    }

    public class MoveParam : ParamBase
    {
        public MoveParam() { }
        public MoveParam(double pos,EMoveMode moveMode,double vel,double acc,double pos_band) 
        {
            this.pos.Value = pos;
            this.MoveMode.Value = moveMode;
            this.velocity.Value = vel;
            this.acceleration.Value = acc;
            this.pos_band_mm.Value = pos_band;
        }
        public ParamDataItenNum pos { get; set; } = new ParamDataItenNum() { Label = "位置" };
        public ParamDataItemEnum<EMoveMode> MoveMode { get; set; } = new ParamDataItemEnum<EMoveMode> { Label = "运动方式", Value = EMoveMode.Abs };
        public ParamDataItenNum velocity { get; set; } = new ParamDataItenNum() { Label = "速度", Value = 10 };
        public ParamDataItenNum acceleration { get; set; } = new ParamDataItenNum() { Label = "加速度", Value = 100 };
        public ParamDataItenNum pos_band_mm { get; set; } = new ParamDataItenNum() { Label = "位置范围(mm)", Value = 0.1 };
        public ObservableCollection<ParamDataItem> Params => new ObservableCollection<ParamDataItem>{
            pos, velocity, acceleration, pos_band_mm
        };
    }

    public class PushParam : ParamBase
    {
        public PushParam() { }
        public PushParam(double dis, double vel, double acc, double forc, double pos_b, double time_b)
        {
            this.distance.Value = dis;
            this.velocity.Value = vel;
            this.acceleration.Value = acc;
            this.force_limit.Value = forc;
            this.pos_band_mm.Value = pos_b;
            this.time_band_ms.Value = time_b;
        }
        public ParamDataItenNum distance { get; set; } = new ParamDataItenNum() { Label = "距离" };
        public ParamDataItenNum velocity { get; set; } = new ParamDataItenNum() { Label = "速度", Value = 10 };
        public ParamDataItenNum acceleration { get; set; } = new ParamDataItenNum() { Label = "加速度", Value = 100 };
        public ParamDataItenNum force_limit { get; set; } = new ParamDataItenNum() { Label = "出力(%)", Value = 50 };
        public ParamDataItenNum pos_band_mm { get; set; } = new ParamDataItenNum() { Label = "位置范围(mm)", Value = 0.1 };
        public ParamDataItenNum time_band_ms { get; set; } = new ParamDataItenNum() { Label = "时间范围(ms)", Value = 500 };
        public ObservableCollection<ParamDataItem> Params => new ObservableCollection<ParamDataItem>{
            distance, velocity, acceleration, force_limit, pos_band_mm, time_band_ms
        };
    }

    public class PrecisePushParam : ParamBase
    {
        public PrecisePushParam() { }
        public PrecisePushParam(double dis, double force, double vel_f, double impact_f, double bandn, double bandms)
        {
            this.distance.Value = dis;
            this.force.Value = force;
            this.velocity_factor.Value = vel_f;
            this.impact_factor.Value = impact_f;
            this.band_n.Value = bandn;
            this.band_ms.Value = bandms;
        }
        public ParamDataItenNum distance { get; set; } = new ParamDataItenNum() { Label = "距离" };
        public ParamDataItenNum force { get; set; } = new ParamDataItenNum() { Label = "出力(%)", Value = 50 };
        public ParamDataItenNum velocity_factor { get; set; } = new ParamDataItenNum() { Label = "距离" };
        public ParamDataItenNum impact_factor { get; set; } = new ParamDataItenNum() { Label = "impact_factor" };
        public ParamDataItenNum band_n { get; set; } = new ParamDataItenNum() { Label = "band_n" };
        public ParamDataItenNum band_ms { get; set; } = new ParamDataItenNum() { Label = "位置范围" };
        public ObservableCollection<ParamDataItem> Params => new ObservableCollection<ParamDataItem> {
            distance,force,velocity_factor,impact_factor, band_n, band_ms
        };
    }

    public class PreciseTouchParam : ParamBase
    {
        public PreciseTouchParam() { }
        public PreciseTouchParam(double dis, double vel, double acc, double forc, double band_m) 
        {
            this.distance.Value = dis;
            this.velocity.Value = vel;
            this.acceleration.Value = acc;
            this.force_threshold.Value = forc;
            this.band_mm.Value = band_m;
        }
        public ParamDataItenNum distance { get; set; } = new ParamDataItenNum() { Label = "距离" };
        public ParamDataItenNum velocity { get; set; } = new ParamDataItenNum() { Label = "速度", Value = 10 };
        public ParamDataItenNum acceleration { get; set; } = new ParamDataItenNum() { Label = "加速度", Value = 100 };
        public ParamDataItenNum force_threshold { get; set; } = new ParamDataItenNum() { Label = "出力(%)", Value = 50 };
        public ParamDataItenNum band_mm { get; set; } = new ParamDataItenNum() { Label = "位置范围(mm)", Value = 0.1 };

        public ObservableCollection<ParamDataItem> Params => new ObservableCollection<ParamDataItem>() {
            distance,velocity ,acceleration,force_threshold,band_mm};
    }

    public enum EGripperMoveType
    {
        Abs,
        Push
    }

    public enum EGripperMoveStateType
    {
        Pending = 0,
        Completed = 1,
        Stopped = 2,
        PosReached = 3,
        ForceReached = 4,
    }
}
