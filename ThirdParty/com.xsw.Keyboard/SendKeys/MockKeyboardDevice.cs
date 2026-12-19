using System;
namespace System.Windows.Input.Test
{
	internal class MockKeyboardDevice : KeyboardDevice
	{
		private static MockKeyboardDevice mInstance;
		public new ModifierKeys Modifiers
		{
			get;
			set;
		}
		public static MockKeyboardDevice Instance
		{
			get
			{
				if (MockKeyboardDevice.mInstance == null)
				{
					MockKeyboardDevice.mInstance = new MockKeyboardDevice();
				}
				return MockKeyboardDevice.mInstance;
			}
		}
		private MockKeyboardDevice() : base(InputManager.Current)
		{
			InputManager current = InputManager.Current;
			PreProcessInputEventHandler delegateForMethod = this.GetDelegateForMethod<PreProcessInputEventHandler>(this, "PreProcessInput");
			current.PreProcessInput -= delegateForMethod;
			NotifyInputEventHandler delegateForMethod2 = this.GetDelegateForMethod<NotifyInputEventHandler>(this, "PreNotifyInput");
			current.PreNotifyInput -= delegateForMethod2;
			ProcessInputEventHandler delegateForMethod3 = this.GetDelegateForMethod<ProcessInputEventHandler>(this, "PostProcessInput");
			current.PostProcessInput -= delegateForMethod3;
			object fieldValue = this.GetFieldValue("_TsfManager").GetFieldValue("_value");
			delegateForMethod = this.GetDelegateForMethod<PreProcessInputEventHandler>(fieldValue, "PreProcessInput");
			current.PreProcessInput -= delegateForMethod;
			delegateForMethod3 = this.GetDelegateForMethod<ProcessInputEventHandler>(fieldValue, "PostProcessInput");
			current.PostProcessInput -= delegateForMethod3;
			object fieldValue2 = this.GetFieldValue("_textcompositionManager").GetFieldValue("_value");
			delegateForMethod = this.GetDelegateForMethod<PreProcessInputEventHandler>(fieldValue2, "PreProcessInput");
			current.PreProcessInput -= delegateForMethod;
			delegateForMethod3 = this.GetDelegateForMethod<ProcessInputEventHandler>(fieldValue2, "PostProcessInput");
			current.PostProcessInput -= delegateForMethod3;
		}
		private T GetDelegateForMethod<T>(object target, string methodName)
		{
			object obj = Delegate.CreateDelegate(typeof(T), target, methodName);
			return (T)((object)obj);
		}
		protected override KeyStates GetKeyStatesFromSystem(Key key)
		{
			return this.GetKeyStatesCore(key, this.Modifiers);
		}
		private KeyStates GetKeyStatesCore(Key key, ModifierKeys Modifiers)
		{
			KeyStates result;
			switch (key)
			{
			case Key.LeftShift:
			case Key.RightShift:
				result = (((Modifiers & ModifierKeys.Shift) == ModifierKeys.Shift) ? KeyStates.Down : KeyStates.None);
				break;
			case Key.LeftCtrl:
			case Key.RightCtrl:
				result = (((Modifiers & ModifierKeys.Control) == ModifierKeys.Control) ? KeyStates.Down : KeyStates.None);
				break;
			case Key.LeftAlt:
			case Key.RightAlt:
				result = (((Modifiers & ModifierKeys.Alt) == ModifierKeys.Alt) ? KeyStates.Down : KeyStates.None);
				break;
			default:
				result = KeyStates.None;
				break;
			}
			return result;
		}
	}
}
