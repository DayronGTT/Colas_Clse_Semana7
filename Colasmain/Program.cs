using System;
using System.Collections.Generic;
using System.Text;
using Colasmain;

namespace Colasmain
{
    public class Program
    {
        static void Main(string[] args)
        {
            Cola c = new Cola();
            c.Encolar(Console.ReadLine());
            c.Encolar(Console.ReadLine());
            c.Encolar(Console.ReadLine());
            c.Encolar(Console.ReadLine());
            Console.WriteLine("----------");
            c.Mostrar();
            Console.WriteLine("----------");
            c.Desencolar();
            c.Mostrar();
            Console.WriteLine("----------");
            Console.WriteLine(c.Pekk());
            //switch (int.Parse(Console.ReadLine()) 
            //{
            //    case 1:
            //        c.Desencolar();
            //    case 2: 
            //        c.Mostrar();
            //    case 3:
            //        c.Encolar(Console.ReadLine());
            //}
        }
    }
}
