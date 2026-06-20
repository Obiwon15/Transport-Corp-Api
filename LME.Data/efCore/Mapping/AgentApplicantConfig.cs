using System;
using System.Collections.Generic;
using System.Text;
using LME.Core.Domain.Entities;
using LME.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LME.Data.efCore.Mapping
{
    class AgentApplicantConfig : IEntityTypeConfiguration<AgentApplicant>
    {
        public void Configure(EntityTypeBuilder<AgentApplicant> builder)
        {
            builder.ToTable(nameof(AgentApplicant));

        }
    }
}
