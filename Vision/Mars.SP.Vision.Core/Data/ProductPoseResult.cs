namespace Mars.SP.Vision.Halcon
{
    public class ProductPoseResult
    {
        public int ProductIndex { get; set; }
        public double TopX { get; set; }
        public double TopY { get; set; }
        public double BottomX { get; set; }
        public double BottomY { get; set; }
        public double Angle { get; set; }
        public bool IsOK { get; set; }

        public ProductPoseResult Clone()
        {
            return new ProductPoseResult()
            {
                ProductIndex = ProductIndex,
                TopX = TopX,
                TopY = TopY,
                BottomX = BottomX,
                BottomY = BottomY,
                Angle = Angle,
                IsOK = IsOK
            };
        }

        public static AGVDownCamResult operator -(ProductPoseResult current, ProductPoseResult baseResult)
        {
            return new AGVDownCamResult()
            {
                ProductIndex = current.ProductIndex,
                TopOffsetX = current.TopX - baseResult.TopX,
                TopOffsetY = current.TopY - baseResult.TopY,
                BottomOffsetX = current.BottomX - baseResult.BottomX,
                BottomOffsetY = current.BottomY - baseResult.BottomY,
                AngleOffset = current.Angle - baseResult.Angle,
                IsOK = current.IsOK && baseResult.IsOK
            };
        }
    }

    public class AGVDownCamResult
    {
        public int ProductIndex { get; set; }
        public double TopOffsetX { get; set; }
        public double TopOffsetY { get; set; }
        public double BottomOffsetX { get; set; }
        public double BottomOffsetY { get; set; }
        public double AngleOffset { get; set; }
        public bool IsOK { get; set; }
    }
}