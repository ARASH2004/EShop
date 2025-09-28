using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.UserAgg.Events
{
    public class ActiveAddressEvent:BaseDomainEvent
    {
        public ActiveAddressEvent(User User , Guid AddresId) 
        {
           var Address= User.UserAddresses.FirstOrDefault(a => a.Id == AddresId);
            Address.Active();
        }
    }
}
