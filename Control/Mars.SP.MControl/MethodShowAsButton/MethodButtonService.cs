using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Mars.SP.MControl
{
    public class MethodButtonService
    {
        public static ObservableCollection<MethodCommandInfo> GetMethodCommands<T>(T targetObject,params string[] methodDisplyNames) 
        {
            var commands = new ObservableCollection<MethodCommandInfo>();

            if (targetObject == null) return commands;

            var methods = targetObject.GetType().GetMethods(
                BindingFlags.Public | BindingFlags.Instance /*| BindingFlags.DeclaredOnly*/);

            foreach (var method in methods)
            {
                var buttonAttr = method.GetCustomAttribute<ButtonableAttribute>();
                if (buttonAttr != null && method.GetParameters().Length == 0)
                {
                    if (methodDisplyNames.Contains(buttonAttr.DisplayName))
                    {
                        var commandInfo = CreateCommandInfo(method, buttonAttr, targetObject);
                        commands.Add(commandInfo);
                    }
                }
            }

            // 按分类和顺序排序
            return new ObservableCollection<MethodCommandInfo>(
                commands.OrderBy(c => c.Category).ThenBy(c => c.Order));
        }

        public static ObservableCollection<MethodCommandInfo> GetMethodCommands<T>(T targetObject) where T : class
        {
            var commands = new ObservableCollection<MethodCommandInfo>();

            if (targetObject == null) return commands;

            var methods = targetObject.GetType().GetMethods(
                BindingFlags.Public | BindingFlags.Instance /*| BindingFlags.DeclaredOnly*/);

            foreach (var method in methods)
            {
                var buttonAttr = method.GetCustomAttribute<ButtonableAttribute>();
                if (buttonAttr != null && method.GetParameters().Length == 0)
                {
                    var commandInfo = CreateCommandInfo(method, buttonAttr, targetObject);
                    commands.Add(commandInfo);
                }
            }

            // 按分类和顺序排序
            return new ObservableCollection<MethodCommandInfo>(
                commands.OrderBy(c => c.Category).ThenBy(c => c.Order));
        }

        private static MethodCommandInfo CreateCommandInfo(MethodInfo method, ButtonableAttribute attr, object target)
        {
            try
            {
                var command = new MethodCommand(() =>
                {
                    ErrorProcessHelper.AsynCatchAndShowMessage(() =>
                    {
                        method.Invoke(target, null);
                    },"");
                });

                return new MethodCommandInfo
                {
                    DisplayName = attr.DisplayName ?? method.Name,
                    Category = attr.Category,
                    Order = attr.Order,
                    Icon = attr.Icon,
                    ToolTip = attr.ToolTip,
                    Command = command,
                    MethodInfo = method
                };
            }
            catch (Exception ex)
            {
                ErrorProcessHelper.ShowMessageBox(ex.Message);
            }

            return null;
        }
    }
}
