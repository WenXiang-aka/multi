using Mars.SP.Common;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Mars.SP.HardWare
{
    public abstract class CameraBase : DeviceBase, ICamera
    {
        public CameraBase()
        {
            this.Parent = DevicesManager.Instance;
            this.DeviceParam = new CameraParam(this);
        }


        public override List<List<IDeviceComponent>> DeviceComponents { get; set; } = new List<List<IDeviceComponent>>();

        protected CameraParam cameraParam;

        public abstract event Action<Object, MImage > ImageCallBackEvent;

        public override IDeviceParam DeviceParam
        {

            get => cameraParam;
            set => cameraParam = (CameraParam)value;

        }

        /// <summary>
        /// 界面绑定使用
        /// </summary>
        public CameraParam MyCameraParam
        {
            get => cameraParam;
            set => UpdateProperty(ref this.cameraParam, value);
        }

        public override EDeviceType DeviceType => EDeviceType.Camera;
        public override bool Initialize()
        {
            try
            {
                bool rtn = this.CameraOpen();
                //rtn &= this.SetSnapType(ECameraSnapType.Continuous);
                //rtn &= this.SetTriggerMode(false);
                if (rtn) this.DeviceState = EDeviceState.Initialized;
                return rtn;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public override bool Close()
        {
            bool rtn = this.CameraStopGrab();
            rtn &= this.CameraClose();
            rtn &= this.CameraDispose();
            return rtn;
        }

        public abstract bool CameraOpen();
        public abstract bool CameraClose();
        public abstract bool CameraStartGrab(bool isRegisterEvent = true);
        public abstract bool CameraStopGrab();
        public abstract bool Snapshot(out MImage image);
        public abstract bool SetSnapType(ECameraSnapType snapType);
        public abstract bool SetTriggerMode(bool isOn);
        public abstract bool SetTrigerSoure(ECameraTriggerSource triggerSource);
        public abstract bool ExTriggerSoftware();
        public abstract bool SetExposureTimeMode(ECameraExposureTimeMode eExposureTimeMode);
        public abstract bool GetExposureTimeMode(out ECameraExposureTimeMode eExposureTimeMode);

        public abstract bool CameraParaSet(ECameraParaType paraType, float para);
        public abstract bool CameraParaRead(ECameraParaType paraType, out float para);
        public virtual bool CameraParaRead(out float ExposureTime, out float Gain)
        {
            bool rtn = CameraParaRead(ECameraParaType.Gain, out Gain);
            rtn &= CameraParaRead(ECameraParaType.ExposureTime, out ExposureTime);
            return rtn;
        }
        public abstract int CameraEnumParaSet(string strKey, uint nValue);
        public abstract int CameraCommandValSet(string strKey);
        public abstract bool CameraDispose();

        public MImage GetOneImage()
        {
            this.CameraStopGrab();
            this.SetTriggerMode(true);
            this.SetTrigerSoure(ECameraTriggerSource.Software);
            this.CameraParaRead(ECameraParaType.ExposureTime, out float exposureTime);
            this.CameraStartGrab(false);

            this.ExTriggerSoftware();
            Thread.Sleep((int)(exposureTime/1000.0) + 5); // 读取曝光时间为us，等待曝光时间+5ms

            int count = 10;
            MImage image = null;
            //this.ExTriggerSoftware();
            // 4. 获取相机图像
            while (true)
            {
                if (count == 0) break;
                Thread.Sleep(50);
                this.Snapshot(out image);
                count--;
                if (image != null)
                {
                    break;
                }
            }

            return image;
        }

        public bool SetCamExLine0AndGrab()
        {
            bool rtn = this.CameraStopGrab();
            rtn &= this.SetTriggerMode(true);
            rtn &= this.SetTrigerSoure(ECameraTriggerSource.Line0);
            rtn &= this.CameraStartGrab();
            return rtn;
        }

        public override void AddInfo(string info)
        {
            AddInfo(info, LogType.Camrera);
        }

        public override string AddWarning(string warning)
        {
            return AddWarning(warning, LogType.Camrera);
        }

        public override string AddError(string error, LogType logType = LogType.Error)
        {
            return AddError(error, LogType.Camrera, logType);
        }
    }
}
