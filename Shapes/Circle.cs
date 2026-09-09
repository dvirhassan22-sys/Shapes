using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shapes
{
    public class Circle : Shape, IRollAble
    {
        private double _radius;
        public double radius { get { return _radius; } set { _radius = value; } }
        public Circle(double radius, Color color) : base(color)

            { this._radius = radius; }
        
        public override double GetArea()
        {
            return Math.PI * _radius * _radius;
        }
        public override double GetPerimeter()
        {
            return 2 * Math.PI * _radius;
        }
        public override string ToString()
        {
            return $"Rectangle: Color = {color},Radius = {_radius}, Area = {GetArea()}, Perimeter = {GetPerimeter()}";
        }
        public void Roll()
        {
            Console.WriteLine("The circle is rolling");
        }
    }
}
