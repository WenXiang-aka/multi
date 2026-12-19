using HalconDotNet;
using Mars.SP.Common;
using Mars.SP.MControl.WPFControlLibrary;
using MaterialDesignThemes.Wpf.Converters;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static MaterialDesignThemes.Wpf.Theme.ToolBar;
using static System.Net.Mime.MediaTypeNames;

namespace Mars.SP.Vision.TwoDView
{
    /// <summary>
    /// DrawingObjectsWPF.xaml 的交互逻辑
    /// </summary>
    public partial class DrawingObjectsWPF
    {
        HDevelopExport hdev_export;
        DisplayResultsDelegate display_results_delegate;
        HDrawingObject.HDrawingObjectCallback cb;
        HObject ho_EdgeAmplitude;
        HObject background_image = null;
        object image_lock = new object();
        private HImage image; //= new HImage("D:\\学习\\Halcon\\Halcon\\HALCON\\【Halcon Function Demo】\\tiemo\\Image\\Img1产品.bmp");

        public bool IsOneObject = false;
        public List<HDrawObj> hDrawObjs = new List<HDrawObj>();
        private HObject _displayImage;
        public HObject DisplayImage
        {
            get { return _displayImage; }
            set { UpdateProperty(ref this._displayImage, value); }
        }
        private HObject _displayObj;
        public HObject DisplayObj
        {
            get { return _displayObj; }
            set { UpdateProperty(ref this._displayObj, value); }
        }

        private bool _isShowToolBar = true;
        public bool IsShowToolBar
        {
            get => this._isShowToolBar;
            set => UpdateProperty(ref this._isShowToolBar, value);
        }

        private bool _isMask = false;
        public bool IsMask
        {
            get => this._isMask;
            set => UpdateProperty(ref this._isMask, value);
        }

        public event Func<HTuple, List<HDrawObj>, HImage, bool, Object> DrawObjChangedEvent;
        // 定义依赖属性
        public static readonly DependencyProperty SaveROIPathProperty = DependencyProperty.Register("SaveROIPath", typeof(string), typeof(DrawingObjectsWPF), new PropertyMetadata());

        public string SaveROIPath
        {
            get => (string)GetValue(SaveROIPathProperty);
            set => SetValue(SaveROIPathProperty, value);
        }

        public DrawingObjectsWPF()
        {
            InitializeComponent();


            this.DataContext = this;
            this.Loaded += DrawingObjectsWPF_Loaded;
            hdev_export = new HDevelopExport();
            // On Windows HALCON cannot automatically return floating licenses, so
            // explicitly return the license in a ProcessExit event handler.
            AppDomain.CurrentDomain.ProcessExit +=
                (sender, eventArgs) => HOperatorSet.SetSystem("return_license", "true");
        }

        // Store a HTuple containing the handle of the HWindow controlled by
        // hSmartWindowControlWPF1, as we will need this fairly often down below.
        private HTuple mWindowID;

        public HTuple DrawingWindowID => hSmartWindowControlWPF1.HalconWindow;
        public HWindow HWindow => hSmartWindowControlWPF1.HalconWindow;
        public HSmartWindowControlWPF HSmartWindowControl => hSmartWindowControlWPF1;

        private void DrawingObjectsWPF_Loaded(object sender, RoutedEventArgs e)
        {
            //Geometry geometry = null;

            //geometry = GetResource<Geometry>("/Mars.SP.WPFResocuce;component/ResourceDictionary.xaml", "Rectangle");
            //for (int i = 0; i < 10; i++)
            //{
            //    toolItems.Add(new ToolItem() { DisplayName = i.ToString(), Geometry = geometry });
            //}

            mWindowID = new HTuple(hSmartWindowControlWPF1.HalconWindow);

            HTuple width, height;
            if (image != null && image.IsInitialized())
            {
                HOperatorSet.GetImageSize(image, out width, out height);
                //hSmartWindowControlWPF1.HalconWindow.SetPart(0.0, 0.0, height - 1, width - 1);
                hSmartWindowControlWPF1.HalconWindow?.DispObj(image);
                hSmartWindowControlWPF1.SetFullImagePart();
            }
        }

