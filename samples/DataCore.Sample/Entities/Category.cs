using DataCore.Core.Attributes;

namespace DataCore.Sample.Entities
{
    [Table("Categories")]
    public class Category
    {
        [PrimaryKey]
        [Column("category_code")]
        public string CategoryCode { get; set; }

        public string Description { get; set; }
    }
}
