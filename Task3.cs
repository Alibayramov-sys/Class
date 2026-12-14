Rectangle r1 = new Rectangle(8, 5);
Console.WriteLine("Sahe: " + r1.calculateArea());
Console.WriteLine("Perimetri: " + r1.calculatePerimeter());

public class Rectangle
{
    public double width;
    public double height;
    public Rectangle(double width, double height)
    {
        this.width = width;
        this.height = height;
    }
    public double calculateArea()
    {
        return width * height;
    }
    public double calculatePerimeter()
    {
        return 2 * (width + height);
    }
}