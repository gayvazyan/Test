using AutoMapperTest.Models.BankClientWrapper.Enums;
using AutoMapperTest.Models.Shared;
using System.Globalization;

namespace AutoMapperTest.Extensions
{
    public static class MapperExtensions
    {
        private static readonly string[] dateTimeFormats = { "dd.MM.yyyy", "dd.MM.yyyy HH:mm:ss", "dd.MM.yy", "dd.MM.yy HH:mm:ss", "dd/MM/yyyy", "dd/MM/yyyy HH:mm:ss", "dd/MM/yy", "dd/MM/yy HH:mm:ss" };

        public static string MapEnumAsValueToString<T>(this T lang) where T : Enum => Convert.ChangeType(lang, Enum.GetUnderlyingType(typeof(T))).ToString();

        public static Language MapToLanguage(this string lang) => Enum.Parse<Language>(lang, true);

        public static Dictionary<Language, string> MapToLanguageDictionary(this IEnumerable<LangValueTranslation> translations) =>
            translations.ToDictionary(keySelector: t => t.Language.MapToLanguage(),
                                      elementSelector: t => t.Value);

        public static Dictionary<Language, string> MapToLanguageDictionary(this IEnumerable<LanguageValueTranslation> translations) =>
            translations.ToDictionary(keySelector: t => t.Language.MapToLanguage(),
                                      elementSelector: t => t.Value);

        public static bool MapStringToBool(this string request) => request.Equals("1") ? true : false;

        public static string MapBoolToString(this bool request) => request ? "1" : "0";

        public static DateTime MapStringToDate(this string request) => !string.IsNullOrEmpty(request) ? DateTime.ParseExact(request, "dd.MM.yyyy", CultureInfo.InvariantCulture) : default;

        public static string MapDateTimeToString(this DateTime request) => request.ToString("dd/MM/yyyy HH:mm:ss");

        public static DateTime MapStringToDateTime(this string request) => !string.IsNullOrEmpty(request) ? DateTime.ParseExact(request, dateTimeFormats, CultureInfo.InvariantCulture, DateTimeStyles.None) : default;

        public static Gender MapSexToGender(this string request) => request.Equals("M") ? Gender.Male : Gender.Female;

    }
}
