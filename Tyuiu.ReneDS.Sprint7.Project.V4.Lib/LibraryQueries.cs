using System;
using System.Collections.Generic;

namespace Tyuiu.ReneDS.Sprint7.Project.V4.Lib
{
    public record LibrarySummary(int Count, int Available, int Readers, int Overdue,
        decimal Total, decimal Average, decimal Min, decimal Max);

    public class LibraryQueries
    {
        private readonly DataService ds;

        public LibraryQueries(DataService service)
        {
            ds = service;
        }

        public IEnumerable<Book> FindBooks(string search, int filter)
        {
            List<Book> result = new List<Book>();
            search = search.Trim().ToLower();
            foreach (Book book in ds.Books)
            {
                if (!book.Title.ToLower().Contains(search) && !book.Author.ToLower().Contains(search))
                    continue;
                if (filter == 1 && !book.IsNew) continue;
                if (filter == 2 && !ds.IsAvailable(book.Id)) continue;
                if (filter == 3 && ds.IsAvailable(book.Id)) continue;
                result.Add(book);
            }
            return result;
        }

        public IEnumerable<Reader> FindReaders(string search)
        {
            List<Reader> result = new List<Reader>();
            search = search.Trim().ToLower();
            foreach (Reader reader in ds.Readers)
            {
                if (reader.FullName.ToLower().Contains(search) ||
                    reader.TicketNumber.ToLower().Contains(search))
                    result.Add(reader);
            }
            return result;
        }

        public static string Status(Loan loan, DateTime today)
        {
            if (loan.ReturnDate != null) return "Возвращена";
            if (loan.DueDate.Date < today.Date) return "Просрочена";
            return "Выдана";
        }

        public IEnumerable<Loan> FindLoans(int filter, DateTime today)
        {
            List<Loan> result = new List<Loan>();
            foreach (Loan loan in ds.Loans)
            {
                if (filter == 1 && loan.ReturnDate != null) continue;
                if (filter == 2 && loan.ReturnDate == null) continue;
                if (filter == 3 && Status(loan, today) != "Просрочена") continue;
                result.Add(loan);
            }
            return result;
        }

        public LibrarySummary Statistics(DateTime today)
        {
            int count = ds.Books.Count;
            int available = 0, overdue = 0;
            decimal total = 0, min = 0, max = 0;
            if (count > 0)
            {
                min = ds.Books[0].Price;
                max = min;
            }
            foreach (Book book in ds.Books)
            {
                total += book.Price;
                if (book.Price < min) min = book.Price;
                if (book.Price > max) max = book.Price;
                if (ds.IsAvailable(book.Id)) available++;
            }
            foreach (Loan loan in ds.Loans)
                if (Status(loan, today) == "Просрочена") overdue++;
            decimal average = count == 0 ? 0 : total / count;
            return new LibrarySummary(count, available, ds.Readers.Count, overdue,
                total, average, min, max);
        }
    }
}
