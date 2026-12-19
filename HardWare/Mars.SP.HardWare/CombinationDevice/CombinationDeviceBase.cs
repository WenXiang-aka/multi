/************************************************************************
 * 项目名称 :  Mars.SP.HardWare.CombinationDevice
 * 项目描述 :     
 * 类 名 称 :  CombinationDeviceBase
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/6/16 9:50:15
 * 更新时间 :  2025/6/16 9:50:15
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Mars.SP.HardWare
{
    public abstract class CombinationDeviceBase : DeviceBase
    {
        #region Event
        #endregion

        #region Fields
        #endregion

        #region Properties
        public CombinationDeviceComponent CurrentComponent { get; set; }
        #endregion

        #region Constructor
        #endregion

        #region  Methods

        public void AddDeviceComponent(CombinationDeviceComponent deviceComponent)
        {
            for (int i = 0; i < this.DeviceComponents.Count; i++)
            {
                List<IDeviceComponent> deviceComponents = this.DeviceComponents[i];
                if (deviceComponents.Count > 0)
                {
                    if (deviceComponents[0].GetType() == deviceComponent.GetType())
                    {
                        deviceComponent.Name = $"{deviceComponent.Name}{deviceComponents.Count + 1}";
                        deviceComponents.Add(deviceComponent);
                        return;
                    }
                }
                else this.DeviceComponents.Remove(deviceComponents);
            }

            deviceComponent.Name = $"{deviceComponent.Name}{1}";
            this.DeviceComponents.Add(new List<IDeviceComponent>() { deviceComponent });
        }

        public void DelDeviceComponent(CombinationDeviceComponent deviceComponent)
        {
            for (int i = 0; i < this.DeviceComponents.Count; i++)
            {
                List<IDeviceComponent> deviceComponents = this.DeviceComponents[i];
                if (deviceComponents.Contains(deviceComponent)) deviceComponents.Remove(deviceComponent);
            }
        }

        #endregion
    }

    public class CombinationDeviceParam : IDeviceParam
    {
        public CombinationDeviceParam(CombinationDeviceBase motionCardBase)
        {

        }

        public List<DeviceBase> DeviceBases { get; set; }

        //private void SplitDeviceComponents()
        //{
        //    this._cardBase.DeviceComponents.ForEach(dcs =>
        //    {
        //        dcs.ForEach(dc =>
        //        {
        //            IAxis axis = dc as IAxis;
        //            if (axis != null) this.Axes.Add(axis);
        //            IDigitInput digitInput = dc as IDigitInput;
        //            if (digitInput != null) this.DigitInputs.Add(digitInput);
        //            IDigitOutput digitOutput = dc as IDigitOutput;
        //            if (digitOutput != null) this.DigitOutputs.Add(digitOutput);
        //            IAnalogInput analogInput = dc as IAnalogInput;
        //            if (analogInput != null) this.AnalogInputs.Add(analogInput);
        //            IAnalogOutput analogOutput = dc as IAnalogOutput;
        //            if (analogOutput != null) this.AnalogOutputs.Add(analogOutput);
        //        });
        //    });
        //}

        public bool Read(XmlNode note)
        {
            bool rtn = true;
            try
            {
                if (note != null)
                {
                    //if (note.Attributes["CardNo"] != null) this.CardNo = uint.TryParse(note.Attributes["CardNo"].Value, out uint cardNo) ? cardNo : 0;
                    //if (note.Attributes["IniFilePath"] != null) this.IniFilePath = note.Attributes["IniFilePath"].Value;
                }

                //this.SplitDeviceComponents();
            }
            catch (Exception ex)
            {
                rtn = false;
            }

            return rtn;
        }

        public bool Write(XmlTextWriter writer)
        {
            bool rtn = true;
            try
            {
                //writer.WriteAttributeString("CardNo", this.CardNo.ToString());
                //writer.WriteAttributeString("IniFilePath", this.IniFilePath);
            }
            catch (Exception)
            {
                rtn = false;
            }

            return rtn;
        }
    }
}