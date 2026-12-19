using Mars.SP.HardwareView.Camera;
using Mars.SP.HardwareView.MotionCard;
using Mars.SP.MControl;
using Mars.SP.Vision.Halcon;
using MvCameraControl;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Mars.SP.HardWare.Camera
{
    public class HikCamera : CameraBase
    {
        static HikCamera()
        {
            try
            {
                SDKSystem.Initialize();
            }
            catch (Exception)
            {
                //离线会报错
            }
        
        }

        //~HikCamera()
        //{
        //    SDKSystem.Finalize();
        //}
        private readonly DeviceTLayerType enumTLayerType = DeviceTLayerType.MvGigEDevice | DeviceTLayerType.MvUsbDevice
            | DeviceTLayerType.MvGenTLGigEDevice | DeviceTLayerType.MvGenTLCXPDevice | DeviceTLayerType.MvGenTLCameraLinkDevice | DeviceTLayerType.MvGenTLXoFDevice;

        private static List<IDeviceInfo> deviceInfoList = new List<IDeviceInfo>();
        private MvCameraControl.IDevice device = null;

       
        private HikCameraError hikCameraError = new HikCameraError();
        private uint timeOut = 1000;//ms
        public HikCamera():base()
        {
            this.Name = "HikCamera";
            this.DisplayName = "海康相机";
        }

        private void StreamGrabber_FrameGrabedEvent(object sender, FrameGrabbedEventArgs e)
        {
            IImage image = e.FrameOut.Image;
            Bitmap bitmap = null; e.FrameOut.Image.ToBitmap();

            if (this.MyCameraParam.ImgRotationAngle == 0)
            {
                bitmap = e.FrameOut.Image.ToBitmap();
            }
            else bitmap = MHalcon.RationBitmap(e.FrameOut.Image.ToBitmap().Bitmap2HObjectBpp8(), this.MyCameraParam.ImgRotationAngle);
            this.ImageCallBackEvent?.Invoke(this, new MImage() 
            { 
                Height = image.Height,
                Width= image.Width,
                Bitmap = bitmap,
                PixelDataPtr = image.PixelDataPtr,
                PixelData = image.PixelData,
                ImageSize = image.ImageSize,
            });

            device.StreamGrabber.FreeImageBuffer(e.FrameOut);
        }

        public HikCamera(DevicesManager motionCardManager) : this()
        {
            //this._configUI = new CameraConfigView(this);
            //this._demoUIBase = new CameraDemoView(this);
        }

        private ConfigUIBase _configUI = null;
        public override ConfigUIBase ParmConfigControl
        {
            get
            {
                if (this._configUI == null)
                    this._configUI = new CameraConfigView(this);
                return this._configUI;
            }
        }

        private DemoUIBase _demoUIBase;
        public override DemoUIBase DemoControl
        {
            get
            {
                if (this._demoUIBase == null)
                    this._demoUIBase = new CameraDemoView(this);
                return this._demoUIBase;
            }
        }

        public override event Action<object, MImage> ImageCallBackEvent;


        public override System.Drawing.Bitmap Icon =>null;

        public override bool CameraOpen()
        {
            bool rtn = false;
            if (deviceInfoList.Count == 0)
                hikCameraError.ErrCheck(MethodBase.GetCurrentMethod().Name,
                    DeviceEnumerator.EnumDevices(enumTLayerType, out deviceInfoList), out string errstr);

            var deviceInfo = deviceInfoList.FirstOrDefault(d => d.SerialNumber == cameraParam.SerialNumber.Trim());
            if (deviceInfo != null)

            {
                // ch:打开设备 | en:Open device
                if (device == null) 
                    device = DeviceFactory.CreateDevice(deviceInfo);

                if (device != null)
                {
                    int result = hikCameraError.ErrCheck("device.Open",
                    device.Open(), out string errstr1);
                    rtn = result == MvError.MV_OK;
                }
            }

            return rtn;
        }

        public override bool CameraClose()
        {
            bool rtn = false;
            int result = 0;
            if (device != null)
            {
                //result = hikCameraError.ErrCheck("device.VideoRecorder.StopRecord()",
                //    device.VideoRecorder.StopRecord(), out string errstr);
                result = hikCameraError.ErrCheck("device.Close()",
                    device.Close(), out string errstr2);
                //device.Dispose();
                //SDKSystem.Finalize();
            }

            rtn = result == MvError.MV_OK;
            return rtn;
        }



        public override bool CameraParaRead(ECameraParaType paraType, out float para)
        {
            int result = -1;
            para = 0;

            switch (paraType)
            {
                case ECameraParaType.ExposureTime:
                    result = hikCameraError.ErrCheck("GetFloatValue:ExposureTime",
                        device.Parameters.GetFloatValue("ExposureTime", out IFloatValue floatValue), out string errstr);
                    para = floatValue.CurValue;
                    break;
                case ECameraParaType.Gain:
                    result = hikCameraError.ErrCheck("GetFloatValue:Gain",
                        device.Parameters.GetFloatValue("Gain", out floatValue), out errstr);
                    para = floatValue.CurValue;
                    break;
                case ECameraParaType.FrameRate:
                    result = hikCameraError.ErrCheck("GetFloatValue:ResultingFrameRate",
                        device.Parameters.GetFloatValue("ResultingFrameRate", out floatValue), out errstr);
                    para = floatValue.CurValue;
                    break;
                case ECameraParaType.Gamma:
                    //result = hikCameraError.ErrCheck("GetFloatValue:ExposureTime",
                    //    device.Parameters.GetFloatValue("ExposureTime", out IFloatValue floatValue), out string errstr);
                    //para = floatValue.CurValue;
                    break;
                default:
                    para = 0;
                    break;

            }

            return result == MvError.MV_OK;

        }

        public override bool CameraParaSet(ECameraParaType paraType, float para)
        {
            int result = -1;

            switch (paraType)
            {
                case ECameraParaType.ExposureTime:
                    para = ValidateExposureTime(para);
                    result = hikCameraError.ErrCheck("SetFloatValue:ExposureTime",
                        device.Parameters.SetFloatValue("ExposureTime", para), out string errstr);
                    break;
                case ECameraParaType.Gain:
                    result = hikCameraError.ErrCheck("SetFloatValue:Gain",
                        device.Parameters.SetFloatValue("Gain", para), out errstr);
                    break;
                case ECameraParaType.FrameRate:
                    result = hikCameraError.ErrCheck("SetFloatValue:ResultingFrameRate",
                        device.Parameters.SetFloatValue("ResultingFrameRate", para), out errstr);
                    break;
                case ECameraParaType.Gamma:
                //result = hikCameraError.ErrCheck("SetFloatValue:ResultingFrameRate",
                //   device.Parameters.SetFloatValue("ResultingFrameRate", para), out errstr);
                //break;
                default:
                    para = 0;
                    break;

            }

            return result == MvError.MV_OK;
        }

        private float ValidateExposureTime(float para)
        {
            this.GetExposureTimeMode(out ECameraExposureTimeMode eExposureTimeMode);
            if (eExposureTimeMode == ECameraExposureTimeMode.UltraShort)
            {
                if (para > 14)
                {
                    para = 14;
                    throw new Exception("超短曝光模式下，曝光时间不能大于14us");
                }
            }

            if (eExposureTimeMode == ECameraExposureTimeMode.Standard)
            {
                if (para < 15)
                {
                    para = 15;
                    throw new Exception("标准曝光模式下，曝光时间不能小于 15us");
                }
            }

            return para;
        }

        public override bool CameraStartGrab(bool isRegisterEvent = true)
        {
            int result = 0;
            if (isRegisterEvent)
            {
                device.StreamGrabber.FrameGrabedEvent -= StreamGrabber_FrameGrabedEvent;
                device.StreamGrabber.FrameGrabedEvent += StreamGrabber_FrameGrabedEvent;
            }

            result = hikCameraError.ErrCheck("StartGrabbing",
                 device.StreamGrabber.StartGrabbing(), out string errstr);

            return result == MvError.MV_OK;
        }

        public override bool CameraStopGrab()
        {
            int result = 0;
            if (device == null) return false;
      
            device.StreamGrabber.FrameGrabedEvent -= StreamGrabber_FrameGrabedEvent;
            result = hikCameraError.ErrCheck("device.StreamGrabber.StopGrabbing()",
                     device.StreamGrabber.StopGrabbing(), out string errstr1);
            
            return result == MvError.MV_OK;
        }

        public override bool ExTriggerSoftware()
        {

            int result = 0;

            result = hikCameraError.ErrCheck("SetCommandValue:TriggerSoftware()",
                      device.Parameters.SetCommandValue("TriggerSoftware"), out string errstr1);

            return result == MvError.MV_OK;
        }

        public override bool SetTrigerSoure(ECameraTriggerSource triggerSource)
        {
            int result = 0;
            switch (triggerSource)
            {
                case ECameraTriggerSource.Software:
                    result = hikCameraError.ErrCheck("SetEnumValueByString:TriggerSource:Software",
                       device.Parameters.SetEnumValueByString("TriggerSource", "Software"), out string errstr);
                    break;
                case ECameraTriggerSource.Line0:
                    result = hikCameraError.ErrCheck("SetEnumValueByString:TriggerSource:Line0",
                        device.Parameters.SetEnumValueByString("TriggerSource", "Line0"), out errstr);
                    break;
                //case ECameraTriggerSource.Line1:
                //    result = hikCameraError.ErrCheck("SetEnumValueByString:TriggerSource:Line1",
                //        device.Parameters.SetEnumValueByString("TriggerSource", "Line1"), out errstr);
                //    break;
                case ECameraTriggerSource.Line2:
                    result = hikCameraError.ErrCheck("SetEnumValueByString:TriggerSource:Line2",
                        device.Parameters.SetEnumValueByString("TriggerSource", "Line2"), out errstr);
                    break;
            }

            return result == MvError.MV_OK;
        }

        public override bool SetSnapType(ECameraSnapType snapType)
        {
            int result = 0;

            switch (snapType)
            {
                case ECameraSnapType.Single:
                    //hrj 0625
                    break;
                case ECameraSnapType.Continuous:

                    result = hikCameraError.ErrCheck("SetEnumValueByString:AcquisitionMode:Continuous",
                       device.Parameters.SetEnumValueByString("AcquisitionMode", "Continuous"), out string errstr1);
                    break;
            }

            return result == MvError.MV_OK;
        }

        public override bool SetTriggerMode(bool isOn)
        {
            int result = 0;

            if (isOn)
            {
                result = hikCameraError.ErrCheck("SetEnumValueByString:TriggerMode:On",
                       device.Parameters.SetEnumValueByString("TriggerMode", "On"), out string errstr1);
                
            }
            else
                result = hikCameraError.ErrCheck("SetEnumValueByString:TriggerMode:Off",
                     device.Parameters.SetEnumValueByString("TriggerMode", "Off"), out string errstr1);

            return result == MvError.MV_OK;
        }

        public override bool SetExposureTimeMode(ECameraExposureTimeMode eExposureTimeMode)
        {
            int result = 0;
            if (!this.cameraParam.IsSupportUltraShortExposure) return true;
            result = hikCameraError.ErrCheck($"SetEnumValueByString(\"ExposureTimeMode\", {eExposureTimeMode.ToString()})",
                     device.Parameters.SetEnumValueByString("ExposureTimeMode", eExposureTimeMode.ToString()), out string errstr1);
            return result == MvError.MV_OK;
        }

        public override bool GetExposureTimeMode(out ECameraExposureTimeMode eExposureTimeMode)
        {
            int result = 0;
            if (!this.cameraParam.IsSupportUltraShortExposure)
            {
                eExposureTimeMode = ECameraExposureTimeMode.Standard;
                return true;
            }

            result = hikCameraError.ErrCheck($"GetEnumValue(\"ExposureTimeMode\")",
                     device.Parameters.GetEnumValue("ExposureTimeMode", out IEnumValue mode), out string errstr1);
            eExposureTimeMode = (ECameraExposureTimeMode)mode.CurEnumEntry.Value;
            return result == MvError.MV_OK;
        }

        public override bool Snapshot(out MImage image)
        {
            int result = 0;

            IFrameOut frameOut;
            image = null;

            result = hikCameraError.ErrCheck("GetImageBuffer",
                           device.StreamGrabber.GetImageBuffer(timeOut, out frameOut), out string errstr1);
            if (frameOut != null)
            {
                image = MImageConvert.ConvertToMImage(frameOut.Image,this.MyCameraParam.ImgRotationAngle);

            }
            else
            {
                Debug.WriteLine("未取到图片");
            }

            //记住要释放指针
            device.StreamGrabber.FreeImageBuffer(frameOut);


            return result == MvError.MV_OK && image != null;
        }

        public override bool SetDefultParam(IDeviceParam defultParm)
        {
            throw new NotImplementedException();
        }

        public override bool SetParam(IDeviceParam parm)
        {
            throw new NotImplementedException();
        }

        public override bool SetParam(string parm)
        {
            throw new NotImplementedException();
        }

        public override int CameraCommandValSet(string strKey)
        {
            throw new NotImplementedException();
        }

        public override int CameraEnumParaSet(string strKey, uint nValue)
        {
            throw new NotImplementedException();
        }

        public override bool CameraDispose()
        {
            try
            {
                this.device?.Dispose();
                SDKSystem.Finalize();
                deviceInfoList.Clear();
                this.device = null;
                return true;
            }
            catch (Exception)
            {
                // ignored 离线SDKSystem.Finalize();会报错
            }
            return true;
        }
    }
}
