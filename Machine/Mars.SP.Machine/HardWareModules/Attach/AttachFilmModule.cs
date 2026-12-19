using Mars.SP.HardWare;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using Mars.SP.Vision.Core;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Mars.SP.Machine.HardWareModules
{
    public abstract class AttachFilmModule : HardwareModuleWithMulitAxisAndCam
    {
        protected const string CategoryTPFilm = nameof(CategoryTPFilm);
        protected const string CategoryTPProduct = nameof(CategoryTPProduct);
        protected const string CategoryAttach = nameof(CategoryAttach);
        protected const string CategoryCheckAttach = nameof(CategoryCheckAttach);


        [ShowParameter(Category = CategoryAttach)]
        public ParamDataItenNum AttachZPos { get; set; } = new ParamDataItenNum { Label = "贴膜Z位置", DecimalPlaces = 3 };
        [ShowParameter(Category = CategoryAttach, Order = 6)]
        public ParamDataItemBool IsEnbleSaveImgSnap { get; set; } = new ParamDataItemBool { Label = "保存图片", Value = false };


        public abstract bool CameraTPFilm(bool isMove);
        public abstract bool CameraTPProduct(bool isMove);
        public abstract bool AttachFilm();
        public abstract bool CamCheckAttach(bool isMove);

        [Buttonable("停止", Category = CategoryCommon)]
        public void StopForBtn()
        {
            base.Stop();
        }
    }
}
