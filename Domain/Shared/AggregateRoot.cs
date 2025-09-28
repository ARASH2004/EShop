using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Shared
{
    public class AggregateRoot:BaseEntitie
    {
        private readonly List<BaseDomainEvent> _BaseDomainEvent = new List<BaseDomainEvent>();
        [NotMapped]
        public List<BaseDomainEvent> DomainEvents => _BaseDomainEvent;
        public void AddDomainEvent(BaseDomainEvent domainEvent)
        {
            _BaseDomainEvent.Add(domainEvent);
        }
        public void RemoveDomainEvent(BaseDomainEvent domainEvent)
        {
            _BaseDomainEvent?.Remove(domainEvent);
        }
    }
}
