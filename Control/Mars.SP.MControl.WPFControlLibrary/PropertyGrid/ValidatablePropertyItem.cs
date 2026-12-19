using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.MControl.WPFControlLibrary
{
    public class ValidatablePropertyItem : PropertyItem
    {
        public ValidatablePropertyItem(object sourceObject, PropertyInfo propertyInfo) : base(sourceObject, propertyInfo)
        {
        }

        public string ErrorMessage { get; set; }
        public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

        //protected override void OnValueChanged()
        //{
        //    ValidateProperty();
        //    base.OnValueChanged();
        //}

        //private void ValidateProperty()
        //{
        //    // 实现基于DataAnnotations的特性验证
        //    var validationAttributes = GetValidationAttributes();
        //    foreach (var attr in validationAttributes)
        //    {
        //        if (!attr.IsValid(Value))
        //        {
        //            ErrorMessage = attr.ErrorMessage;
        //            return;
        //        }
        //    }
        //    ErrorMessage = null;
        //}
    }
}
