using HalconDotNet;
using HandyControl.Controls;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using Mars.SP.Vision.Core;
using Microsoft.Win32;
using Prism.Dialogs;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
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

namespace Mars.SP.Vision.TwoDView
{
    /// <summary>
    /// HalconModelView.xaml 的交互逻辑
    /// </summary>
    public partial class HalconModelView
    {
        public HalconModelView()
        {
            InitializeComponent();

            this.DataContext = this;
            this.Loaded += HalconModelView_Loaded;
        }

        public CreateModelParameter CreateModelParameter { get; set; } = new CreateModelParameter();

        public FindModelParameter FindModelParameter { get; set; } = new FindModelParameter();

        public List<ModelResult> ModelResults { get; set; } = new List<ModelResult>();

        public ParamDataItenNum ParamDataItenNum { get; set; } = new ParamDataItenNum() { DecimalPlaces = 2, Value = 20, Label = "test" };

        private string _modelResultMessage = string.Empty;
        public string ModelResultMessage
        {
            get { return _modelResultMessage; }
            set { UpdateProperty(ref _modelResultMessage, value); }
        }


        /// <summary>
        /// Region of interest defined by the sum of
        /// the positive and negative ROIs
        /// </summary>
        private HRegion mROIModel;

        /// <summary>
        /// Region obtained by summing up all negative 
        /// and positive ROI objects from the ROIList 
        /// </summary>
        public HRegion ModelROI;

        /// <summary>Training image with full domain</summary>
        public HImage oImage;

        /// <summary> 
        /// The model image is the training image with  
        /// a domain reduced by the region mROIModel
        /// </summary>
        private HImage mImage;

        /// <summary> 
        /// Test image in which the model is searched.
        /// </summary>
		private HImage tImage;

        private HXLD ModelContour;

        private HImage PyramidImages;
        private HRegion PyramidROIs;
        private int currentImgLevel = 1;    //mNumLevel
        private int maxPyramidLevel = 6;
        private HHomMat2D homSc2D = new HHomMat2D();
        HTuple hv_DrawID = new HTuple(), hv_ModelID = new HTuple();
        HObject ho_TemplateImage, ho_ModelContours, ho_TransContours, ho_ModelRegion;
        HTuple hv_ModelRegionArea = new HTuple(), hv_RefRow = new HTuple();
        HTuple hv_RefColumn = new HTuple(), hv_HomMat2D = new HTuple();
        HTuple hv_MatchResultID = new HTuple(), hv_NumMatchResult = new HTuple();
        HTuple hv_I = new HTuple(), hv_Row = new HTuple(), hv_Column = new HTuple();
        HTuple hv_Angle = new HTuple(), hv_ScaleRow = new HTuple();
        HTuple hv_ScaleColumn = new HTuple(), hv_Score = new HTuple();

        HObject ho_MatchContour = null;
        HObject ho_MatchContours = null;

        bool isCreateModel = false;
        bool isCreateModelSuccess = false;
        bool isFindModel = false;
        public string SavePath = string.Empty;
        public List<double> Scores = new List<double>();

        private List<HDrawObj> drawObjs = new List<HDrawObj>();
        private void HalconModelView_Loaded(object sender, RoutedEventArgs e)
        {
            this.MDrawingObjectsWPF.DrawObjChangedEvent += MDrawingObjectsWPF_DrawObjChangedEvent;
            HOperatorSet.GenEmptyObj(out ho_ModelRegion);
            HOperatorSet.GenEmptyObj(out ho_TemplateImage);
            HOperatorSet.GenEmptyObj(out ho_ModelContours);
            HOperatorSet.GenEmptyObj(out ho_TransContours);
            HOperatorSet.GenEmptyObj(out ho_MatchContour);
            HOperatorSet.GenEmptyObj(out ho_MatchContours);
            CreateModelParameter.min_size.ValueChanged += Min_size_ValueChanged;
            CreateModelParameter.contrast_low.ValueChanged += Contrast_low_ValueChanged; ;
            CreateModelParameter.contrast_high.ValueChanged += Contrast_high_ValueChanged;
            CreateModelParameter.num_levels.ValueChanged += Num_levels_ValueChanged;
            CreateModelParameter.IsAutoContrastChangedEvent += CreateModelParameter_IsAutoContrastChangedEvent;
            CreateModelParameter.IsAutoMinSizeChangedEvent += CreateModelParameter_IsAutoMinSizeChangedEvent;
            CreateModelParameter.IsAutoNumLevelsChangedEvent += CreateModelParameter_IsAutoNumLevelsChangedEvent;
            CreateModelParameter.IsBondingScaleChangedEvent += CreateModelParameter_IsBondingScaleChangedEvent;
        }

