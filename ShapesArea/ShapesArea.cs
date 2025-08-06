using System;

abstract class Shape
{
    public abstract double GetArea();
} 

class Circle : Shape
{
    private double radius;

    public Circle(double radius) 
    {
        this.radius = radius; 
    }

    public override double GetArea()
    {
        return Math.PI * radius * radius;
    }
}

class Rectangle : Shape
{
    private double width;
    private double length;

    public Rectangle(double width, double length)
    {
        this.width = width;
        this.length = length;
    }

    public override double GetArea()
    {
        return width * length;
    }
}

class Program
{
    static void Main()
    {
        Shape circle = new Circle(7);
        Shape rectangle = new Rectangle(4, 8);

        Console.WriteLine(circle.GetArea());
        Console.WriteLine(rectangle.GetArea());
    }
}