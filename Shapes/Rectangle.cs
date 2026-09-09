using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shapes
{
    public class Rectangle : Shape
    {
        private double _width;
        public double width
        {
            get { return _width; }
            set { _width = value; }
        }
        private double _height;
        public double height
        {
            get { return _height; }
            set { _height = value; }
        }
        public Rectangle(double width, double height,Color color):base(color) 
        {
            this.width = width;
            this.height = height;
        }
        public override double GetArea()
        {
            return _width * _height;
        }
        public override double GetPerimeter()
        {
            return 2 * (_height + _width);
        }
        public override string ToString()
        {
            return $"Rectangle: Color = {color},Height = {_height}, Width = {_width}, Area = {GetArea()}, Perimeter = {GetPerimeter()}";
        }
    }
}
