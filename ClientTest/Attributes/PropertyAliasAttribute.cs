

namespace ClientTest.Attributes
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
    public class PropertyAliasAttribute : Attribute
    {
        public string Alias { get; private set; }

        public PropertyAliasAttribute(string aliasValue)
        {
            Alias = aliasValue;

        }
    }
}
