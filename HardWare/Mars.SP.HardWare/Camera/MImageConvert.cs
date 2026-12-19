/************************************************************************
 * 项目名称 :  Mars.SP.HardWare.Camera
 * 项目描述 :     
 * 类 名 称 :  MImageConvert
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/6/26 13:18:54
 * 更新时间 :  2025/6/26 13:18:54
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.Vision.Halcon;
using MvCameraControl;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.HardWare.Camera
{
    public class MImageConvert
    {
        public static MImage ConvertToMImage(IImage image,double angleDeg)
        {
            if (image == null)
                throw new ArgumentNullException(nameof(image));
            Bitmap bitmap = null;
            if (angleDeg == 0)
            {
                bitmap = image.ToBitmap();
            }
            else 
            {
                 bitmap = MHalcon.RationBitmap(image.ToBitmap().Bitmap2HObjectBpp8(), angleDeg);
            }

            MImage mImage = new MImage
            {
                PixelDataPtr = image.PixelDataPtr,
                PixelData = image.PixelData,
                Width = image.Width,
                Height = image.Height,
                ImageSize = image.ImageSize,
               
                Bitmap = bitmap,
            };

            return mImage;
        }

    }
}