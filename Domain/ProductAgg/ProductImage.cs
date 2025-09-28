using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.ProductAgg
{
    public class ProductImage:BaseEntitie
    {
        public string ImageLocation { get; private set; }
        public Guid ProductId { get; private set; }
        public Product Product { get; private set; }
        public ProductImage(string ImageLocation , Guid ProductId )
        {
            this.ImageLocation = ImageLocation;
            this.ProductId = ProductId;
        }
    }
}
