using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    public static class Helper
    {
        public static bool IsValidName(this string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return false;
            if (name.Length < 3) return false;
            if (!char.IsUpper(name[0])) return false;
            if (name.Contains(' ')) return false;

            foreach(char c in name)
            {
                if (!char.IsLetter(c)) return false;
            }
            return true;
        }

        public static bool isValidClassName(this string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return false;
            if (name.Length != 5) return false;

            string letters = name.Substring(0, 2);
            string digits = name.Substring(2);

            return letters.All(char.IsUpper) && digits.All(char.IsDigit);
        }
    }
}
