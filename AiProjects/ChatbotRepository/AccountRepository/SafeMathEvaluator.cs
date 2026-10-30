using System;
using System.Globalization;

namespace AiProjects
{
    public sealed class SafeMathEvaluator
    {
        private string text;
        private int index;

        public decimal Evaluate(string expression)
        {
            if (string.IsNullOrWhiteSpace(expression) || expression.Length > 1000)
                throw new ArgumentException("Invalid expression.");
            text = expression;
            index = 0;
            decimal result = ParseExpression();
            SkipSpace();
            if (index != text.Length) throw new FormatException("Unexpected character.");
            return result;
        }

        private decimal ParseExpression()
        {
            decimal value = ParseTerm();
            while (true)
            {
                SkipSpace();
                if (Take('+')) value = checked(value + ParseTerm());
                else if (Take('-')) value = checked(value - ParseTerm());
                else return value;
            }
        }

        private decimal ParseTerm()
        {
            decimal value = ParseFactor();
            while (true)
            {
                SkipSpace();
                if (Take('*')) value = checked(value * ParseFactor());
                else if (Take('/'))
                {
                    decimal divisor = ParseFactor();
                    if (divisor == 0m) throw new DivideByZeroException();
                    value = value / divisor;
                }
                else return value;
            }
        }

        private decimal ParseFactor()
        {
            SkipSpace();
            if (Take('+')) return ParseFactor();
            if (Take('-')) return checked(-ParseFactor());
            if (Take('('))
            {
                decimal value = ParseExpression();
                SkipSpace();
                if (!Take(')')) throw new FormatException("Missing closing parenthesis.");
                return value;
            }
            int start = index;
            while (index < text.Length && ((text[index] >= '0' && text[index] <= '9') || text[index] == '.')) index++;
            if (start == index) throw new FormatException("Number expected.");
            decimal number;
            if (!decimal.TryParse(text.Substring(start, index - start), NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out number)) throw new FormatException("Invalid number.");
            return number;
        }

        private void SkipSpace()
        {
            while (index < text.Length && char.IsWhiteSpace(text[index])) index++;
        }

        private bool Take(char c)
        {
            if (index < text.Length && text[index] == c) { index++; return true; }
            return false;
        }
    }
}
