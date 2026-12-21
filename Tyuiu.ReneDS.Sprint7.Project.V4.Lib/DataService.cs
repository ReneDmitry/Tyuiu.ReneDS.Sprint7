using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.VisualBasic.FileIO;

namespace Tyuiu.ReneDS.Sprint7.Project.V4.Lib
{
    public class DataService
    {
        private List<Book> books = new List<Book>();
        private List<Reader> readers = new List<Reader>();
        private List<Loan> loans = new List<Loan>();

        public IReadOnlyList<Book> Books => books;
        public IReadOnlyList<Reader> Readers => readers;
        public IReadOnlyList<Loan> Loans => loans;

        public bool IsAvailable(int bookId)
        {
            return books.Any(b => b.Id == bookId) &&
                   !loans.Any(l => l.BookId == bookId && l.ReturnDate == null);
        }

        private static void CheckBook(Book book)
        {
            if (string.IsNullOrWhiteSpace(book.Title) || string.IsNullOrWhiteSpace(book.Author))
                throw new ArgumentException("Введите название книги и автора.");

            if (book.Year < 1 || book.Year > DateTime.Today.Year)
                throw new ArgumentException("Проверьте год издания.");

            if (book.Price < 0)
                throw new ArgumentException("Цена не может быть отрицательной.");
        }

        public int AddBook(Book book)
        {
            CheckBook(book);
            int id = checked(books.Select(b => b.Id).DefaultIfEmpty(0).Max() + 1);
            books.Add(new Book
            {
                Id = id,
                Title = book.Title,
                Author = book.Author,
                Year = book.Year,
                Price = book.Price,
                IsNew = book.IsNew,
                Annotation = book.Annotation
            });
            return id;
        }

        public void UpdateBook(Book book)
        {
            CheckBook(book);
            int index = books.FindIndex(b => b.Id == book.Id);
            if (index < 0)
                throw new ArgumentException("Книга не найдена.");

            books[index] = book;
        }

        public void DeleteBook(int bookId)
        {
            if (loans.Any(l => l.BookId == bookId))
                throw new InvalidOperationException("У книги есть история выдач. Удаление невозможно.");

            if (books.RemoveAll(b => b.Id == bookId) == 0)
                throw new ArgumentException("Книга не найдена.");
        }

        private static void CheckReader(Reader reader)
        {
            if (string.IsNullOrWhiteSpace(reader.TicketNumber) || string.IsNullOrWhiteSpace(reader.FullName))
                throw new ArgumentException("Введите номер билета и ФИО читателя.");
        }

        public void AddReader(Reader reader)
        {
            CheckReader(reader);
            string ticket = reader.TicketNumber.Trim();
            if (readers.Any(r => r.TicketNumber == ticket))
                throw new ArgumentException("Такой номер билета уже существует.");

            readers.Add(new Reader
            {
                TicketNumber = ticket,
                FullName = reader.FullName,
                Address = reader.Address,
                Phone = reader.Phone
            });
        }

        public void UpdateReader(Reader reader)
        {
            CheckReader(reader);
            int index = readers.FindIndex(r => r.TicketNumber == reader.TicketNumber);
            if (index < 0)
                throw new ArgumentException("Читатель не найден.");

            readers[index] = reader;
        }

        public void DeleteReader(string ticket)
        {
            if (loans.Any(l => l.TicketNumber == ticket))
                throw new InvalidOperationException("У читателя есть история выдач. Удаление невозможно.");

            if (readers.RemoveAll(r => r.TicketNumber == ticket) == 0)
                throw new ArgumentException("Читатель не найден.");
        }

        public int IssueBook(int bookId, string ticket, DateTime issueDate, DateTime dueDate)
        {
            var loan = new Loan
            {
                Id = checked(loans.Select(l => l.Id).DefaultIfEmpty(0).Max() + 1),
                BookId = bookId,
                TicketNumber = ticket,
                IssueDate = issueDate.Date,
                DueDate = dueDate.Date
            };
            AddLoan(loan);
            return loan.Id;
        }

        private void AddLoan(Loan loan)
        {
            if (!books.Any(b => b.Id == loan.BookId))
                throw new ArgumentException("Книга не найдена.");

            if (!readers.Any(r => r.TicketNumber == loan.TicketNumber))
                throw new ArgumentException("Читатель не найден.");

            if (loan.DueDate < loan.IssueDate || loan.ReturnDate < loan.IssueDate)
                throw new ArgumentException("Дата возврата раньше даты выдачи.");

            if (loans.Any(l => l.BookId == loan.BookId &&
                (!l.ReturnDate.HasValue || l.ReturnDate.Value > loan.IssueDate)))
                throw new InvalidOperationException("На указанную дату книга уже выдана.");

            loans.Add(loan);
        }

