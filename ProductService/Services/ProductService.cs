using ProductService.DTOs;
using ProductService.Entities;
using ProductService.Repositories;

namespace ProductService.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;

        public ProductService(IProductRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<Product>> GetAll(int page, int pageSize)
        {
            return await _repo.GetAll(page, pageSize);
        }

        public async Task<Product?> GetById(Guid id)
        {
            return await _repo.GetById(id);
        }

        public async Task<Product> Create(ProductDto dto)
        {
            var product = new Product
            {
                Name = dto.Name,
                StockQty = dto.StockQty,
                Price = dto.Price
            };

            return await _repo.Create(product);
        }

        public async Task<bool> ReduceStock(Guid productId, int quantity)
        {
            var product = await _repo.GetById(productId);

            if (product == null)
                return false;

            if (product.StockQty < quantity)
                return false;

            product.StockQty -= quantity;

            await _repo.Update(product);

            return true;
        }
    }
}