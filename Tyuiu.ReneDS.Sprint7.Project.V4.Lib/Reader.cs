using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tyuiu.ReneDS.Sprint7.Project.V4.Lib
{
    public class Reader
    {
        public string TicketNumber { get; set; } = ""; // номер читательского билета
        public string FullName { get; set; } = ""; // ФИО читателя 
        public string Address { get; set; } = ""; // адрес
        public string Phone { get; set; } = ""; // телефон
    }
}
