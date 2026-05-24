using ProductService.Entities;

namespace ProductService.Repositories
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAll(int page, int pageSize);

        Task<Product?> GetById(Guid id);

        Task<Product> Create(Product product);

        Task Update(Product product);
    }
}