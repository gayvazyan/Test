namespace QueryParams.Attributes
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public class QueryAliasAttribute : Attribute
    {
        public QueryAliasAttribute(string queryAlias)
        {
            Alias = queryAlias ?? throw new ArgumentNullException(nameof(queryAlias));
        }

        public string Alias { get; }
    }
}
