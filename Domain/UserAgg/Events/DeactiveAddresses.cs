using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.UserAgg.Events
{
    public class DeactiveAddresses:BaseDomainEvent
    {
        public DeactiveAddresses(User User , Guid AddresId)
        {
            User.UserAddresses.Where(a=>a.Id != AddresId).ToList().ForEach(a => a.DeActive());
        }
    }
}
