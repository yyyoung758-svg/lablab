using System;
using TriangleLib;

namespace TriangleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Triangle t1 = new Triangle();

            Triangle t2 = new Triangle(0, 0, 3, 0, 0, 4);

            Triangle t3 = new Triangle(t2);

            Console.WriteLine("t2: " + t2.GetInfo());
            Console.WriteLine("Perimeter: " + t2.GetPerimeter());
            Console.WriteLine("Area: " + t2.GetArea());

            Console.WriteLine("\nt3 (copy): " + t3.GetInfo());
        }
    }
}