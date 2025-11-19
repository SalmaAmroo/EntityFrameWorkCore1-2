using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ass1.Entities
{
    // By Data Annotations
    internal class Stud_Course
    {
        [ForeignKey("Student")]
        public int Stud_ID { get; set; }
        // Navigation Prop
        public Student Student { get; set; }
        [ForeignKey("Course")]
        public int Course_ID { get; set; }
        // Navigation Prop
        public Course Course { get; set; }
        [Column(TypeName = "decimal(5, 2)")]
        public decimal Grade { get; set; }


    }
}
