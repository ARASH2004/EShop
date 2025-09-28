using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Shared.Exceptions
{
    public class BaseDomainExeption:Exception
    {
        public BaseDomainExeption() 
        { 
        }
        public BaseDomainExeption (string message) : base(message)
        {

        }

    }

}
