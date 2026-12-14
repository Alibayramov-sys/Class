Book b1 = new Book();
Book b2 = new Book("Ali, Nino");
Book b3 = new Book("Sefiller", "Victor Hugo", 1500, 25.5);

b1.ShowInfo();
b2.ShowInfo();
b3.ShowInfo();

public class Book
{
    private string title;
    private string author;
    private int pages;
    private double price;
    public Book()
    {
        title = "Unknown";
        author = "Unknown";
        pages = 0;
        price = 0.0;
    }
    public Book(string title)
    {
        this.title = title;
        author = "Unknown";
        pages = 0;
        price = 0.0;
    }
    public Book(string title, string author, int pages, double price)
    {
        this.title = title;
        this.author = author;
        this.pages = pages;
        this.price = price;
    }
    public void ShowInfo()
    {
        Console.WriteLine($"Title: {title}, Author: {author}, Pages: {pages}, Price: {price}");
    }
}