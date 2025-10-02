using ConsoleAppEx.Models;

namespace ConsoleAppEx.Extensions
{
    public static class MapperExtensions
    {
        public static string MapLanguageToStr(this Language lang) => ((int)lang).ToString();

        public static Language MapToLanguage(this string lang) => Enum.Parse<Language>(lang.ToUpper());

        public static Dictionary<Language, string> MapToLanguageDictionary(this IEnumerable<LangValueTranslation> translations) =>
            translations.ToDictionary(keySelector: t => t.Language.MapToLanguage(),
                                      elementSelector: t => t.Value);

        public static Dictionary<Language, string> MapToLanguageDictionary(this IEnumerable<LanguageValueTranslation> translations) =>
            translations.ToDictionary(keySelector: t => t.Language.MapToLanguage(),
                                      elementSelector: t => t.Value);

        public static bool MapStringToBool(this string request) => request.Equals("1") ? true : false;

        public static string MapBoolToString(this bool request) => request ? "1" : "0";
    }
}
