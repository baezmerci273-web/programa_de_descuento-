using System;
using System.Runtime.CompilerServices;

namespace PROGRAMA_DESCUENTO
{
    class program
    {
        static void Main(string[] arg)
        {

            int estudiante;
            int edad;
            double compra;
            double descuento;

            Console.WriteLine("COLMADO SEBASTIAN");
            Console.WriteLine("Ven y bebete eso como fuera jugo de chinola");

            Console.WriteLine("usted es estudiante?");
                estudiante= int.Parse(Console.ReadLine());
            Console.WriteLine("Que edad tiene?");
            edad = int.Parse(Console.ReadLine());
            Console.WriteLine("Cual es el valor de su  compra?");
            compra = double.Parse(Console.ReadLine());

            descuento = compra * 0.20;
            descuento = compra - descuento;

            if (estudiante==1 || edad >= 65  || compra > 1000)
            {
                Console.WriteLine("Usted aplica pra un 20% de descuento");
                Console.WriteLine("Total a pagar:" + descuento);
            }
            else
            {
                Console.WriteLine("Usted no aplica, vuelva pronto");
            }

        }
        
    }
}
