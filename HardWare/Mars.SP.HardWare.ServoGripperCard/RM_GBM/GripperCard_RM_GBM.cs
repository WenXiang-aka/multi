using Mars.SP.Common;
using Mars.SP.HardWare.ModbusDevice;
using Mars.SP.HardwareView;
using Mars.SP.HardwareView.Camera;
using NModbus;
using Rmaxis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.HardWare.ServoGripperCard
{
    public class GripperCard_RM_GBM : ServoGripperCardBase
    {
        public GripperCard_RM_GBM()
        {
            this.Name = "GripperCard_RM_GBM";
            this.DisplayName = "增广电缸夹爪设备";
            this.DeviceParam = new ServoGripperCardParam(this);
        }

        public GripperCard_RM_GBM(DevicesManager motionCardManager) : this()
        {
            
        }


        private ConfigUIBase _configUI = null;
        public override ConfigUIBase ParmConfigControl
        {
            get
            {
                if (this._configUI == null)
                    this._configUI = new ServoGripperCardConfigView(this);
                return this._configUI;
            }
        }

        private DemoUIBase _demoUIBase;
        public override DemoUIBase DemoControl
        {
            get
            {
                if (this._demoUIBase == null)
                    this._demoUIBase = new ServoGripperCardDemoView(this);
                return this._demoUIBase;
            }
        }

        public List<AxisProxy> AxisProxyList = new List<AxisProxy>();

        public override bool Connect()
        {
            bool rtn= false;
            AxisProxyList.Clear();
            this.CommonCommunicationDeviceList.Clear(); 
            rtn = this.CommonCommunicationDevice.Initialize();
            this.CommonCommunicationDeviceList.Add(this.CommonCommunicationDevice);
            NModbusMasterDeviceBase nModbusMasterDeviceBase = this.CommonCommunicationDevice as NModbusMasterDeviceBase;
            AxisProxyList.Add(new AxisProxy(nModbusMasterDeviceBase));
            if (rtn && IsCommunicationDeviceList)
            {
                if (this.DeviceComponents[0].Count > 1)
                {

                    for (int i = 0; i < this.DeviceComponents[0].Count - 1; i++)
                    {
                        Gripper_RM_GBM gripper_RM_GBM = this.DeviceComponents[0][i] as Gripper_RM_GBM;
                        if (CommonCommunicationDevice is NModbusRTUMasterDevice deviceRtu)
                        {
                            deviceRtu = CloneHelper.DeepCopyXML(deviceRtu);
                        }
                        else if (CommonCommunicationDevice is NModbusTCPMasterDevice deviceTcp)
                        {
                            deviceTcp = CloneHelper.DeepCopyXML(deviceTcp);
                            if (deviceTcp.DeviceParam is TCPPortParam param)
                            {
                                string[] strings = param.IP.Split('.');
                                if (strings.Length == 4)
                                {
                                    if (int.TryParse(strings[3], out int value))
                                    {
                                        param.IP = $"{strings[0]}.{strings[1]}.{strings[2]}.{value + i + 1}";
                                    }
                                }
                                
                                rtn &= deviceTcp.Initialize();
                                this.CommonCommunicationDeviceList.Add(deviceTcp);
                                AxisProxyList.Add(new AxisProxy(deviceTcp));
                            }
                        }
                    }
                }
            }
           
            
            return rtn;

        }

        public override void Disconnect()
        {
            foreach (var item in CommonCommunicationDeviceList)
            {
                item.Close();
            }
            this.CommonCommunicationDevice.Close();
        }

        public override bool VirtualInitialize(List<string> gripperNames)
        {
            if (this.EDeviceCommunicationModuleType == EDeviceCommunicationModuleType.ModbusRTU)
            {
                this.CommonCommunicationDevice = new NModbusRTUMasterDevice();
            }
            else
            {
                this.CommonCommunicationDevice = new NModbusTCPMasterDevice();
            }
            this.ServoGripperCardParam.RefreshParam(this);
            int axisNum = this.ServoGripperCardParam.GripperNo;

            ServoGripperCardParam motionCardParam = this.DeviceParam as ServoGripperCardParam;
            motionCardParam.ServoGrippers.Clear();
            this.DeviceComponents.Clear();
            List<IDeviceComponent> deviceComponents = new List<IDeviceComponent>();
            string moduleNmae = "夹抓模块";
            for (int i = 0; i < axisNum; i++)
            {
                Gripper_RM_GBM axis = new Gripper_RM_GBM(this)
                {
                    AxisParam = new AxisParam()
                    {
                        CardNo = 0,
                        CardID = this.ID,

                        //默认值
                        AxisCongigForUser = new AxisConfigForUser()
                        {
                            AxisName =$"夹爪{i+1}",
                            AxisNo = (uint)i + 1,
                            ModuleName = moduleNmae,
                            MaxSpeed = 100,
                            JogSpeed = 10,
                            SoftLimitML = -500,
                            SoftLimitPL = 500,
                            AxisBand = 5,
                            PerPulse = 1.0f,
                            SLinetime = 1,
                            StaTime = 20
                        },

                    }
                };
                motionCardParam.ServoGrippers.Add(axis);
                deviceComponents.Add(axis);
            }
            this.DeviceComponents.Add(deviceComponents);
            return true;

        }
    }
}
