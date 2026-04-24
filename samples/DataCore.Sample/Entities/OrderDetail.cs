using DataCore.Core.Attributes;

namespace DataCore.Sample.Entities
{
    [Table("OrderDetails")]
    public class OrderDetail
    {
        [PrimaryKey]
        public int OrderId { get; set; }

        [PrimaryKey]
        public int ProductId { get; set; }

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }
    }
}
