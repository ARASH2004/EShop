using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.SellerAgg.Events
{
    public class IncreaseInventoryCount:BaseDomainEvent
    {
        public IncreaseInventoryCount(SellerInventory SellerInventory , int Count) 
        {
            SellerInventory.IncreaseInventory(Count);
        }
    }
}
