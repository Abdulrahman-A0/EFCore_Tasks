using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task2.Data.Models
{
    //Finsihed
    public class Book
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }

        public int LibraryId { get; set; }
        public Library Library { get; set; }

        public List<BookLoan> Loans { get; set; }
    }
}
