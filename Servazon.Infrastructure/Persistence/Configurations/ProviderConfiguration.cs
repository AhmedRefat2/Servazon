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
    public class ProviderConfiguration : IEntityTypeConfiguration<Provider>
    {
        public void Configure(EntityTypeBuilder<Provider> builder)
        {
            builder.Property(x => x.Bio)
                   .HasMaxLength(1000);

            builder.Property(x => x.NationalIdImageUrl)
                   .IsRequired()
                   .HasMaxLength(500);

            builder.Property(x => x.VerificationStatus)
                   .IsRequired();

            builder.Property(x => x.RatingAverage)
                   .HasDefaultValue(0);

            builder.Property(x => x.TotalCompletedOrders)
                   .HasDefaultValue(0);

            builder.HasOne(x => x.User)
                   .WithOne(x => x.Provider)
                   .HasForeignKey<Provider>(x => x.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(x => x.ProviderServices)
                   .WithOne(x => x.Provider)
                   .HasForeignKey(x => x.ProviderId);

            builder.HasMany(x => x.AssignedRequests)
                   .WithOne(x => x.Provider)
                   .HasForeignKey(x => x.ProviderId);
        }
    }
}
