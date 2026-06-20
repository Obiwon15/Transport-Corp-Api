using LME.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace LME.Data.efCore.Mapping
{
    class AgentCommissionConfig : IEntityTypeConfiguration<AgentCommission>
    {
        public void Configure(EntityTypeBuilder<AgentCommission> builder)
        {
            builder.HasKey(x => x.Id);
            builder.ToTable(nameof(AgentCommission));
        }
    }
}
