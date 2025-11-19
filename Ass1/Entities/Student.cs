using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ass1.Entities
{
    // By Convention
    internal class Student 
    {
        public int ID { get; set; }

        public string FName { get; set; }

        public string LName { get; set; }

        public string  Address { get; set; }

        public int Age{ get; set; }

        // Relationships [Ass 2]

        #region Relationship Between Student & Department [Many to One]
        // FK [We put FK in M- side]
        public int DepartmentId { get; set; }

        // Navigation Prop

        public Department Department { get; set; }
        #endregion

        #region Relationship Between Student & Course [Many to Many]

        public List<Stud_Course> Stud_Courses { get; set; }

        #endregion
    }
}
