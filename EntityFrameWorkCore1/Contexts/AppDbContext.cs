using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Demo.Entities;
using Demo.Configurations;
namespace Demo.Contexts
{
    internal class AppDbContext : DbContext
    {
        #region FLUENT API & Class Configuration 

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    modelBuilder.ApplyConfiguration(new EmployeeConfiguration());

        // modelBuilder.Entity<Employee>().HasKey(E => E.EmpId);
        // modelBuilder.Entity<Employee>().Property(E => E.Name)
        //             .IsRequired()
        //             .HasColumnType("varchar")
        //             .HasMaxLength(50);

        // modelBuilder.Entity<Employee>().Property(E => E.Age)
        //            .IsRequired(false);

        // modelBuilder.Entity<Employee>().Property(E => E.Salary)
        //             .HasColumnType("Money");

        //// modelBuilder.Entity<Employee>().Property(E => E.DateOfCreation)
        //          //   .HasDefaultValue(DateTime.Now);

        // modelBuilder.Entity<Employee>().Property(E => E.DateOfCreation)
        //           .HasDefaultValueSql("GetDate()");


        //modelBuilder.Entity<Employee>(E =>
        //{
        //    E.HasKey(E => E.EmpId);
        //    E.Property(E => E.Name)
        //                .IsRequired()
        //                .HasColumnType("varchar")
        //                .HasMaxLength(50);

        //   E.Property(E => E.Age)
        //               .IsRequired(false);

        //   E.Property(E => E.Salary)
        //                .HasColumnType("Money");

        //    // modelBuilder.Entity<Employee>().Property(E => E.DateOfCreation)
        //    //   .HasDefaultValue(DateTime.Now);

        //   E.Property(E => E.DateOfCreation)
        //              .HasDefaultValueSql("GetDate()");

        //});


        //base.OnModelCreating(modelBuilder);
        //}

        #endregion

        /// DbContext ==> is a class which is responsible for interacting with database
        /// DbSet<T> ==> is a class which is responsible for interacting with a table in database
        /// T ==> is a class which is responsible for mapping with table in database
        /// Step 1: Install Entity Framework Core Packages
        /// Step 2: Create Entity Classes [Poco Classes]
        /// Step 3: Create DbContext Class [Context Class]
        /// Step 4: Configure Connection String
        /// Step 5: Configure DbContext Class to use Connection String
        /// Step 6: Create Migration with Command Must install package for it 
        /// Step 7: Update Database
        /// 

        //override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    // configure DbContext class to use connection string

        //    // to open connection to sql server we create object from this class in Program.cs
        //    optionsBuilder.UseSqlServer("Server =.;Database = EFCoreDB;TrustServerCertificate=True;Trusted_Connection =True;");
        //}

        //public DbSet<Employee> Employees { get; set; }

        //public DbSet<Department> Departments { get; set; } // property for Departments table from datatype DBSet

    }
}
