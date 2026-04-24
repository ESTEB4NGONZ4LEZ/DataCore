namespace DataCore.Core.Query
{
    public readonly struct SqlParameter
    {
        public string Name { get; }
        public object Value { get; }

        public SqlParameter(string name, object value)
        {
            Name = name;
            Value = value;
        }
    }
}
