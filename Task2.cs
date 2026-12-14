Car car1 = new Car("Toyota", "Camry", 2020, "Blue", 100 );
car1.Start();
car1.ShowInfo();
car1.Stop();

public class Car
{
    public string brand;
    public string model;
    public int year;
    public string color;
    public int speed;

    public Car(string brand, string model, int year, string color, int speed)
    {
        this.brand = brand;
        this.model = model;
        this.year = year;
        this.color = color;
        this.speed = speed;
    }
    public void Start()
    {
        Console.WriteLine($"{year} {color} {brand} {model} is starting.");
    }
    public void ShowInfo()
    {
        Console.WriteLine($"Car Info: {year} {color} {brand} {model}, Speed: {speed}");
    }
    public void Stop()
    {
        Console.WriteLine($"{year} {color} {brand} {model} is stopping.");
    }
}
