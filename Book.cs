using System;

namespace Lab2
{
    class Book : LibraryItem
    {
        public string ISBN;
        public string Genre;

        public Book(string title, string author, int year, string isbn, string genre)
            : base(title, author, year)
        {
            ISBN = isbn;
            Genre = genre;
        }

        public override void DisplayDetails()
        {
            base.DisplayDetails();
            Console.WriteLine("ISBN: " + ISBN + ", Genre: " + Genre);
        }
    }
}
