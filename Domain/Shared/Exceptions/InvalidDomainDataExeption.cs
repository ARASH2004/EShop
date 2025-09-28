using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Shared.Exceptions
{
    public class InvalidDomainDataExeption:BaseDomainExeption
    {
        public InvalidDomainDataExeption() { }
        public InvalidDomainDataExeption(string Message):base(Message) { }
        
    }
}
