using OrderService.DTOs;
using OrderService.Entities;

namespace OrderService.Services
{
    public interface IOrderService
    {
        Task<Order?> Create(CreateOrderDto dto);

        Task<IEnumerable<Order>> GetAll();
    }
}