using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPOCP.Shape
{
    public class rectangle : IShape
    {
        public double Length { get; set; }
        public double Width { get; set; }
        public rectangle(double length, double width)
        {
            Length = length;
            Width = width;
        }
        public double Area()
        {
            return Length * Width;
        }   

    }
}




