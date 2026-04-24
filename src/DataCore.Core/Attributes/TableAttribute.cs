using System;

namespace DataCore.Core.Attributes
{
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class TableAttribute : Attribute
    {
        public string Name { get; }
        public string Schema { get; set; }

        public TableAttribute(string name) => Name = name;
    }
}
