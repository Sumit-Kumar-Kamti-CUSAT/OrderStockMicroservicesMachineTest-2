namespace ProductService.DTOs
{
    public class ProductDto
    {
        public required string Name { get; set; }

        public int StockQty { get; set; }

        public decimal Price { get; set; }
    }
}