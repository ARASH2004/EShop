using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.UserAgg
{
    public interface UserRepo
    {
        Task Save (User User);
        Task Remove(Guid UserId);
        Task<User> Get (Guid UserId);
        Task<List<User>> GetAll ();
        Task<List <User>> GetAllRoyalUser();
    }
}
