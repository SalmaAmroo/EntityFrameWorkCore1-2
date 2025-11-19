using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Entities
{
    // Employee Class [Entity] Or Poco Class [Plain OLD CLR Object] ==> in heap its just data

    #region Mapping By Convention [Default Behaviour]
    //internal class Employee
    //{
    //    public int Id { get; set; }

    //    public string Name { get; set; }

    //    public int Age { get; set; }

    //    public string Email { get; set; }

    //    public DateTime DateOfCreation { get; set; }


    //}
    #endregion

    #region Mapping By Data Annotations
    //[Table("Employees", Schema = "dbo")]
    //internal class Employee
    //{
    //    [Key]
    //    [DatabaseGenerated(DatabaseGeneratedOption.None)] // to avoid auto increment
    //    public int EmpId { get; set; }
    //    [Required]
    //    [Column("EmpName", TypeName = "varchar")]
    //    [MaxLength(50)]
    //    [StringLength(50, MinimumLength = 10)]
    //    public string Name { get; set; }
    //    [Range(20, 60)]
    //    public int? Age { get; set; }
    //    [EmailAddress]
    //    public string Email { get; set; }
    //    [Phone]
    //    public string PhoneNumber { get; set; }
    //    [Column(TypeName = "Money")]
    //    [DataType(DataType.Currency)]
    //    public double Salary { get; set; }
    //    [NotMapped]
    //    public double TotalSalary { get; set; }

    //    public string Password { get; set; }


    //}
    #endregion

    #region Mapping By Fluent API 

    //class Employee
    //{
    //    public int EmpId { get; set; }
    //    public string Name { get; set; }
    //    public int? Age { get; set; }
    //    public double Salary { get; set; }

    //    public DateTime DateOfCreation { get; set; }

    //}
    #endregion
}
