using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Shared.Exceptions
{
    public class DataIsDuplicatedExeption : BaseDomainExeption
    {
        public DataIsDuplicatedExeption()
        {
        }

        public DataIsDuplicatedExeption(string message) : base(message)
        {
        }
    }
}
