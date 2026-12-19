using HalconDotNet;
using HandyControl.Controls;
using Mars.SP.HardWare;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using Mars.SP.Vision.Halcon;
using Mars.SP.Vision.TwoDView;
using System;
using System.Collections.Generic;
using System.Linq;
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
using System.Xml.Linq;

namespace Mars.SP.Machine
{
    public class PlanenessInspectionModuleView : DemoUIBaseG<PlanenessInspectionModule>
    {
    }

    /// <summary>
    /// PlanenessInspectionModuleDemoView.xaml 的交互逻辑
    /// </summary>
    public partial class PlanenessInspectionModuleDemoView 
    {
        private HWindow _2DWindow => this.Camera3DView._2DWindow;
        private HWindow _3DWidow => this.Camera3DView._3DWindow;
        private HWindow DrawIOWindow => this.DrawingObj.HWindow;
        public PlanenessInspectionModuleDemoView()
        {
            Application.Current.Resources.MergedDictionaries.Clear();
            Application.Current.Resources.MergedDictionaries.Add(
                new ResourceDictionary { Source = new Uri("/Mars.SP.WPFResocuce;component/ResourceDictionary.xaml", UriKind.Relative) });
            Application.Current.Resources.MergedDictionaries.Add(
                new ResourceDictionary { Source = new Uri("/Mars.SP.MControl.WPFControlLibrary;component/Themes/Generic.xaml", UriKind.Relative) });
            InitializeComponent();
        }

        public PlanenessInspectionModuleDemoView(PlanenessInspectionModule module):this() 
        {
            this._module = module;
            this.Module = module;
            this.DrawingObj.DelCurrentObjectEvent += DrawingObj_DelCurrentObjectEvent;
            this.DrawingObj.AddDrawObjEvent += DrawingObj_AddDrawObjEvent;
            this._module.HDrawRoIListSelectedChangeEvent += _module_HDrawRoIListSelectedChangeEvent;
            this._module.ShowCamWindowEvent += _module_ShowCamWindowEvent;


        }

        private void DrawingObj_AddDrawObjEvent(HDrawObj obj)
        {
           this._module.CurrentROI.HDrawObjs.Add(obj);
        }

        private void DrawingObj_DelCurrentObjectEvent(HDrawObj obj)
        {
           this._module.DelHDrawObj(obj);
        }

        private void _module_ShowCamWindowEvent()
        {
            this.SetHwindow();
        }

        private void _module_HDrawRoIListSelectedChangeEvent(Vision.TwoDView.HDrawObjList obj,HObject hObject)
        {
            try
            {
                this.DrawingObj.AddDrawObjEvent -= DrawingObj_AddDrawObjEvent;
                this.SetHwindow();
                HObject imageGray;
                HOperatorSet.GenEmptyObj(out  imageGray);
                this._mHalcon.ImgRealToByte(-100, 100, hObject, out imageGray);
                this.DrawingObj.SetImg(new HImage(imageGray));
                this.DrawingObj.SetHDrawObjs(obj);
                this.DrawingObj.AddDrawObjEvent += DrawingObj_AddDrawObjEvent;

            }
            catch (Exception ex)
            {
                
            }
         
        }

