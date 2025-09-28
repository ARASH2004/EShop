using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.UserAgg.Service
{
    public interface IUserServicesRepo
    {
        bool IsEmailExist(string Email);
        bool IsPhoneNumberExist (string PhoneNumber);
        bool IsAddressExist(string CityAddress, string State, string PostalCode);
    }
}
