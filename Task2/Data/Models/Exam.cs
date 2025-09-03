using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task2.Data.Models
{
    //Finished
    public class Exam
    {
        public int ExamId { get; set; }
        public DateTime ExamDate { get; set; }
        public ExamType Type { get; set; }

        public int CourseId { get; set; }
        public Course Course { get; set; }

        public List<ExamResult> ExamResults { get; set; }
    }
    public enum ExamType
    {
        Midterm,
        Final
    }

}
