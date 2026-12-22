using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.ReneDS.Sprint7.Project.V4.Lib;

namespace Tyuiu.ReneDS.Sprint7.Project.V4.Test
{
    [TestClass]
    public sealed class LibraryQueriesTest
    {
        private readonly DataService ds = new DataService();
        private readonly DateTime day = new DateTime(2026, 12, 22);
        private LibraryQueries query = null!;

        [TestInitialize]
        public void SetUp()
        {
            query = new LibraryQueries(ds);
            ds.AddBook(new Book { Title = "Каштанка", Author = "А. Чехов", Year = 2018, Price = 300 });
            ds.AddBook(new Book { Title = "Обломов", Author = "И. Гончаров", Year = 2024, Price = 501, IsNew = true });
            ds.AddReader(new Reader { TicketNumber = "007", FullName = "Анна Петрова" });
            ds.IssueBook(1, "007", day.AddDays(-7), day);
        }

        [TestMethod]
        public void SearchByTitleAndAuthor()
        {
            Assert.AreEqual(1, query.FindBooks(" КАШТ ", 0).Single().Id);
            Assert.AreEqual(2, query.FindBooks("гончаров", 0).Single().Id);
        }

        [TestMethod]
        public void SearchByNameAndTicket()
        {
            Assert.AreEqual("007", query.FindReaders("петр").Single().TicketNumber);
            Assert.AreEqual("Анна Петрова", query.FindReaders("007").Single().FullName);
        }

        [TestMethod]
        public void FilterBooks()
        {
            Assert.AreEqual(2, query.FindBooks("", 1).Single().Id);
            Assert.AreEqual(2, query.FindBooks("", 2).Single().Id);
            Assert.AreEqual(1, query.FindBooks("", 3).Single().Id);
            Assert.IsFalse(query.FindBooks("Каштанка", 2).Any());
        }

        [TestMethod]
        public void OverdueAfterDueDateOnly()
        {
            Assert.AreEqual(0, query.Statistics(day).Overdue);
            Assert.AreEqual(1, query.Statistics(day.AddDays(1)).Overdue);
            ds.ReturnBook(1, day.AddDays(2));
            Assert.AreEqual(0, query.Statistics(day.AddDays(2)).Overdue);
            Assert.AreEqual(1, query.FindLoans(2, day.AddDays(2)).Count());
        }

        [TestMethod]
        public void ValidStatistics()
        {
            var result = query.Statistics(day);
            Assert.AreEqual(2, result.Count);
            Assert.AreEqual(1, result.Available);
            Assert.AreEqual(801m, result.Total);
            Assert.AreEqual(400.5m, result.Average);
            Assert.AreEqual(300m, result.Min);
            Assert.AreEqual(501m, result.Max);
        }

        [TestMethod]
        public void EmptyLibrary()
        {
            var result = new LibraryQueries(new DataService()).Statistics(day);
            Assert.AreEqual(new LibrarySummary(0, 0, 0, 0, 0, 0, 0, 0), result);
        }
    }
}
