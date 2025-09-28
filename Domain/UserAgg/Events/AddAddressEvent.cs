using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.UserAgg.Events;

public class AddAddressEvent:BaseDomainEvent
{
    private UserAddress UserAddress;
    public AddAddressEvent(User User, string CityAddress, string State, string PostalCode)
    {
       
        UserAddress = new UserAddress(User.Id, State,CityAddress, PostalCode,User);
        User.UserAddresses.Add(UserAddress);
    }

}