        public void ReturnBook(int loanId, DateTime date)
        {
            Loan? loan = loans.Find(l => l.Id == loanId);
            if (loan == null)
                throw new ArgumentException("Запись о выдаче не найдена.");

            if (loan.ReturnDate.HasValue)
                throw new InvalidOperationException("Книга уже возвращена.");

            if (date.Date < loan.IssueDate)
                throw new ArgumentException("Дата возврата раньше даты выдачи.");

            loan.ReturnDate = date.Date;
        }

        private const string BookHeader = "Id;Title;Author;Year;Price;IsNew;Annotation";
        private const string ReaderHeader = "TicketNumber;FullName;Address;Phone";
        private const string LoanHeader = "Id;BookId;TicketNumber;IssueDate;DueDate;ReturnDate";
        private static readonly CultureInfo Culture = CultureInfo.InvariantCulture;

        private static string Row(params object?[] values)
        {
            return string.Join(";", values.Select(value =>
            {
                string text = value is DateTime date
                    ? date.ToString("yyyy-MM-dd", Culture)
                    : Convert.ToString(value, Culture) ?? "";
                return "\"" + text.Replace("\"", "\"\"") + "\"";
            }));
        }

        private static void WriteCsv(string path, string header, IEnumerable<string> rows)
        {
            string temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                File.WriteAllLines(temp, rows.Prepend(header), new UTF8Encoding(true));
                File.Move(temp, path, true);
            }
            finally
            {
                if (File.Exists(temp))
                    File.Delete(temp);
            }
        }

        public void Save(string folder)
        {
            Directory.CreateDirectory(folder);
            WriteCsv(Path.Combine(folder, "Books.csv"), BookHeader,
                books.Select(b => Row(b.Id, b.Title, b.Author, b.Year, b.Price, b.IsNew, b.Annotation)));
            WriteCsv(Path.Combine(folder, "Readers.csv"), ReaderHeader,
                readers.Select(r => Row(r.TicketNumber, r.FullName, r.Address, r.Phone)));
            WriteCsv(Path.Combine(folder, "Loans.csv"), LoanHeader,
                loans.Select(l => Row(l.Id, l.BookId, l.TicketNumber, l.IssueDate, l.DueDate, l.ReturnDate)));
        }

        private static IEnumerable<string[]> ReadCsv(string path, string header)
        {
            using var parser = new TextFieldParser(path, Encoding.UTF8);
            parser.SetDelimiters(";");
            parser.HasFieldsEnclosedInQuotes = true;
            parser.TrimWhiteSpace = false;
            string[] columns = header.Split(';');
            string[]? first = parser.ReadFields();
            if (first == null || !first.SequenceEqual(columns))
                throw new InvalidDataException("Проверьте заголовок файла " + Path.GetFileName(path));

            while (!parser.EndOfData)
            {
                long line = parser.LineNumber;
                string[]? fields = parser.ReadFields();
                if (fields == null || fields.Length != columns.Length)
                    throw new InvalidDataException($"Файл {Path.GetFileName(path)}, строка {line}.");
                yield return fields;
            }
        }

        public void Load(string folder)
        {
            var data = new DataService();
            foreach (string[] f in ReadCsv(Path.Combine(folder, "Books.csv"), BookHeader))
            {
                var book = new Book
                {
                    Id = int.Parse(f[0], Culture),
                    Title = f[1],
                    Author = f[2],
                    Year = int.Parse(f[3], Culture),
                    Price = decimal.Parse(f[4], NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, Culture),
                    IsNew = bool.Parse(f[5]),
                    Annotation = f[6]
                };
                CheckBook(book);
                if (book.Id <= 0 || data.books.Any(b => b.Id == book.Id))
                    throw new InvalidDataException("Проверьте номера книг в Books.csv.");
                data.books.Add(book);
            }

            foreach (string[] f in ReadCsv(Path.Combine(folder, "Readers.csv"), ReaderHeader))
            {
                data.AddReader(new Reader
                {
                    TicketNumber = f[0],
                    FullName = f[1],
                    Address = f[2],
                    Phone = f[3]
                });
            }

            var history = new List<Loan>();
            foreach (string[] f in ReadCsv(Path.Combine(folder, "Loans.csv"), LoanHeader))
            {
                var loan = new Loan
                {
                    Id = int.Parse(f[0], Culture),
                    BookId = int.Parse(f[1], Culture),
                    TicketNumber = f[2],
                    IssueDate = DateTime.ParseExact(f[3], "yyyy-MM-dd", Culture),
                    DueDate = DateTime.ParseExact(f[4], "yyyy-MM-dd", Culture),
                    ReturnDate = f[5] == "" ? null : DateTime.ParseExact(f[5], "yyyy-MM-dd", Culture)
                };
                if (loan.Id <= 0 || history.Any(l => l.Id == loan.Id))
                    throw new InvalidDataException("Проверьте номера выдач в Loans.csv.");
                history.Add(loan);
            }

            foreach (Loan loan in history.OrderBy(l => l.IssueDate).ThenBy(l => l.Id))
                data.AddLoan(loan);

            books = data.books;
            readers = data.readers;
            loans = data.loans;
        }
    }
}
