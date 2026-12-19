/************************************************************************
 * 项目名称 :  Mars.SP.MControl
 * 项目描述 :     
 * 类 名 称 :  DynamicDataItem
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/9/27 11:07:17
 * 更新时间 :  2025/9/27 11:07:17
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Xml.Serialization;

namespace Mars.SP.MControl
{

    public abstract class ParamDataItem : NotifyPropertyChanged
    {
        private string _name;
        public string Name
        {
            get => this._name;
            set => UpdateProperty(ref this._name, value);
        }
        public abstract DataType Type { get; }  // 数据类型标识

        private string _label;
        public string Label
        {
            get => this._label;
            set => UpdateProperty(ref this._label, value);
        }   
        public bool IsReadOnly { get; set; } = false; // 是否只读
        public string Category { get; set; } = "通用";
        public int Order { get; set; } = 0;
        public string ToolTip { get; set; }
    }

    public class ParamDataItemCollection : NotifyPropertyChanged
    {
        public ParamDataItemCollection() { }
        private string _headerStr;
        public string HeaderStr
        {
            get => this._headerStr;
            set => UpdateProperty(ref this._headerStr, value);
        }

        public ObservableCollection<ParamDataItem> ParamDataItems {  get; set; }= new ObservableCollection<ParamDataItem>();
    }

    public class ParamDataAndCommandItemCollection : ParamDataItemCollection
    {
        public ObservableCollection<MethodCommandInfo>  MethodCommandInfos { get; set; } = new ObservableCollection<MethodCommandInfo>();
    }

    public abstract class ParamDataItem<T> : ParamDataItem
    {

        private T _value;
        public T Value
        {
            get => _value;
            set
            {
                bool isvalueChanged = false;
                if (_value != null) isvalueChanged = !_value.Equals(value);
                UpdateProperty(ref _value, value);
                if (_value != null)
                {
                    // 两数关联时。放在UpdateProperty之后触发，放在之前会有问题
                   ValueChanged?.Invoke(value);
                }
            }
        }

        public bool IsTrigValueChanged = true;

        public event Action<T> ValueChanged;

        public static implicit operator T(ParamDataItem<T> param) => param.Value;
    }

    public class ParamDataItenNum : ParamDataItem<double>
    {
        public override DataType Type { get => DataType.Num; }

        private double _min = -99999;
        public double Min
        {
            get => _min;
            set => UpdateProperty(ref _min, value);
        }

        private double _max = 99999;
        public double Max
        {
            get => _max;
            set => UpdateProperty(ref _max, value);
        }
        public int DecimalPlaces { get; set; } = 3; // 小数位数，默认为2位

        //public static implicit operator double(ParamDataItenNum param) => (double)param.Value;
    }

    public class ParamDataItemInt : ParamDataItem<int>
    {
        public override DataType Type { get => DataType.Num; }

        private double _min = -99999;
        public double Min
        {
            get => _min;
            set => UpdateProperty(ref _min, value);
        }

        private double _max = 99999;
        public double Max
        {
            get => _max;
            set => UpdateProperty(ref _max, value);
        }
        public int DecimalPlaces { get; } = 0; // 

        //public static implicit operator int(ParamDataItemInt param) => (int)param.Value;
    }
    public class ParamDataItemBool : ParamDataItem<bool>
    {
        public override DataType Type { get => DataType.Bool; }
        public static implicit operator bool(ParamDataItemBool param) => (bool)param.Value;
    }
    public class ParamDataItemString : ParamDataItem<string>
    {
        public override DataType Type { get => DataType.String; }
    }


    public class ParamDataItemEnum<T> : ParamDataItem<T> where T : struct, Enum
    {
        [XmlIgnore]
        public override DataType Type { get => DataType.Enum; }

        [XmlIgnore]
        public string EnumTypeName => $"{typeof(T).FullName},{typeof(T).Assembly.FullName}";

       // public static implicit operator T(ParamDataItemEnum<T> param) => (T)param.Value;

    }

    public class ParamDataItemColor : ParamDataItem<Color>
    {
        public override DataType Type => DataType.Color;
    }
    public enum DataType { Bool, Num, String,Enum ,Color}
}