using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task2.Data.Models
{
    //Finished
    public class Assignment
    {
        public int AssignmentId { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public DateTime DueDate { get; set; }

        public int CourseId { get; set; }
        public Course Course { get; set; }

        public List<Submission> Submissions { get; set; }
    }
}
