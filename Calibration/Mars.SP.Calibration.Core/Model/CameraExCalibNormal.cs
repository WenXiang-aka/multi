using Mars.SP.HardwareView.MotionCard;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.Calibration.Core
{
    public class CameraExCalibNormal : CameraExCalib
    {
        public override string TypeDisplay2Name { get; set; } = "普通相机外参标定";
        public override void Create()
        {
            CalibPos = new AxisPosCollection()
            {
                AxisList = new ObservableCollection<AxisPos>()
                {

                    new AxisPos() { AxisName = "X轴", Axis = AxisX, Pos = this.XCenterPos },
                    new AxisPos() { AxisName = "Y轴", Axis = AxisY, Pos = this.YCenterPos },
                    new AxisPos() { AxisName = "R轴", Axis = AxisR, Pos = this.RCenterPos }
                },
                PosName = "中心坐标"
            };
        }
       
    }
}
