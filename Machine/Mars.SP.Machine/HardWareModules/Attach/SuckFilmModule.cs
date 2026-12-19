using Mars.SP.HardWare;
using Mars.SP.HardwareView.MotionCard;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using Mars.SP.Vision.Core;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Media3D;
using System.Xml.Serialization;

namespace Mars.SP.Machine
{
    public abstract class SuckFilmModule : HardwareModuleWithMulitAxisAndCam
    {
        protected const string CategorySuck = nameof(CategorySuck);
        protected const string CategoryCheckSuck = nameof(CategoryCheckSuck);

        [ShowParameter(Category = CategorySuck)]
        public ParamDataItenNum SuckZPos { get; set; } = new ParamDataItenNum { Label = "吸膜Z位置", DecimalPlaces = 3 };
        [ShowParameter(Category = CategorySuck)]
        public ParamDataItemBool IsEnbleSaveImgSnap { get; set; } = new ParamDataItemBool { Label = "保存图片", Value = false };

        public abstract bool CameraTPFilm(bool isMove);
        public abstract bool SuckFilm();
        public abstract bool CamCheckFilm(bool isMove);

    }
}
