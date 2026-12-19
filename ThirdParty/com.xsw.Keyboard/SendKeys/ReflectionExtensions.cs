using System;
using System.Reflection;
namespace System.Windows.Input.Test
{
	internal static class ReflectionExtensions
	{
		public static object GetFieldValue(this object instance, string fieldName)
		{
			Type type = instance.GetType();
			FieldInfo fieldInfo = null;
			while (type != null)
			{
				fieldInfo = type.GetField(fieldName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (fieldInfo != null)
				{
					break;
				}
				type = type.BaseType;
			}
			if (fieldInfo == null)
			{
				throw new FieldAccessException("Field " + fieldName + " was not found on type " + type.ToString());
			}
			return fieldInfo.GetValue(instance);
		}
	}
}
