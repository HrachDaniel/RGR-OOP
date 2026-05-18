using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RGR.Logic
{
    public static class NumeralSystemOperations
    {
        // Допоміжний метод: символ у число
        private static int CharToInt(char c)
        {
            if (c >= '0' && c <= '9') return c - '0';
            if (c >= 'A' && c <= 'F') return c - 'A' + 10;
            if (c >= 'a' && c <= 'f') return c - 'a' + 10;
            throw new Exception($"Неприпустимий символ '{c}' для системи числення.");
        }

        // Допоміжний метод: число у символ
        private static char IntToChar(int n)
        {
            if (n >= 0 && n <= 9) return (char)(n + '0');
            if (n >= 10 && n <= 15) return (char)(n - 10 + 'A');
            throw new Exception("Помилка конвертації числа в символ.");
        }

        // Переведення з будь-якої системи у десяткову (внутрішній формат Long)
        public static long ToDecimal(string number, int fromBase)
        {
            if (string.IsNullOrEmpty(number)) return 0;

            long result = 0;
            long power = 1;
            bool isNegative = number[0] == '-';
            int startIndex = isNegative ? 1 : 0;

            for (int i = number.Length - 1; i >= startIndex; i--)
            {
                int val = CharToInt(number[i]);
                if (val >= fromBase) throw new Exception("Символ не відповідає обраній базі.");
                result += val * power;
                power *= fromBase;
            }
            return isNegative ? -result : result;
        }

        // Переведення з десяткової у будь-яку систему
        public static string FromDecimal(long number, int toBase)
        {
            if (number == 0) return "0";

            string result = "";
            bool isNegative = number < 0;
            if (isNegative) number = -number;

            while (number > 0)
            {
                result = IntToChar((int)(number % toBase)) + result;
                number /= toBase;
            }
            return isNegative ? "-" + result : result;
        }

        // 1. Конвертація
        public static string ConvertBase(string number, int fromBase, int toBase)
        {
            long dec = ToDecimal(number, fromBase);
            return FromDecimal(dec, toBase);
        }

        // 2. Додавання
        public static string Add(string num1, int base1, string num2, int base2, int resultBase)
        {
            long dec1 = ToDecimal(num1, base1);
            long dec2 = ToDecimal(num2, base2);
            return FromDecimal(dec1 + dec2, resultBase);
        }

        // 3. Множення
        public static string Multiply(string num1, int base1, string num2, int base2, int resultBase)
        {
            long dec1 = ToDecimal(num1, base1);
            long dec2 = ToDecimal(num2, base2);
            return FromDecimal(dec1 * dec2, resultBase);
        }
    }
}