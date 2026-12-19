using HalconDotNet;
using Mars.SP.MControl.WPFControlLibrary;
using Mars.SP.Vision.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.Vision.Halcon
{
    public class Show3DHelper
    {
        private Task _taskShow3D;
        private show_3D _3D = new show_3D();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="hv_WindowHandle"></param>
        /// <param name="pointCloudHead"></param>
        /// <param name="ho_HeightImage"></param>
        /// <param name="xRotation">角度，不是弧度</param>
        /// <param name="yRotation"></param>
        /// <param name="zRotation"></param>
        public void ShowAndTrasfer3D(HTuple hv_WindowHandle, PointCloudHead pointCloudHead, HObject ho_HeightImage, double xRotation, double yRotation, double zRotation)
        {
            HTuple hv_Width = new HTuple(), hv_Height = new HTuple();
            HTuple hv_resolutionX = new HTuple(), hv_resolutionY = new HTuple(), hv_resolutionZ = new HTuple();
            HTuple hv_value = new HTuple(), hv_GenParamName = new HTuple();
            HTuple hv_GenParamValue = new HTuple(), hv_Pose = new HTuple();
            HTuple hv_SampledObjectModel3D = new HTuple();
            HObject ho_ImageX, ho_ImageY, ho_ImageZ;
            HOperatorSet.GenEmptyObj(out ho_ImageX);
            HOperatorSet.GenEmptyObj(out ho_ImageY);
            HOperatorSet.GenEmptyObj(out ho_ImageZ);

            try
            {
                if (ho_HeightImage == null || MHalcon.IsHObjectEmpty(ho_HeightImage))
                {
                    MessageBoxHelper.ShowError("图像为空！");
                    return;
                }

                if (this._taskShow3D == null || this._taskShow3D.IsCompleted)
                {
                    show_3D.ExitLoop = false;

                    _3D.hv_ExpDefaultWinHandle = hv_WindowHandle;

                    {
                        hv_Height = pointCloudHead._height;
                        hv_Width = pointCloudHead._width;
                        hv_resolutionX = pointCloudHead._resolutionX;
                        hv_resolutionY = pointCloudHead._resolutionY;

                        hv_resolutionZ = 1;

                        HOperatorSet.ScaleImage(ho_HeightImage, out ho_ImageZ, hv_resolutionZ, 0);
                        HOperatorSet.Threshold(ho_ImageZ, out HObject ho_Regions, -100, 100);

                        HOperatorSet.MinMaxGray(ho_Regions, ho_ImageZ, 0, out HTuple min, out HTuple max, out HTuple range);
                        HOperatorSet.ReduceDomain(ho_ImageZ, ho_Regions, out ho_ImageZ);
                        HOperatorSet.GetImageSize(ho_ImageZ, out HTuple width1, out HTuple height1);
                        ho_ImageX.Dispose();
                        HOperatorSet.GenImageSurfaceFirstOrder(out ho_ImageX, "real", hv_resolutionX,
                            0, 0, 0, 0, hv_Width, hv_Height);
                        ho_ImageY.Dispose();
                        HOperatorSet.GenImageSurfaceFirstOrder(out ho_ImageY, "real", 0, hv_resolutionY,
                            0, 0, 0, hv_Width, hv_Height);

                        HOperatorSet.XyzToObjectModel3d(ho_ImageX, ho_ImageY, ho_ImageZ, out HTuple hv_ObjectModel3D1);

                        HOperatorSet.SampleObjectModel3d(hv_ObjectModel3D1, "fast", 0.1, new HTuple(), new HTuple(), out hv_SampledObjectModel3D);

                        HDevWindowStack.Push(hv_WindowHandle);
                        HOperatorSet.TupleRad(xRotation, out HTuple radX);
                        HOperatorSet.TupleRad(yRotation, out HTuple radY);
                        HOperatorSet.TupleRad(zRotation, out HTuple radZ);
                        HOperatorSet.CreatePose(0, 0, 0, xRotation, yRotation, zRotation, "Rp+T", "gba", "point", out HTuple Pose);
                        HOperatorSet.RigidTransObjectModel3d(hv_SampledObjectModel3D, Pose, out HTuple objectModel3DRigidTrans);
                        HOperatorSet.GetObjectModel3dParams(objectModel3DRigidTrans, "point_coord_z", out HTuple Zpoints);
                        this.ShowModel3ds(_3D.hv_ExpDefaultWinHandle, objectModel3DRigidTrans);
                    }
                }
                else
                {
                    MessageBoxHelper.ShowMessage("请停止显示");
                    show_3D.ExitLoop = true;
                }
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                hv_Width.Dispose();
                hv_Height.Dispose();
                hv_resolutionX.Dispose();
                hv_resolutionY.Dispose();
                hv_resolutionZ.Dispose(); 
                hv_value.Dispose();
                hv_GenParamName.Dispose();
                hv_GenParamValue.Dispose();
                hv_Pose.Dispose();
                hv_SampledObjectModel3D.Dispose();
                ho_ImageX.Dispose();
                ho_ImageY.Dispose(); ;
                ho_ImageZ.Dispose(); ;
            }
            
        }

        public void ShowModel3ds(HTuple hv_WindowHandle, HTuple model3ds)
        {
            if (this._taskShow3D == null || this._taskShow3D.IsCompleted)
            {
                _3D.hv_ExpDefaultWinHandle = hv_WindowHandle;

                HTuple hv_GenParamName = new HTuple();
                HTuple hv_GenParamValue = new HTuple();
                HTuple min = new HTuple();
                HTuple max = new HTuple();

                HOperatorSet.GetObjectModel3dParams(model3ds, "point_coord_z", out HTuple Zpoints);
                HOperatorSet.TupleMax(Zpoints, out max);
                HOperatorSet.TupleMin(Zpoints, out min);

                hv_GenParamName.Dispose();
                hv_GenParamName = new HTuple();
                hv_GenParamName[0] = "lut";
                hv_GenParamName[1] = "color_attrib";
                hv_GenParamName[2] = "light_position";
                hv_GenParamName[3] = "disp_pose";
                hv_GenParamName[4] = "alpha";
                hv_GenParamName[5] = "color_attrib_start";
                hv_GenParamName[6] = "color_attrib_end";

                hv_GenParamValue.Dispose();
                hv_GenParamValue = new HTuple();
                hv_GenParamValue[0] = "color2";
                hv_GenParamValue[1] = "coord_z";
                hv_GenParamValue[2] = "0.0 0.0 -0.3 0.5";
                hv_GenParamValue[3] = "true";
                hv_GenParamValue[4] = 0.9;
                hv_GenParamValue[5] = min;
                hv_GenParamValue[6] = max;
                this._taskShow3D = Task.Run(() =>
                {
                    _3D.visualize_object_model_3d(_3D.hv_ExpDefaultWinHandle, model3ds, new HTuple(),
                                new HTuple(), hv_GenParamName, hv_GenParamValue, 20, 17,
                                15, out HTuple hv_PoseOut);
                });
            }
            else
                _3D.ObjectModel3D = model3ds;
        }
    }
}
