using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _16._4
{
    using System;

    public abstract class Shape
    {
        public abstract double Area();
    }

    public class Circle : Shape
    {
        private double radius;

        public Circle(double r)
        {
            radius = r;
        }

        public override double Area()
        {
            return 3.14 * radius * radius;
        }
    }

    public class Square : Shape
    {
        private double side;

        public Square(double s)
        {
            side = s;
        }

        public override double Area()
        {
            return side * side;
        }
    }

    class Program
    {
        static void Main()
        {
            Shape[] shapes = { new Circle(5), new Square(4) };

            foreach (var s in shapes)
            {
                Console.WriteLine(s.Area());
            }
        }
    }
}
