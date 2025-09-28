using Domain.Shared;
using Domain.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.SellerAgg.Events
{
    public class ChangestatusEvent:BaseDomainEvent
    {
        public ChangestatusEvent(Seller Seller,SellerStatus Status, string? Reason=null)
        {
            switch(Status)
            {
                case SellerStatus.inactive:
                    Seller.ChangeStatus(SellerStatus.inactive);
                    break;
                case SellerStatus.accepted:
                    Seller.ChangeStatus(SellerStatus.accepted);
                    break;
                case SellerStatus.rejected:
                    Seller.ChangeStatus(SellerStatus.rejected,Reason);
                    break;
            }
        }

    }
}
