using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace eComm.Catalog.API.Domain.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }
        public int ProductCode { get; set; }
        public string ProductName { get; set; }
        public string? ProductDesc { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal ProductCost { get; set; }
        public Category? Category { get; set; }
        public Brand? Brand { get; set; }
   

    }

    public class Brand
    {
        [Key]
        public int Id { get; set; }
        public string BandName { get; set; }
        public string BandDesc { get; set; } = string.Empty;
        public int? ProductId { get; set; }
        public Product? Product { get; set; }

    }

    public class Category
    {
        [Key]
        public int Id { get; set; }
        public int CategoryCode { get; set; }
        public string CategoryName { get; set; }
        public string CategoryDesc { get; set; }
        public int? ProductId { get; set; }
        public Product? Product { get; set; }
    }
}
