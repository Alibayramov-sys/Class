Product p1 = new Product(1, "Noutbuk", 1200, 10);

p1.Sell(3);
p1.Sell(20);
p1.Restock(5);
p1.Restock(-4);
p1.ShowInfo();

Product p2 = new Product(2, "Telefon", -300, 5);

public class Product
{
    public int Id;
    public string Name;
    public decimal Price;
    public int Stock;

    public Product(int id, string name, decimal price, int stock)
    {
        this.Id = id;
        this.Name = name;

        if (price > 0)
        {
            this.Price = price;
        }
        else
        {
            Console.WriteLine("Qiymet 0-dan boyuk olmalidir");
            this.Price = 1;
        }

        if (stock >= 0)
        {
            this.Stock = stock;
        }
        else
        {
            Console.WriteLine("Stok menfi ola bilmez");
            this.Stock = 0;
        }
    }

    public void Sell(int quantity)
    {
        if (quantity <= 0)
        {
            Console.WriteLine("Miqdar 0-dan boyuk olmalidir");
        }
        else if (quantity > Stock)
        {
            Console.WriteLine("Stokda kifayet qeder mehsul yoxdur");
        }
        else
        {
            Stock = Stock - quantity;
            Console.WriteLine(quantity + " eded satildi");
        }
    }

    public void Restock(int quantity)
    {
        if (quantity <= 0)
        {
            Console.WriteLine("Miqdar 0-dan boyuk olmalidir");
        }
        else
        {
            Stock = Stock + quantity;
            Console.WriteLine(quantity + " eded elave edildi");
        }
    }

    public decimal CalculateTotalValue()
    {
        return Price * Stock;
    }

    public void ShowInfo()
    {
        Console.WriteLine($"Id: {Id}, Ad: {Name}, Qiymet: {Price}, Stok: {Stock}, Umumi deyer: {CalculateTotalValue()}");
    }
}