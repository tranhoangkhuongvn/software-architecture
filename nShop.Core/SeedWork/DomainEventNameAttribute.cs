namespace nShop.Core.SeedWork
{
    [AttributeUsage(AttributeTargets.Class)]
    public class DomainEventNameAttribute(string name) : Attribute
    {
        public string Name { get; } = name;
    }
}
