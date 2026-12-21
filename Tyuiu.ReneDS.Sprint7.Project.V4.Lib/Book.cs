using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tyuiu.ReneDS.Sprint7.Project.V4.Lib
{
    public class Book
    {
        public int Id { get; set; } // номер книги
        public string Title { get; set; } = ""; // название
        public string Author { get; set; } = ""; // автор
        public int Year { get; set; } // год издания
        public decimal Price { get; set; } // цена
        public bool IsNew { get; set; } // является ли новым изданием 
        public string Annotation { get; set; } = ""; // красткая аннотация 
    }
}
