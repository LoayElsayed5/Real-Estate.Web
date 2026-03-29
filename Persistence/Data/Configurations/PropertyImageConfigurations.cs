using DomainLayer.Models.PropertyModule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Persistence.Data.Configurations
{
    internal class PropertyImageConfigurations : IEntityTypeConfiguration<PropertyImage>
    {
        public void Configure(EntityTypeBuilder<PropertyImage> builder)
        {
            builder.ToTable("Property Images");

            builder.Property(pi => pi.AdditionalImage)
          .HasConversion(
              v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null), // List -> JSON string
              v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions)null) ?? new List<string>() // JSON string -> List
          )
          .Metadata.SetValueComparer(
              new ValueComparer<ICollection<string>>(
                  (c1, c2) => (c1 ?? new List<string>()).SequenceEqual(c2 ?? new List<string>()),
                  c => (c ?? new List<string>()).Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
                  c => (c ?? new List<string>()).ToList()
              )
          );

        }
    }
}
