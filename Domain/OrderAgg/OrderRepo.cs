using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.OrderAgg
{
    public interface OrderRepo
    {
          Task<Order> Save(Order order);
          Task Remove();
          Task<Order> GetById(Guid id);
          Task<List<Order>> GetAllUserOrders(Guid UserId);
           
    }
}
