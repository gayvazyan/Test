using System.Collections;
using System.Reflection;
using QueryParams.Attributes;

namespace QueryParams.Extentions
{
    public static class QueryParamExtensions
    {
        public static IEnumerable<KeyValuePair<string, object>> GetQueryParams<T>(this T model)
        {
            ArgumentNullException.ThrowIfNull(model);

            List<KeyValuePair<string, object>> queryParams = [];

            foreach (var prop in model?.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance)
                                                 .Where(prop => prop.GetValue(model) is not null && prop.GetCustomAttribute<QueryIgnoreAttribute>() is null))
            {
                var key = prop.GetCustomAttribute<QueryAliasAttribute>()?.Alias ?? prop.Name;

                if (prop.PropertyType != typeof(string) &&
                    prop.PropertyType.IsAssignableTo(typeof(IEnumerable)))
                {
                    foreach (var propItemValue in prop.GetValue(model) as IEnumerable)
                        queryParams.Add(new KeyValuePair<string, object>(key, propItemValue));
                }
                else
                    queryParams.Add(new KeyValuePair<string, object>(key, prop.GetValue(model)));
            }

            return queryParams;
        }

        public static string AddQueryParams(this string endpoint, object model) =>
            $"{endpoint}?{string.Join("&", model.GetQueryParams().Select(CreateQueryParamPair))}";

        public static string CreateQueryParamPair(KeyValuePair<string, object> pair) =>
            CreateQueryParamPair(pair.Key, pair.Value);

        public static string CreateQueryParamPair(string key, object value) =>
            $"{Uri.EscapeDataString(key)}={Uri.EscapeDataString(value?.ToString() ?? string.Empty)}";
    }
}