        private void CreateModelParameter_IsBondingScaleChangedEvent(bool obj)
        {
            if (obj)
            {
                CreateModelParameter.scale_column_min.Value = CreateModelParameter.scale_row_min.Value;
                CreateModelParameter.scale_column_max.Value = CreateModelParameter.scale_row_max.Value;
            }      
        }

        private void CreateModelParameter_IsAutoNumLevelsChangedEvent(bool obj)
        {
            if (obj)
            {
                this.MDrawingObjectsWPF.RefershModelObj();
            }
        }

        private void CreateModelParameter_IsAutoMinSizeChangedEvent(bool obj)
        {
            if (obj)
            {
                this.MDrawingObjectsWPF.RefershModelObj();
            }
        }

      

        bool IsAutoContrastChanged = false;
        private void CreateModelParameter_IsAutoContrastChangedEvent(bool obj)
        {
            if (obj)
            {
                this.MDrawingObjectsWPF.RefershModelObj();
            }
        }

        private void Contrast_high_ValueChanged(int obj)
        {
            if (!DrawObjChanged)
            {
                this.MDrawingObjectsWPF.RefershModelObj(false);
            }
        }

        private void Contrast_low_ValueChanged(int obj)
        {
            if (!DrawObjChanged)
                this.MDrawingObjectsWPF.RefershModelObj(false);
        }

        private void Min_size_ValueChanged(int obj)
        {
            if (!DrawObjChanged)
                this.MDrawingObjectsWPF.RefershModelObj(false);
        }

        private void Num_levels_ValueChanged(int obj)
        {
            if (!DrawObjChanged)
                this.MDrawingObjectsWPF.RefershModelObj(false);
        }

        private bool DrawObjChanged = false;
        private object MDrawingObjectsWPF_DrawObjChangedEvent(HalconDotNet.HTuple arg1, List<HDrawObj> arg2, HalconDotNet.HImage arg3, bool isdetermineShapeParameter)
        {
            //throw new NotImplementedException();
            try
            {
                DrawObjChanged = true;
                drawObjs = arg2;
                if (isCreateModel)
                {
                    isCreateModel = false;
                    return ho_TransContours;
                }

                if (isFindModel)
                {
                    isFindModel = false;
                    return ho_MatchContours;
                }
                defineModelROI(arg2);
                setModelROI(ModelROI);
                if (isdetermineShapeParameter) determineShapeParameter();
                inspectShapeModel();
                ModelContour = getModelContour();
                DrawObjChanged = false;
                //HOperatorSet.TrainGenericShapeModel(mImage, hv_ModelID);
                //HOperatorSet.GetShapeModelContours(out ho_ModelContours, hv_ModelID, 1);
                ////
                ////Matching 01: Support for displaying the model
                ////Matching 01: Get the reference position
                //HOperatorSet.AreaCenter(ModelROI, out hv_ModelRegionArea, out hv_RefRow,
                //    out hv_RefColumn);
                //hv_HomMat2D.Dispose();
                //HOperatorSet.VectorAngleToRigid(0, 0, 0, hv_RefRow, hv_RefColumn, 0, out hv_HomMat2D);
                //ho_TransContours.Dispose();
                //HOperatorSet.AffineTransContourXld(ho_ModelContours, out ho_TransContours, hv_HomMat2D);
               
            }
            catch (Exception)
            {
                //throw;
            }
            oImage = arg3;

            //return ho_TransContours;
            return ModelContour;
        }

        private void CreateModelBtn_Click(object sender, RoutedEventArgs e)
        {
            this.CreateModel();
            this.MDrawingObjectsWPF.RefershModelObj();
        }

        private void SaveModelBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!isCreateModelSuccess && hv_ModelID == null || hv_ModelID.Length == 0)
            {
                MessageBoxHelper.ShowMessage("请先创建模板！");
                return;
            }

            if (string.IsNullOrEmpty(this.SavePath))
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "*.shm|*.shm";
                string files;

