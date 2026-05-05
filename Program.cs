using System;
using System.Collections.Generic;

abstract class Shape : IComparable<Shape>
{
    private string name;

    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    public Shape(string name)
    {
        Name = name;
    }

    public abstract double Area();
    public abstract double Perimeter();

    public int CompareTo(Shape other)
    {
        return this.Area().CompareTo(other.Area());
    }
}

class Circle : Shape
{
    private double radius;

    public double Radius
    {
        get { return radius; }
        set { radius = value; }
    }

    public Circle(string name, double radius) : base(name)
    {
        Radius = radius;
    }

    public override double Area()
    {
        return Math.PI * radius * radius;
    }

    public override double Perimeter()
    {
        return 2 * Math.PI * radius;
    }
}

class Square : Shape
{
    private double side;

    public double Side
    {
        get { return side; }
        set { side = value; }
    }

    public Square(string name, double side) : base(name)
    {
        Side = side;
    }

    public override double Area()
    {
        return side * side;
    }

    public override double Perimeter()
    {
        return 4 * side;
    }
}

class Program
{
    static void Main()
    {
        List<Shape> shapes = new List<Shape>();

        for (int i = 0; i < 10; i++)
        {
            Console.WriteLine($"Enter shape #{i + 1} (circle/square): ");
            string type = Console.ReadLine().ToLower();

            Console.Write("Enter name: ");
            string name = Console.ReadLine();

            if (type == "circle")
            {
                Console.Write("Enter radius: ");
                double radius = double.Parse(Console.ReadLine());
                shapes.Add(new Circle(name, radius));
            }
            else if (type == "square")
            {
                Console.Write("Enter side: ");
                double side = double.Parse(Console.ReadLine());
                shapes.Add(new Square(name, side));
            }
            else
            {
                Console.WriteLine("Unknown shape. Try again.");
                i--; // repeat iteration
            }
        }

        Console.WriteLine("\nAll shapes:");
        foreach (var shape in shapes)
        {
            Console.WriteLine($"Name: {shape.Name}, Area: {shape.Area():F2}, Perimeter: {shape.Perimeter():F2}");
        }

        Shape maxPerimeterShape = shapes[0];
        foreach (var shape in shapes)
        {
            if (shape.Perimeter() > maxPerimeterShape.Perimeter())
            {
                maxPerimeterShape = shape;
            }
        }

        Console.WriteLine($"\nShape with largest perimeter: {maxPerimeterShape.Name}");

        shapes.Sort();

        Console.WriteLine("\nShapes sorted by area:");
        foreach (var shape in shapes)
        {
            Console.WriteLine($"Name: {shape.Name}, Area: {shape.Area():F2}");
        }
    }
}