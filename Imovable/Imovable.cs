using System;

interface Imovable
{
    void move();
}

class Car : Imovable
{
    public void move()
    {
        Console.WriteLine("Car is moving");
    }
}

class Bicycle : Imovable
{
    public void move()
    {
        Console.WriteLine("Bicycle is moving");
    }
}

class program
{
    static void Main()
    {
        Imovable Car = new Car();
        Imovable Bicycle = new Bicycle();

        Car.move();
        Bicycle.move();
    }
}