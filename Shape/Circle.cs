using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Shape
{
    internal class Circle : Shape
    {
        private double R;

     
        public double circle
        {
            get { return R; }
            set { R = value; }
        }
        public double Perimeter()
        {
            double P = 2 * 3.14 * R;
            Console.WriteLine("Пеример круга = {0}", P);
            return P;
        }
        public double Square()
        {
            double S = 3.14 * R * R;
            Console.WriteLine("Площадь круга = {0}\n", S);
            return S;
        }
        new public void Print()
        {
            Console.WriteLine("Радиус окружности = {0}", R);
      
        }
    }
}
