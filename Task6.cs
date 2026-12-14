Circle c1 = new Circle(5);
c1.ShowInfo();

public class Circle
{
    private double radius;
    public Circle(double r)
    {
        radius = r;
    }
    public void ShowInfo()
    {
        Console.WriteLine($"Circle with radius: {radius}");
        Console.WriteLine($"Area: {CalculateArea()}");
        Console.WriteLine($"Circumference: {CalculateCircumference()}");
    }
    private double CalculateArea()
    {
        return 3.14 * radius * radius;
    }
    private double CalculateCircumference()
    {
        return 2 * 3.14 * radius;
    }
}