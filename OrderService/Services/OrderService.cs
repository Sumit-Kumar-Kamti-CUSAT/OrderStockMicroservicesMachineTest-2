using OrderService.DTOs;
using OrderService.Entities;
using OrderService.Repositories;

namespace OrderService.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _repo;
        private readonly HttpClient _httpClient;

        public OrderService(IOrderRepository repo, HttpClient httpClient)
        {
            _repo = repo;
            _httpClient = httpClient;
        }

        public async Task<Order?> Create(CreateOrderDto dto)
        {
            var response = await _httpClient.GetAsync(
                $"https://localhost:7001/api/Product");

            if (!response.IsSuccessStatusCode)
                return null;

            var order = new Order
            {
                ProductId = dto.ProductId,
                Quantity = dto.Quantity
            };

            return await _repo.Create(order);
        }

        public async Task<IEnumerable<Order>> GetAll()
        {
            return await _repo.GetAll();
        }
    }
}