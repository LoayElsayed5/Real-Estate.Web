using DomainLayer.Models.PropertyModule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Data.Configurations
{
    internal class PropertyConfigurations : IEntityTypeConfiguration<Property>
    {
        public void Configure(EntityTypeBuilder<Property> builder)
        {
            builder.ToTable("Properties");

            builder.Property(p => p.Title)
                   .HasColumnType("varchar")
                   .HasMaxLength(150);

            builder.Property(p => p.Description)
                   .HasColumnType("varchar")
                   .HasMaxLength(500);

            builder.Property(p => p.PriceInCashSale)
                   .HasColumnType("decimal(18,2)");

            builder.Property(p => p.PriceInRent)
                   .HasColumnType("decimal(18,2)");

            builder.Property(p => p.Area)
       .HasColumnType("decimal(18,2)");

            builder.Property(p => p.PublisherEmail)
                   .HasColumnType("varchar")
                   .HasMaxLength(100);

            builder.HasOne(P => P.Images)
                .WithOne(PI => PI.property)
                .HasForeignKey<PropertyImage>(PI => PI.PropertyId)
                .IsRequired(true);


            builder.OwnsOne(P => P.location);


            builder.HasMany(P => P.installmentPlans)
                .WithOne(IP => IP.Property)
                .HasForeignKey(IP => IP.PropertyId)
                .IsRequired(true);
        }
    }
}
