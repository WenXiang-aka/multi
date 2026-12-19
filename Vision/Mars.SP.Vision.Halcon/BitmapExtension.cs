using HalconDotNet;
using MvCameraControl;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.Vision.Halcon
{
    public static class BitmapExtension
    {
        public static HObject Bitmap2HObjectBpp24(this Bitmap bmp)
        {
            HObject image;
            try
            {
                Rectangle rect = new Rectangle(0, 0, bmp.Width, bmp.Height);
                BitmapData srcBmpData = bmp.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
                HOperatorSet.GenImageInterleaved(out image, srcBmpData.Scan0, "bgr", bmp.Width, bmp.Height, 0, "byte", 0, 0, 0, 0, -1, 0);
                bmp.UnlockBits(srcBmpData);
            }
            catch (Exception ex)
            {
                image = null;
            }

            return image;
        }
        public static HObject Bitmap2HObjectBpp8(this Bitmap bmp)
        {
            HObject image = null;
            try
            {
                if (bmp != null)
                {

                    Rectangle rect = new Rectangle(0, 0, bmp.Width, bmp.Height);
                    BitmapData srcBmpData = bmp.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format8bppIndexed);
                    HOperatorSet.GenImage1(out image, "byte", bmp.Width, bmp.Height, srcBmpData.Scan0);
                    bmp.UnlockBits(srcBmpData);
                }
            }
            catch (Exception ex)
            {
                image = null;
            }

            return image;
        }

        public static HObject ConvertIImageToHObject(this IImage iImage)
        {
            int width = (int)iImage.Width;
            int height = (int)iImage.Height;
            IntPtr ptr = iImage.PixelDataPtr; // 获取图像数据指针[1,7](@ref)

            HObject hoImage = new HObject();
            if (iImage.PixelType == MvGvspPixelType.PixelType_Gvsp_HB_Mono8)
                HOperatorSet.GenImage1(out hoImage, "byte", width, height, ptr);
            //不是PixelType_Gvsp_HB_Mono8时需要验证
            switch (iImage.PixelType)
            {
                case MvGvspPixelType.PixelType_Gvsp_BayerGR8:
                    HOperatorSet.CfaToRgb(hoImage, out hoImage, "bayer_gr", "bilinear");
                    break;

                case MvGvspPixelType.PixelType_Gvsp_BayerRG8:
                    HOperatorSet.CfaToRgb(hoImage, out hoImage, "bayer_rg", "bilinear");
                    break;

                case MvGvspPixelType.PixelType_Gvsp_BayerGB8:
                    HOperatorSet.CfaToRgb(hoImage, out hoImage, "bayer_gb", "bilinear");
                    break;
                case MvGvspPixelType.PixelType_Gvsp_BayerBG8:
                    HOperatorSet.CfaToRgb(hoImage, out hoImage, "bayer_bg", "bilinear");
                    break;

                default:
                    throw new NotSupportedException($"Unsupported pixel format: {iImage.PixelType}");
            }
            return hoImage;
        }

        //https://blog.csdn.net/qq_23107577/article/details/113258116
        /************************************************************************
         *  @fn     ConvertBayer8ToHalcon()
         *  @brief  Bayer8转换为Halcon格式数据
         *  @param  Hobj                   [OUT]          转换后的输出Hobject数据
         *  @param  nHeight                [IN]           图像高度
         *  @param  nWidth                 [IN]           图像宽度
         *  @param  nPixelType             [IN]           源数据格式
         *  @param  pData                  [IN]           源数据
         *  @return 成功，返回STATUS_OK；错误，返回STATUS_ERROR 
         ************************************************************************/
        //int ConvertBayer8ToHalcon(Halcon::Hobject* Hobj, int nHeight, int nWidth, MvGvspPixelType nPixelType, unsigned char* pData)
        //{
        //    if (NULL == Hobj || NULL == pData)
        //    {
        //        return MV_E_PARAMETER;
        //    }

        //    gen_image1(Hobj, "byte", nWidth, nHeight, (Hlong)pData);

        //    if (nPixelType == PixelType_Gvsp_BayerGR8)
        //    {
        //        cfa_to_rgb(*Hobj, Hobj, "bayer_gr", "bilinear");
        //    }
        //    else if (nPixelType == PixelType_Gvsp_BayerRG8)
        //    {
        //        cfa_to_rgb(*Hobj, Hobj, "bayer_rg", "bilinear");
        //    }
        //    else if (nPixelType == PixelType_Gvsp_BayerGB8)
        //    {
        //        cfa_to_rgb(*Hobj, Hobj, "bayer_gb", "bilinear");
        //    }
        //    else if (nPixelType == PixelType_Gvsp_BayerBG8)
        //    {
        //        cfa_to_rgb(*Hobj, Hobj, "bayer_bg", "bilinear");
        //    }

        //    return MV_OK;

        //}


        public static HImage HObjectToHImage(HObject hObject)
        {
            // 获取图像指针和参数
            HTuple pointer, type, width, height;
            HOperatorSet.GetImagePointer1(hObject, out pointer, out type, out width, out height);

            // 生成HImage对象
            HImage image = new HImage();
            image.GenImage1(type, width, height, pointer);
            return image;
        }

        public static HImage HObjectToHImageRGB(HObject hObject)
        {
            // 获取RGB通道指针和参数
            HTuple ptrRed, ptrGreen, ptrBlue, type, width, height;
            HOperatorSet.GetImagePointer3(hObject, out ptrRed, out ptrGreen, out ptrBlue, out type, out width, out height);

            // 生成HImage对象
            HImage image = new HImage();
            image.GenImage3(type, width, height, ptrRed, ptrGreen, ptrBlue);
            return image;
        }

        public static HImage ConvertHObjectToHImage(HObject hObject)
        {
            HTuple channels;
            HOperatorSet.CountChannels(hObject, out channels);

            if (channels.I == 1)
                return HObjectToHImage(hObject);      // 灰度图
            else if (channels.I == 3)
                return HObjectToHImageRGB(hObject);   // 彩色图
            else
                throw new Exception("不支持的通道数");
        }
    }
}
