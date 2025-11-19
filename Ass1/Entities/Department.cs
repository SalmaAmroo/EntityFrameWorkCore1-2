using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ass1.Entities
{
    internal class Department
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public DateTime HiringDate { get; set; }

        #region Relationship Between Student & Department [Many to One]
        // Navigation Prop
        public List<Student> Students { get; set; }
        #endregion

        #region Relationship Between Instructor & Department [Many to One]
        // Navigation Prop
        public List<Instructor> Instructors { get; set; }
        #endregion

        #region Relationship Between Instructor & Department [one to One]
        [ForeignKey("Manager")]
        public int? Ins_ID { get; set; }
        public Instructor Manager { get; set; }


        #endregion



    }
}
