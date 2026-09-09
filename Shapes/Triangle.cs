using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shapes
{
    public class Triangle : Shape
    {
        private double sideA;
        public double A
        {
            get { return sideA; }
            set { sideA = value; }
        }
        private double sideB;
        public double B
        {
            get { return sideB; }
            set { sideB = value; }
        }
        private double sideC;
        public double C
        {
            get { return sideC; }
            set { sideC = value; }
        }

        public Triangle(double a, double b, double c,Color color):base(color)
        {
            if (sideA + sideC >= sideB && sideA + sideB >= sideC && sideB + sideC >= sideA)
            {
                sideA = a;
                sideB = b;
                sideC = c;
            }
            else
            {
                sideA = 1; sideB = 1; sideC = 1;
            }
        }
        public Triangle() : this(1, 1, 1,Color.Black) { }
        public override double GetArea()
        {
            double s = (sideA + sideB + sideC) / 2;
            return Math.Sqrt(s * (s - sideA) * (s - sideB) * (s - sideC));
        }
        public override double GetPerimeter()
        {
            return sideA + sideB + sideC;
        }
        public override string ToString()
        {
            return $"Rectangle: Color = {color},A = {sideA}, B = {sideB},c = {sideC} ,Area = {GetArea()}, Perimeter = {GetPerimeter()}";
        }
    }
}