        private void Refresh_DataBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                if (this._module.ScanProductNum.Value != this._module.LineMeasureLaserItemDataList.Count)
                {
                    this._module.LineMeasureLaserItemDataList.Clear();
                    for (int i = 0; i < this._module.ScanProductNum.Value; i++)
                    {
                        this._module.LineMeasureLaserItemDataList.Add(new LineMeasureLaserItemData()
                        {
                            Name = $"产品{i + 1}"
                        });
                    }
                }
            });
        }


        private void Show2DMenuItem_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                int width = this._module.CurrentItemData.Head._width;
                int height = this._module.CurrentItemData.Head._height;

                this.Show2DImg(DrawIOWindow, this._module.CurrentItemData.ho_HightImg, width, height, out HObject img);
                this.DrawingObj.HSmartWindowControl.SetFullImagePart(new HImage(img));
            });

        }

        private void Show3DRetractMenuItem_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                this.SetHwindow();
                this.Camera3DView.ho_ImageHeight = this._module.CurrentItemData.ho_HightImg;
                this.Camera3DView._height = this._module.CurrentItemData.Head._height;
                this.Camera3DView._width = this._module.CurrentItemData.Head._width;
                this.Camera3DView._resolutionX = this._module.CurrentItemData.Head._resolutionX;
                this.Camera3DView._resolutionY = this._module.CurrentItemData.Head._resolutionY;
                this.Camera3DView.ShowAndTrasfer3D(0, 0, 0);
            });
        }

        private void CalculatePlanenessMenuItem_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                this._module.CalculateCurrentProductPlaneness();
            });

        }

        private MHalcon _mHalcon = new MHalcon();
        private void Show2DImg(HWindow hWindow, HObject hObject, int width, int height,out HObject imageGray)
        {
            this.SetHwindow();
            HOperatorSet.GenEmptyObj(out imageGray);

            try
            {
                hWindow.ClearWindow();
                HOperatorSet.SetSystem("width", width);
                HOperatorSet.SetSystem("height", height);
                this.WindowControl_Resize(hWindow, width, height);
                //if (HOperatorSet.IsGrayImage())
                {
                    this._mHalcon.ImgRealToByte(-100, 100, hObject, out imageGray);
                    hWindow.DispObj(imageGray);
                }
                //else
                //    hWindow.DispObj(hObject);
            }
            catch (Exception ex)
            {

            }
            finally
            {
                //imageGray.Dispose();
            }

        }

        private void WindowControl_Resize(HWindow hWindow, int width, int height)
        {
            //获取窗口控件的宽度和高度
            int windowWidth = (int)this.DrawingObj.Width;
            int windowHeight = (int)DrawingObj.Height;

            //计算图像和窗口的宽高比
            double windowAspectRatio = (double)windowWidth / windowHeight;
            double imageAspectRatio = (double)width / height;

            // 根据宽高比计算显示区域，确保图像比例不变
            int partWidth, partHeight;
            if (imageAspectRatio > windowAspectRatio)
            {
                //图像更宽，限制宽度，调整高度
                partWidth = width;
                partHeight = (int)(width / windowAspectRatio);
            }
            else
            {
                //图像更高，限制高度，调整宽度
                partHeight = height;
                partWidth = (int)(height * windowAspectRatio);
            }

            //设置Halcon窗口的显示区域，使其包含完整图像的居中部分
            int partOffsetX = (partWidth - width) / 2;
            int partOffsetY = (partHeight - height) / 2;
            HOperatorSet.SetPart(hWindow, -partOffsetY, -partOffsetX, partHeight - partOffsetY - 1, partWidth - partOffsetX - 1);
        }

        private void GetRectCenterByModelAndLineParamSetView_CreateModelHandler(object sender, RoutedEventArgs e)
        {
            try
            {
                this._mHalcon.ImgRealToByte(-100, 100, this._module.CurrentItemData.ho_HightImg, out HObject imageGray);
                this._module.CurrentImage = new HImage(imageGray);
            }
            catch (Exception ex)
            {
                MessageBoxHelper.ShowError(ex.Message);
            }
        }

        private void SetHwindow()
        {
            //if (this.DrawingObj?.HSmartWindowControl == null|| this.DrawingObj.HWindow==null) return;
            //int width = 3200;
            //int height = 7000;
            //this.DrawingObj.HSmartWindowControl.WindowSize = new System.Windows.Size(width, height);
            //this.DrawingObj.HSmartWindowControl.HImagePart = new System.Windows.Rect(0, 0, width - 1, height - 1);
            //this.DrawingObj.HSmartWindowControl.SetFullImagePart();
            //HOperatorSet.SetPart(this.DrawingObj.HWindow, 0, 0, height, width);
            if (this._module == null) return;
            this._module.HalconDrawObjWindow = this.DrawingObj.HWindow;
            this._module.Halcon3DWindow = this._3DWidow;
        }

        private void ShowAll_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                this.SetHwindow();
                HObject imageGray;
                HObject hObject = this._module.CurrentItemData.ho_HightImg;
                HOperatorSet.GenEmptyObj(out imageGray);
                this._mHalcon.ImgRealToByte(-100, 100, hObject, out imageGray);
                this.DrawingObj.SetImg(new HImage(imageGray));
                HDrawObjList hDrawObjList = new HDrawObjList();
                hDrawObjList.HDrawObjs.AddRange(this._module.PlaneDrawObjList.HDrawObjs);
                hDrawObjList.HDrawObjs.AddRange(this._module.TargetDrawObjList.HDrawObjs);
                this.DrawingObj.SetHDrawObjs(hDrawObjList);

            });
        }

        private void ShowTansObj_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                this.SetHwindow();
                HObject imageGray;
                HObject hObject = this._module.CurrentItemData.ho_HightImg;
                HOperatorSet.GenEmptyObj(out imageGray);
                this._mHalcon.ImgRealToByte(-100, 100, hObject, out imageGray);
                this.DrawingObj.SetImg(new HImage(imageGray));
                HDrawObjList hDrawObjList = new HDrawObjList();
                hDrawObjList.HDrawObjs.AddRange(this._module.PlaneDrawObjList.TransHDrawObjs);
                hDrawObjList.HDrawObjs.AddRange(this._module.TargetDrawObjList.TransHDrawObjs);
                this.DrawingObj.SetHDrawObjs(hDrawObjList);
            });
        }

        private void DrawObjsClear_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                this.DrawingObj.ClearShowObjects();
            });
        }

        private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            this.SetHwindow();
        }

        private void SaveData_Btn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                StationManager.Instance.Save();
            });
        }
    }
}
