using System.Reflection;
using ClientTest.Attributes;

namespace ClientTest.Extensions
{
    public static class ObjectExtensions
    {
        public static IEnumerable<KeyValuePair<string, string?>> GetQueryParams<T>(this T model) =>
            model?.GetType()
                  .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                  .Where(prop => prop.GetValue(model) != null && prop.GetCustomAttribute<QueryIgnoreAttribute>() is null)
                  .Select(prop => new KeyValuePair<string, string?>(key: prop.GetCustomAttribute<PropertyAliasAttribute>()?.Alias ?? prop.Name,
                                                                    value: prop.GetValue(model)?.ToString()))
            ?? throw new ArgumentNullException(nameof(model));
    }

}
