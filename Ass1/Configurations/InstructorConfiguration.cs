using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ass1.Entities;

namespace Ass1.Configurations
{
    internal class InstructorConfiguration: IEntityTypeConfiguration<Instructor>
    {
        public void Configure(EntityTypeBuilder<Instructor> Ins)
        {
            Ins.ToTable("Instructors", "dbo");
            Ins.HasKey(i => i.ID);
            Ins.Property(i => i.ID)
                .HasColumnName("InstructorID");
                
            Ins.Property(i => i.Name)
                .IsRequired()
                .HasMaxLength(100);

            Ins.Property(i => i.Bouns)
                .HasColumnType("decimal(18,2)")
                .HasDefaultValue(0);
            Ins.Property(i => i.Salary)
                .HasColumnType("decimal(18,2)")
                .IsRequired();
            Ins.Property(i => i.Address)
                .HasMaxLength(200);
            Ins.Property(i => i.HourRate)
                .HasColumnType("decimal(18,2)")
                .IsRequired();
            Ins.Property(i => i.Dept_ID)
                .IsRequired();
        }

    }
}
