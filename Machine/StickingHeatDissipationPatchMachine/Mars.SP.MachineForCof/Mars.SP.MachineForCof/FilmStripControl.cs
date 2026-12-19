using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Mars.SP.MachineForCof
{
    public class FilmItem : INotifyPropertyChanged
    {
        private Color _color;
        private double _width = 120;
        private double _height = 80;
        private string _label = "";

        public Color Color
        {
            get => _color;
            set
            {
                _color = value;
                OnPropertyChanged();
            }
        }

        public double Width
        {
            get => _width;
            set
            {
                _width = value;
                OnPropertyChanged();
            }
        }

        public double Height
        {
            get => _height;
            set
            {
                _height = value;
                OnPropertyChanged();
            }
        }

        public string Label
        {
            get => _label;
            set
            {
                _label = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class FilmStripControl : Control
    {
        private ItemsControl _itemsControl;
        private FilmStripPanel _filmPanel;

        static FilmStripControl()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(FilmStripControl),
                new FrameworkPropertyMetadata(typeof(FilmStripControl)));
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            _filmPanel = GetTemplateChild("PART_FilmPanel") as FilmStripPanel;
            _itemsControl = GetTemplateChild("PART_ItemsControl") as ItemsControl;

            if (_itemsControl != null)
            {
                if (_itemsControl.ItemsSource is INotifyCollectionChanged collection)
                {
                    collection.CollectionChanged += OnItemsChanged;
                }
            }
        }

        private void OnItemsChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == NotifyCollectionChangedAction.Add)
            {
                // 新项添加到开始位置
                if (_itemsControl != null)
                {
                    _itemsControl.Items.MoveCurrentToLast();
                }

                // 更新胶卷长度
                UpdateFilmLength();
            }
        }

        private void UpdateFilmLength()
        {
            if (_filmPanel != null && _itemsControl != null)
            {
                // 根据项目数量调整齿孔数量
                int itemCount = _itemsControl.Items.Count;
                if (itemCount > 0)
                {
                    // _filmPanel.PerforationCount = itemCount + 2; // 比项目数多几个齿孔
                }
            }
        }

        public static readonly DependencyProperty ItemsProperty =
            DependencyProperty.Register("Items", typeof(ObservableCollection<FilmItem>),
                typeof(FilmStripControl),
                new FrameworkPropertyMetadata(
                    new ObservableCollection<FilmItem>(),
                    FrameworkPropertyMetadataOptions.AffectsMeasure,
                    OnItemsChanged));

        private static void OnItemsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = d as FilmStripControl;
            if (control != null)
            {
                if (e.OldValue is INotifyCollectionChanged oldCollection)
                {
                    oldCollection.CollectionChanged -= control.OnItemsChanged;
                }

                if (e.NewValue is INotifyCollectionChanged newCollection)
                {
                    newCollection.CollectionChanged += control.OnItemsChanged;
                }

                control.UpdateFilmLength();
            }
        }

        public static readonly DependencyProperty OrientationProperty =
            DependencyProperty.Register("Orientation", typeof(Orientation),
                typeof(FilmStripControl),
                new FrameworkPropertyMetadata(Orientation.Horizontal,
                    FrameworkPropertyMetadataOptions.AffectsArrange |
                    FrameworkPropertyMetadataOptions.AffectsMeasure));

        public static readonly DependencyProperty SpacingProperty =
            DependencyProperty.Register("Spacing", typeof(double),
                typeof(FilmStripControl),
                new FrameworkPropertyMetadata(20.0,
                    FrameworkPropertyMetadataOptions.AffectsArrange |
                    FrameworkPropertyMetadataOptions.AffectsMeasure));

        public static readonly DependencyProperty FilmColorProperty =
            DependencyProperty.Register("FilmColor", typeof(Color),
                typeof(FilmStripControl),
                new FrameworkPropertyMetadata(Colors.Black,
                    FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty PerforationCountProperty =
            DependencyProperty.Register("PerforationCount", typeof(int),
                typeof(FilmStripControl),
                new FrameworkPropertyMetadata(8,
                    FrameworkPropertyMetadataOptions.AffectsRender));

        public static readonly DependencyProperty NewItemPositionProperty =
            DependencyProperty.Register("NewItemPosition", typeof(NewItemPosition),
                typeof(FilmStripControl),
                new FrameworkPropertyMetadata(NewItemPosition.Left,
                    FrameworkPropertyMetadataOptions.None));

        public ObservableCollection<FilmItem> Items
        {
            get => (ObservableCollection<FilmItem>)GetValue(ItemsProperty);
            set => SetValue(ItemsProperty, value);
        }

        public Orientation Orientation
        {
            get => (Orientation)GetValue(OrientationProperty);
            set => SetValue(OrientationProperty, value);
        }

        public double Spacing
        {
            get => (double)GetValue(SpacingProperty);
            set => SetValue(SpacingProperty, value);
        }

        public Color FilmColor
        {
            get => (Color)GetValue(FilmColorProperty);
            set => SetValue(FilmColorProperty, value);
        }

        public int PerforationCount
        {
            get => (int)GetValue(PerforationCountProperty);
            set => SetValue(PerforationCountProperty, value);
        }

        public NewItemPosition NewItemPosition
        {
            get => (NewItemPosition)GetValue(NewItemPositionProperty);
            set => SetValue(NewItemPositionProperty, value);
        }
    }

    public enum NewItemPosition
    {
        Left,
        Right
    }
}
