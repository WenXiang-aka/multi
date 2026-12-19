/************************************************************************
 * 项目名称 :  Mars.SP.Vision.Core
 * 项目描述 :     
 * 类 名 称 :  ModelParameter
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/9/27 11:03:58
 * 更新时间 :  2025/9/27 11:03:58
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using HalconDotNet;
using Mars.SP.MControl;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Dynamic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using static System.TimeZoneInfo;
using System.Xml.Serialization;

namespace Mars.SP.Vision.Core
{
    public class ModelParameter
    {
        public string Name { get; set; }
  
    }

    public class CreateModelParameter : NotifyPropertyChanged
    {
        public string Name { get; set; }
        public ParamDataItemInt contrast_high { get; set; } = new ParamDataItemInt() { Label = "对比度（高）", Value = 50, Min = 0, Max = 255 };
        public ParamDataItemInt contrast_low { get; set; } = new ParamDataItemInt() { Label = "对比度（低）", Value = 50, Min = 0, Max = 255 };
        public ParamDataItemInt min_contrast { get; set; } = new ParamDataItemInt() { Label = "最小对比度", Value = 10, Min = 0, Max = 255 };
        public ParamDataItemInt min_size { get; set; } = new ParamDataItemInt() { Label = "最小组件", Value = 100, Min = 0, Max = 500 };
        public ParamDataItemInt num_levels { get; set; } = new ParamDataItemInt() { Label = "金字塔等级", Value = 2, Min = 0, Max = 10 };
        public ParamDataItenNum scale_row_max { get; set; } = new ParamDataItenNum() { Label = "行缩放最大比例", Value = 1.1, Min = 0.5, Max = 2, DecimalPlaces = 2 };
        public ParamDataItenNum scale_row_min { get; set; } = new ParamDataItenNum() { Label = "行缩放最小比例", Value = 0.9, Min = 0.5, Max = 2, DecimalPlaces = 2 };
        public ParamDataItenNum scale_column_max { get; set; } = new ParamDataItenNum() { Label = "列缩放最大比例", Value = 1.1, Min = 0.5, Max = 2, DecimalPlaces = 2 };
        public ParamDataItenNum scale_column_min { get; set; } = new ParamDataItenNum() { Label = "列缩放最小比例", Value = 0.9, Min = 0.5, Max = 2, DecimalPlaces = 2 };


        public event Action<EMetric> MetricChangedEvent;
        private EMetric _metric = EMetric.ignore_local_polarity;
        public EMetric metric
        {
            get { return _metric; }
            set
            {
                bool isValueChanged = _metric != value;
                UpdateProperty(ref this._metric, value);
                if (isValueChanged)
                    MetricChangedEvent?.Invoke(value);
            }
        }

        public event Action<bool> IsAutoContrastChangedEvent;
        private bool _isAutoContrast = true;
        public bool IsAutoContrast
        {
            get { return _isAutoContrast; }
            set
            {
                bool isValueChanged = _isAutoContrast != value;
                UpdateProperty(ref _isAutoContrast, value);
                if (isValueChanged)
                {
                    IsAutoContrastChangedEvent?.Invoke(value);
                }
            }
        }

        public event Action<bool> IsAutoMinSizeChangedEvent;
        private bool _isAutoMinSize = true;
        public bool IsAutoMinSize
        {
            get { return _isAutoMinSize; }
            set
            {
                bool isValueChanged = _isAutoMinSize != value;
                UpdateProperty(ref this._isAutoMinSize, value);
                if (isValueChanged)
                {
                    this.IsAutoMinSizeChangedEvent?.Invoke(value);
                }
            }
        }

        public event Action<bool> IsAutoNumLevelsChangedEvent;
        private bool _isAutoNumLevels = true;
        public bool IsAutoNumLevels
        {
            get { return _isAutoNumLevels; }
            set
            {
                bool isValueChanged = _isAutoNumLevels != value;
                UpdateProperty(ref this._isAutoNumLevels, value);
                if (isValueChanged)
                {
                    IsAutoNumLevelsChangedEvent?.Invoke(value);
                }
            }
        }

        public event Action<bool> IsBondingScaleChangedEvent;
        private bool _isBondingScale = true;
        public bool IsBondingScale
        {
            get { return _isBondingScale; }
            set
            {
                bool isValueChanged = _isBondingScale != value;
                UpdateProperty(ref this._isBondingScale, value);
                if (isValueChanged)
                {
                    IsBondingScaleChangedEvent?.Invoke(value);
                }
            }
        }

        public void RegisterDataChangeEvent()
        {
            this.contrast_high.ValueChanged += Contrast_high_ValueChanged;
            this.contrast_low.ValueChanged += Contrast_low_ValueChanged;

            this.scale_row_min.ValueChanged += Scale_row_min_ValueChanged;
            this.scale_row_max.ValueChanged += Scale_row_max_ValueChanged;

            this.scale_column_min.ValueChanged += Scale_column_min_ValueChanged;
            this.scale_column_max.ValueChanged += Scale_column_max_ValueChanged;

            this.min_size.ValueChanged += Min_size_ValueChanged;
            this.num_levels.ValueChanged += Num_levels_ValueChanged;
        }


        private bool isScale_row_max_ValueChanged;
        private void Scale_row_max_ValueChanged(double obj)
        {
            if (this.IsBondingScale)
            {
                if (this.scale_row_max.Value != this.scale_column_max.Value)
                {
                    if (isScale_column_max_ValueChanged) return;
                    isScale_row_max_ValueChanged = true;
                    this.scale_column_max.Value = this.scale_row_max.Value;
                    isScale_row_max_ValueChanged = false;
                }

                if (this.scale_row_max.Value <= this.scale_row_min.Value)
                {
                    if (isScale_row_min_ValueChanged) return;
                    isScale_row_max_ValueChanged = true;
                    this.scale_row_min.Value = this.scale_row_max.Value;
                    isScale_row_max_ValueChanged = false;
                }
            }
            else
            {
                if (this.scale_row_max.Value <= this.scale_row_min.Value)
                {
                    if (isScale_row_min_ValueChanged) return;
                    isScale_row_max_ValueChanged = true;
                    this.scale_row_min.Value = this.scale_row_max.Value;
                    isScale_row_max_ValueChanged = false;
                }
            }
        }

        private bool isScale_row_min_ValueChanged;
        private void Scale_row_min_ValueChanged(double obj)
        {
            if (this.IsBondingScale)
            {
                if (this.scale_row_min.Value != this.scale_column_min.Value)
                {
                    if (isScale_column_min_ValueChanged) return;
                    isScale_row_min_ValueChanged = true;
                    this.scale_column_min.Value = this.scale_row_min.Value;
                    isScale_row_min_ValueChanged = false;
                }

                if (this.scale_row_max.Value <= this.scale_row_min.Value)
                {
                    if (isScale_row_max_ValueChanged) return;
                    isScale_row_min_ValueChanged = true;
                    this.scale_row_max.Value = this.scale_row_min.Value;
                    isScale_row_min_ValueChanged = false;
                }
            }
            else
            {
                if (this.scale_row_max.Value <= this.scale_row_min.Value)
                {
                    if (isScale_row_max_ValueChanged) return;
                    isScale_row_min_ValueChanged = true;
                    this.scale_row_max.Value = this.scale_row_min.Value;
                    isScale_row_min_ValueChanged = false;
                }
            }
        }

        private bool isScale_column_max_ValueChanged;
        private void Scale_column_max_ValueChanged(double obj)
        {
            if (this.IsBondingScale)
            {
                if (this.scale_row_max.Value != this.scale_column_max.Value)
                {
                    if (isScale_row_max_ValueChanged) return;
                    isScale_column_max_ValueChanged = true;
                    this.scale_row_max.Value = this.scale_column_max.Value;
                    isScale_column_max_ValueChanged = false;
                }

                if (this.scale_column_max.Value <= this.scale_column_min.Value)
                {
                    if (this.isScale_column_min_ValueChanged) return;
                    isScale_column_max_ValueChanged = true;
                    this.scale_column_min.Value = this.scale_column_max.Value;
                    isScale_column_max_ValueChanged = false;
                }
            }
            else
            {
                if (this.scale_column_max.Value <= this.scale_column_min.Value)
                {
                    if (this.isScale_column_min_ValueChanged) return;
                    isScale_column_max_ValueChanged = true;
                    this.scale_column_min.Value = this.scale_column_max.Value;
                    isScale_column_max_ValueChanged = false;
                }
            }
        }

        private bool isScale_column_min_ValueChanged;
        private void Scale_column_min_ValueChanged(double obj)
        {
            if (this.IsBondingScale)
            {
                if (this.scale_row_min.Value != this.scale_column_min.Value)
                {
                    if (isScale_row_min_ValueChanged) return;
                    isScale_column_min_ValueChanged = true;
                    this.scale_row_min.Value = this.scale_column_min.Value;
                    isScale_column_min_ValueChanged = false;
                }

                if (this.scale_column_max.Value <= this.scale_column_min.Value)
                {
                    if (this.isScale_column_max_ValueChanged) return;
                    isScale_column_min_ValueChanged = true;
                    this.scale_column_max.Value = this.scale_column_min.Value;
                    isScale_column_min_ValueChanged = false;
                }
            }
            else
            {
                if (this.scale_column_max.Value <= this.scale_column_min.Value)
                {
                    if (this.isScale_column_max_ValueChanged) return;
                    isScale_column_min_ValueChanged = true;
                    this.scale_column_max.Value = this.scale_column_min.Value;
                    isScale_column_min_ValueChanged = false;
                }
            }
        }

        private bool isContrast_low_ValueChanged = false;
        private void Contrast_low_ValueChanged(int obj)
        {
            if (contrast_low.Value >= contrast_high.Value)
            {
                if (isContrast_high_ValueChanged) return;
                isContrast_low_ValueChanged = true;
                this.contrast_high.Value = contrast_low.Value;
                isContrast_low_ValueChanged = false;
            }
        }

        private bool isContrast_high_ValueChanged = false;
        private void Contrast_high_ValueChanged(int obj)
        {
            if (contrast_low.Value >= contrast_high.Value)
            {
                if (isContrast_low_ValueChanged) return;
                isContrast_high_ValueChanged = true;
                contrast_low.Value = this.contrast_high.Value;
                isContrast_high_ValueChanged = false;
            }
        }

        private void Min_size_ValueChanged(int obj)
        {
            //throw new NotImplementedException();
        }
        private void Num_levels_ValueChanged(int obj)
        {
            //throw new NotImplementedException();
        }

    }

    public class FindModelParameter
    {

        // -------------------- find model -----------------------

        public ParamDataItemInt mAngleStart { get; set; } = new ParamDataItemInt() { Label = "起始角度", Value = -30, Min = -180, Max = 180 };

        public ParamDataItemInt mAngleExtent { get; set; } = new ParamDataItemInt() { Label = "角度范围", Value = 60, Min = 0, Max = 360 };

        /// <summary>
        /// Defines the score a potential match must have at least 
        /// to be accepted as an instance of the model in the image
        /// </summary>
        public ParamDataItenNum mMinScore { get; set; } = new ParamDataItenNum() { Label = "最小匹配分数", Value = 0.75, Min = 0, Max = 1, DecimalPlaces = 2 };
        /// <summary>
        /// Number of instances of the model to be found
        /// </summary>
		public ParamDataItemInt mNumMatches { get; set; } = new ParamDataItemInt() { Label = "匹配个数", Value = 1, Min = 1, Max = 100 };
        /// <summary>
        /// 'Greediness' of the search heuristic (0 means safe but slow - 
        /// 1 means fast but matches may be missed).
        /// </summary>
		public ParamDataItenNum mGreediness { get; set; } = new ParamDataItenNum() { Label = "贪心算法", Value = 0.75, Min = 0, Max = 1, DecimalPlaces = 2 };
        /// <summary>
        /// Defines fraction two instances may at most overlap in order
        /// to consider them as different instances, and hence
        /// to be returned separately
        /// </summary>
		public ParamDataItenNum mMaxOverlap { get; set; } = new ParamDataItenNum() { Label = "最大重叠度", Value = 0.5, Min = 0, Max = 1, DecimalPlaces = 2 };

        //private ESubpixel _mSubpixe = ESubpixel.least_squares;
        ///// <summary>
        ///// Determines whether the instances should be extracted with 
        ///// subpixel accuracy
        ///// </summary>
        //public ESubpixel mSubpixel
        //{
        //    get => this._mSubpixe;
        //    set => this._mSubpixe = value;
        //}

        public ParamDataItemEnum<ESubpixel> mSubpixelEnum { get; set; } = new ParamDataItemEnum<ESubpixel>() { Label = "亚像素精度", Value = ESubpixel.least_squares };

        /// <summary>
        /// Determines the lowest pyramid level to which the 
        /// found matches are tracked. Mechanism is used to 
        /// speed up the matching.
        /// </summary>
		public ParamDataItemInt mLastPyramidLevel { get; set; } = new ParamDataItemInt() { Label = "最大金字塔数", Value = 1, Min = 1, Max = 5 };

        public ParamDataItenNum mResultScore { get; set; } = new ParamDataItenNum() { Label = "匹配结果分数", Value = 0, Min = 0, Max = 1, DecimalPlaces = 2, IsReadOnly = true };

        [XmlIgnore]
        public ObservableCollection<ParamDataItem> Params => new ObservableCollection<ParamDataItem>()
        {
            mAngleStart,
            mAngleExtent,
            mMinScore,
            mGreediness,
            mMaxOverlap,
            mSubpixelEnum,
            mLastPyramidLevel
        };
    }

    public class ModelResult
    {
        public int Index;
        public double Score;
        public double Row;
        public double Column;
        public double Angle;
        public double ScaleRow;
        public double ScaleColumn;
        public double[] HomMat2D;

        public string GetStringHeader => "序号,得分,行,列,角度,行比例,列比例";
        public override string ToString()
        {
            return $"{Index},{Score},{Row},{Column},{Angle},{ScaleRow},{ScaleColumn}";
        }

        public StringBuilder GetModelResultMessage()
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.AppendLine($"序号:{Index}");
            stringBuilder.AppendLine($"得分:{Score}");
            stringBuilder.AppendLine($"行:{Row}");
            stringBuilder.AppendLine($"列:{Column}");
            stringBuilder.AppendLine($"角度:{Angle}");
            stringBuilder.AppendLine($"行比例:{ScaleRow}");
            stringBuilder.AppendLine($"列比例:{ScaleColumn}");
            return stringBuilder;
        }
    }

    public enum EMetric
    {
        auto,
        use_polarity,
        ignore_global_polarity,
        ignore_local_polarity,
        ignore_color_polarity,
    }

    public enum ESubpixel
    {
        none,
        interpolation,
        least_squares,
        least_squares_high,
        least_squares_very_high,
    }
}