        public ObservableCollection<ToolItem> toolItems { get; set; } = new ObservableCollection<ToolItem>();
        private void HSmartWindowControl_HMouseDoubleClick(object sender, HalconDotNet.HSmartWindowControlWPF.HMouseEventArgsWPF e)
        {

        }

        private void ToolListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //"pack://application:,,,/ZH.Vision.Resources;component/Resources/Image/PickIcon/angle.png"


        }

        public T GetResource<T>(string uri, string key) where T : class
        {
            foreach (ResourceDictionary rd in System.Windows.Application.Current.Resources.MergedDictionaries)
            {
                if (rd.Source == new Uri(uri, UriKind.RelativeOrAbsolute))
                    return rd[key] as T;
            }
            return default;
        }

        private void Rectangle_MouseDown(object sender, MouseButtonEventArgs e)
        {
            // Add new rectangle1 drawing object.

            try
            {
                AddNewRectangle1();
            }
            catch (Exception)
            {


            }
        }

        public void AddNewRectangle1(HRectangle1 hDrawObj = null)
        {
            HTuple draw_id;
            if (this.IsOneObject) this.ClearAllObjects();
            if (hDrawObj == null)
                hDrawObj = new HRectangle1() { row1 = 100, column1 = 100, row2 = 200, column2 = 200 };
            hdev_export.add_new_drawing_object(hDrawObj, mWindowID, out draw_id);
            SetCallbacks(hDrawObj);
        }

        private void Rectangle2_MouseDown(object sender, MouseButtonEventArgs e)
        {
            // Add new rectangle2 drawing object.
            try
            {
                AddNewRectangle2();
            }
            catch (Exception)
            {


            }
        }

        public void AddNewRectangle2(HRectangle2 hDrawObj = null)
        {
            HTuple draw_id;
            if (this.IsOneObject) this.ClearAllObjects();
            if (hDrawObj == null)
                hDrawObj = new HRectangle2() { row = 200, column = 200, phi = Math.PI / 2.0, length1 = 100, length2 = 100 };
            hdev_export.add_new_drawing_object(hDrawObj, mWindowID, out draw_id);
            SetCallbacks(hDrawObj);
        }

        private void Circle_MouseDown(object sender, MouseButtonEventArgs e)
        {
            // Add new circle drawing object.
            try
            {
                AddNewCircle();
            }
            catch (Exception)
            {


            }
        }

        public void AddNewCircle(HCircle hDrawObj = null)
        {
            if (this.IsOneObject) this.ClearAllObjects();
            HTuple draw_id;
            if (hDrawObj == null)
                hDrawObj = new HCircle() { row = 200, column = 200, radius = 120 };
            hdev_export.add_new_drawing_object(hDrawObj, mWindowID, out draw_id);
            SetCallbacks(hDrawObj);
        }

        private void Ellipse_MouseDown(object sender, MouseButtonEventArgs e)
        {
            // Add new ellipse drawing object.
            try
            {
                AddNewEllipse();
            }
            catch (Exception)
            {


            }

        }

        public void AddNewEllipse(HEllipse hDrawObj = null)
        {
            if (this.IsOneObject) this.ClearAllObjects();
            HTuple draw_id;
            if (hDrawObj == null)
                hDrawObj = new HEllipse() { row = 200, column = 200, phi = 0, radius1 = 100, radius2 = 60 };
            hdev_export.add_new_drawing_object(hDrawObj, mWindowID, out draw_id);
            SetCallbacks(hDrawObj);
        }

        private void Polygon_MouseDown(object sender, MouseButtonEventArgs e)
        {

        }

        public event Action<HDrawObj> AddDrawObjEvent;
        private void SetCallbacks(HDrawObj hDrawObj)
        {
            // Set callbacks for all relevant interactions.
            IntPtr ptr = Marshal.GetFunctionPointerForDelegate(cb);
            HOperatorSet.SetDrawingObjectCallback(hDrawObj.DrawID, "on_resize", ptr);
            HOperatorSet.SetDrawingObjectCallback(hDrawObj.DrawID, "on_drag", ptr);
            HOperatorSet.SetDrawingObjectCallback(hDrawObj.DrawID, "on_attach", ptr);
            HOperatorSet.SetDrawingObjectCallback(hDrawObj.DrawID, "on_select", ptr);
            lock (image_lock)
            {
                HOperatorSet.AttachDrawingObjectToWindow(mWindowID, hDrawObj.DrawID);
            }
            this.AddDrawObj(hDrawObj.DrawID, hDrawObj);
            this.AddDrawObjEvent?.Invoke(hDrawObj);
        }

