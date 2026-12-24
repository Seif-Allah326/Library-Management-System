namespace BookStore;

class Book
{
    public int ID {set; get;}
    public string? Title {set; get;}
    public string? Author {set; get;}
    public bool IsAvailable {set; get;} = true;

    public void Info()
    {
        Console.WriteLine($"ID: {ID}");
        Console.WriteLine($"Title: {Title}");
        Console.WriteLine($"Author: {Author}");
        Console.WriteLine($"Is Available: {IsAvailable}");
    }
}