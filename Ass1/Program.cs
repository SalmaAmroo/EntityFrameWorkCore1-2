using Ass1.Contexts;
using Ass1.Entities;
using System;
class Program
{
    static void Main()
    {
        using (var context = new AppDbContext())
        {
            // CRUD Operations
            // Insert Data
            var dept1 = new Department { Name = "Computer Science", HiringDate = DateTime.Now };
            var dept2 = new Department { Name = "Information Technology", HiringDate = DateTime.Now };
            context.AddRange(dept1, dept2);
            context.SaveChanges();
            var ins1 = new Instructor
            {
                Name = "Karim Abdelghani",
                Address = "Cairo",
                Bouns = 20000,
                Salary = 70000,
                HourRate = 150,
                Dept_ID = dept1.ID
            };
            var ins2 = new Instructor
            {
                Name = "Omar Ahmed",
                Address = "Bani-suef",
                Bouns = 1500,
                Salary = 30000,
                HourRate = 130,
                Dept_ID = dept2.ID
            };
            context.AddRange(ins1, ins2);
            context.SaveChanges();
            var topic1 = new Topic { Name = "ASP.NET Core" };
            var topic2 = new Topic { Name = "Entity Framework Core" };
            context.AddRange(topic1, topic2);
            context.SaveChanges();
            var course1 = new Course
            {
                Name = "Web Applications",
                Duration = 4,
                Description = "Learn web development from zero",
                Top_ID = topic1.ID
            };
            var course2 = new Course
            {
                Name = "Database Systems",
                Duration = 3,
                Description = "Learn Database Systems from zero",
                Top_ID = topic2.ID
            };
            context.AddRange(course1, course2);
            context.SaveChanges();
            var student1 = new Student { FName = "Salma", LName = "Amro", Address = "Bani-Suef", Age = 20, DepartmentId = dept1.ID };
            var student2 = new Student { FName = "Habiba", LName = "Amro", Address = "Alex", Age = 21, DepartmentId = dept1.ID };
            var student3 = new Student { FName = "Hoda", LName = "Fahmy", Address = "Bani-Suef", Age = 20, DepartmentId = dept2.ID };
            context.AddRange(student1, student2, student3);
            context.SaveChanges();

            var studCourse1 = new Stud_Course { Course_ID = course1.ID, Stud_ID = student1.ID, Grade = 98 };
            var studCourse2 = new Stud_Course { Course_ID = course2.ID, Stud_ID = student2.ID, Grade = 100 };
            context.AddRange(studCourse1, studCourse2);
            context.SaveChanges();

            var courseInst1 = new Course_Inst { Course_ID = course1.ID, Inst_ID = ins1.ID, Evaluate = 4.5m };
            var courseInst2 = new Course_Inst { Course_ID = course2.ID, Inst_ID = ins2.ID, Evaluate = 5.4m };
            context.AddRange(courseInst1, courseInst2);
            context.SaveChanges();

            // Read Data

            // Read All Departments 

            var Department = context.Departments.ToList();

            foreach (var dept in Department)
            {
                Console.WriteLine($"Department ID: {dept.ID}, Name: {dept.Name}, Hiring Date: {dept.HiringDate}");

            }

            // Read Information about a specific Instructor

            var Instructor = context.Instructors
                .Where(i => i.Name == "Karim Abdelghani")
                .FirstOrDefault();

            Console.WriteLine($"Instructor ID: {Instructor.ID}, Name: {Instructor.Name}, Address: {Instructor.Address}, Salary: {Instructor.Salary}, Bouns: {Instructor.Bouns}, HourRate: {Instructor.HourRate}");

            // Update Data

            var deptt = context.Departments.FirstOrDefault(d => d.ID == 1);
            if (deptt != null)
            {
                deptt.Name = "Computer Engineering";
                context.SaveChanges();
            }

            // Delete Data
            var studentt = context.Students.FirstOrDefault(s => s.ID == 3);
            if (studentt != null)
            {
                context.Students.Remove(studentt);
                context.SaveChanges();
            }
        }
    }
}

