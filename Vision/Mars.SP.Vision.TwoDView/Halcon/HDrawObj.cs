/************************************************************************
 * 项目名称 :  Mars.SP.Vision.TwoDView
 * 项目描述 :     
 * 类 名 称 :  DrawObj
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/9/25 18:53:57
 * 更新时间 :  2025/9/25 18:53:57
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using HalconDotNet;
using Mars.SP.MControl;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Xml.Serialization;

namespace Mars.SP.Vision.TwoDView
{
    [XmlInclude(typeof(HRectangle1))]
    [XmlInclude(typeof(HRectangle2))]
    [XmlInclude(typeof(HCircle))]
    [XmlInclude(typeof(HEllipse))]
    public abstract class HDrawObj
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public EDrawObj EDrawObj { get; set; }

        public double Row { get; set; }
        public double Col { get; set; }
        [XmlIgnore]
        public HTuple DrawID;
        [XmlIgnore]
        public abstract HTuple DrawingObjectParams { get; set; }

        public abstract void CreateDrawingObject(out HTuple drawID);
        public abstract HDrawObj GetObjParam();
        public abstract string ObjectParamsStr { get; }

        [XmlIgnore]
        public abstract HObject GetDrawHObject { get; }

        public EDrawOperateType EDrawOperateType { get; set; }

        public abstract HDrawObj TransformObj(HTuple homMat);

    }

    public class HRectangle1 : HDrawObj
    {
        public HRectangle1()
        {
            Description = "rectangle1";
        }

        [XmlIgnore]
        public override HTuple DrawingObjectParams { get; set; } = new HTuple("row1").TupleConcat(
                "column1").TupleConcat("row2").TupleConcat("column2");

        public override string ObjectParamsStr => $"row1:{row1:f3},column1:{column1:f3},row2:{row2:f3},row2:{row2:f3}";

        [XmlIgnore]
        public override HObject GetDrawHObject
        {
            get 
            {
                HOperatorSet.GenRectangle1(out HObject rectangle, this.row1, this.column1, this.row2, this.column2);
                return rectangle;
            }
        }

        public double row1, column1, row2, column2;
        public override HDrawObj GetObjParam()
        {
            try
            {
                HOperatorSet.GetDrawingObjectParams(DrawID, new HTuple("row1").TupleConcat(
                "column1").TupleConcat("row2").TupleConcat("column2"), out HTuple genParamValue);
                if (genParamValue.Length >= 4)
                {
                    row1 = genParamValue[0];
                    column1 = genParamValue[1];
                    row2 = genParamValue[2];
                    column2 = genParamValue[3];
                    this.Row = (row1 + row2) / 2.0;
                    this.Col = (column1 + column2) / 2.0;
                }


            }
            catch (Exception ex)
            {
            
            }

            return this;
        }

        public override void CreateDrawingObject(out HTuple drawID)
        {
            HOperatorSet.CreateDrawingObjectRectangle1(this.row1, this.column1, this.row2, this.column2, out drawID);
            this.DrawID = drawID;
        }

        public override HDrawObj TransformObj(HTuple homMat)
        {
            HRectangle1 hRectangle1 = new HRectangle1();
            HOperatorSet.AffineTransPoint2d(homMat, this.row1, this.column1, out HTuple hTupleY1, out HTuple hTupleX1);
            HOperatorSet.AffineTransPoint2d(homMat, this.row2, this.column2,  out HTuple hTupleY2, out HTuple hTupleX2);
            if (hTupleX1.Length > 0) hRectangle1.column1 = hTupleX1.D;
            if (hTupleY1.Length > 0) hRectangle1.row1 = hTupleY1.D;
            if (hTupleX2.Length > 0) hRectangle1.column2 = hTupleX2.D;
            if (hTupleY2.Length > 0) hRectangle1.row2 = hTupleY2.D;

            return hRectangle1;
        }
    }

    public class HRectangle2 : HDrawObj
    {
        public HRectangle2()
        {
            Description = "rectangle2";
        }
        [XmlIgnore]
        public override HTuple DrawingObjectParams { get; set; } = new HTuple("row").TupleConcat(
               "column").TupleConcat("phi").TupleConcat("length1").TupleConcat("length2");
        [XmlIgnore]
        public override HObject GetDrawHObject
        {
            get
            {
                HOperatorSet.GenRectangle2(out HObject rectangle, this.row, this.column, this.phi, this.length1, this.length2);
                return rectangle;
            }
        }
        public override string ObjectParamsStr => $"row:{row:f3},column:{column:f3},phi:{phi * 180 / Math.PI:f3},length1:{length1:f3},length2:{length2:f3}";
        public double row, column, phi, length1, length2;
        public override HDrawObj GetObjParam()
        {
            try
            {
                HOperatorSet.GetDrawingObjectParams(DrawID, DrawingObjectParams, out HTuple genParamValue);
                if (genParamValue.Length >= 5)
                {
                    row = genParamValue[0];
                    column = genParamValue[1];
                    phi = genParamValue[2];
                    length1 = genParamValue[3];
                    length2 = genParamValue[4];
                    this.Row = row;
                    this.Col = column;
                }

                return this;
            }
            catch (Exception ex)
            {
               
            }

            return this;
        }

        public override void CreateDrawingObject(out HTuple drawID)
        {
            HOperatorSet.CreateDrawingObjectRectangle2(this.row, this.column, this.phi, this.length1, this.length2, out drawID);
            this.DrawID = drawID;
        }

        public override HDrawObj TransformObj(HTuple homMat)
        {
            HRectangle2 hRectangle2 = new HRectangle2();
            HOperatorSet.AffineTransPoint2d(homMat, this.row, this.column, out HTuple hTupleY1, out HTuple hTupleX1);

            HOperatorSet.HomMat2dToAffinePar(homMat, out HTuple hv_Sx, out HTuple hv_Sy, out HTuple hv_Phi,
               out HTuple hv_Theta, out HTuple hv_Tx, out HTuple hv_Ty);
            if (hTupleX1.Length > 0) hRectangle2.column = hTupleX1.D;
            if (hTupleY1.Length > 0) hRectangle2.row = hTupleY1.D;
            if (hv_Phi.Length > 0) hRectangle2.phi = this.phi + hv_Phi.D;
            hRectangle2.length1 = this.length1;
            hRectangle2.length2 = this.length2;

            return hRectangle2;

        }
    }
    public class HCircle : HDrawObj
    {
        public HCircle()
        {
            Description = "circle";
        }
        [XmlIgnore]
        public override HTuple DrawingObjectParams { get; set; } = new HTuple("row").TupleConcat(
             "column").TupleConcat("radius");
        [XmlIgnore]
        public override HObject GetDrawHObject
        {
            get
            {
                HOperatorSet.GenCircle(out HObject circle, this.row, this.column, this.radius);
                return circle;
            }
        }

        public override string ObjectParamsStr => $"row:{row:f3},column:{column:f3},radius:{radius:f3}";

        public double row, column, radius;
        public override HDrawObj GetObjParam()
        {
            try
            {
                HOperatorSet.GetDrawingObjectParams(DrawID, DrawingObjectParams, out HTuple genParamValue);
                if (genParamValue.Length >= 3)
                {
                    row = genParamValue[0];
                    column = genParamValue[1];
                    radius = genParamValue[2];
                    this.Row = row;
                    this.Col = column;
                }

            }
            catch (Exception ex)
            {

            }

            return this;
        }

        public override void CreateDrawingObject(out HTuple drawID)
        {
            HOperatorSet.CreateDrawingObjectCircle(this.row, this.column, this.radius, out drawID);
            this.DrawID = drawID;
        }

        public override HDrawObj TransformObj(HTuple homMat)
        {
            HCircle hCircle = new HCircle();
            HOperatorSet.AffineTransPoint2d(homMat, this.row, this.column, out HTuple hTupleY1, out HTuple hTupleX1);
            if (hTupleX1.Length > 0) hCircle.column = hTupleX1.D;
            if (hTupleY1.Length > 0) hCircle.row = hTupleY1.D;
            hCircle.radius = this.radius;
            return hCircle;
        }
    }

    public class HEllipse : HDrawObj
    {
        public HEllipse()
        {
            Description = "ellipse";
        }
        [XmlIgnore]
        public override HTuple DrawingObjectParams { get; set; } = new HTuple("row").TupleConcat(
               "column").TupleConcat("phi").TupleConcat("radius1").TupleConcat("radius2");
        [XmlIgnore]
        public override HObject GetDrawHObject
        {
            get
            {
                HOperatorSet.GenEllipse(out HObject ellipse, this.row, this.column,this.phi,this.radius1, this.radius2);
                return ellipse;
            }
        }

        public override string ObjectParamsStr => $"row:{row:f3},column:{column:f3},phi:{phi * 180 / Math.PI:f3},radius1:{radius1:f3},radius2:{radius2:f3}";

        public double row, column, phi, radius1, radius2;
        public override HDrawObj GetObjParam()
        {
            try
            {
                HOperatorSet.GetDrawingObjectParams(DrawID, DrawingObjectParams, out HTuple genParamValue);
                if (genParamValue.Length >= 3)
                {
                    row = genParamValue[0];
                    column = genParamValue[1];
                    phi = genParamValue[2];
                    radius1 = genParamValue[3];
                    radius2 = genParamValue[4];
                    this.Row = row;
                    this.Col = column;
                }

            }
            catch (Exception ex)
            {
               
            }

            return this;

        }

        public override void CreateDrawingObject(out HTuple drawID)
        {
            HOperatorSet.CreateDrawingObjectEllipse(this.row, this.column, this.phi, radius1, this.radius2, out drawID);
            this.DrawID = drawID;
        }

        public override HDrawObj TransformObj(HTuple homMat)
        {
            HEllipse hEllipse = new HEllipse();
            HOperatorSet.AffineTransPoint2d(homMat, this.row, this.column, out HTuple hTupleY1, out HTuple hTupleX1);
            HOperatorSet.HomMat2dToAffinePar(homMat, out HTuple hv_Sx, out HTuple hv_Sy, out HTuple hv_Phi,
               out HTuple hv_Theta, out HTuple hv_Tx, out HTuple hv_Ty);
            if (hTupleX1.Length > 0) hEllipse.column = hTupleX1.D;
            if (hTupleY1.Length > 0) hEllipse.row = hTupleY1.D;
            if (hv_Phi.Length > 0) hEllipse.phi = this.phi + hv_Phi.D;
            hEllipse.radius1 = this.radius1;
            hEllipse.radius2 = this.radius2;

            return hEllipse;
        }
    }



    public enum EDrawObj
    {
        Rectangle1,
        Rectangle2,
        Circle,
        Ellipse
    }

    public enum EDrawOperateType
    {
        Add,
        Sub,
    }

    public class HDrawObjList
    {
        public string Name { get; set; }

        public List<HDrawObj> HDrawObjs { get; set; } = new List<HDrawObj>();

        [XmlIgnore]
        public List<HDrawObj> TransHDrawObjs { get; set; } = new List<HDrawObj>();
        public ParamDataItemColor HDrawObjColor { get; set; } = new ParamDataItemColor() { Label = "绘制颜色", Value = Colors.Gray };

        public HObject GetUnionRegion()
        {
            HObject hObject;
            HOperatorSet.GenEmptyObj(out hObject);

            foreach (HDrawObj hDrawObj in HDrawObjs)
            {
                HObject hObject1;
                HOperatorSet.GenEmptyObj(out hObject1);
                hObject1 = hDrawObj.GetDrawHObject;
                HObject ExpTmpOutVar_0;
                HOperatorSet.Union2(hObject1, hObject, out ExpTmpOutVar_0);
                hObject.Dispose();
                hObject = ExpTmpOutVar_0;
                hObject1.Dispose();
            }

            return hObject;
        }
        public HObject GetTransUnionRegion()
        {
            HObject hObject;
            HOperatorSet.GenEmptyObj(out hObject);

            foreach (HDrawObj hDrawObj in TransHDrawObjs)
            {
                HObject hObject1;
                HOperatorSet.GenEmptyObj(out hObject1);
                hObject1 = hDrawObj.GetDrawHObject;
                HObject ExpTmpOutVar_0;
                HOperatorSet.Union2(hObject1, hObject, out ExpTmpOutVar_0);
                hObject.Dispose();
                hObject = ExpTmpOutVar_0;
                hObject1.Dispose();
            }

            return hObject;
        }


        public void TransfermAllObj(HTuple homMat)
        {
            this.TransHDrawObjs.Clear();
            foreach (HDrawObj hDrawObj in this.HDrawObjs)
            {
                this.TransHDrawObjs.Add(hDrawObj.TransformObj(homMat));
            }
          
        }

        public void TransfermAllObj(HTuple homMat, List<HDrawObj> hDrawObjs)
        {
            List<HDrawObj> tempHDrawObjs = new List<HDrawObj>();
            tempHDrawObjs.AddRange(hDrawObjs);
            this.TransHDrawObjs.Clear();
            foreach (HDrawObj hDrawObj in tempHDrawObjs)
            {
                this.TransHDrawObjs.Add(hDrawObj.TransformObj(homMat));
            }
        }
    }
}
