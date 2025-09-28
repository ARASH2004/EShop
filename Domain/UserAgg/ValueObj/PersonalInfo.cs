using Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.UserAgg.ValueObj
{
    public class PersonalInfo:BaseValueObj
    {
        public string FirstName { get; private set; }
        public string FamilyName { get; private set; }
        public string Gender { get; private set; }
        public PersonalInfo(string FirstName ,string FamilyName , bool Gender )
        {
            this.FirstName = FirstName;
            this.FamilyName = FamilyName;
            if (Gender)
            {
                this.Gender = "Femail";
            }
            else
            {
                this.Gender = "Mail";
            }
        }
    }
}
