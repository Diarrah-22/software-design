using lab4.Classes;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace lab4.TestClasses
{
    [TestClass]
    public class EdgeCaseTest
    {
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestEmptyTitleBookCreation()
        {
            Book book = new Book
            {
                Title = "",   
                Author = "William Shakespeare"
            };
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void TestInvalidMagazineCreation()
        {
            Magazine magazine = new Magazine
            {
                Title = "The Storm",
                Author = "Luke Mogelson",
                IssueNumber = 0   
            };
        }

      
    }
}
