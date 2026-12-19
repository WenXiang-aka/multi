using Mars.SP.Common;
using Mars.SP.HardwareView;
using Mars.SP.Vision.Core;
using SR7Link;
using SRAPI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Mars.SP.HardWare.LineMeasureLaser
{
    public class SRCLineMeasureLaser : LineMeasureLaserBase
    {
        #region Callback instance
        //public SRCSharpTools srcsharpTools;
        public SR7ApiBase iSR7APi;
        #endregion

        #region Callback
        private ErrConnectCallBack ErrConnectDelegate;
        private SR7IFGetDataCallBack GetDataDelegate;

        // 定义一个 AutoResetEvent 用于等待回调信号 
        //Define an AutoResetEvent to wait for the callback signal
        private AutoResetEvent callbackEvent = new AutoResetEvent(false);
        private CancellationTokenSource cancellationTokenSource; // 用于取消任务 / Used to cancel tasks
        #endregion

        #region flag
        private bool isScanning = false;  // 标记是否正在扫描 / Mark whether scanning is in progress
        private bool clickStop = true;
        #endregion

        bool isIOTrigger = true;
        private ConfigUIBase _configUI = null;
        public override ConfigUIBase ParmConfigControl
        {
            get
            {
                if (this._configUI == null)
                    this._configUI = new HardwareCommonConfigView(this);
                return this._configUI;
            }
        }

        private DemoUIBase _demoUIBase;
        public override DemoUIBase DemoControl
        {
            get
            {
                if (this._demoUIBase == null)
                    this._demoUIBase = new LineMeasureLaserDemoView(this);
                return this._demoUIBase;
            }
        }
        public override System.Drawing.Bitmap Icon => null;

        public override event Action<object, float[], PointCloudHead> LineLaserDataCallBackEvent;

        private ELineLaserCallBackType _laserCallBackType => this.LaserParam.CallBackType;
        private float _zRadio = 100000.0f;
        public SRCLineMeasureLaser()
        {
            this.Name = "SRCLineMeasureLaser";
            this.DisplayName = "深视3D线激光";
            DeviceParam = new LineMeasureLaserParam(this);
            //this.ParmConfigControl = new PointMeasureLaserConfigView(this);
            //this.DemoControl = new PointMeasureLaserDemoView(this);
        }
        public SRCLineMeasureLaser(DevicesManager motionCardManager) : this()
        {
            //this._configUI = new CameraConfigView(this);
            //this._demoUIBase = new CameraDemoView(this);
        }

        public override bool Initialize()
        {
            bool rtn = false;
            try
            {
                this.InitAPIIns(_laserCallBackType);
                int nOpenRet = iSR7APi.Open(0, this.LaserParam.Ip, 2000, ErrConnectDelegate);

                int nSetParamRet = -1;
                //设置相机参数，否则无法取图 / Set the camera parameters, otherwise you will not be able to take pictures
                //一次回调和无限回调可以设置批处理测量On，批处理数据接收无和循环 / One-time callback and infinite callback can set batch measurement On, batch data receiving None and loop
                //异步回调必须在Ed软件中设置 / Asynchronous callbacks must be set in the EdgeImaging software
                int nReadBastchValue = -1;
                int getParamRet = iSR7APi.GetParams(0, -1, SR7IF_SETTING_ITEM.BATCH_ON_OFF, out nReadBastchValue);
                if (nReadBastchValue != 1)
                {
                    nSetParamRet = iSR7APi.SetParams(0, (int)SAVEPOWEROFF.ESAPO_SAVE, -1, SR7IF_SETTING_ITEM.BATCH_ON_OFF, 1);
                    this.AddInfo($"Set Batch On Off: {nSetParamRet}");
                }
                if (_laserCallBackType == ELineLaserCallBackType.OneTime)
                {
                    nSetParamRet = iSR7APi.SetParams(0, (int)SAVEPOWEROFF.ESAPO_SAVE, -1, SR7IF_SETTING_ITEM.CYCLICAL_PATTERN, 0);
                    int nSetParamRet1 = iSR7APi.SetParams(0, (int)SAVEPOWEROFF.ESAPO_SAVE, -1, SR7IF_SETTING_ITEM.SEGMENT_BUFER, 0);

                    this.AddInfo($"Set Batch Data Receive: {nSetParamRet1}{nSetParamRet1}");
                    nSetParamRet += nSetParamRet1;
                }
                else if (_laserCallBackType == ELineLaserCallBackType.Sync)
                {
                    nSetParamRet = iSR7APi.SetParams(0, (int)SAVEPOWEROFF.ESAPO_SAVE, -1, SR7IF_SETTING_ITEM.SEGMENT_BUFER, 1);
                    this.AddInfo($"Set Batch Data Receive: {nSetParamRet}");
                }
                else if (_laserCallBackType == ELineLaserCallBackType.InfiniteLoop)
                {
                    nSetParamRet = iSR7APi.SetParams(0, (int)SAVEPOWEROFF.ESAPO_SAVE, -1, SR7IF_SETTING_ITEM.CYCLICAL_PATTERN, 1);
                }

                rtn = nSetParamRet == 0;
                if (rtn) this.DeviceState = EDeviceState.Initialized;
                return rtn;
              
            }
            catch (Exception)
            {

                throw;
            }

            return rtn;
          
        }

        void InitAPIIns(ELineLaserCallBackType nMode)
        {
            switch (nMode)
            {
                case ELineLaserCallBackType.OneTime:
                    iSR7APi = new SR7ApiOneTimeCallbackImpl(); break;
                case ELineLaserCallBackType.Sync:
                    iSR7APi = new SR7ApiSyncCallbackImpl(); break;
                case ELineLaserCallBackType.InfiniteLoop:
                    iSR7APi = new SR7ApiInfiniteLoopCallbackImpl(); break;
                default:
                    throw new ArgumentException("Invalid mode", nameof(nMode));
            }


        }


        public void ErrConnectFunc(int dwDeviceId, int nErrCode)
        {
            iSR7APi.CameraAOnline = false;
            iSR7APi.CameraBOnline = false;

            //:1:Data overflow，3:Disconnect， 4:Wrong version
            //Non-asynchronous mode: -1 represents a general error, such as link failure, setup failure, data acquisition failure, etc., -1000;
            switch (nErrCode)
            {
                case 1:
                    this.AddError($"Into ConnectExceptionCallback  Error Code: {nErrCode}:Data overflow");
                    break;
                case 3:
                    this.AddError($"Into ConnectExceptionCallback  Error Code: {nErrCode}:Disconnect");
                    break;
                case 4:
                    this.AddError($"Into ConnectExceptionCallback  Error Code: {nErrCode}:Wrong versio");
                    break;
                case -1:
                    this.AddError($"Into ConnectExceptionCallback  Error Code: {nErrCode}");
                    break;
                default:
                    break;
            }
        }


        public override bool ClearData(int chanel)
        {
            throw new NotImplementedException();
        }

        public override bool GetMultiData(int scanNum, List<double[]> values)
        {
            
            return true;
        }

        private int scanNum = 100; //默认扫描行数 / Default number of scan lines
        bool _isRegisted = false;
        public override bool StartMeasure()
        {
            int height = this.LaserParam.ScanNum;
            int ntProfileDataWidth = iSR7APi.GetProfileDataWidth();
            if (iSR7APi.CameraBOnline)
            {
                ntProfileDataWidth /= 2;
                this.LaserParam.ProfileDataWidth = ntProfileDataWidth;
            }
              
            //set api members
            iSR7APi.BatchPoints = height;

            //无限循环回调不用设置扫描行数/Infinite loop callback does not need to set the number of scan lines
            if (_laserCallBackType != ELineLaserCallBackType.InfiniteLoop)
            {
                //一次回调 异步回调 只需要注册一次
                //无限循环停止后，需要再次注册回调
                //One callback Asynchronous callback Only needs to be registered once
                //After the infinite loop stops, the callback needs to be registered again
                //callbackNum = height;
                int setParamRet = iSR7APi.SetParams(0, 1, -1, SR7IF_SETTING_ITEM.BATCH_POINT, height);
                this.AddInfo($"set batch point param {setParamRet}");
                if (setParamRet != 0)
                {
                    return true;
                }
            }

            //start scan
            InitImageBufferMem(iSR7APi.CameraBOnline, ntProfileDataWidth, height);
            int nInitRet = -1;
            if (!this._isRegisted || this._laserCallBackType == ELineLaserCallBackType.InfiniteLoop)
            {
                GetDataDelegate = new SR7IFGetDataCallBack(GetDataCallBack);
                nInitRet = iSR7APi.Init(this.LaserParam.CalBackNum, profile16Bits, -1, GetDataDelegate);
                if (nInitRet == 0) this._isRegisted = true;
                this.AddInfo($"Init Camera {nInitRet} ");
            }

            int startRet = iSR7APi.Start(isIOTrigger, -1);

            return startRet == 0;

        }

        public void GetDataCallBack(int nProfileWidth, int nHighlen, int nFlag, int nStatusCode, int ProfileBits)
        {
            profile16Bits = (uint)ProfileBits;
            if (nStatusCode == 0)
            {
                this.AddInfo($"Into GetDataFunc W:{nProfileWidth},H:{nHighlen},ErrCode:{nStatusCode}");
                //这里拿到相机数据做显示，可以根据其他具体业务实现自己的逻辑
                //The camera data is obtained here for display, and you can implement your own logic according to other specific businesses
                int nTempWidth = nProfileWidth;// iSR7APi.GetProfileDataWidth();
                //双相机时，一次回调和异步回调nProfileWidth=3200，无限循环回调nProfileWidth=6400
                //For dual cameras, nProfileWidth=3200 for one-time callback and asynchronous callback, and nProfileWidth=6400 for infinite loop callback
                if (iSR7APi.CameraBOnline && _laserCallBackType ==  ELineLaserCallBackType.InfiniteLoop)//双相机 / dual camera
                    nTempWidth /= 2;

                int offset = coutCallbackPoints * nTempWidth;
                //iSR7APi.BatchPoints = nHighlen;
                //SImagePro.SPointCloudHead pcHead = new SImagePro.SPointCloudHead(0, 0, 0, 0, 0);
                //pcHead.width = (uint)nTempWidth;
                //pcHead.height = (uint)iSR7APi.BatchPoints;
                //pcHead.xInterval = iSR7APi.GetProfileData_XPitch();
                //pcHead.yInterval = iSR7APi.GetProfileData_XPitch();

                uint width = (uint)nTempWidth;
                uint height = (uint)iSR7APi.BatchPoints;
                double xInterval = iSR7APi.GetProfileData_XPitch();
                double yInterval = iSR7APi.GetProfileData_XPitch();
                this.LaserParam.ProfileData_XPitch = xInterval;
                //this.LaserParam.ProfileData_YPitch = yInterval;

                if (coutCallbackPoints == 0)
                {
                    InitImageBufferMem(iSR7APi.CameraBOnline, nProfileWidth, iSR7APi.BatchPoints);
                   // ShowRGBImage(ImgBuff32[0], pcHead, pictureBoxA);
                }
                if (ProfileBits == 0)
                {
                    int[] tempHeightDataA = new int[nTempWidth * nHighlen];
                    byte[] tempGrayDataA = new byte[nTempWidth * nHighlen];
                    iSR7APi.GetData(tempHeightDataA, tempGrayDataA, Encoder[0], (int)width, (int)nHighlen, 0);
                    //Array.Copy(tempHeightDataA, 0, ImgBuff32[0], offset, nTempWidth * nHighlen);
                    //Array.Copy(tempGrayDataA, 0, GrayBuff[0], offset, nTempWidth * nHighlen);

                    var ImgRealData = DataProccessHelper.DivideArrayFast(tempHeightDataA, this._zRadio);


                    if (ImgBuff32 != null && ImgBuff32.Length != 0 && ImgBuff32[0] != null)
                    {
                        //ImgBuff32

                       PointCloudHead pointCloudHead = new PointCloudHead
                        {
                            _width = (int)width,
                            _height = (int)height,
                            _resolutionX = xInterval,
                            _resolutionY = yInterval
                        };
                        this.LineLaserDataCallBackEvent?.Invoke(this, ImgRealData, pointCloudHead);
                        //ShowRGBImage(ImgBuff32[0], pcHead, pictureBoxA);
                    }
                }
                else
                {
                    short[] temp16bitDataA = new short[nTempWidth * nHighlen];
                    byte[] tempGrayDataA = new byte[nTempWidth * nHighlen];
                    iSR7APi.GetData(temp16bitDataA, tempGrayDataA, Encoder[0], (int)width, (int)nHighlen, 0);
                    Array.Copy(temp16bitDataA, 0, ImgBuff16[0], offset, nTempWidth * nHighlen);
                    Array.Copy(tempGrayDataA, 0, GrayBuff[0], offset, nTempWidth * nHighlen);

                    int[] showtemp16bitDataA = new int[width * height];
                    //ShowTiff16Data(ImgBuff16[0], showtemp16bitDataA);

                    var ImgRealData = DataProccessHelper.DivideArrayFast(temp16bitDataA, this._zRadio);


                    if (ImgBuff32 != null && ImgBuff32.Length != 0 && ImgBuff32[0] != null)
                    {
                        PointCloudHead pointCloudHead = new PointCloudHead
                        {
                            _width = (int)width,
                            _height = (int)height,
                            _resolutionX = xInterval,
                            _resolutionY = yInterval
                        };
                        //ImgBuff32
                        this.LineLaserDataCallBackEvent?.Invoke(this, ImgRealData, pointCloudHead);
                        //ShowRGBImage(ImgBuff32[0], pcHead, pictureBoxA);
                    }
                }

                if (iSR7APi.CameraBOnline && ImgBuff32[1] != null)
                {
                    if (ProfileBits == 0)
                    {
                        int[] tempHeightDataB = new int[nTempWidth * nHighlen];
                        byte[] tempGrayDataB = new byte[nTempWidth * nHighlen];
                        iSR7APi.GetData(tempHeightDataB, tempGrayDataB, Encoder[1], (int)width, (int)nHighlen, 1);
                        Array.Copy(tempHeightDataB, 0, ImgBuff32[1], offset, nTempWidth * nHighlen);
                        Array.Copy(tempGrayDataB, 0, GrayBuff[1], offset, nTempWidth * nHighlen);
                        //ShowRGBImage(ImgBuff32[1], pcHead, pictureBoxB);
                    }
                    else
                    {
                        short[] tempHeightDataB = new short[nTempWidth * nHighlen];
                        byte[] tempGrayDataB = new byte[nTempWidth * nHighlen];
                        iSR7APi.GetData(tempHeightDataB, tempGrayDataB, Encoder[1], (int)width, (int)nHighlen, 1);
                        Array.Copy(tempHeightDataB, 0, ImgBuff16[1], offset, nTempWidth * nHighlen);
                        Array.Copy(tempGrayDataB, 0, GrayBuff[1], offset, nTempWidth * nHighlen);

                        int[] showtemp16bitDataB = new int[width * height];

                        //ShowTiff16Data(ImgBuff16[1], showtemp16bitDataB);

                        //ShowRGBImage(showtemp16bitDataB, pcHead, pictureBoxB);
                    }

                }
                coutCallbackPoints += nHighlen;
                if (this._laserCallBackType != ELineLaserCallBackType.InfiniteLoop)
                {
                    if (this._laserCallBackType == ELineLaserCallBackType.OneTime)
                    {
                        coutCallbackPoints = 0;
                        // callbackEvent.Set();
                    }
                    else if (this._laserCallBackType == ELineLaserCallBackType.Sync && coutCallbackPoints >= iSR7APi.BatchPoints)
                    {
                        coutCallbackPoints = 0;
                        // callbackEvent.Set();
                    }
                }
            }
            else
            {
                this.AddInfo($"Data CallBack Exception:{nStatusCode}");
               // callbackEvent.Set();
            }
        }

        public override bool StopMeasure()
        {
            int rtn = -1;
            rtn = iSR7APi.Stop();
            return rtn == 0;
        }


        public override bool GetSingleData(out double[] value)
        {
            throw new NotImplementedException();
        }

        
        public override bool SetMeasureMode(ELineLaserSnapType snapType)
        {
            throw new NotImplementedException();
        }


        public override bool SetTrggerSource(ELineLaserTriggerSource triggerSource)
        {
            this.isIOTrigger = triggerSource == ELineLaserTriggerSource.Hardware;
            return true;
        }



        public override bool Stop()
        {
            return base.Stop() && this.StopMeasure();
        }

        public override bool Close()
        {
            int nRet = -1;
            if (iSR7APi == null) return false;
            nRet = iSR7APi.Stop();
            nRet += iSR7APi.Close();
            return base.Close() && (nRet == 0);
        }

        public override bool SetParam(IDeviceParam parm)
        {
            throw new NotImplementedException();
        }

        public override bool SetParam(string parm)
        {
            throw new NotImplementedException();
        }

        public override bool SetProgramNo(int programNo)
        {
            throw new NotImplementedException();
        }

        public override bool GetProgramNo(ref int programNo)
        {
            throw new NotImplementedException();
        }



        public override bool SetDefultParam(IDeviceParam defultParm)
        {
            throw new NotImplementedException();
        }

        #region Image cache variable
        //image cache
        public int[][] ImgBuff32;   // 32-bit height data
        public short[][] ImgBuff16; // 16-bit height data
        public byte[][] GrayBuff;    // Grayscale data
        public int[][] Encoder;    // Encoder data
        #endregion

        private int lastTotalPoints = 0; // 记录上次的总点数 / Record the last total points
        public int coutCallbackPoints;//统计总回调行数 / Count the total number of callback rows
        public uint profile16Bits = 0;//0:32bit 1:16bit

        #region Init Memory

        public void InitImageBufferMem(bool isExistCameraB, int nWidth, int nHeight)
        {
            int nTotalPoints = nWidth * nHeight;
            if (nTotalPoints <= 0 || nTotalPoints <= lastTotalPoints)
            {
                for (int i = 0; i < 2; i++)
                {

                    for (int j = 0; j < nTotalPoints; j++)
                    {
                        ImgBuff32[i][j] = -1000000000;  // 初始化为 -1000000000
                    }
                    for (int j = 0; j < nTotalPoints; j++)
                    {
                        ImgBuff16[i][j] = 0;
                        GrayBuff[i][j] = 0;
                    }
                    for (int j = 0; j < nHeight; j++)
                    {
                        Encoder[i][j] = 0;
                    }

                }
                return; // 避免重复初始化 / Avoid repeated initialization
            }

            // 如果 nTotalPoints 发生变化，才重新分配内存
            // If nTotalPoints changes, reallocate memory
            FreeMemory();

            ImgBuff32 = new int[2][];
            ImgBuff16 = new short[2][];
            GrayBuff = new byte[2][];
            Encoder = new int[2][];

            for (int i = 0; i < 2; i++)
            {
                ImgBuff32[i] = new int[nTotalPoints];    // 32-bit 高度数据 / height data
                for (int j = 0; j < nTotalPoints; j++)
                {
                    ImgBuff32[i][j] = -1000000000;  // 初始化为 -1000000000
                }
                ImgBuff16[i] = new short[nTotalPoints];  // 16-bit 高度数据 / height data
                GrayBuff[i] = new byte[nTotalPoints];     // 灰度数据 / grayscale data
                Encoder[i] = new int[nHeight];       // 编码器数据 / Encoder data

            }

            lastTotalPoints = nTotalPoints;
        }

        public void FreeMemory()
        {
            if (ImgBuff32 != null)
            {
                ImgBuff32 = null;
                ImgBuff16 = null;
                GrayBuff = null;
                Encoder = null;
                lastTotalPoints = 0;
                GC.Collect();
            }
        }

        #endregion

    }

    public class DataProccessHelper
    {
        // 将int[][]转换为float[][]并除以一个double除数
        public static unsafe float[][] DivideJaggedArrayFast(int[][] array, double divisor)
        {
            if (divisor == 0)
                throw new DivideByZeroException("除数不能为0");

            int rows = array.Length;
            float[][] result = new float[rows][];

            for (int i = 0; i < rows; i++)
            {
                int cols = array[i].Length;
                result[i] = new float[cols];

                // 固定int[]和float[]的内存块
                fixed (int* srcPtr = array[i])
                fixed (float* dstPtr = result[i])
                {
                    int* src = srcPtr;
                    float* dst = dstPtr;

                    for (int j = 0; j < cols; j++)
                    {
                        // 将int转换为float，然后除以double除数
                        *dst = (float)(*src / divisor);
                        src++;
                        dst++;
                    }
                }
            }

            return result;
        }

        // 将int[][]转换为float[][]并除以一个double除数
        public static unsafe float[][] DivideJaggedArrayFast(short[][] array, double divisor)
        {
            if (divisor == 0)
                throw new DivideByZeroException("除数不能为0");

            int rows = array.Length;
            float[][] result = new float[rows][];

            for (int i = 0; i < rows; i++)
            {
                int cols = array[i].Length;
                result[i] = new float[cols];

                // 固定int[]和float[]的内存块
                fixed (short* srcPtr = array[i])
                fixed (float* dstPtr = result[i])
                {
                    short* src = srcPtr;
                    float* dst = dstPtr;

                    for (int j = 0; j < cols; j++)
                    {
                        // 将int转换为float，然后除以double除数
                        *dst = (float)(*src / divisor);
                        src++;
                        dst++;
                    }
                }
            }

            return result;
        }

        // 基础指针版本：int[] 转换为 float[] 并除以 double
        public static unsafe float[] DivideArrayFast(int[] array, double divisor)
        {
            if (divisor == 0)
                throw new DivideByZeroException("除数不能为0");

            int length = array.Length;
            float[] result = new float[length];

            // 固定内存块
            fixed (int* srcPtr = array)
            fixed (float* dstPtr = result)
            {
                int* src = srcPtr;
                float* dst = dstPtr;

                for (int i = 0; i < length; i++)
                {
                    *dst = (float)(*src / divisor);
                    src++;
                    dst++;
                }
            }

            return result;
        }

        public static unsafe float[] DivideArrayFast(short[] array, double divisor)
        {
            if (divisor == 0)
                throw new DivideByZeroException("除数不能为0");

            int length = array.Length;
            float[] result = new float[length];

            // 固定内存块
            fixed (short* srcPtr = array)
            fixed (float* dstPtr = result)
            {
                short* src = srcPtr;
                float* dst = dstPtr;

                for (int i = 0; i < length; i++)
                {
                    *dst = (float)(*src / divisor);
                    src++;
                    dst++;
                }
            }

            return result;
        }
    }
}
