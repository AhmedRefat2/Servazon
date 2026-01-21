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
    internal class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.Property(x => x.Amount)
                   .HasPrecision(10, 2)
                   .IsRequired();

            builder.Property(x => x.PlatformCommission)
                   .HasPrecision(10, 2);

            builder.Property(x => x.ProviderNetAmount)
                   .HasPrecision(10, 2);

            builder.Property(x => x.ProviderTransactionId)
                   .HasMaxLength(200);
        }
    }
}
