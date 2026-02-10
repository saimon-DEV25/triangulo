using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TRIANGULO.Models
{
    public class Triangulo
    {
        public double A { get; set; }
        public double B { get; set; }
        public double C { get; set; }

        public double Perimetro()
        {
            return( A + B + C) / 2.0;
        }
        public double Area()
        {
            double p = Perimetro();

         return  Math.Sqrt(p*((p-A)*(p-B)*(p-C)));
        }
    }

}