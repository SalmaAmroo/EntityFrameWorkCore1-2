using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Ass1.Entities
{
    // By Data Annotations
    internal class Course
    {

        [Key]
        public int ID { get; set; }
        [Required]
        [MaxLength (100)]
        public string Name { get; set; }
        [Required]
        public int Duration { get; set; }
        [MaxLength(250)]
        public string Description { get; set; }

        #region Relationship Between Student & Course [Many to Many]

        public List<Stud_Course> Stud_Courses { get; set; }

        #endregion

        #region Relationship Between Topic & Course [One to Many]

        [ForeignKey ("Topic")]
        public int Top_ID { get; set; }

        // navigation Prop
        public Topic Topic { get; set; }

        #endregion

        #region Relationship Between Instructor & Course [Many to Many]

        public List<Course_Inst> Course_Insts { get; set; }

        #endregion





    }
}