        private HDrawObj AddDrawObj(HTuple draw_id, HDrawObj draw_obj)
        {
            if (draw_obj != null)
            {
                if (this.IsOneObject) this.hDrawObjs.Clear();
                draw_obj.EDrawOperateType = this.IsMask ? EDrawOperateType.Sub : EDrawOperateType.Add;
                if (this.IsMask)
                {
                    HOperatorSet.SetDrawingObjectParams(draw_id, "color", "red");
                }
                else
                {
                    HOperatorSet.SetDrawingObjectParams(draw_id, "color", "green");
                }

                if (!this.hDrawObjs.Contains(draw_obj))
                    this.hDrawObjs.Add(draw_obj);
            }

            return draw_obj;
        }

        private HDrawObj AddDrawObj(HTuple draw_id, HDrawObj draw_obj, string color)
        {
            if (draw_obj != null)
            {
                if (this.IsOneObject) this.hDrawObjs.Clear();
                draw_obj.EDrawOperateType = this.IsMask ? EDrawOperateType.Sub : EDrawOperateType.Add;
                if (this.IsMask)
                {
                    HOperatorSet.SetDrawingObjectParams(draw_id, "color", "red");
                }
                else
                {
                    HOperatorSet.SetDrawingObjectParams(draw_id, "color", "green");
                }

                if (!this.hDrawObjs.Contains(draw_obj))
                    this.hDrawObjs.Add(draw_obj);
            }

            return draw_obj;
        }


        private void OnClearAllObjects_Click(object sender, RoutedEventArgs e)
        {
            lock (image_lock)
            {
                foreach (var dobj in hDrawObjs)
                {
                    HOperatorSet.DetachDrawingObjectFromWindow(this.DrawingWindowID, dobj.DrawID);
                }

                hDrawObjs.Clear();
            }
            hSmartWindowControlWPF1.HalconWindow.ClearWindow();
        }

        public event Action<HDrawObj> DelCurrentObjectEvent;
        public void DelCurrentObject()
        {
            if (this.hDrawingObject != null)
            {
                hDrawObjs.Remove(this.hDrawingObject);
                this.DelCurrentObjectEvent?.Invoke(this.hDrawingObject);
                HOperatorSet.DetachDrawingObjectFromWindow(this.DrawingWindowID, this.hDrawingObject.DrawID);
            }
        }
        public void ClearAllObjects()
        {
            try
            {
                lock (image_lock)
                {
                    foreach (var dobj in hDrawObjs)
                    {
                        if (dobj != null)
                            HOperatorSet.DetachDrawingObjectFromWindow(this.DrawingWindowID, dobj.DrawID);
                    }
                    hDrawObjs.Clear();
                }
                //hSmartWindowControlWPF1.HalconWindow.ClearWindow();
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                hDrawObjs.Clear();
            }

        }

        public void ClearShowObjects()
        {
            try
            {
                lock (image_lock)
                {
                    foreach (var dobj in hDrawObjs)
                    {
                        if (dobj != null)
                            HOperatorSet.DetachDrawingObjectFromWindow(this.DrawingWindowID, dobj.DrawID);
                        // HOperatorSet.ClearDrawingObject(dobj.DrawID);
                    }
                }
                //hSmartWindowControlWPF1.HalconWindow.ClearWindow();
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
            }

        }


        private void hSmartWindowControlWPF1_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {

        }

        public HDrawObj hDrawingObject;
        protected void DisplayCallback(IntPtr draw_id, IntPtr window_handle, string type)
        {
            // On callback, process and display image. Note that starting with HALCON 18.05, we must wrap
            // draw_id in a HHandle so that it is correctly treated like a handle when calling back into
            // HALCON.
            this.background_image = image?.Clone();
            lock (image_lock)
            {
                hDrawingObject = hDrawObjs.FirstOrDefault(o => o.DrawID.O.ToString() == new HHandle(draw_id).ToString());

                hdev_export.process_image(background_image, out ho_EdgeAmplitude, mWindowID, new HHandle(draw_id), hDrawingObject);

            }
            // You need to switch to the UI thread to display the results.
            Dispatcher.BeginInvoke(display_results_delegate);
        }