                if ((bool)saveFileDialog.ShowDialog())
                {
                    files = saveFileDialog.FileName;

                    if (!files.EndsWith(".shm") && !files.EndsWith(".SHM"))
                        files += ".shm";
                    this.SavePath = files;
                }
            }

            try
            {
                if (!string.IsNullOrEmpty(this.SavePath))
                    HOperatorSet.WriteShapeModel(this.hv_ModelID, this.SavePath);
            }
            catch (Exception ex)
            {
                MessageBoxHelper.ShowError(ex.Message);
            }


        }

        private void contrast_highParamView_ManualOperateChangeValue(object sender, RoutedEventArgs e)
        {
            this.CreateModelParameter.IsAutoContrast = false;
            this.MDrawingObjectsWPF.RefershModelObj();
        }

        private void min_sizeParamView_ManualOperateChangeValue(object sender, RoutedEventArgs e)
        {
            this.CreateModelParameter.IsAutoMinSize = false;
            this.MDrawingObjectsWPF.RefershModelObj();
        }

        private void num_levelsParamView_ManualOperateChangeValue(object sender, RoutedEventArgs e)
        {
            this.CreateModelParameter.IsAutoNumLevels = false;
            this.MDrawingObjectsWPF.RefershModelObj();
        }

        private void FindModelBtn_Click(object sender, RoutedEventArgs e)
        {
            FindModel();
            this.MDrawingObjectsWPF.RefershModelObj();
        }

        /// <summary>
        /// Calculates the ModelROI region for all objects contained 
        /// in ROIList, by adding and subtracting the positive and 
        /// negative ROI objects.
        /// </summary>
        public bool defineModelROI(List<HDrawObj> hDrawObjs)
        {
            HRegion tmpAdd, tmpDiff, tmp;
            double row, col;

            if (hDrawObjs == null || hDrawObjs.Count == 0)
                return false;

            tmpAdd = new HRegion();
            tmpDiff = new HRegion();
            tmpAdd.GenEmptyRegion();
            tmpDiff.GenEmptyRegion();

            for (int i = 0; i < hDrawObjs.Count; i++)
            {
                if (hDrawObjs[i] != null)
                {
                    switch (hDrawObjs[i].EDrawOperateType)
                    {
                        case EDrawOperateType.Add:
                            tmp = new HRegion(hDrawObjs[i].GetDrawHObject);
                            tmpAdd = tmp.Union2(tmpAdd);
                            break;
                        case EDrawOperateType.Sub:
                            tmp = new HRegion(hDrawObjs[i].GetDrawHObject);
                            tmpDiff = tmp.Union2(tmpDiff);
                            break;
                        default:
                            break;
                    }//end of switch
                }
               
            }//end of for

            ModelROI = null;

            if (tmpAdd.AreaCenter(out row, out col) > 0)
            {
                tmp = tmpAdd.Difference(tmpDiff);
                if (tmp.AreaCenter(out row, out col) > 0)
                    ModelROI = tmp;
            }

            //in case the set of positiv and negative ROIs dissolve 
            if (ModelROI == null || hDrawObjs.Count == 0)
                return false;

            return true;
        }

        /// <summary>
        /// Compute the model image and the model contour for the applied ROI.
        /// </summary>
        public void setModelROI(HRegion roi)
        {
            mROIModel = roi;
            PyramidROIs = null;
            //createNewModelID = true;

            if (mROIModel == null)
            {
                mImage = null;
                return;
            }

            mImage = oImage?.ReduceDomain(mROIModel);

            //determineStepRanges();

            //if (parameterSet.isOnAuto())
            //    determineShapeParameter();

        }

        /// <summary>
        /// Creates the model contour.
        /// </summary>
		public void inspectShapeModel()
        {
            HRegion tmpReg;
            HImage tmpImg;

            if (mImage == null)
            {
                //NotifyIconObserver(MatchingAssistant.ERR_NO_MODEL_DEFINED);
                return;
            }

            PyramidImages = oImage.InspectShapeModel(out tmpReg,
                                                     (int)maxPyramidLevel,
                                                      CreateModelParameter.contrast_low.Value);
            tmpImg = mImage.InspectShapeModel(out PyramidROIs,
                                              (int)maxPyramidLevel,
                                              new HTuple(CreateModelParameter.contrast_low.Value).TupleConcat(new HTuple(CreateModelParameter.contrast_high.Value).TupleConcat( new HTuple(CreateModelParameter.min_size.Value))));

        }

        /// <summary>
        /// Gets the model for the current image level
        /// </summary>
        public HXLD getModelContour()
        {
            if (PyramidROIs == null)
                return null;

            homSc2D.HomMat2dIdentity();

            return ((PyramidROIs.SelectObj(currentImgLevel)).
                                           GenContourRegionXld("center")).
                                           AffineTransContourXld(homSc2D);
        }

        /// <summary>
        /// Determines the values for the matching parameters
        /// contained in the auto-list automatically.
        /// </summary>
        public void determineShapeParameter()
        {
            HTuple paramValue = new HTuple();
            HTuple paramList = new HTuple();

            if (mImage == null)
            {
                return;
            }

            try
            {
                paramList = mImage.DetermineShapeModelParams(this.CreateModelParameter.IsAutoNumLevels ? new HTuple("auto") : new HTuple(this.CreateModelParameter.IsAutoNumLevels),
                                                             (double)-Math.PI,
                                                             (double)(Math.PI * 2),
                                                             new HTuple(CreateModelParameter.scale_row_min.Value),
                                                             new HTuple(CreateModelParameter.scale_row_max.Value),
                                                            "none",
                                                             CreateModelParameter.metric.ToString(),
                                                             this.CreateModelParameter.IsAutoContrast ? new HTuple("auto") : new HTuple(CreateModelParameter.contrast_high.Value - CreateModelParameter.contrast_low.Value),
                                                             this.CreateModelParameter.IsAutoContrast ? new HTuple("auto") : new HTuple(CreateModelParameter.contrast_low.Value),
                                                             new HTuple("all"),
                                                             out paramValue);

                if (paramValue.Length == 8)
                {
                    if (this.CreateModelParameter.IsAutoNumLevels) CreateModelParameter.num_levels.Value = (int)paramValue[0];
                    if (this.CreateModelParameter.IsAutoContrast)
                    {
                        CreateModelParameter.contrast_low.Value = (int)paramValue[4];
                        CreateModelParameter.contrast_high.Value = (int)paramValue[5];
                        CreateModelParameter.min_contrast.Value = (int)paramValue[7];
                    }

                    if (this.CreateModelParameter.IsAutoMinSize) CreateModelParameter.min_size.Value = (int)paramValue[6];
                }
                
            }
            catch (HOperatorException e)
            {
                
                return;
            }

         
        }

        private bool CheckCreateShapeInputOK()
        {
            bool rtn = true;
            if (oImage == null)
            {
                rtn = false;
                MessageBoxHelper.ShowMessage("未输入图片！");
            }
            if (this.drawObjs == null || this.drawObjs.Count == 0)
            {
                rtn = false;
                MessageBoxHelper.ShowMessage("未绘制ROI！");
            }


            return rtn;
        }

        public void CreateModel()
        {
            try
            {
                isCreateModel = true;
               
                hv_ModelID.Dispose();
                HOperatorSet.CreateGenericShapeModel(out hv_ModelID);
                //Matching 01: set the model parameters

                if (!CheckCreateShapeInputOK()) return;


                if (!this.CreateModelParameter.IsAutoContrast)
                {
                    HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "contrast_high", this.CreateModelParameter.contrast_high.Value);
                    HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "contrast_low", this.CreateModelParameter.contrast_low.Value);
                }

                // HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "min_contrast", this.CreateModelParameter.min_contrast.Value);


                //using (HDevDisposeHelper dh = new HDevDisposeHelper())
                //{
                //    HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "angle_step", (new HTuple(0.1736)).TupleRad()
                //        );
                //}

                //HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "scale_column_step", 0.0025);
                //HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "scale_row_step", 0.0036);
                if (!this.CreateModelParameter.IsAutoNumLevels)
                {
                    HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "num_levels", this.CreateModelParameter.num_levels.Value);
                }

                if (this.CreateModelParameter.IsBondingScale)
                {
                    if (this.CreateModelParameter.scale_row_max.Value != 1) HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "iso_scale_max", this.CreateModelParameter.scale_row_max.Value);
                    if (this.CreateModelParameter.scale_row_min.Value != 1) HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "iso_scale_min", this.CreateModelParameter.scale_row_min.Value);
                }
                else
                {
                    if (this.CreateModelParameter.scale_row_max.Value != 1) HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "scale_row_max", this.CreateModelParameter.scale_row_max.Value);
                    if (this.CreateModelParameter.scale_row_min.Value != 1) HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "scale_row_min", this.CreateModelParameter.scale_row_min.Value);

                    if (this.CreateModelParameter.scale_column_max.Value != 1) HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "scale_column_max", this.CreateModelParameter.scale_column_max.Value);
                    if (this.CreateModelParameter.scale_column_min.Value != 1) HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "scale_column_min", this.CreateModelParameter.scale_column_min.Value);
                }

                if (!this.CreateModelParameter.IsAutoMinSize)
                {
                    HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "min_size", this.CreateModelParameter.min_size.Value);
                }

                HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "metric", this.CreateModelParameter.metric.ToString());


                HOperatorSet.TrainGenericShapeModel(mImage, hv_ModelID);
                //
                //Matching 01: Get the model contour for transforming it later into the image
                ho_ModelContours.Dispose();
                HOperatorSet.GetShapeModelContours(out ho_ModelContours, hv_ModelID, 1);
                //
                //Matching 01: Support for displaying the model
                //Matching 01: Get the reference position
                hv_ModelRegionArea.Dispose(); hv_RefRow.Dispose(); hv_RefColumn.Dispose();
                HOperatorSet.AreaCenter(ModelROI, out hv_ModelRegionArea, out hv_RefRow,
                    out hv_RefColumn);
                hv_HomMat2D.Dispose();
                HOperatorSet.VectorAngleToRigid(0, 0, 0, hv_RefRow, hv_RefColumn, 0, out hv_HomMat2D);
                ho_TransContours.Dispose();
                HOperatorSet.AffineTransContourXld(ho_ModelContours, out ho_TransContours, hv_HomMat2D);
                this.isCreateModelSuccess = true;

            }
            catch (Exception ex)
            {
                this.isCreateModelSuccess = false;
                MessageBoxHelper.ShowError(ex.Message);
            }
            finally
            {
                ho_ModelRegion?.Dispose();
                ho_TemplateImage?.Dispose();
                ho_ModelContours?.Dispose();

                hv_DrawID?.Dispose();
                hv_ModelRegionArea?.Dispose();
                hv_RefRow?.Dispose();
                hv_RefColumn?.Dispose();
                hv_HomMat2D?.Dispose();
            }
          

        }

        public void FindModel()
        {
            try
            {
                if (oImage == null)
                {
                    MessageBoxHelper.ShowMessage("未输入图片！");
                    return;
                }

                this.isFindModel = true;
                if (!isCreateModelSuccess && hv_ModelID == null || hv_ModelID.Length == 0)
                {
                    MessageBoxHelper.ShowMessage("请先创建模板！");
                    return;
                } 

                //Matching 01:  * * * * * * * * * * * * * * * * * * * * * * *
                //Matching 01: BEGIN of generated code for model application
                //Matching 01: Set the search paramaters
                HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "border_shape_models", "false");
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "angle_start", (new HTuple(this.FindModelParameter.mAngleStart.Value)).TupleRad()
                        );
                }
                using (HDevDisposeHelper dh = new HDevDisposeHelper())
                {
                    HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "angle_end", (new HTuple(this.FindModelParameter.mAngleStart.Value + this.FindModelParameter.mAngleExtent.Value)).TupleRad()
                    );
                }

                //set_generic_shape_model_param(ModelID, 'angle_start', rad(-62))
                //set_generic_shape_model_param(ModelID, 'angle_end', rad(242))
                //set_generic_shape_model_param(ModelID, 'min_score', 0.67)
                //set_generic_shape_model_param(ModelID, 'num_matches', 3)
                //set_generic_shape_model_param(ModelID, 'max_overlap', 0.44)
                //set_generic_shape_model_param(ModelID, 'border_shape_models', 'false')
                //set_generic_shape_model_param(ModelID, 'subpixel', 'least_squares_high')
                //set_generic_shape_model_param(ModelID, 'greediness', 0.79)
                //set_generic_shape_model_param(ModelID, 'pyramid_level_lowest', 4)
                HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "min_score", this.FindModelParameter.mMinScore.Value);
                HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "num_matches", this.FindModelParameter.mNumMatches.Value);
                HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "subpixel", this.FindModelParameter.mSubpixelEnum.Value.ToString());
                HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "greediness", this.FindModelParameter.mGreediness.Value);
                HOperatorSet.SetGenericShapeModelParam(hv_ModelID, "pyramid_level_lowest", this.FindModelParameter.mLastPyramidLevel.Value);
                //Matching 01: The following operations are usually moved into
                //Matching 01: that loop where the acquired images are processed
                //
                //Matching 01: Find the model
                hv_MatchResultID.Dispose(); hv_NumMatchResult.Dispose();
                HOperatorSet.FindGenericShapeModel(oImage, hv_ModelID, out hv_MatchResultID,
                    out hv_NumMatchResult);
                HTuple end_val74 = hv_NumMatchResult - 1;
                HTuple step_val74 = 1;
                HOperatorSet.GenEmptyObj(out ho_MatchContours);
                Scores.Clear();
                ModelResults.Clear();
                StringBuilder stringBuilder = new StringBuilder();
                stringBuilder.AppendLine($"匹配个数:{hv_NumMatchResult}");
                for (hv_I = 0; hv_I.Continue(end_val74, step_val74); hv_I = hv_I.TupleAdd(step_val74))
                {
                    ho_MatchContour.Dispose();
                    HOperatorSet.GetGenericShapeModelResultObject(out ho_MatchContour, hv_MatchResultID,
                        hv_I, "contours");

                    HObject ExpTmpOutVar_0;
                    HOperatorSet.ConcatObj(ho_MatchContours, ho_MatchContour, out ExpTmpOutVar_0
                        );
                    ho_MatchContours.Dispose();
                    ho_MatchContours = ExpTmpOutVar_0;
                    if (HDevWindowStack.IsOpen())
                    {
                        HOperatorSet.SetColor(this.MDrawingObjectsWPF.HWindow, "green");
                    }
                    if (HDevWindowStack.IsOpen())
                    {
                        HOperatorSet.DispObj(ho_MatchContour, this.MDrawingObjectsWPF.HWindow);
                    }
                    //
                    //Matching 01: Retrieve parameters of the detected match
                    hv_Row.Dispose();
                    HOperatorSet.GetGenericShapeModelResult(hv_MatchResultID, hv_I, "row", out hv_Row);
                    hv_Column.Dispose();
                    HOperatorSet.GetGenericShapeModelResult(hv_MatchResultID, hv_I, "column", out hv_Column);
                    hv_Angle.Dispose();
                    HOperatorSet.GetGenericShapeModelResult(hv_MatchResultID, hv_I, "angle", out hv_Angle);
                    hv_ScaleRow.Dispose();
                    HOperatorSet.GetGenericShapeModelResult(hv_MatchResultID, hv_I, "scale_row",
                        out hv_ScaleRow);
                    hv_ScaleColumn.Dispose();
                    HOperatorSet.GetGenericShapeModelResult(hv_MatchResultID, hv_I, "scale_column",
                        out hv_ScaleColumn);
                    hv_HomMat2D.Dispose();
                    HOperatorSet.GetGenericShapeModelResult(hv_MatchResultID, hv_I, "hom_mat_2d",
                        out hv_HomMat2D);
                    hv_Score.Dispose();
                    HOperatorSet.GetGenericShapeModelResult(hv_MatchResultID, hv_I, "score", out hv_Score);
                    Scores.Add(hv_Score.D);


                    ModelResult modelResult = new ModelResult();
                    if (hv_Score.Length > 0)
                    {
                        modelResult.Index = hv_I + 1;
                        modelResult.Score = hv_Score.D;
                        modelResult.Angle = hv_Angle.D;
                        modelResult.Row = hv_Row.D;
                        modelResult.Column = hv_Column.D;
                        modelResult.ScaleRow = hv_ScaleRow.D;
                        modelResult.ScaleColumn = hv_ScaleColumn.D;
                        modelResult.HomMat2D = hv_HomMat2D;
                        this.ModelResults.Add(modelResult);
                        stringBuilder.AppendLine(modelResult.GetModelResultMessage().ToString());
                    }

                    this.ModelResultMessage = stringBuilder.ToString();             
                }
            }

            catch (Exception ex)
            {
                MessageBoxHelper.ShowError(ex.Message);
            }
            finally
            {
                ho_ModelRegion?.Dispose();
                ho_TemplateImage?.Dispose();
                ho_ModelContours?.Dispose();

                hv_DrawID?.Dispose();
                hv_ModelRegionArea?.Dispose();
                hv_RefRow?.Dispose();
                hv_RefColumn?.Dispose();
                hv_HomMat2D?.Dispose();
            }
        }

        public void SetImage(HImage hImage)
        {
            this.MDrawingObjectsWPF.SetImg(hImage);
            this.MDrawingObjectsWPF.RefershModelObj();
        }
    }
}
