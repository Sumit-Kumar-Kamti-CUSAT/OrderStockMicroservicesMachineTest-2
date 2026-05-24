using System.ComponentModel.DataAnnotations;

namespace OrderService.Entities
{
    public class Order
    {
        [Key]
        public Guid OrderId { get; set; }

        public Guid ProductId { get; set; }

        public int Quantity { get; set; }

        public string Status { get; set; } = "CREATED";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}