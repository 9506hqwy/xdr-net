namespace RpcGen;

[AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
internal sealed class KeywordValueAttribute(string value) : Attribute
{
    public string Value { get; } = value;
}
