using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Mars.SP.MControl
{
    public class ShowParamService
    {
        public static ObservableCollection<ParamDataItem> GetShowParamDataItems<T>(T targetObject, params string[] Category)
        {
            var paramDataItems   = new ObservableCollection<ParamDataItem>();

            if (targetObject == null) return paramDataItems;

            var propertyInfos = targetObject.GetType().GetProperties(
                BindingFlags.Public | BindingFlags.Instance);

            foreach (var property in propertyInfos)
            {
                var paramAttr = property.GetCustomAttribute<ShowParameterAttribute>();
                if (paramAttr != null)
                {
                    if (Category.Contains(paramAttr.Category))
                    {
                        ParamDataItem paramDataItem = property.GetValue(targetObject) as ParamDataItem;
                        if (paramDataItem != null)
                        {
                            paramDataItem.Category = paramAttr.Category;
                            paramDataItem.Order = paramAttr.Order;
                            paramDataItem.ToolTip = paramAttr.ToolTip;
                            paramDataItems.Add(paramDataItem);
                        }
                    }
                }
            }

            return paramDataItems;
        }

        public static ObservableCollection<ParamDataItem> GetShowParamDataItems<T>(T targetObject)
        {
            var paramDataItems = new ObservableCollection<ParamDataItem>();

            if (targetObject == null) return paramDataItems;

            var propertyInfos = targetObject.GetType().GetProperties(
                BindingFlags.Public | BindingFlags.Instance /*| BindingFlags.DeclaredOnly*/);

            foreach (var property in propertyInfos)
            {
                var paramAttr = property.GetCustomAttribute<ShowParameterAttribute>();
                if (paramAttr != null)
                {
                    ParamDataItem paramDataItem = property.GetValue(targetObject) as ParamDataItem;
                    if (paramDataItem != null)
                    {
                        paramDataItem.Category= paramAttr.Category ;
                        paramDataItem.Order= paramAttr.Order;
                        paramDataItem.ToolTip = paramAttr.ToolTip;
                        paramDataItems.Add(paramDataItem);
                    } 
                }
            }

            return new ObservableCollection<ParamDataItem>(paramDataItems.OrderBy(c => c.Category).ThenBy(c => c.Order));
        }
    }
}
