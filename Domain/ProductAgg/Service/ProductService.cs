using Domain.SellerAgg;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.ProductAgg.Service
{
    public interface ProductService
    {
        List<Seller> SellersOfProduct(Guid ProductId);
    }
}
