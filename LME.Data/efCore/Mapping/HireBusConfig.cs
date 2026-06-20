using LME.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LME.Data.efCore.Mapping
{
    class HireBusConfig : IEntityTypeConfiguration<HireBus>
    {
        public void Configure(EntityTypeBuilder<HireBus> builder)
        {
            builder.HasKey(x => x.Id);
            builder.ToTable(nameof(HireBus));
        }
    }
}
