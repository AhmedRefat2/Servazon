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
    public class AddressConfiguration : IEntityTypeConfiguration<Address>
    {
        public void Configure(EntityTypeBuilder<Address> builder)
        {
            builder.Property(x => x.Label)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(x => x.Street)
                   .IsRequired()
                   .HasMaxLength(250);

            builder.Property(x => x.City)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(x => x.Region)
                   .HasMaxLength(100);

            builder.HasIndex(x => new { x.UserId, x.IsDefault });
        }
    }
}
