using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio2c_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double nota;
            string clasificacion = "";

            Console.Write("Ingrese una nota (0-20): ");
            nota = Convert.ToDouble(Console.ReadLine());

            if (nota < 0 || nota > 20)
            {
                Console.WriteLine("La nota debe estar entre 0 y 20.");
                return;
            }

            if (nota >= 0 && nota <= 10)
            {
                clasificacion = "Desaprobado";
            }
            else if (nota >= 11 && nota <= 13)
            {
                clasificacion = "Regular";
            }
            else if (nota >= 14 && nota <= 17)
            {
                clasificacion = "Bueno";
            }
            else if (nota >= 18 && nota <= 20)
            {
                clasificacion = "Excelente";
            }

            Console.WriteLine("Clasificacion:" + clasificacion);

            if (nota >= 14 && nota % 2 == 0)
            {
                Console.WriteLine("Buen desempeño con nota par");
            }

            if (nota % 2 != 0 || nota < 11)
            {
                Console.WriteLine("Necesita reforzar");
            }

            double raizC = Math.Sqrt(nota);
            double potenciaC = Math.Pow(nota, 3);

            Console.WriteLine("Raiz cuadrada: " + raizC);
            Console.WriteLine("Potencia al cubo: " + potenciaC);

            Console.ReadKey();

        }
    }
}
