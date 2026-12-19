using System;
using System.Collections.Generic;
namespace System.Windows.Input.Test
{
    public class SendKeys
    {
        /// <summary>
        /// 按键输入
        /// </summary>
        /// <param name="element"></param>
        /// <param name="text"></param>
        public static void Send(UIElement element, string text)
        {
            IEnumerable<KeyPressInfo> enumerable = SendKeysParser.Parse(text);
            foreach (KeyPressInfo current in enumerable)
            {
                SendKeys.Send(element, current.Key, current.Modifiers);
            }
        }
        /// <summary>
        /// 按键输入
        /// </summary>
        /// <param name="element"></param>
        /// <param name="key"></param>
        /// <param name="modifiers"></param>
        public static void Send(UIElement element, Key key, ModifierKeys modifiers)
        {
            KeyboardDevice keyboardDevice = InputManager.Current.PrimaryKeyboardDevice;
            if (modifiers != ModifierKeys.None)
            {
                MockKeyboardDevice instance = MockKeyboardDevice.Instance;
                instance.Modifiers = modifiers;
                keyboardDevice = instance;
            }
            SendKeys.RaiseKeyEvent(element, key, modifiers, keyboardDevice);
        }
        /// <summary>
        /// 字符串输入,中文输入适用
        /// </summary>
        /// <param name="element"></param>
        /// <param name="text"></param>
        public static void SendInput(UIElement element, string text)
        {
            InputManager current = InputManager.Current;
            InputDevice primaryKeyboardDevice = current.PrimaryKeyboardDevice;
            TextComposition composition = new TextComposition(current, element, text);
            TextCompositionEventArgs textCompositionEventArgs = new TextCompositionEventArgs(primaryKeyboardDevice, composition);
            textCompositionEventArgs.RoutedEvent = UIElement.PreviewTextInputEvent;
            element.RaiseEvent(textCompositionEventArgs);
            textCompositionEventArgs.RoutedEvent = UIElement.TextInputEvent;
            element.RaiseEvent(textCompositionEventArgs);
        }
        private static void RaiseKeyEvent(UIElement element, Key key, ModifierKeys modifiers, KeyboardDevice keyboardDevice)
        {
            PresentationSource inputSource = PresentationSource.FromVisual(element);
            int tickCount = Environment.TickCount;
            KeyEventArgs keyEventArgs = new KeyEventArgs(keyboardDevice, inputSource, tickCount, key);
            keyEventArgs.RoutedEvent = Keyboard.PreviewKeyDownEvent;
            element.RaiseEvent(keyEventArgs);
            keyEventArgs.RoutedEvent = Keyboard.KeyDownEvent;
            element.RaiseEvent(keyEventArgs);
            SendKeys.SendInputIfNecessary(element, key, modifiers, keyboardDevice);
            keyEventArgs.RoutedEvent = Keyboard.PreviewKeyUpEvent;
            element.RaiseEvent(keyEventArgs);
            keyEventArgs.RoutedEvent = Keyboard.KeyUpEvent;
            element.RaiseEvent(keyEventArgs);
        }
        private static void SendInputIfNecessary(UIElement element, Key key, ModifierKeys modifiers, KeyboardDevice keyboardDevice)
        {
            if (!modifiers.HasFlag(ModifierKeys.Control) && !modifiers.HasFlag(ModifierKeys.Alt))
            {
                string text = KeyboardLayout.Instance.GetInputForGesture(new KeyPressInfo(key, modifiers));
                if (text == "")
                {
                    text = SendKeys.GetInputFromKey(key);
                }
                if (!string.IsNullOrEmpty(text))
                {
                    if (modifiers == ModifierKeys.Shift)
                    {
                        text = text.ToUpperInvariant();
                    }
                    else
                    {
                        text = text.ToLowerInvariant();
                    }
                    SendKeys.SendInput(element, text);
                }
            }
        }
        private static string GetInputFromKey(Key key)
        {
            switch (key)
            {
                case Key.Back:
                case Key.Tab:
                case Key.Return:
                case Key.Escape:
                case Key.Space:
                case Key.Prior:
                case Key.Next:
                case Key.End:
                case Key.Home:
                case Key.Left:
                case Key.Up:
                case Key.Right:
                case Key.Down:
                    break;
                case Key.LineFeed:
                case Key.Clear:
                case Key.Pause:
                case Key.Capital:
                case Key.KanaMode:
                case Key.JunjaMode:
                case Key.FinalMode:
                case Key.HanjaMode:
                case Key.ImeConvert:
                case Key.ImeNonConvert:
                case Key.ImeAccept:
                case Key.ImeModeChange:
                    goto IL_8A;
                default:
                    switch (key)
                    {
                        case Key.Insert:
                        case Key.Delete:
                            break;
                        default:
                            goto IL_8A;
                    }
                    break;
            }
            string result = "";
            return result;
            IL_8A:
            result = new KeyConverter().ConvertToInvariantString(key);
            return result;
        }
    }
}
