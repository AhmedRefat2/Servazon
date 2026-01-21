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
    public class ReviewConfiguration : IEntityTypeConfiguration<Review>
    {
        public void Configure(EntityTypeBuilder<Review> builder)
        {
            builder.Property(x => x.Rating)
                         .IsRequired();

            builder.Property(x => x.Comment)
                   .HasMaxLength(1000);

            // One Review per ServiceRequest
            builder.HasIndex(x => x.ServiceRequestId)
                   .IsUnique();

            // ServiceRequest → Review (CASCADE)
            builder.HasOne(x => x.ServiceRequest)
                   .WithOne(x => x.Review)
                   .HasForeignKey<Review>(x => x.ServiceRequestId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Provider → Review (NO CASCADE)
            builder.HasOne(x => x.Provider)
                   .WithMany(x => x.Reviews)
                   .HasForeignKey(x => x.ProviderId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Customer → Review (NO CASCADE)
            builder.HasOne(x => x.Customer)
                   .WithMany()
                   .HasForeignKey(x => x.CustomerId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
