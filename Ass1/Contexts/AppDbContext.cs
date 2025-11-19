using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Ass1.Entities;
using Ass1.Configurations;

namespace Ass1.Contexts
{
    class AppDbContext : DbContext
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new InstructorConfiguration());

            /// Configure many-to-many relationship between Course and Student
            modelBuilder.Entity<Stud_Course>().HasKey(SC => new { SC.Course_ID, SC.Stud_ID });
            modelBuilder.Entity<Stud_Course>().HasOne(SC => SC.Student)
                .WithMany(S => S.Stud_Courses)
                .HasForeignKey(SC => SC.Stud_ID);
            modelBuilder.Entity<Stud_Course>().HasOne(SC => SC.Course)
                .WithMany(C => C.Stud_Courses)
                .HasForeignKey(SC => SC.Course_ID);
            /// end 

            /// Configure many-to-many relationship between Course and Instructor
            modelBuilder.Entity<Course_Inst>()
                        .HasKey(ci => new { ci.Course_ID, ci.Inst_ID });

            modelBuilder.Entity<Course_Inst>()
                .HasOne(ci => ci.Instructor)
                .WithMany(i => i.Course_Insts)
                .HasForeignKey(ci => ci.Inst_ID);

            modelBuilder.Entity<Course_Inst>()
                .HasOne(ci => ci.Course)
                .WithMany(c => c.Course_Insts)
                .HasForeignKey(ci => ci.Course_ID);

            /// end

            /// 
            modelBuilder.Entity<Instructor>()
           .HasOne(i => i.Department)
           .WithMany(d => d.Instructors)
           .HasForeignKey(i => i.Dept_ID)
           .OnDelete(DeleteBehavior.NoAction); 

            modelBuilder.Entity<Department>()
           .HasOne(d => d.Manager)
           .WithOne(i => i.DepartmentManaged)
           .HasForeignKey<Department>(d => d.Ins_ID)
           .OnDelete(DeleteBehavior.NoAction);



            base.OnModelCreating(modelBuilder);
        }
        override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=Ass1;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        public DbSet<Student> Students { get; set; }

        public DbSet<Department> Departments { get; set; }

        public DbSet<Instructor> Instructors { get; set; }

        public DbSet<Course> Courses { get; set; }

        public DbSet<Stud_Course> Stud_Courses { get; set; }

        public DbSet<Course_Inst> Course_Insts { get; set; }

        public DbSet<Topic> Topic { get; set; }





    }
}
