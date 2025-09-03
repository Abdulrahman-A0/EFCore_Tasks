using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task2.Data.Models
{
    //Finished--------------
    public class Department
    {
        public int DepartmentId { get; set; }
        public string Name { get; set; }
        public string? OfficeLocation { get; set; }

        public int? HeadOfDepartmentId { get; set; }
        public Instructor? HeadOfDepartment { get; set; }
        public List<Student> Students { get; set; }

        public List<Instructor> Instructors { get; set; }
        public List<Course> Courses { get; set; }
    }
}
