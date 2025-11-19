using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ass1.Entities
{
    internal class Instructor
    {
        public int ID { get; set; }
        public string Name { get; set; }

        public decimal Bouns { get; set; }

        public decimal Salary { get; set; }

        public string Address  { get; set; }

        public decimal HourRate { get; set; }

        #region Relationship Between Instructor & Department [Many to One]
        public int Dept_ID { get; set; }

        public Department Department { get; set; }
        #endregion

        #region Relationship Between Instructor & Course [Many to Many]

        public List<Course_Inst> Course_Insts { get; set; }

        #endregion

        // one to one with department as manager
        public Department DepartmentManaged { get; set; }


    }
}
