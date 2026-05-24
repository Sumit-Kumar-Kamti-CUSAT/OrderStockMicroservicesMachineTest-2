using ProductService.DTOs;
using ProductService.Entities;

namespace ProductService.Services
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetAll(int page, int pageSize);

        Task<Product?> GetById(Guid id);

        Task<Product> Create(ProductDto dto);

        Task<bool> ReduceStock(Guid productId, int quantity);
    }
}