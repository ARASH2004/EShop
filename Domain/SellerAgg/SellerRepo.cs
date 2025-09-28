using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.SellerAgg
{
    public interface SellerRepo
    {
        Task<List<SellerInventory>> LoadProductsOfSeller( Guid sellerId );
        Task<List<Seller>> LoadSellerOfProduct ( Guid productId );
        Task SaveSeller(Seller seller );
        Task DeleteSeller( Guid sellerId );
    }
}
