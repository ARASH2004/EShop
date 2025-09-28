using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.UserAgg.Events
{
    public class EditAdressEvent:BaseDomainEvent
    {
       
        public EditAdressEvent( User User ,Guid AddressId ,string State, string PostalCode)
        {
           
            var oldAddress = User.UserAddresses.FirstOrDefault(p=>p.Id == AddressId);
            if (oldAddress != null) 
            {
                User.UserAddresses.Remove(oldAddress);
                var UpdatedAddress = oldAddress.UpdateAddress(State, PostalCode);
                User.UserAddresses.Add(UpdatedAddress);
            }

        }
    }
}
