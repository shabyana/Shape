using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shape
{
    internal class Program
    {
        static void Main(string[] args)
            {
                Square1 a1 = new Square1();
            a1.sqr = 10;
            a1.Perimeter();
            a1.Square();
            a1.Print();
            a1.Rotate();
            

                Circle a2 = new Circle();
            a2.circle = 5;
            a2.Print();
            a2.Perimeter();
            a2.Square();

            Triangle a3 = new Triangle();
            a3.sideA = 5;
            a3.sideB = 3;
            a3.sideC = 4;
            a3.Perimeter();
            a3.Square();
            a3.Print();
            a3.Rotate();
            

        }
    }
}
