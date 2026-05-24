using OrderService.Entities;

namespace OrderService.Repositories
{
    public interface IOrderRepository
    {
        Task<Order> Create(Order order);

        Task<IEnumerable<Order>> GetAll();
    }
}