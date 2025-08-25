using System;

namespace Lab2
{
    class Magazine : LibraryItem
    {
        public int IssueNumber;
        public string Frequency;

        public Magazine(string title, string author, int year, int issue, string frequency)
            : base(title, author, year)
        {
            IssueNumber = issue;
            Frequency = frequency;
        }

        public override void DisplayDetails()
        {
            base.DisplayDetails();
            Console.WriteLine("Issue No: " + IssueNumber + ", Frequency: " + Frequency);
        }
    }
}
