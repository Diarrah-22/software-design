using System;

namespace lab4.Classes
{
    public class Magazine : Book
    {
        private int issueNumber;

        public int IssueNumber
        {
            get { return issueNumber; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Issue number must be greater than zero.");
                issueNumber = value;
            }
        }

        public Magazine() { }

        public Magazine(string title, string author, int issueNumber)
        {
            Title = title;
            Author = author;
            IssueNumber = issueNumber;
        }
    }
}
