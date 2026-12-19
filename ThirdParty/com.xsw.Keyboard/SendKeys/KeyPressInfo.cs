using System;
namespace System.Windows.Input.Test
{
	public class KeyPressInfo
	{
		public Key Key
		{
			get;
			set;
		}
		public ModifierKeys Modifiers
		{
			get;
			set;
		}
		public KeyPressInfo(Key key)
		{
			this.Key = key;
			this.Modifiers = ModifierKeys.None;
		}
		public KeyPressInfo(Key key, ModifierKeys modifierKeys)
		{
			this.Key = key;
			this.Modifiers = modifierKeys;
		}
		public override string ToString()
		{
			string text = this.Key.ToString();
			if (this.Modifiers != ModifierKeys.None)
			{
				text = this.Modifiers.ToString() + " + " + text;
			}
			return text;
		}
	}
}
