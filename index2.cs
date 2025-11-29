//  violate OCP
public class AreaCalculator
{
    public double CalculateArea(string shape, double size)
    {
        if (shape == "circle")
        {
            return 3.14 * size * size;
        }
        else if (shape == "square")
        {
            return size * size;
        }
        else if (shape == "triangle")
        {
            return 0.5 * size * size;
        }

        return 0;
    }
}

class Program
{
    static void Main()
    {
        AreaCalculator a = new AreaCalculator();
        Console.WriteLine(a.CalculateArea("circle", 5));
    }
}

// //////////////////////////////////////////////////////////////////////////////////////
// corrected code OCP
public interface IShape
{
    double GetArea();
}

public class Circle : IShape
{
    public double Radius { get; set; }
    public Circle(double radius)
    {
        Radius = radius;
    }
    public double GetArea()
    {
        return 3.14 * Radius * Radius;
    }
}

// مربع
public class Square : IShape
{
    public double Side { get; set; }
    public Square(double side)
    {
        Side = side;
    }
    public double GetArea()
    {
        return Side * Side;
    }
}

public class AreaCalculator
{
    public double CalculateArea(IShape shape)
    {
        return shape.GetArea();
    }
}

class Program
{
    static void Main()
    {
        AreaCalculator calc = new AreaCalculator();

        IShape c = new Circle(5);
        IShape s = new Square(4);

        Console.WriteLine(calc.CalculateArea(c));
        Console.WriteLine(calc.CalculateArea(s));
    }
}
