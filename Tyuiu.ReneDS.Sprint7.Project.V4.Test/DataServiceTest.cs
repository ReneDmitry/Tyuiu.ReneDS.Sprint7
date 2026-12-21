using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using System.Reflection.PortableExecutable;
using Tyuiu.ReneDS.Sprint7.Project.V4.Lib;

namespace Tyuiu.ReneDS.Sprint7.Project.V4.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        private readonly DataService ds = new DataService();
        private readonly DateTime day = new DateTime(2026, 12, 21);
        private readonly string folder = Path.Combine(Path.GetTempPath(), "LibraryRDS-" + Guid.NewGuid());
        private int bookId;

        [TestInitialize]
        public void PrepareData()
        {
            bookId = ds.AddBook(new Book
            {
                Title = "Мастер и Маргарита",
                Author = "М. А. Булгаков",
                Year = 2023,
                Price = 650.50m,
                IsNew = true,
                Annotation = "Роман; \"Москва\"" + Environment.NewLine + "Вторая строка"
            });
            ds.AddReader(new Reader
            {
                TicketNumber = "001",
                FullName = "Иванов Иван",
                Address = "ул. Книжная, 1",
                Phone = "+7 000 000-00-00"
            });
        }

        [TestCleanup]
        public void CleanUp()
        {
            if (Directory.Exists(folder))
                Directory.Delete(folder, true);
        }

        [TestMethod]
        public void ValidAddBookAndReader()
        {
            Assert.AreEqual(1, ds.Books.Count);
            Assert.AreEqual("Мастер и Маргарита", ds.Books[0].Title);
            Assert.AreEqual("001", ds.Readers[0].TicketNumber);
            Assert.IsTrue(ds.IsAvailable(bookId));
        }

        [TestMethod]
        public void ValidUpdateAndDelete()
        {
            ds.UpdateBook(new Book { Id = bookId, Title = "Идиот", Author = "Ф. М. Достоевский", Year = 2020 });
            ds.UpdateReader(new Reader { TicketNumber = "001", FullName = "Петров Пётр" });
            Assert.AreEqual("Идиот", ds.Books[0].Title);
            Assert.AreEqual("Петров Пётр", ds.Readers[0].FullName);

            ds.DeleteBook(bookId);
            ds.DeleteReader("001");
            Assert.AreEqual(0, ds.Books.Count);
            Assert.AreEqual(0, ds.Readers.Count);
        }

        [TestMethod]
        public void ValidIssueAndReturn()
        {
            int loanId = ds.IssueBook(bookId, "001", day, day.AddDays(14));
            Assert.IsFalse(ds.IsAvailable(bookId));

            ds.ReturnBook(loanId, day.AddDays(2));
            Assert.IsTrue(ds.IsAvailable(bookId));
            Assert.AreEqual(day.AddDays(2), ds.Loans[0].ReturnDate);
        }

        [TestMethod]
        public void CannotIssueBookTwice()
        {
            ds.IssueBook(bookId, "001", day, day.AddDays(14));
            try
            {
                ds.IssueBook(bookId, "001", day, day.AddDays(14));
                Assert.Fail("Повторная выдача должна быть запрещена.");
            }
            catch (InvalidOperationException)
            {
                Assert.AreEqual(1, ds.Loans.Count);
            }
        }

        [TestMethod]
        public void CannotReturnBeforeIssueDate()
        {
            int loanId = ds.IssueBook(bookId, "001", day, day.AddDays(7));
            try
            {
                ds.ReturnBook(loanId, day.AddDays(-1));
                Assert.Fail("Дата возврата раньше даты выдачи.");
            }
            catch (ArgumentException)
            {
                Assert.IsNull(ds.Loans[0].ReturnDate);
            }
        }

        [TestMethod]
        public void CannotAddDuplicateTicket()
        {
            try
            {
                ds.AddReader(new Reader { TicketNumber = "001", FullName = "Другой читатель" });
                Assert.Fail("Номер билета должен быть уникальным.");
            }
            catch (ArgumentException)
            {
                Assert.AreEqual(1, ds.Readers.Count);
            }
        }

        [TestMethod]
        public void ValidSaveAndLoadCsv()
        {
            int first = ds.IssueBook(bookId, "001", day, day.AddDays(7));
            ds.ReturnBook(first, day.AddDays(2));
            ds.IssueBook(bookId, "001", day.AddDays(3), day.AddDays(10));
            ds.Save(folder);

            DataService loaded = new DataService();
            loaded.Load(folder);

            Assert.AreEqual(ds.Books[0].Annotation, loaded.Books[0].Annotation);
            Assert.AreEqual(650.50m, loaded.Books[0].Price);
            Assert.AreEqual("001", loaded.Readers[0].TicketNumber);
            Assert.AreEqual(2, loaded.Loans.Count);
            Assert.AreEqual(day.AddDays(2), loaded.Loans[0].ReturnDate);
            Assert.IsNull(loaded.Loans[1].ReturnDate);
            Assert.IsFalse(loaded.IsAvailable(bookId));
        }

        [TestMethod]
        public void BadCsvKeepsCurrentData()
        {
            new DataService().Save(folder);
            File.WriteAllText(Path.Combine(folder, "Loans.csv"), "Неверный заголовок");
            try
            {
                ds.Load(folder);
                Assert.Fail("Повреждённый файл должен вызвать ошибку.");
            }
            catch (InvalidDataException)
            {
                Assert.AreEqual(1, ds.Books.Count);
                Assert.AreEqual(1, ds.Readers.Count);
            }
        }
    }
}
