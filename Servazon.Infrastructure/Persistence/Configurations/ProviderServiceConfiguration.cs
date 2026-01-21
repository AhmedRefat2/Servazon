using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Servazon.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Servazon.Infrastructure.Persistence.Configurations
{
    internal class ProviderServiceConfiguration : IEntityTypeConfiguration<ProviderService>
    {
        public void Configure(EntityTypeBuilder<ProviderService> builder)
        {
            builder.Property(x => x.BasePrice)
                   .HasPrecision(10, 2)
                   .IsRequired();

            builder.Property(x => x.EstimatedDuration);

            builder.HasIndex(x => new { x.ProviderId, x.CategoryId })
                   .IsUnique();

            builder.HasOne(x => x.Category)
                   .WithMany(x => x.ProviderServices)
                   .HasForeignKey(x => x.CategoryId);
        }
    }
}
