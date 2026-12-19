using System;
using System.Collections.Generic;
namespace System.Windows.Input.Test
{
    public class SendKeysParser
    {
        private string text;
        private int current = 0;
        private bool insideParentheses = false;
        private ModifierKeys currentModifiers = ModifierKeys.None;
        private List<KeyPressInfo> result = new List<KeyPressInfo>();
        private Dictionary<string, KeyPressInfo> specialValues = new Dictionary<string, KeyPressInfo>
        {

            {
                "+",
                new KeyPressInfo(Key.OemPlus, ModifierKeys.Shift)
            },

            {
                "^",
                new KeyPressInfo(Key.D6, ModifierKeys.Shift)
            },

            {
                "%",
                new KeyPressInfo(Key.D5, ModifierKeys.Shift)
            },

            {
                "{",
                new KeyPressInfo(Key.Oem4, ModifierKeys.Shift)
            },

            {
                "}",
                new KeyPressInfo(Key.Oem6, ModifierKeys.Shift)
            },

            {
                "[",
                new KeyPressInfo(Key.Oem4)
            },

            {
                "]",
                new KeyPressInfo(Key.Oem6)
            },

            {
                "(",
                new KeyPressInfo(Key.D9, ModifierKeys.Shift)
            },

            {
                ")",
                new KeyPressInfo(Key.D0, ModifierKeys.Shift)
            },

            {
                "~",
                new KeyPressInfo(Key.Oem3, ModifierKeys.Shift)
            },

            {
                "BACKSPACE",
                new KeyPressInfo(Key.Back)
            },

            {
                "BS",
                new KeyPressInfo(Key.Back)
            },

            {
                "BKSP",
                new KeyPressInfo(Key.Back)
            },

            {
                "CAPSLOCK",
                new KeyPressInfo(Key.Capital)
            },

            {
                "DEL",
                new KeyPressInfo(Key.Delete)
            },

            {
                "DELETE",
                new KeyPressInfo(Key.Delete)
            },

            {
                "DOWN",
                new KeyPressInfo(Key.Down)
            },

            {
                "END",
                new KeyPressInfo(Key.End)
            },

            {
                "ENTER",
                new KeyPressInfo(Key.Enter)
            },

            {
                "RETURN",
                new KeyPressInfo(Key.Return)
            },

            {
                "ESC",
                new KeyPressInfo(Key.Escape)
            },

            {
                "HELP",
                new KeyPressInfo(Key.Help)
            },

            {
                "HOME",
                new KeyPressInfo(Key.Home)
            },

            {
                "INSERT",
                new KeyPressInfo(Key.Insert)
            },

            {
                "INS",
                new KeyPressInfo(Key.Insert)
            },

            {
                "LEFT",
                new KeyPressInfo(Key.Left)
            },

            {
                "NUMLOCK",
                new KeyPressInfo(Key.NumLock)
            },

            {
                "PGDN",
                new KeyPressInfo(Key.Next)
            },

            {
                "PGUP",
                new KeyPressInfo(Key.Prior)
            },

            {
                "PRTSC",
                new KeyPressInfo(Key.Snapshot)
            },

            {
                "RIGHT",
                new KeyPressInfo(Key.Right)
            },

            {
                "SCROLLOCK",
                new KeyPressInfo(Key.Scroll)
            },

            {
                "TAB",
                new KeyPressInfo(Key.Tab)
            },

            {
                "UP",
                new KeyPressInfo(Key.Up)
            },

            {
                "F1",
                new KeyPressInfo(Key.F1)
            },

            {
                "F2",
                new KeyPressInfo(Key.F2)
            },

            {
                "F3",
                new KeyPressInfo(Key.F3)
            },

            {
                "F4",
                new KeyPressInfo(Key.F4)
            },

            {
                "F5",
                new KeyPressInfo(Key.F5)
            },

            {
                "F6",
                new KeyPressInfo(Key.F6)
            },

            {
                "F7",
                new KeyPressInfo(Key.F7)
            },

            {
                "F8",
                new KeyPressInfo(Key.F8)
            },

            {
                "F9",
                new KeyPressInfo(Key.F9)
            },

            {
                "F10",
                new KeyPressInfo(Key.F10)
            },

            {
                "F11",
                new KeyPressInfo(Key.F11)
            },

            {
                "F12",
                new KeyPressInfo(Key.F12)
            },

            {
                "F13",
                new KeyPressInfo(Key.F13)
            },

            {
                "F14",
                new KeyPressInfo(Key.F14)
            },

            {
                "F15",
                new KeyPressInfo(Key.F15)
            },

            {
                "F16",
                new KeyPressInfo(Key.F16)
            }
        };
        private char CurrentChar
        {
            get
            {
                return this.text[this.current];
            }
        }
        public static IEnumerable<KeyPressInfo> Parse(string text)
        {
            return new SendKeysParser().ParseSendKeysString(text);
        }
        public IEnumerable<KeyPressInfo> ParseSendKeysString(string text)
        {
            this.text = text;
            this.current = 0;
            int num = this.current;
            while (this.current < text.Length)
            {
                if (this.CurrentChar == '{')
                {
                    this.ParseCurly();
                    if (!this.insideParentheses && this.currentModifiers != ModifierKeys.None)
                    {
                        this.currentModifiers = ModifierKeys.None;
                    }
                }
                else
                {
                    if (this.CurrentChar == '~')
                    {
                        this.current++;
                        this.Add(Key.Return);
                        if (!this.insideParentheses && this.currentModifiers != ModifierKeys.None)
                        {
                            this.currentModifiers = ModifierKeys.None;
                        }
                    }
                    else
                    {
                        if (this.CurrentChar == '+')
                        {
                            this.currentModifiers |= ModifierKeys.Shift;
                            this.current++;
                        }
                        else
                        {
                            if (this.CurrentChar == '^')
                            {
                                this.currentModifiers |= ModifierKeys.Control;
                                this.current++;
                            }
                            else
                            {
                                if (this.CurrentChar == '%')
                                {
                                    this.currentModifiers |= ModifierKeys.Alt;
                                    this.current++;
                                }
                                else
                                {
                                    if (this.CurrentChar == '(')
                                    {
                                        if (this.insideParentheses)
                                        {
                                            this.Error("Unbalanced parentheses: unexpected second (");
                                        }
                                        this.insideParentheses = true;
                                        this.current++;
                                    }
                                    else
                                    {
                                        if (this.CurrentChar == ')')
                                        {
                                            if (!this.insideParentheses)
                                            {
                                                this.Error("Unbalanced parentheses: unexpected closing )");
                                            }
                                            this.insideParentheses = false;
                                            this.currentModifiers = ModifierKeys.None;
                                            this.current++;
                                        }
                                        else
                                        {
                                            if (this.IsPrintableChar())
                                            {
                                                this.ParseChar();
                                                if (!this.insideParentheses && this.currentModifiers != ModifierKeys.None)
                                                {
                                                    this.currentModifiers = ModifierKeys.None;
                                                }
                                            }
                                            else
                                            {
                                                this.Error("Unexpected character: '" + this.CurrentChar + "'");
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                if (num == this.current)
                {
                    this.Error("Didn't advance forward, stuck at parsing character '" + this.CurrentChar + "'");
                }
                num = this.current;
            }
            return this.result;
        }
        private void Error(string p)
        {
            throw new Exception(string.Concat(new object[]
            {
                p,
                Environment.NewLine,
                " at position ",
                this.current
            }));
        }
        private void ParseCurly()
        {
            foreach (KeyValuePair<string, KeyPressInfo> keyValuePair in this.specialValues)
            {
                string key = keyValuePair.Key;
                if (this.current + key.Length + 2 <= this.text.Length)
                {
                    if (this.text.Substring(this.current + 1, key.Length + 1).Equals(key + "}", StringComparison.OrdinalIgnoreCase))
                    {
                        this.current += key.Length + 2;
                        KeyPressInfo value = keyValuePair.Value;
                        this.Add(value);
                        return;
                    }
                }
            }
            int num = this.text.IndexOf('}', this.current);
            if (num == -1)
            {
                this.Error("Closing curly missing");
            }
            this.Error("Unknown key: " + this.text.Substring(this.current, num - this.current + 1));
        }
        private void Add(KeyPressInfo gesture)
        {
            if (this.currentModifiers != ModifierKeys.None)
            {
                gesture = new KeyPressInfo(gesture.Key, gesture.Modifiers | this.currentModifiers);
            }
            this.result.Add(gesture);
        }
        private void Add(Key key)
        {
            this.Add(new KeyPressInfo(key));
        }
        private void ParseChar()
        {
            ModifierKeys modifierKeys = ModifierKeys.None;
            string text = this.CurrentChar.ToString();
            KeyPressInfo keyGestureForChar = KeyboardLayout.Instance.GetKeyGestureForChar(text[0]);
            Key key;
            if (keyGestureForChar != null)
            {
                key = keyGestureForChar.Key;
                modifierKeys = keyGestureForChar.Modifiers;
            }
            else
            {
                if (char.IsUpper(text, 0))
                {
                    text = text.ToLower();
                    modifierKeys = ModifierKeys.Shift;
                }
                key = (Key)new KeyConverter().ConvertFromInvariantString(text);
            }
            if (key != Key.None)
            {
                this.Add(new KeyPressInfo(key, modifierKeys));
                this.current++;
            }
        }
        private bool IsPrintableChar()
        {
            return char.IsLetterOrDigit(this.CurrentChar) || KeyboardLayout.Instance.GetKeyGestureForChar(this.CurrentChar) != null;
        }
    }
}
