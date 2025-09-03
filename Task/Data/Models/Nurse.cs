using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Task.Data.Models
{
    public class Nurse
    {
        [Key]
        public int Number { get; set; }
        public string Name { set; get; }
        public string Address { get; set; }
    }
}
