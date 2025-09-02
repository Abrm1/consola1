using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace consola_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //mostar un mensaje
            Console.WriteLine("Bienvenido a C#");
            //--Definir variables
            int a, b, suma;

            //--Entrada de Datos
            //Solicitando datos
            Console.WriteLine("Ingrese primer numero");
            //Guardar los datos
            a = Convert.ToInt32(Console.ReadLine());

            //--Proceso--
            suma = a + b;

            //--Salida de Datos--
            Console.WriteLine("");
            Console.WriteLine($"La suma de (a) + (b) = (Suma)");
        }
    }
}
