using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Mars.SP.HardWare.RobotArm
{
    public class DobotCRA_DI : DigitalInputBase
    {
        private SixAxisRobotArmDobotCRA _sixAxisRobotArmDobotCRA;
        public DobotCRA_DI(SixAxisRobotArmDobotCRA motionCard)
        {
            this.Parent = motionCard;
            this._sixAxisRobotArmDobotCRA = motionCard;
        }
        public override bool GetInput(out bool value)
        {
            return _sixAxisRobotArmDobotCRA.GetDigitalInput((int)this.Index, out value);
        }
    }

    public class DobotCRA_DO : DigitalOutputBase
    {
        private SixAxisRobotArmDobotCRA _sixAxisRobotArmDobotCRA;
        public DobotCRA_DO(SixAxisRobotArmDobotCRA motionCard)
        {
            this.Parent = motionCard;
            this._sixAxisRobotArmDobotCRA = motionCard;
        }
        public override bool GetOutput(out bool value)
        {
            return _sixAxisRobotArmDobotCRA.GetDigitalOutput((int)this.Index, out value);
        }

        public override bool SetOutput(bool value)
        {
            return _sixAxisRobotArmDobotCRA.SetDigitalOutput((int)this.Index, value);
        }
    }

    public class DobotCRA_AI : AnalogInputBase
    {
        private SixAxisRobotArmDobotCRA _sixAxisRobotArmDobotCRA;
        public DobotCRA_AI(SixAxisRobotArmDobotCRA motionCard)
        {
            this.Parent = motionCard;
            this._sixAxisRobotArmDobotCRA = motionCard;
        }
        public override bool GetCardInput(out double value)
        {
            return _sixAxisRobotArmDobotCRA.GetAnalogInput((int)this.Index, out value);
        }
    }

    public class DobotCRA_AO : AnalogOutputBase
    {
        private SixAxisRobotArmDobotCRA _sixAxisRobotArmDobotCRA;
        public DobotCRA_AO(SixAxisRobotArmDobotCRA motionCard)
        {
            this.Parent = motionCard;
            this._sixAxisRobotArmDobotCRA = motionCard;
        }
        public override bool GetCardOutput(out double value)
        {
            return _sixAxisRobotArmDobotCRA.GetAnalogOutput((int)this.Index, out value);
        }

        public override bool SetCardOutput(double value)
        {
            return _sixAxisRobotArmDobotCRA.SetAnalogOutput((int)this.Index, value);
        }
    }
}
