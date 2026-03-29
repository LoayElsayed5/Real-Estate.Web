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
    internal class InstallmentPlanConfiguration : IEntityTypeConfiguration<InstallmentPlan>
    {
        public void Configure(EntityTypeBuilder<InstallmentPlan> builder)
        {
            builder.ToTable("Installment Plans");

            builder.Property(ip => ip.DownPayment)
                   .HasColumnType("decimal(18,2)");

            builder.Property(ip => ip.MonthlyPayment)
                   .HasColumnType("decimal(18,2)");

            builder.Property(ip => ip.FinalPayment)
                   .HasColumnType("decimal(18,2)");
        }
    }
}
