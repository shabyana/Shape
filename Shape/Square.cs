using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shape
{
    internal class Square1: Shape
    {
        private double A;
        
        public double sqr
        {
            get { return A; }
            set { A = value; }
        }

        public double Perimeter()
        {
            double P = A*4;
            Console.WriteLine("Пеример квадрата = {0}", P);
            return P;
        }
        public double Square()
        {
            double S = A*A;
            Console.WriteLine("Площадь квадрата = {0}", S);
            return S;
        }
        new public void Print()
        {
            Console.WriteLine("Сторона квадрата = {0}", A);
         
        }
        public void Rotate()
        {
            Console.WriteLine("Квадрат повернулся\n");
        }
    }
}
