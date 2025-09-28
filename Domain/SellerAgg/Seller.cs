using Domain.SellerAgg.Events;
using Domain.Shared;
using Domain.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.SellerAgg
{
    public class Seller:AggregateRoot
    {
        public string ShopName { get; private set; }
        public SellerStatus Status { get; private set; }
        public List<SellerInventory> Inventory { get; private set; }
        public string RejectionDesc { get; private set; }
        public Seller(string ShopName)
        {
           Status= SellerStatus.New;
            this.ShopName = ShopName;
        }
        public void ChangeStatus(SellerStatus Status, string? Reason = null)
        {
            this.Status = Status;
            if (Reason != null)
            {
                RejectionDesc = Reason;
            }
        }
                        //Events//
        public void ActiveateSeller()
        {
            BaseDomainEvent Accept = new ChangestatusEvent(this,SellerStatus.accepted);
            AddDomainEvent(Accept);

        }
        public void RemoveSeller()
        {
            BaseDomainEvent Remove = new ChangestatusEvent(this, SellerStatus.inactive);
            AddDomainEvent (Remove);
        }
        public void RejectSeller(string Reason)
        {
            BaseDomainEvent Reject = new ChangestatusEvent(this, SellerStatus.rejected,Reason);
            AddDomainEvent(Reject);
        }
      
    }
}
