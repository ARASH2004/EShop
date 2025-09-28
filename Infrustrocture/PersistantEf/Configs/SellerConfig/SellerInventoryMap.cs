using Domain.OrderAgg;
using Domain.SellerAgg;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrustrocture.PersistantEf.Configs.SellerConfig
{
    public class SellerInventoryMap : IEntityTypeConfiguration<SellerInventory>
    {
        public void Configure(EntityTypeBuilder<SellerInventory> builder)
        {
            throw new NotImplementedException();
        }
    }
}
