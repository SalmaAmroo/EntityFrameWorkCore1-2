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
    internal class Course_Inst
    {
        #region Relationship Between Instructor & Course [Many to Many]

        [Required]
        [ForeignKey("Course")]
        public int Course_ID { get; set; }
        public Course Course { get; set; }

        [Required]
        [ForeignKey("Instructor")]
        public int Inst_ID { get; set; }
        public Instructor Instructor { get; set; }

        public decimal Evaluate { get; set; }

        #endregion
    }
}
