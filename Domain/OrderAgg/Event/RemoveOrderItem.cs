using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.OrderAgg.Event
{
    public class RemoveOrderItem:BaseDomainEvent
    {
        public RemoveOrderItem(Order Order, Guid ItemId) 
        {
            var Item = Order.Items.Where(p=>p.Id == ItemId).FirstOrDefault();
            Order.Items.Remove(Item);
        }
    }
}
