using System;

namespace Lab2
{
    class LibraryItem
    {
        public string Title;
        public string Author;
        public int PublicationYear;

        public LibraryItem(string title, string author, int year)
        {
            Title = title;
            Author = author;
            PublicationYear = year;
        }

        public virtual void DisplayDetails()
        {
            Console.WriteLine("Title: " + Title + ", Author: " + Author + ", Year: " + PublicationYear);
        }
    }
}
