using LME.Core.Domain.Entities;
using LME.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LME.Data.efCore.Mapping
{
    class SMSProfileConfig : IEntityTypeConfiguration<SMSProfile>
    {
        public void Configure(EntityTypeBuilder<SMSProfile> builder)
        {
            builder.ToTable(nameof(SMSProfile));
        }
    }
}
