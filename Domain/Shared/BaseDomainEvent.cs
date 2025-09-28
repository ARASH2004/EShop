using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Shared
{
    public class BaseDomainEvent
    {
        public DateTime CreatedDate { get;private set; }
        public BaseDomainEvent()
        {
            CreatedDate = DateTime.Now;
        }
    }
}
