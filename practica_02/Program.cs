using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double num1, num2,suma;
            Console.WriteLine("ingrese el primer numero");
            num1 = double.Parse(Console.ReadLine());
            Console.WriteLine("ingrese el segundo numero");
            num2 = double.Parse(Console.ReadLine());
            suma = num1 + num2;
            Console.WriteLine("su suma es " + suma);
            Console.ReadKey();
        }
    }
}
