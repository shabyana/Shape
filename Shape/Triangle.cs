using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shape
{
    internal class Triangle: Shape, IRotatable
    {
        
        private double a;
        private double b;
        private double c;

        public double sideA
        {
            get { return a; }
            set { a = value; }
        }
        public double sideB
        {
            get { return b; }
            set { b = value; }
        }
        public double sideC
        {
            get { return c; }
            set { c = value; }
        }

        public double Perimeter()
        {
                double P = a + b + c;
            Console.WriteLine("Пеример треугольника = {0}", P);
            return P;
        }
            public double Square()
            {
                double p = (a + b + c) / 2;
                double S = Math.Sqrt(p * (p - a) * (p - b) * (p - c));
                Console.WriteLine("Площадь треугольника = {0}", S);
                return S;
            }
        new public void Print()
        {
           Console.WriteLine("Стороны треугольника: {0}, {1}, {2}", a, b, c);
           
        }

        public void Rotate()
        {
            Console.WriteLine("Треугольник повернулся\n");
        }
    }

}

