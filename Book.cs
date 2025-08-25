public class Book
{
    public string Title;
    public string Author;
    public int Pages;

    public void Read()
    {
        Console.WriteLine("Reading book: " + Title + " by " + Author);
    }
}
