/************************************************************************
 * 项目名称 :  Mars.SP.HardWare
 * 项目描述 :     
 * 类 名 称 :  IIOBase
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/6/16 9:54:39
 * 更新时间 :  2025/6/16 9:54:39
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Mars.SP.HardWare
{
    public abstract class IOBase : IIO,INotifyPropertyChanged
    {
        #region INotifyPropertyChanged

        /// <summary>
        /// 属性改变事件
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// 构造函数
        /// </summary>


        /// <summary>
        /// 更新属性值
        /// </summary>
        /// <typeparam name="T">泛型</typeparam>
        /// <param name="propertyValue">私有属性</param>
        /// <param name="newValue">新的值</param>
        /// <param name="propertyName">公有属性名</param>
        protected void UpdateProperty<T>(ref T propertyValue, T newValue, [System.Runtime.CompilerServices.CallerMemberName] string propertyName = "")
        {
            if (!object.Equals(propertyValue, newValue))
            {
                propertyValue = newValue;
                if (this.PropertyChanged != null)
                {
                    this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
                }
            }
        }

        /// <summary>
        /// 更新属性值
        /// </summary>
        /// <param name="propertyName">属性名称</param>
        protected void UpdateProperty(string propertyName)
        {
            if (this.PropertyChanged != null) this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// 通知属性更新
        /// </summary>
        /// <param name="propertyName">属性名称</param>
        protected void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string propertyName = "")
        {
            if (this.PropertyChanged != null)
            {
                this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        #endregion
        public uint CardNo { get; set; }
        public string ParentID { get; set; }

        [DataGridColumn("点位号")]
        public virtual uint Index { get; set; }

        [DataGridColumn("名称")]
        public string Name { get; set; }

        [DataGridColumn("模块号")]
        public string ModuleName { get; set; }

        [DataGridColumn("站号")]
        public uint StationNo { get; set; }

        public virtual Type DviceComponentType => this.GetType();
        public abstract EDeviceComponent EDeviceComponent { get; }
        public virtual DemoUIBase DemoControl { get; }
        public IDevice Parent { get; set; }

        [DataGridColumn("IO类型")]
        public EIOType IOType { get; set; } = EIOType.Local;

        private string _id = Guid.NewGuid().ToString();
        public string ID
        {
            set { _id = value; }
            get { return _id; }
        }
        public virtual bool Read(XmlNode node)
        {
            if (node != null)
            {
                if (node.Attributes["ID"] != null) this.ID = node.Attributes["ID"].Value;
                else this.ID = Guid.NewGuid().ToString();
                if (node.Attributes["CardNo"] != null) this.CardNo = uint.TryParse(node.Attributes["CardNo"].Value, out uint cardNo) ? cardNo : 0;
                if (node.Attributes["StationNo"] != null) this.StationNo = uint.TryParse(node.Attributes["StationNo"].Value, out uint value) ? value : 0;
                if (node.Attributes["ParentID"] != null) this.ParentID = node.Attributes["ParentID"].Value;
                if (node.Attributes["Index"] != null) this.Index = uint.TryParse(node.Attributes["Index"].Value, out uint index) ? index : 0;
                if (node.Attributes["Name"] != null) this.Name = node.Attributes["Name"].Value;
                if (node.Attributes["ModuleName"] != null) this.ModuleName = node.Attributes["ModuleName"].Value;
                if (node.Attributes["IOType"] != null) this.IOType = EIOType.TryParse(node.Attributes["IOType"].Value, out EIOType value) ? value : EIOType.Local;
            }

            return true;
        }
        public virtual bool Write(XmlTextWriter writer)
        {
            if (writer != null)
            {
                writer.WriteAttributeString("ID", this.ID);
                writer.WriteAttributeString("CardNo", this.CardNo.ToString());
                writer.WriteAttributeString("StationNo", this.StationNo.ToString());
                writer.WriteAttributeString("ParentID", this.ParentID);
                writer.WriteAttributeString("Index", this.Index.ToString());
                writer.WriteAttributeString("Name", this.Name.ToString());
                writer.WriteAttributeString("ModuleName", this.ModuleName);
                writer.WriteAttributeString("IOType", this.IOType.ToString());
            }

            return true;
        }
    }

    public abstract class DigitalInputBase : IOBase, IDigitInput
    {
        public override EDeviceComponent EDeviceComponent => EDeviceComponent.DI;

        private bool _value = true;
        public virtual bool Value
        {
            get => _value;
            set { UpdateProperty(ref _value, value); }
        }
        public abstract bool GetInput(out bool value);
    }

    public abstract class DigitalOutputBase : IOBase, IDigitOutput
    {
        public override EDeviceComponent EDeviceComponent => EDeviceComponent.DO;
        public virtual bool DefultValue { get; set; }

        private bool _value = false;
        public virtual bool Value
        {
            get => _value;
            set { UpdateProperty(ref _value, value); }
        }
        public EDigitalOutputType OutputType { get; set; }

        public override bool Write(XmlTextWriter writer)
        {
            base.Write(writer);
            writer.WriteAttributeString("DefultValue", this.DefultValue.ToString());
            writer.WriteAttributeString("Value", this.Value.ToString());
            writer.WriteAttributeString("OutputType", ((int)this.OutputType).ToString());

            return true;
        }

        public override bool Read(XmlNode node)
        {
            base.Read(node);
            if (node.Attributes["DefultValue"] != null) this.DefultValue = bool.TryParse(node.Attributes["DefultValue"].Value, out bool defultValue) ? defultValue : false;
            //if (node.Attributes["Value"] != null) this.Value = bool.TryParse(node.Attributes["Value"].Value, out bool value) ? value : false;
            if (node.Attributes["OutputType"] != null) this.OutputType = (EDigitalOutputType)(int.TryParse(node.Attributes["OutputType"].Value, out int value) ? value : 0);
            return true;
        }

        public abstract bool GetOutput(out bool value);
        public abstract bool SetOutput(bool value);
    }

    public abstract class AnalogInputBase : IOBase, IAnalogInput
    {

        [DataGridColumn("通道号")]
        public override uint Index { get; set; }
        public override EDeviceComponent EDeviceComponent => EDeviceComponent.AI;

        private double _value;
        public virtual double Value
        {
            get { return _value; }
            set { UpdateProperty(ref _value, value); }
        }

        [DataGridColumn("K")]
        public virtual double ResutionK { get; set; }

        [DataGridColumn("B")]
        public virtual double ResutionB { get; set; }
        public abstract bool GetCardInput(out double value);
        public virtual bool GetInput(out double value)
        {
            double val = 0;
            bool rtn = GetCardInput(out val);
            value = ResutionK * val + ResutionB;
            //this.Value = val;
            return rtn;
        }
        public override bool Write(XmlTextWriter writer)
        {
            base.Write(writer);
            writer.WriteAttributeString("ResutionK", this.ResutionK.ToString());
            writer.WriteAttributeString("ResutionB", this.ResutionB.ToString());

            return true;
        }
        public override bool Read(XmlNode node)
        {
            base.Read(node);
            if (node.Attributes["ResutionK"] != null) this.ResutionK = double.TryParse(node.Attributes["ResutionK"].Value, out double ResutionK) ? ResutionK : 0;
            if (node.Attributes["ResutionB"] != null) this.ResutionB = double.TryParse(node.Attributes["ResutionB"].Value, out double ResutionB) ? ResutionB : 0;
            return true;
        }
    }
    public abstract class AnalogOutputBase : IOBase, IAnalogOutput
    {
        [DataGridColumn("通道号")]
        public override uint Index { get; set; }
        public override EDeviceComponent EDeviceComponent => EDeviceComponent.AO;
        public virtual double DefultValue { get; set; }

        [DataGridColumn("K")]
        public virtual double ResutionK { get; set; }

        [DataGridColumn("B")]
        public virtual double ResutionB { get; set; }

        private double _value;
        public virtual double Value
        {
            get { return _value; }
            set { UpdateProperty(ref _value, value); }
        }

        public virtual bool GetOutput(out double value)
        {
            double val = 0;
            bool rtn = GetCardOutput(out val);
            value = ResutionK * val + ResutionB;
            //this.Value = this.Value;
            return rtn;
        }
        public virtual bool SetOutput(double value)
        {
            bool rtn = false;
            double val = 0;
            if (ResutionK < 0.0000001) return rtn;
            value = value / ResutionK - ResutionB;
            //this.Value = value;
            rtn = SetCardOutput(value);
            return rtn;
        }

        public abstract bool GetCardOutput(out double value);
        public abstract bool SetCardOutput(double value);
        public override bool Write(XmlTextWriter writer)
        {
            base.Write(writer);
            writer.WriteAttributeString("DefultValue", this.DefultValue.ToString());
            writer.WriteAttributeString("Value", this.Value.ToString());
            writer.WriteAttributeString("ResutionK", this.ResutionK.ToString());
            writer.WriteAttributeString("ResutionB", this.ResutionB.ToString());

            return true;
        }

        public override bool Read(XmlNode node)
        {
            base.Read(node);
            if (node.Attributes["ResutionK"] != null) this.ResutionK = double.TryParse(node.Attributes["ResutionK"].Value, out double ResutionK) ? ResutionK : 0;
            if (node.Attributes["ResutionB"] != null) this.ResutionB = double.TryParse(node.Attributes["ResutionB"].Value, out double ResutionB) ? ResutionB : 0;
            if (node.Attributes["DefultValue"] != null) this.DefultValue = double.TryParse(node.Attributes["DefultValue"].Value, out double defultValue) ? defultValue : 0;
            if (node.Attributes["Value"] != null) this.Value = double.TryParse(node.Attributes["Value"].Value, out double value) ? value : 0;
            return true;
        }

    
    }
}