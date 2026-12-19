using HalconDotNet;
using System.IO;
using System.Xml.Serialization;

namespace Mars.SP.Machine
{
    public class AlgorithmDataCode2D
    {
        public string AlgorParamPath { get; set; }

        public string CodeType { get; set; } = "Data Matrix ECC 200";

        [XmlIgnore]
        private HTuple _dataCodeHandle = new HTuple();

        [XmlIgnore]
        public string Code { get; private set; } = "";

        public void Ini()
        {
            if (!Directory.Exists(AlgorParamPath)) Directory.CreateDirectory(AlgorParamPath);
            HOperatorSet.CreateDataCode2dModel(CodeType, "default_parameters", "enhanced_recognition", out _dataCodeHandle);
        }

        public string Read(HWindow window, HObject image)
        {
            Code = "";

            HOperatorSet.FindDataCode2d(image, out HObject symbolXLDs, _dataCodeHandle, new HTuple(), new HTuple(), out HTuple resultHandles, out HTuple decodedDataStrings);

            if (decodedDataStrings.Length > 0) Code = decodedDataStrings[0].S;

            if (window != null)
            {
                HOperatorSet.DispObj(image, window);

                if (symbolXLDs != null)
                {
                    HOperatorSet.SetColor(window, "green");
                    HOperatorSet.DispObj(symbolXLDs, window);
                }

                HOperatorSet.SetColor(window, string.IsNullOrEmpty(Code) ? "red" : "green");
                HOperatorSet.SetTposition(window, 20, 20);
                HOperatorSet.WriteString(window, string.IsNullOrEmpty(Code) ? "DataCode: NG" : "DataCode: " + Code);
            }

            symbolXLDs?.Dispose();
            resultHandles.Dispose();
            decodedDataStrings.Dispose();

            return Code;
        }
    }
}