        private void hSmartWindowControlWPF1_HInitWindow(object sender, EventArgs e)
        {
            // Initialize window:
            // - Read and attach background image.
            // - Initialize display results delegate function.
            // - Initialize callbacks.
            hdev_export.hv_ExpDefaultWinHandle = hSmartWindowControlWPF1.HalconWindow;

            if (image != null) hSmartWindowControlWPF1.HalconWindow.AttachBackgroundToWindow(image);
            display_results_delegate = new DisplayResultsDelegate(() =>
            {
                lock (image_lock)
                {
                    if (ho_EdgeAmplitude != null)
                        hdev_export.display_results(ho_EdgeAmplitude, hDrawingObject);
                }
            });
            cb = new HDrawingObject.HDrawingObjectCallback(DisplayCallback);
        }

        public void SetImg()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "*.bmp|*.bmp";
            if ((bool)openFileDialog.ShowDialog())
            {
                SetImg(openFileDialog.FileName);
            }
        }

        private void ShowImg(HImage image)
        {
            if (image != null && image.IsInitialized())
            {
                hSmartWindowControlWPF1.HalconWindow?.DispObj(image);
                hSmartWindowControlWPF1.SetFullImagePart();
                hSmartWindowControlWPF1.HalconWindow?.AttachBackgroundToWindow(image);
            }
        }

        public void SetImg(string path)
        {
            this.image = new HImage(path);
            ShowImg(image);
        }

        public void SetImg(HImage image)
        {
            this.image = image;
            ShowImg(image);
        }

        private void AddImg_Btn_Click(object sender, RoutedEventArgs e)
        {
            this.SetImg();
        }

        private void hSmartWindowControlWPF1_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            RefershModelObj();
        }

        public void RefershModelObj(bool isdetermineShapeParameter = true)
        {
            var result = DrawObjChangedEvent?.Invoke(this.mWindowID, this.hDrawObjs, this.image, isdetermineShapeParameter);
            ho_EdgeAmplitude = (HObject)result;
            // You need to switch to the UI thread to display the results.
            Dispatcher.BeginInvoke(display_results_delegate);
        }

        private void Import_Btn_Click(object sender, RoutedEventArgs e)
        {
            this.hDrawObjs = SerializeHelper.Load(typeof(List<HDrawObj>), "D://DrawPbjs") as List<HDrawObj>;
            for (int i = 0; i < hDrawObjs.Count; i++)
            {
                var item = hDrawObjs[i];
                hdev_export.add_new_drawing_object(item, mWindowID, out item.DrawID);
                SetCallbacks(item);
            }

        }


        private void Output_Btn_Click(object sender, RoutedEventArgs e)
        {
            SerializeHelper.Save(this.hDrawObjs, "D://DrawPbjs");
        }

        public void SetHDrawObjs(HDrawObjList hDrawObjList)
        {
            if (this.DrawingWindowID == null || string.IsNullOrEmpty(this.DrawingWindowID.H.ToString())) return;
            for (int i = 0; i < this.hDrawObjs.Count; i++)
            {
                var item = this.hDrawObjs[i];
                HOperatorSet.DetachDrawingObjectFromWindow(this.DrawingWindowID, item.DrawID);
                //HOperatorSet.ClearDrawingObject(item.DrawID);
            }

            this.hDrawObjs.Clear();
            HOperatorSet.ClearWindow(DrawingWindowID);
            this.ShowImg(this.image);
            for (int i = 0; i < hDrawObjList.HDrawObjs.Count; i++)
            {
                var item = hDrawObjList.HDrawObjs[i];
                hdev_export.add_new_drawing_object(item, mWindowID, out item.DrawID);
                SetCallbacks(item);
            }
        }

        private void Del_MeueItem_Click(object sender, RoutedEventArgs e)
        {
            this.DelCurrentObject();
        }
    }


    public delegate void DisplayResultsDelegate();

    public class ToolItem
    {
        public ToolItem() { }
        public string DisplayName { get; set; }
        public string Description { get; set; }
        public Geometry Geometry { get; set; }

        public event Action Click;
    }
}
