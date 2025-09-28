using Domain.ProductAgg;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.SellerAgg
{
    public class SellerInventory:BaseEntitie
    {
        public Guid SellerId { get;private set; }
        public Seller Seller { get; private set; }
        public int Count { get; private set; }
        public Guid ProductId { get; private set; }
        public Product Product { get; private set; }
        public double Price { get; private set; }

        public SellerInventory(Guid sellerId, int count, Guid productId, double price)
        {
            if (price < 1 || count < 1)
            {
                throw new InvalidDataException();
            }
            SellerId = sellerId;
            Count = count;
            ProductId = productId;
            Price = price;
        }
        public void IncreaseInventory(int Count)
        {
            if (Count > 1)
            {
                this.Count += Count;
            }
            else
            {
                throw new ArgumentOutOfRangeException("atleast you nead 1");
            }
        }
        public void DecreaseInventory(int Count)
        {
            if (Count > 1)
            {
                this.Count -= Count;
            }
            else
            {
                throw new ArgumentOutOfRangeException("atleast you nead 1");
            }
        }
    }
}
