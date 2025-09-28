using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.OrderAgg.Event
{
    public class AddOrderItem:BaseDomainEvent
    {
        public AddOrderItem(Order Order, Guid ProductId, int Count) 
        {
            var NewItem = new OrderItems(Order.Id, ProductId, Count);
            Order.Items.Add(NewItem);
        }
        
    }
}
