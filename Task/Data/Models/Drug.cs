using System.ComponentModel.DataAnnotations;

namespace Task.Data.Models
{
    public class Drug
    {
        [Key]
        public int Code { get; set; }
        public int Dosage { get; set; }
    }
}
