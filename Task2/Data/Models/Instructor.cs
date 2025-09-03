using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task2.Data.Models
{
    //Finished---------------------
    public class Instructor
    {
        public int InstructorId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateOnly HireDate { get; set; }

        public int DepartmentId { get; set; }
        public Department Department { get; set; }

        public Department? ManagedDepartment { get; set; }

        public List<CourseSchedule> courseSchedules { get; set; }
    }
}
