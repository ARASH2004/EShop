using Domain.CategoryAgg;
using Domain.ProductAgg.Service;
using Domain.SellerAgg;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.ProductAgg
{
    public class Product:AggregateRoot
    {
        private readonly ProductService _ProductService;

        public string ProductName { get; private set; }
        public List<ProductImage> ImageLocation { get; private set; }
        public Guid CategoryId { get; private set; }
        public Category Category { get; private set; }
        public string ProductDesc { get; private set; }
        public Product(string ProductName,string Desc,Guid CategoryId,ProductService ProductService)
        {
            this.ProductName = ProductName;
            this.ProductDesc = Desc;
            this.CategoryId = CategoryId;
            _ProductService = ProductService;
        }
        public void AddImage(string ImageLocation)
        {

        }
        public void REmoveImage(string ImageLocation)
        {
        }
        public List<Seller> SellersOfProduct()
        {
            return _ProductService.SellersOfProduct(Id);
        }
    }
}
