namespace ConsoleAppEx.Extensions
{
    public static class StringExtensions
    {
        public static string MaskCardNumber(this string input, int firstDigitLength = 6, int lastDigitLength = 2, char mark = 'x') =>
            string.Concat(input.Substring(0, firstDigitLength), new String(mark, input.Length - firstDigitLength - lastDigitLength), input.Substring(input.Length - firstDigitLength, lastDigitLength));
    }
}
