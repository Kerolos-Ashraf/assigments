using assigment_EFCORE02.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assigment_EFCORE02.Data.Configrations
{
    public class InstructorConfiguration : IEntityTypeConfiguration<Instructor>
    {
        public void Configure(EntityTypeBuilder<Instructor> builder)
        {
            builder.ToTable("Instructor");
            builder.HasKey(i => i.ID);

            builder.Property(i => i.Name)
                   .IsRequired()
                   .HasMaxLength(120);

            builder.Property(i => i.Salary)
                   .HasColumnType("decimal(18,2)");

            builder.Property(i => i.HourRateBouns)
                   .HasColumnName("HourRateBouns")
                   .HasColumnType("decimal(18,2)");

            builder.Property(i => i.Adress)
                   .HasMaxLength(250);

            builder.Property(i => i.Dept_ID)
                   .HasColumnName("Dept_ID");
            
        }
    }
}
