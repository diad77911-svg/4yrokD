using System;
using System.Text;

namespace DecimalNumberTask
{

    public struct DecimalNumber
    {
        private readonly long value;

        public DecimalNumber(long value)
        {
            this.value = value;
        }

        public string ToBinary()
        {
            return ConvertToBase(2);
        }

        public string ToOctal()
        {
            return ConvertToBase(8);
        }

        public string ToHexadecimal()
        {
            return ConvertToBase(16);
        }

    
        private string ConvertToBase(int radix)
        {
            if (radix < 2 || radix > 16)
                throw new ArgumentOutOfRangeException(nameof(radix), "radix must be between 2 and 16.");

            if (value == 0)
                return "0";

        
            bool isNegative = value < 0;
            long absValue = Math.Abs(value);

            const string digits = "0123456789ABCDEF";
            var result = new StringBuilder();

            while (absValue > 0)
            {
                int remainder = (int)(absValue % radix);
                result.Insert(0, digits[remainder]);
                absValue /= radix;
            }

            if (isNegative)
                result.Insert(0, "-");

            return result.ToString();
        }

        public override string ToString()
        {
            return value.ToString();
        }
    }
}