using Demo.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Configurations
{
    
    //  internal class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    //{
        //public void Configure(EntityTypeBuilder<Employee> E)
        //{
        //    E.HasKey(E => E.EmpId);
        //    E.Property(E => E.Name)
        //                .IsRequired()
        //                .HasColumnType("varchar")
        //                .HasMaxLength(50);

        //    E.Property(E => E.Age)
        //                .IsRequired(false);

        //    E.Property(E => E.Salary)
        //                 .HasColumnType("Money");

        //    // modelBuilder.Entity<Employee>().Property(E => E.DateOfCreation)
        //    //   .HasDefaultValue(DateTime.Now);

        //    E.Property(E => E.DateOfCreation)
        //               .HasDefaultValueSql("GetDate()");
        //}
   // }
}
