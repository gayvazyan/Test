namespace ConsoleAppEx.Hepler
{
    public class MaskHelper
    {
        public static string MaskCard(string cardNumber, int firstDigitLength = 4, int lastDigitLength = 4, char mark = 'x')
        {
            return MaskString(cardNumber, firstDigitLength, lastDigitLength, mark);
        }
        private static string MaskString(string str, int firstDigitLength, int lastDigitLength, char mark)
        {
            var firstDigits = str.Substring(0, firstDigitLength);
            var lastDigits = str.Substring(str.Length - lastDigitLength, lastDigitLength);

            var requiredMask = new String(mark, str.Length - firstDigits.Length - lastDigits.Length);

            var maskedString = string.Concat(firstDigits, requiredMask, lastDigits);

            return maskedString;
        }
    }
}
