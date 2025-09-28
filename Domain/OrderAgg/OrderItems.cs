using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.OrderAgg
{
    public class OrderItems:BaseEntitie
    {
        public Guid OrderId { get;private set; }
        public double Price { get;private set; }
        public Guid ProductId { get;private set; }
        public int Count { get;private set; }
        public double TotalPrice =>Price*Count;

        public OrderItems(Guid OrderId ,Guid ProductId ,int Count )
        {
            this.OrderId = OrderId;
            this.ProductId = ProductId;
            this.Count = Count;
        }
        
        public OrderItems Update(int Count)
        {
            if (Count > 1)
            {
                this.Count = Count;
                return this;
            }
            else 
            {
                throw new ArgumentOutOfRangeException("it sould be atleast 1");
            }
        }
    }
}
