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
    internal class ServiceRequestConfiguration : IEntityTypeConfiguration<ServiceRequest>
    {
        public void Configure(EntityTypeBuilder<ServiceRequest> builder)
        {
            builder.Property(x => x.Description)
                   .IsRequired()
                   .HasMaxLength(2000);

            builder.Property(x => x.ImageUrls)
                   .HasColumnType("text");

            builder.Property(x => x.CurrentStatus)
                   .IsRequired();

            builder.HasOne(x => x.Address)
                   .WithMany()
                   .HasForeignKey(x => x.AddressId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Category)
                   .WithMany(x => x.ServiceRequests)
                   .HasForeignKey(x => x.CategoryId);

            builder.HasOne(x => x.Payment)
                   .WithOne(x => x.ServiceRequest)
                   .HasForeignKey<Payment>(x => x.ServiceRequestId);

            builder.HasOne(x => x.Review)
                   .WithOne(x => x.ServiceRequest)
                   .HasForeignKey<Review>(x => x.ServiceRequestId);

            builder.HasMany(x => x.ChatMessages)
                   .WithOne(x => x.ServiceRequest)
                   .HasForeignKey(x => x.ServiceRequestId);
        }
    }
}
