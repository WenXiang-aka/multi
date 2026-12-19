/************************************************************************
 * 项目名称 :  Mars.SP.HardWare.MotionCard.InovanceCard
 * 项目描述 :     
 * 类 名 称 :  InovanceCard
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/6/17 13:50:26
 * 更新时间 :  2025/6/17 13:50:26
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using Mars.SP.Common;
using Mars.SP.HardwareView.MotionCard;

namespace Mars.SP.HardWare.MotionCard.InovanceCard
{
    public class InovanceCard : MotionCardBase
    {
        private short _ioGrpLength = 8; 
        public InovanceCard() 
        {
            DeviceParam = new InovanceCardParam(this);
            this.Name = "InovanceCard";
            this.DisplayName = "汇川运动控制卡设备";
        }

        public InovanceCard(DevicesManager motionCardManager) : this()
        {
            this.cardParam = new InovanceCardParam(this);
            DeviceParam = this.cardParam;
            //this._configUI = new MotionCardConfigView(this);
            //this._demoUIBase = new MotionCardDemoView(this);
        }


        ulong cardHandle = 0;

        private InovanceCardParam cardParam 
        {
            get
            {
                return (InovanceCardParam)DeviceParam;
            }
            set 
            {
                DeviceParam = value;
            }
        }

        private ConfigUIBase _configUI = null;
        public override ConfigUIBase ParmConfigControl
        {
            get
            {
                if (this._configUI == null)
                    this._configUI = new MotionCardConfigView(this);
                return this._configUI;
            }
        }

        private DemoUIBase _demoUIBase;
        public override DemoUIBase DemoControl
        {
            get
            {
                if (this._demoUIBase == null)
                    this._demoUIBase = new MotionCardDemoView(this);
                return this._demoUIBase;
            }
        }
        public override Bitmap Icon { get; }
        public override bool Initialize()
        {
            bool ret = false;
            try
            {
                //【1】获取卡
                Int32 nCardNo = 0;
                Int32 nCardNum = 0;
                uint rtn = InovanceIMC30GEError.ErrCheck(MethodBase.GetCurrentMethod().Name,
                   ImcApi.IMC_GetCardsNum(ref nCardNum), out string errMsg);
                if (rtn == 0 && nCardNum >= 0)
                {
                    //  Inovance.InoMotionCotrollerShop.InoServiceContract.EtherCATConfigApi.ImcApi.IMC_CloseCard();
                    //【2】打开卡句柄
                    rtn = InovanceIMC30GEError.ErrCheck(MethodBase.GetCurrentMethod().Name,
                           ImcApi.IMC_OpenCardHandle(nCardNo, ref cardHandle), out errMsg);
                    cardParam.CardHandle = cardHandle;//同步板卡参数

                    //【3】下载设备参数
                    //【3】下载设备参数
                    string deviceConfigPath = $"{MotionCardParam.ParamPath}\\Inovance\\DeviceParameter.xml";
                    string systemConfigPath = $"{MotionCardParam.ParamPath}\\Inovance\\SystemParameter.xml";
                    rtn = ImcApi.IMC_DownLoadDeviceConfig(cardHandle, deviceConfigPath);

                    //【4】启动主站
                    uint masterStatus = 0;
                    rtn = ImcApi.IMC_GetECATMasterSts(cardHandle, ref masterStatus);
                    if (rtn == 0 && masterStatus != ImcApi.EC_MASTER_OP)
                    {
                        rtn = ImcApi.IMC_ScanCardECAT(cardHandle, 1); //默认阻塞式启动EtherCAT

                        //【5】下载系统参数
                        rtn = ImcApi.IMC_DownLoadSystemConfig(cardHandle, systemConfigPath);


                        //【6】扫描卡内资源  hrj??
                        ImcApi.TRsouresNum tResource = new ImcApi.TRsouresNum();//实例化板卡外设硬件资源
                        rtn = ImcApi.IMC_GetCardResource(cardHandle, ref tResource);

                        //IO 和轴设置CardHandle
                        SetCardHandle();
                        ret = true;
                    }
                    else
                    {
                        ret = false;
                    }
                  
                }

                if (ret) this.DeviceState = EDeviceState.Initialized;
                return ret;
            }
            catch
            {
                return false;
            }
        }

        private void SetCardHandle()
        {
            try
            {
                cardParam.Axes.ForEach(a => {
                    InovanceAxisParam inovanceAxisParam = a.AxisParam as InovanceAxisParam;
                    if (inovanceAxisParam != null)
                        inovanceAxisParam.CardHandle = cardHandle;
                });
                cardParam.DigitInputs.ForEach(d =>
                {
                    InovanceDigitalInput inovanceDigitalInput = d as InovanceDigitalInput;
                    if (inovanceDigitalInput != null)
                    {
                        inovanceDigitalInput.cardHandle = cardHandle;
                    }
                });

                cardParam.DigitOutputs.ForEach(d =>
                {
                     InovanceDigitalOutput inovanceDigitalOutput = d as InovanceDigitalOutput;
                    if (inovanceDigitalOutput != null)
                    {
                        inovanceDigitalOutput.cardHandle = cardHandle;
                    }
                });

                cardParam.AnalogInputs.ForEach(a =>
                {
                    InovanceAnalogInput inovanceAnalogInput = a as InovanceAnalogInput;
                    if (inovanceAnalogInput != null)
                    {
                        inovanceAnalogInput.cardHandle = cardHandle;
                    }
                });

                cardParam.AnalogOutputs.ForEach(a =>
                {
                    InovanceAnalogOutput inovanceAnalogOutput = a as InovanceAnalogOutput;
                    if (inovanceAnalogOutput != null)
                    {
                        inovanceAnalogOutput.cardHandle = cardHandle;
                    }
                });

            }
            catch (Exception ex)
            {
                this.ErrInfo = ex.Message;

            }

        }
        public override bool Close()
        {
            uint ret = InovanceIMC30GEError.ErrCheck(MethodBase.GetCurrentMethod().Name,
                ImcApi.IMC_CloseCard(cardHandle), out string errMsg);
            return ret == 0;
        }

        public override bool IniCoord(short coordNo, short dimension, List<AxisBase> axes, double speed, double acc)
        {
            var axeslist = axes.Select(a => a.AxisParam.AxisCongigForUser.AxisNo);
            short[] pSyncMvMaskAxNo = new short[axes.Count];
            for (int i = 0; i < axes.Count; i++)
            {
                pSyncMvMaskAxNo[i] = (short)axes[i].AxisParam.AxisCongigForUser.AxisNo;
            }

            uint ret = ImcApi.IMC_SetupMutiSyncSys(this.cardHandle, coordNo, pSyncMvMaskAxNo, (short)axes.Count);
            ret += ImcApi.IMC_MutiSyncClrError(cardHandle, coordNo);
            ret += ImcApi.IMC_MutiSyncClrData(cardHandle, coordNo);
            double ratio = 1;// 倍率
            ret += ImcApi.IMC_MutiSyncSetRatio(cardHandle, coordNo, ratio);//设置多轴同步运动倍率

            // 设置编程模式为绝对位置编程 :0 绝对 1: 相对
            ret += ImcApi.IMC_MutiSyncSetType(cardHandle, coordNo, 0);//设置多轴同步运动位置模式
            return ret == 0;

        }


        public override bool StartCoord(short coordNo)
        {
            base.StartCoord(coordNo);
            uint ret = ImcApi.IMC_MutiSyncStart(this.cardHandle, coordNo);
            return ret == 0;
        }

        public override bool StopCoord(short coordNo, bool isClearCoord = true)
        {
            base.StopCoord(coordNo, isClearCoord);
            uint ret = ImcApi.IMC_MutiSyncStop(this.cardHandle, coordNo, 0);
            Thread.Sleep(100);
            if (isClearCoord) ret += ImcApi.IMC_DeleteMutiSyncSys(cardHandle, coordNo);
            return ret == 0;
        }


        public override bool Line(short coordNo, List<AxisBase> axes, List<double> points, double speed, double acc,double blendRatio)
        {
            bool rtn = true;
            var axeslist = axes.Select(a => a.AxisParam.AxisCongigForUser.AxisNo);
            double[] posList = new double[axes.Count];
            if (axes.Count > 0 && axes.Count == points.Count)
            {
                for (int i = 0; i < points.Count; i++)
                {
                    posList[i] = points[i] * axes[i].AxisParam.AxisCongigForUser.PerPulse;
                }

                speed = speed * axes[0].AxisParam.AxisCongigForUser.PerPulse;
                acc = acc * axes[0].AxisParam.AxisCongigForUser.PerPulse;

                //ImcApi.IMC_MutiSyncMotionInSynVelAcc(this.cardHandle, coordNo, posList, speed, acc, acc, blendRatio, 0);
                ImcApi.IMC_MutiSyncMotionLookaheadInSynVelAcc(this.cardHandle, coordNo, posList, speed, acc, acc, blendRatio, 0);
            }

            return rtn;
        }

        public override bool Circle(short coordNo, List<AxisBase> axes, List<List<double>> pointsList, List<double> speeds, List<double> accs, List<double> blendRatio)
        {
            throw new NotImplementedException();
        }


        public override bool CheckCoordMoveDone(short coordNo)
        {
            uint ret = 999;
            while (true)
            {
                if (this.DeviceState == EDeviceState.Stop) break;
                Thread.Sleep(5);
                short syncMvSts = 0;
                string str= string.Empty;
                ret = ImcApi.IMC_MutiSyncGetStatus(this.cardHandle, coordNo, ref  syncMvSts);
                if (ret == 0)
                {
                    if ((syncMvSts & 0xff) == 0)
                    {
                        str = "停止";
                        return false;
                    }

                    if (((syncMvSts & 0xff) == 1) && (((syncMvSts >> 8) & 0xff) == 0))
                    {
                        str = "启动";//syncMvSts & 0xff) == 1
                        short[] syncMvArrvialSts = new short[coordNo + 1];
                        ret = ImcApi.IMC_MutiSyncGetArrivalSts(this.cardHandle, coordNo, syncMvArrvialSts);

                        //if (((syncMvArrvialSts[coordNo] >> coordNo) & 0xff) == 1)
                        Debug.WriteLine($"检查到位结果{syncMvArrvialSts[0]}");
                        if (syncMvArrvialSts[0] == 1)
                        {
                            return true;
                        }
                    }

                    if (((syncMvSts >> 8) & 0xff) == 0)
                    {
                        str = "正常";
                    }

                    if (((syncMvSts >> 8) & 0xff) == 1)
                    {
                        str = "急停";
                        return false;
                    }
                }
                else
                {
                    return false;
                }
               
            }

            return false;
        }


    
        public override bool SetParam(string parm)
        {
            throw new NotImplementedException();
        }

        public override bool SetSingleAxisCompareData(short comPort, AxisBase axis, List<double> points, List<double> err)
        {
            int[] posList = new int[points.Count];
            for (int i = 0; i < points.Count; i++)
            {
                posList[i] = (int)(points[i] * axis.AxisParam.AxisCongigForUser.PerPulse);
            }

            return 0 == ImcApi.IMC_SetCompareData(this.cardHandle, comPort, (short)points.Count, posList);
        }

        public override bool SetPosCompareData(short comport, List<AxisBase> axes, List<List<double>> points, List<double> err)
        {
            uint ret = 1;
            //for (int i = 0; i < points.Count; i++)
            //{
            //    for (int j = 0; j < points[i].Count; j++)
            //    {
            //        points[i][j] = points[i][j] * axes[j].AxisParam.AxisCongigForUser.PerPulse;
            //    }
            //    ret = ImcApi.IMC_SetCompareData(this.cardHandle, comport, (short)axes.Count, (short)points.Count);
            //}
           
            return ret== 0;
        }

        public override bool SetPosCompareParam(PosCompareParam posCompareParam)
        {
            uint ret = ImcApi.IMC_CompareSrcConfig(this.cardHandle, posCompareParam.CompPortNo,
                posCompareParam.CompDimension, new short[] { posCompareParam.CompSrc }, new short[] { posCompareParam.CompType });
            ret += ImcApi.IMC_CompareOutputConfig(this.cardHandle, posCompareParam.CompPortNo,
                posCompareParam.CompCtrlMode, posCompareParam.CompStLevel, posCompareParam.CompOutputType, posCompareParam.CompPulseWidth);
            ret += ImcApi.IMC_SetComparePosType(this.cardHandle, posCompareParam.CompPortNo, posCompareParam.CompPosType);

            // 0:静态获取数据类型比较，
            // 1:动态获取数据类型比较; 即: 动态计算比较间距，然后更新比较输出缓冲区
            ret += ImcApi.IMC_SetCompareDataType(this.cardHandle, posCompareParam.CompPortNo, 1);
            return ret == 0;
        }



        public override bool PosCompareStart(short comPort)
        {
            return 0 == ImcApi.IMC_StartCompareOut(this.cardHandle, comPort);
        }

        public override bool PosCompareStop(short comPort)
        {
            return 0 == ImcApi.IMC_StopCompareOut(this.cardHandle, comPort);
        }


        public override bool CheckPosCompareDone(short comPort, int number)
        {
            Int16 compSts = 0;
            Int32 compTimesCompared = 0;
            while (true)
            {
                
                ImcApi.IMC_GetCompareStatus(this.cardHandle, comPort, ref compSts, ref compTimesCompared);

                //compSts各路比较的状态:
                //bit0:0比较完成1比较进行中
                //bit1:是否有错
                //bit2:动态设置的比较位已过，但无法进行比较
                //各路比较输出的次数

                
                bool isCompared = (compSts & 0x01) == 0x01;
                if (isCompared/* && compTimesCompared == number*/)
                {
                    return true;
                }

                bool isErr = (compSts & 0x02) == 0x02;
                bool isdynamicCompareErr = (compSts & 0x04) == 0x04;
                if (isErr || isdynamicCompareErr)
                {
                    return false;
                }

                if (this.DeviceState == EDeviceState.Stop) return false;
                Thread.Sleep(50);
            }
        }

        public override bool Pause()
        {
            return base.Pause();
        }


        public override bool Resume()
        {
            return base.Resume();
        }

        public override bool Circle(short coordNo, List<AxisBase> axes, List<double> points, double speed, double acc, double blendRatio)
        {
            throw new NotImplementedException();
        }
        public override bool GetRealTrigPos(List<AxisBase> axes, List<List<double>> points)
        {
            throw new NotImplementedException();
        }
        public override bool SetDefultParam(IDeviceParam defultParm)
        {
            throw new NotImplementedException();
        }

        public override bool SetParam(IDeviceParam parm)
        {
            throw new NotImplementedException();
        }

        public override bool VirtualInitialize(List<string> lAxis, List<string> lDI, List<string> lDO, List<string> lAI, List<string> lAO)
        {
            bool rtn = true;
            int _servoNum = lAxis.Count;
            int _diNum = lDI.Count;
            int _doNum = lDO.Count;
            int _aiNum = lAI.Count;
            int _aoNum = lAO.Count;
            try
            {
                MotionCardParam motionCardParam = this.DeviceParam as MotionCardParam;
                motionCardParam.ClearDeviceComponents();
                this.DeviceComponents.Clear();
                List<IDeviceComponent> deviceComponents = new List<IDeviceComponent>();

                for (int i = 0; i < _servoNum / 2; i++)
                {
                    if (string.IsNullOrEmpty(lAxis[2 * i])) { continue; }
                    IAxis axis = new InovanceAxis(this)
                    {

                        AxisParam = new AxisParam()
                        {
                            CardNo = ((MotionCardParam)this.DeviceParam).CardNo,
                            CardID = this.ID,

                            //默认值
                            AxisCongigForUser = new AxisConfigForUser()
                            {
                                AxisName = lAxis[2 * i],
                                AxisNo = (uint)i,
                                ModuleName = lAxis[2 * i + 1],
                                Acc = 5000,
                                Dec = 5000,
                                MaxSpeed = 500,
                                JogSpeed = 50,
                                SoftLimitML = -500,
                                SoftLimitPL = 500,
                                AxisBand = 5,
                                PerPulse = 1000,
                                SLinetime = 50,
                                StaTime = 20
                            },
                            AxisCongigForGoHome = new AxisCongigForGoHome
                            {
                                AxisName = lAxis[2 * i],
                                AxisNo = (uint)i,
                                ModuleName = lAxis[2 * i + 1],
                                HomeSpeed1 = 100,
                                HomeSpeed2 = 10,
                                HomeAcc = 1000,
                                HomeDec = 1000,
                                HomeDir = EHomeDir.Negative,
                                HomeMode = 8,
                                HomePos = 0,
                                HomePriority = 0,
                                HomeShift = 0,
                                IsHomeDone = false,
                            }
                        }
                    };
                    motionCardParam.Axes.Add(axis);
                    deviceComponents.Add(axis);
                }
                this.DeviceComponents.Add(deviceComponents);

                List<IDeviceComponent> InovanceDigitalInputs = new List<IDeviceComponent>();
                for (int i = 0; i < _diNum / 2; i++)
                {
                    if (string.IsNullOrEmpty(lDI[2 * i + 1])) continue;
                    InovanceDigitalInput digitInput = new InovanceDigitalInput(this)
                    {
                        CardNo = ((MotionCardParam)this.DeviceParam).CardNo,
                        Index = (uint)i,
                        ModuleName = lDI[2 * i + 1],
                        Name = lDI[2 * i]
                    };
                    motionCardParam.DigitInputs.Add(digitInput);
                    InovanceDigitalInputs.Add(digitInput);
                }
                this.DeviceComponents.Add(InovanceDigitalInputs);

                List<IDeviceComponent> InovanceDigitalOutputs = new List<IDeviceComponent>();
                for (int i = 0; i < _doNum / 2; i++)
                {
                    if (string.IsNullOrEmpty(lDO[2 * i + 1])) continue;
                    InovanceDigitalOutput digitOutput = new InovanceDigitalOutput(this)
                    {
                        CardNo = ((MotionCardParam)this.DeviceParam).CardNo,
                        Index = (uint)i,
                        ModuleName = lDO[2 * i + 1],
                        Name = lDO[2 * i],
                        DefultValue = false,
                    };
                    motionCardParam.DigitOutputs.Add(digitOutput);
                    InovanceDigitalOutputs.Add(digitOutput);
                }
                this.DeviceComponents.Add(InovanceDigitalOutputs);


                List<IDeviceComponent> InovanceAnalogInputs = new List<IDeviceComponent>();
                for (int i = 0; i < _aiNum / 2; i++)
                {
                    if (string.IsNullOrEmpty(lAI[2 * i + 1])) continue;
                    InovanceAnalogInput analogInput = new InovanceAnalogInput(this)
                    {
                        CardNo = ((MotionCardParam)this.DeviceParam).CardNo,
                        Index = (uint)i,
                        ModuleName = lAI[2 * i + 1],
                        Name = lAI[2 * i],
                        ResutionB = 10,
                        ResutionK = 1
                    };
                    motionCardParam.AnalogInputs.Add(analogInput);
                    InovanceAnalogInputs.Add(analogInput);
                }
                this.DeviceComponents.Add(InovanceAnalogInputs);

                List<IDeviceComponent> InovanceAnalogOutputs = new List<IDeviceComponent>();
                for (int i = 0; i < _aoNum / 2; i++)
                {
                    if (string.IsNullOrEmpty(lAO[2 * i + 1])) continue;
                    InovanceAnalogOutput analogOutput = new InovanceAnalogOutput(this)
                    {
                        CardNo = ((MotionCardParam)this.DeviceParam).CardNo,
                        Index = (uint)i,
                        ModuleName = lAO[2 * i + 1],
                        Name = lAO[2 * i],
                        DefultValue = 100,
                        ResutionB = 0,
                        ResutionK = 1
                    };
                    motionCardParam.AnalogOutputs.Add(analogOutput);
                    InovanceAnalogOutputs.Add(analogOutput);
                }

                this.DeviceComponents.Add(InovanceAnalogOutputs);

                this.DeviceParam = motionCardParam;
            }
            catch (Exception ex)
            {
                this.ErrInfo = ex.Message;
                rtn = false;
            }

            return rtn;
        }

        public override bool CompareManualOutput(PosCompareParam posCompareParam)
        {
            throw new NotImplementedException();
        }


        //public override bool GetInput(int startIndex, int lenght, out double[] values)
        //{
        //    throw new NotImplementedException();
        //}

        //public override bool GetIOutput(int startIndex, int lenght, out double[] values)
        //{
        //    throw new NotImplementedException();
        //}

        //public override bool SetOutput(int startIndex, int lenght, double[] values)
        //{
        //    throw new NotImplementedException();
        //}

        //public override bool GetInput(int startIndex, int lenght, out bool[] values)
        //{
        //    bool rtn = false;
        //    short grpNo = (short)Math.Ceiling((double)lenght / (double)this._ioGrpLength);
        //    short value = 0;
        //    List<bool> valuesList = new List<bool>();
        //    for (int i = 0; i < grpNo; i++)
        //    {
        //        uint ret = ImcApi.IMC_GetEcatGrpDi(this.cardHandle, grpNo, ref value);
        //        bool[] bools = DataHepler.ShortToBoolArray(value);
        //        for (int j = 0; j < bools.Length; j++)
        //        {
        //            valuesList.Add(bools[j]);
        //        }
        //    }

        //    values = valuesList.ToArray();

        //    return rtn;
        //}

        //public override bool GetIOutput(int startIndex, int lenght, out bool[] values)
        //{
        //    throw new NotImplementedException();
        //}

        //public override bool SetOutput(int startIndex, int lenght, bool[] values)
        //{
        //    throw new NotImplementedException();
        //}
    }
}