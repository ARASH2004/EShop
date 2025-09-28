using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Shared.Exceptions
{
    public class NullOrEmptyDomainDataException: BaseDomainExeption
    {
        public NullOrEmptyDomainDataException()
        {
            
        }
        public NullOrEmptyDomainDataException(string massage):base(massage) 
        {
            
        }
        public static void CheckString(string value, string nameOfField)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new NullOrEmptyDomainDataException($"{nameOfField} is null or empty");
        }
    }
}
