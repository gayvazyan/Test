using ConsoleAppEx.Enums;

namespace ConsoleAppEx.Extensions
{
    public static class EnumExtensions
    {
        public static TEnum AddFlagGeneric<TEnum>(this TEnum sourceStatusFlags, params TEnum[] additionFlags) where TEnum : struct, Enum
        {
            int result = Convert.ToInt32(sourceStatusFlags);

            foreach (var flag in additionFlags)
                result |= Convert.ToInt32(flag);

            return (TEnum)Enum.ToObject(typeof(TEnum), result);
        }

        public static TransactionStatus AddFlag(this TransactionStatus sourceStatusFlags, params TransactionStatus[] additionFlags)
        {
            foreach (var flag in additionFlags)
                sourceStatusFlags |= flag;

            return sourceStatusFlags;
        }
    }
}
