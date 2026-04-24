namespace DataCore.Sample.Entities
{
    // Entidad sin atributos — configurada completamente por fluent builder
    public class Product
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string InternalCode { get; set; }
    }
}
