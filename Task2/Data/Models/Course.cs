using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task2.Data.Models
{
    public class Course
    {
        public int CourseId { get; set; }
        public string Title { get; set; }
        public int Credits { get; set; }

        public int DepartmentId { get; set; }
        public Department Department { get; set; }

        public List<Enrollment> Enrollments { get; set; }
        public List<CourseSchedule> courseSchedules { get; set; }
        public List<Assignment> Assignments { get; set; }
        public List<Exam> Exams { get; set; }
    }
}
