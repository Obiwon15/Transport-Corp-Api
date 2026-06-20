using LME.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LME.Data.efCore.Mapping
{
    class HirePassengerConfig : IEntityTypeConfiguration<HirePassenger>
    {
        public void Configure(EntityTypeBuilder<HirePassenger> builder)
        {
            builder.HasKey(x => x.Id);
            builder.ToTable(nameof(HirePassenger));
        }
    }
}
