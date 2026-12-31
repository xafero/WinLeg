using System;
using System.Windows.Forms;

namespace WinLeg.Core
{
    public static class Parsing
    {
        public static int? ToNullable(int value)
        {
            return value == int.MinValue ? (int?)null : value;
        }

        public static Keys ParseKey(string text)
        {
            var result = Keys.None;
            foreach (var part in text.Split('+'))
            {
                var name = part.Trim();
                if (name.Equals("Ctrl", StringComparison.OrdinalIgnoreCase))
                    name = "Control";
                else if (name.Length == 1 && char.IsDigit(name[0]))
                    name = "D" + name;

                result |= (Keys)Enum.Parse(typeof(Keys), name, true);
            }
            return result;
        }
    }
}