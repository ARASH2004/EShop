using Domain.OrderAgg.Event;
using Domain.Shared;
using Domain.UserAgg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.OrderAgg
{
    public class Order:AggregateRoot
    {
        public Guid UserId { get; private set; }
        public User User { get; private set; }
        public List<OrderItems> Items { get; private set; }
        public OrderAddress Address { get; private set; }
        public double TotalPrice => Items.Sum(x => x.TotalPrice);
        public Order(Guid UserId, OrderAddress OrderAddress)
        {
            this.UserId = UserId;
            this.Address = OrderAddress;
        }
        public void AddItem(Guid ProductId, int Count)
        {
            BaseDomainEvent AddItem = new AddOrderItem(this , ProductId,Count);
            DomainEvents.Add(AddItem);
        }
        public void RemoveItem(Guid ItemId) 
        {
            BaseDomainEvent RemoveItem = new RemoveOrderItem(this , ItemId);
            DomainEvents.Add(RemoveItem);
        }
        public void UpdateItemCount(Guid ItemId , int Count) 
        {
            BaseDomainEvent UpdateItem = new UpdateOrderItem(this, ItemId, Count);
            DomainEvents.Add(UpdateItem);
        }
    }
}
