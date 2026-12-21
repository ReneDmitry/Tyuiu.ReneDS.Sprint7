using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tyuiu.ReneDS.Sprint7.Project.V4.Lib
{
    public class Loan
    {
        public int Id { get; set; } // номер выдачи
        public int BookId { get; set; } // номер выданной книги
        public string TicketNumber { get; set; } = ""; // номер читательского билета
        public DateTime IssueDate { get; set; } // дата выдачи
        public DateTime DueDate { get; set; } // плановая дата возврата
        public DateTime? ReturnDate { get; set; } // фактическая дата возврата 
    }
}
