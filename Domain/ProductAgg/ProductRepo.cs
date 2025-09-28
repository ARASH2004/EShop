using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.ProductAgg
{
    public interface ProductRepo
    {
        Task<Product> GetById(Guid Id);
        Task<List<Product>> GetAll();
        Task<Product> Save(Product product);
    }
}
