using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library.backend.DTOs
{
    public class BorrowDto
    {
        public int Id { get; set; }
        public DateTime? DateBorrowed { get; set; }
        public DateTime? DateDue { get; set; }
        public DateTime? DateReturn { get; set; }
        public int? StudentId { get; set; }
        public int? BookId { get; set; }
        public string StudentName { get; set; }
        public string BookTitle { get; set; }
    }
}