using System.ComponentModel.DataAnnotations;

namespace ProductService.Entities
{
    public class Product
    {
        [Key]
        public Guid ProductId { get; set; }

        public required string Name { get; set; }

        public int StockQty { get; set; }

        public decimal Price { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}