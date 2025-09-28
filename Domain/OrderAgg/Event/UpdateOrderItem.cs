using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.OrderAgg.Event
{
    public class UpdateOrderItem:BaseDomainEvent
    {
        public UpdateOrderItem(Order Order, Guid ItemId,int Count) 
        {
          var OldItem = Order.Items.Where(p=>p.Id == ItemId).FirstOrDefault();
          Order.Items.Remove(OldItem);
          var NewItem =OldItem.Update(Count);
          Order.Items.Add(NewItem);
          
        }
    }
}
