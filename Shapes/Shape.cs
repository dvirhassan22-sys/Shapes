using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shapes
{
    public abstract class Shape
    {
        private static int counter=0;
        private string idNum;
        public string IdNum
        {
            get { return idNum; }
            set { idNum = value; }
        }
        public enum Color
        {
            Red,
            Blue,
            Green,
            Yellow,
            Black,
            White
        }
        private Color _color;
        public Shape(Color color)
        {
            counter++;
            idNum = counter.ToString("D9");
            this._color = color;
        }
        public abstract double GetArea();
        public abstract double GetPerimeter();
        public override string ToString()
        {
            return $"Shape ID: {idNum}";
        }
        public Color color
        {
            get { return _color; }
        }
    }
}
