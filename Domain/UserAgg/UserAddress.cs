using Domain.OrderAgg;
using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.UserAgg
{
    public class UserAddress:BaseEntitie
    {
        public Guid UserId { get; private set; }
        public string State { get; private set; }
        public string CityAddress { get; private set; }
        public string PostalCode { get; private set; }
        public User User { get; private set; }
        public bool IsActive { get; private set; }
        public UserAddress(Guid UserId,string CityAddress, string State, string PostalCode, User User)
        {
            this.UserId = UserId;
            this.State = State;
            this.CityAddress = CityAddress;
            this.PostalCode = PostalCode;
            this.User = User;
            this.IsActive = true;
        }
        public UserAddress UpdateAddress(string State , string CityAddress, string PostalCode)
        {
            this.State = State ;
            this.CityAddress = CityAddress;
            this.PostalCode = PostalCode;
            return this;
        }

        public void DeActive ()
        {
            this.IsActive = false;
        }
        public void Active()
        {
            this.IsActive = true;
        }
    }
}
