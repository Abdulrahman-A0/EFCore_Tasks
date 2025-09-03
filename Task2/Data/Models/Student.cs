using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task2.Data.Models
{
    public class Student
    {
        public int StudentId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string? Phone { get; set; }
        public DateTime BirthDate { get; set; }
        public string? Address { get; set; }

        public int DepartmentId { get; set; }
        public Department Department { get; set; }

        public List<Enrollment> Enrollments { get; set; }
        public List<Submission> Submissions { get; set; }
        public List<ExamResult> ExamsResults { get; set; }
        public List<BookLoan> BookLoans { get; set; }
    }

}
