using System.Diagnostics.CodeAnalysis;
using System.Text.Json;

namespace ConsoleAppEx
{
    public static class CommonHelper
    {
        public static TModel? DeserializeAnonymousType<TModel>([StringSyntax(StringSyntaxAttribute.Json)] string json, TModel edample) =>
            JsonSerializer.Deserialize<TModel>(json);
    }
}
