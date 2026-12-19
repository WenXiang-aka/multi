using System;
using System.Collections.Generic;
namespace System.Windows.Input.Test
{
	public class KeyboardLayout
	{
		public static readonly KeyboardLayout Instance = new KeyboardLayout();
		private static readonly Dictionary<char, KeyPressInfo> printableChars = new Dictionary<char, KeyPressInfo>
		{

			{
				' ',
				new KeyPressInfo(Key.Space)
			},

			{
				',',
				new KeyPressInfo(Key.OemComma)
			},

			{
				'<',
				new KeyPressInfo(Key.OemComma, ModifierKeys.Shift)
			},

			{
				'.',
				new KeyPressInfo(Key.OemPeriod)
			},

			{
				'>',
				new KeyPressInfo(Key.OemPeriod, ModifierKeys.Shift)
			},

			{
				'/',
				new KeyPressInfo(Key.Oem2)
			},

			{
				'?',
				new KeyPressInfo(Key.Oem2, ModifierKeys.Shift)
			},

			{
				'-',
				new KeyPressInfo(Key.OemMinus)
			},

			{
				'_',
				new KeyPressInfo(Key.OemMinus, ModifierKeys.Shift)
			},

			{
				'=',
				new KeyPressInfo(Key.OemPlus)
			},

			{
				'+',
				new KeyPressInfo(Key.OemPlus, ModifierKeys.Shift)
			},

			{
				'[',
				new KeyPressInfo(Key.Oem4)
			},

			{
				'{',
				new KeyPressInfo(Key.Oem4, ModifierKeys.Shift)
			},

			{
				']',
				new KeyPressInfo(Key.Oem6)
			},

			{
				'}',
				new KeyPressInfo(Key.Oem6, ModifierKeys.Shift)
			},

			{
				'\\',
				new KeyPressInfo(Key.Oem5)
			},

			{
				'|',
				new KeyPressInfo(Key.Oem5, ModifierKeys.Shift)
			},

			{
				';',
				new KeyPressInfo(Key.Oem1)
			},

			{
				':',
				new KeyPressInfo(Key.Oem1, ModifierKeys.Shift)
			},

			{
				'`',
				new KeyPressInfo(Key.Oem3)
			},

			{
				'~',
				new KeyPressInfo(Key.Oem3, ModifierKeys.Shift)
			},

			{
				'\'',
				new KeyPressInfo(Key.Oem7)
			},

			{
				'"',
				new KeyPressInfo(Key.Oem7, ModifierKeys.Shift)
			},

			{
				'!',
				new KeyPressInfo(Key.D1, ModifierKeys.Shift)
			},

			{
				'@',
				new KeyPressInfo(Key.D2, ModifierKeys.Shift)
			},

			{
				'#',
				new KeyPressInfo(Key.D3, ModifierKeys.Shift)
			},

			{
				'$',
				new KeyPressInfo(Key.D4, ModifierKeys.Shift)
			},

			{
				'%',
				new KeyPressInfo(Key.D5, ModifierKeys.Shift)
			},

			{
				'^',
				new KeyPressInfo(Key.D6, ModifierKeys.Shift)
			},

			{
				'&',
				new KeyPressInfo(Key.D7, ModifierKeys.Shift)
			},

			{
				'*',
				new KeyPressInfo(Key.D8, ModifierKeys.Shift)
			},

			{
				'(',
				new KeyPressInfo(Key.D9, ModifierKeys.Shift)
			},

			{
				')',
				new KeyPressInfo(Key.D0, ModifierKeys.Shift)
			}
		};
		public KeyPressInfo GetKeyGestureForChar(char index)
		{
			KeyPressInfo result = null;
			KeyboardLayout.printableChars.TryGetValue(index, out result);
			return result;
		}
		public string GetInputForGesture(KeyPressInfo gesture)
		{
			string result;
			foreach (KeyValuePair<char, KeyPressInfo> current in KeyboardLayout.printableChars)
			{
				if (current.Value.Key == gesture.Key && current.Value.Modifiers == gesture.Modifiers)
				{
					result = current.Key.ToString();
					return result;
				}
			}
			result = "";
			return result;
		}
	}
}
