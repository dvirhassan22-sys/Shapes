using System;
using System.Collections.Generic;
using Shapes;

public class Program
{
    public static void Main(string[] args)
    {
        Rectangle rectangle = new Rectangle(10, 5,Shape.Color.Green);
        Circle circle = new Circle(4,Shape.Color.Blue);
        Triangle triangle = new Triangle(3, 4, 5,Shape.Color.Red);

        Dictionary<string, Shape> shapes = new Dictionary<string, Shape>();

        shapes.Add(rectangle.IdNum, rectangle);
        shapes.Add(triangle.IdNum, triangle);
        shapes.Add(circle.IdNum, circle);

        foreach (KeyValuePair<string, Shape> item in shapes)
        {
            Console.WriteLine($"ID: {item.Key}, Shape: {item.Value}");
        }
        circle.Roll();
    }
}
