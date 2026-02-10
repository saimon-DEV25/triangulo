
using TRIANGULO.Models;

Triangulo trinagulo1 = new Triangulo();
Triangulo2 trinagulo2 = new Triangulo2();

Console.WriteLine("de as medidas do triangulo");
trinagulo1.A = double.Parse(Console.ReadLine());
trinagulo1.B = double.Parse(Console.ReadLine());
trinagulo1.C= double.Parse(Console.ReadLine());
Console.WriteLine("de as medidas do 2triangulo");
trinagulo2.A = double.Parse(Console.ReadLine());
trinagulo2.B = double.Parse(Console.ReadLine());
trinagulo2.C= double.Parse(Console.ReadLine());
trinagulo1.Perimetro();
trinagulo2.Perimetro2();


double area1 = trinagulo1.Area();
double area2 = trinagulo2.Area2();

if (area1>area2)
{
    Console.WriteLine("o 1 e maior");

}
else if (area1==area2)
{
        Console.WriteLine("sao iguais");

}
else
{
            Console.WriteLine("o 2 e maior");

}