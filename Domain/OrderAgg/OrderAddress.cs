using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.OrderAgg
{
    public class OrderAddress:BaseEntitie
    {
        public Guid OrderId { get; private set; }
        public string State { get; private set; }
        public string PostalCode { get; private set; }
        public Order Order { get; private set; }
        public OrderAddress(Guid  OrderId ,string State ,string PostalCode )
        {
            this.OrderId = OrderId;
            this.State = State;
            this.PostalCode = PostalCode;
        }
    }
}
