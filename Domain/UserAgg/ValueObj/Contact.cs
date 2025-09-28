using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.UserAgg.ValueObj
{
    public class Contact:BaseValueObj
    {
        public string  Email { get; private set; }
        public string PhoneNumber { get; private set; }
        public Contact(string Email ,string PhoneNumber)
        {
            this.Email = Email;
            this.PhoneNumber = PhoneNumber;
        }
    }
}
