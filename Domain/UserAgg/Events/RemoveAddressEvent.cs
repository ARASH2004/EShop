using Domain.Shared;
using Domain.Shared.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.UserAgg.Events;

public class RemoveAddressEvent:BaseDomainEvent
{
   private UserAddress  RemoveAdress;
    public RemoveAddressEvent(User User,Guid AdressId)
    {
        
         RemoveAdress = User.UserAddresses.FirstOrDefault(p=>p.Id == AdressId);
        if (RemoveAdress != null)
        {
            User.UserAddresses.Remove(RemoveAdress);
        }
        else
        {
            throw new InvalidDomainDataExeption("no address founded");
        }

    }
}
