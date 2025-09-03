using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task2.Data.Models
{
    public class Classroom
    {
        public int ClassroomId { get; set; }
        public string Building { get; set; }
        public string RoomNumber { get; set; }
        public int Capacity { get; set; }

        public List<CourseSchedule> courseSchedules { get; set; }
    }
}
