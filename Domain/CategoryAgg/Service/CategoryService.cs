using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.CategoryAgg.Service
{
    public interface CategoryService
    {
        bool IsCategoryExist(Guid categoryId , Guid? ParentId = null);
    }
}
