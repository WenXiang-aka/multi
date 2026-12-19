/************************************************************************
 * 项目名称 :  Mars.SP.HardWare.Camera
 * 项目描述 :     
 * 类 名 称 :  MImage
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/6/26 11:04:07
 * 更新时间 :  2025/6/26 11:04:07
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.HardWare
{
    public class MImage
    {
        public IntPtr PixelDataPtr;
        public byte[] PixelData;
        public uint Width;
        public uint Height;
        public PixelFormat PixelType;
        public ulong ImageSize;
        public Bitmap Bitmap;
    }
  

}